using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;
using Student_teacher.Infrastructure.Data;

namespace Student_teacher.Infrastructure.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public TeacherRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Teacher>> GetAllAsync()
        {
            var result= await _dbContext.Teachers
                .Include(t => t.Students)
                .AsNoTracking()
                .ToListAsync();
            return result;
        }

        public async Task<Teacher?> GetByIdAsync(int id)
        {
            return await _dbContext.Teachers
                .Include(t => t.Students)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Teacher> AddAsync(Teacher teacher)
        {
            _dbContext.Teachers.Add(teacher);
            await _dbContext.SaveChangesAsync();
            return teacher;
        }

        public async Task<Teacher?> UpdateAsync(int id, Teacher teacher)
        {
            var existing = await _dbContext.Teachers.FindAsync(id);
            if (existing == null)
                return null;

            existing.Name = teacher.Name;
            existing.CreatedDate = teacher.CreatedDate;

            await _dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var teacher = await _dbContext.Teachers.FindAsync(id);
            if (teacher == null)
                return false;

            _dbContext.Teachers.Remove(teacher);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
