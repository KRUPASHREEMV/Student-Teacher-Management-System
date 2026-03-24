using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;
using Student_teacher.Infrastructure.Data;

namespace Student_teacher.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StudentRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            var result= await _dbContext.Students
                .Include(s => s.Teacher)
                .AsNoTracking()
                .ToListAsync();
            return result;

        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _dbContext.Students
                .Include(s => s.Teacher)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student> AddAsync(Student student)
        {
            _dbContext.Students.Add(student);
            await _dbContext.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> UpdateAsync(int id, Student student)
        {
            var existing = await _dbContext.Students.FindAsync(id);
            if (existing == null)
                return null;

            existing.Name = student.Name;
            existing.TeacherId = student.TeacherId;
            existing.CreatedDate = student.CreatedDate;

            await _dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if (student == null)
                return false;

            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
