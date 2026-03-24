using System.Collections.Generic;
using System.Threading.Tasks;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Interface
{
    public interface ITeacherRepository
    {
        Task<List<Teacher>> GetAllAsync();
        Task<Teacher?> GetByIdAsync(int id);
        Task<Teacher> AddAsync(Teacher teacher);
        Task<Teacher?> UpdateAsync(int id, Teacher teacher);
        Task<bool> DeleteAsync(int id);
    }
}
