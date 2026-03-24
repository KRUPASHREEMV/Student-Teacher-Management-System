using System.Collections.Generic;
using System.Threading.Tasks;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Interface
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task<Student> AddAsync(Student student);
        Task<Student?> UpdateAsync(int id, Student student);
        Task<bool> DeleteAsync(int id);
    }
}
