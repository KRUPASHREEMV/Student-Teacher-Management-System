using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Command;
using Student_teacher.Application.Dto;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Handler
{
    public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentDto?>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ITeacherRepository _teacherRepository; // Add this

        public UpdateStudentCommandHandler(IStudentRepository studentRepository, ITeacherRepository teacherRepository)
        {
            _studentRepository = studentRepository;
            _teacherRepository = teacherRepository; // Add this
        }

        public async Task<StudentDto?> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            // Map StudentDto to Student entity
            var student = new Student
            {
                Id = request.StudentDto.Id.HasValue ? request.StudentDto.Id.Value : 0,
                Name = request.StudentDto.Name,
                TeacherId = request.StudentDto.TeacherId.HasValue ? request.StudentDto.TeacherId.Value : 0,
                // Map other properties as needed
            };

            var updatedStudent = await _studentRepository.UpdateAsync(request.Id, student);

            if (updatedStudent is null)
                return null;

            Teacher? teacher = null;
            if (updatedStudent.TeacherId != 0)
            {
                teacher = await _teacherRepository.GetByIdAsync(updatedStudent.TeacherId);
                
            }

            // Map Student entity back to StudentDto
            return new StudentDto
            {
                Id = updatedStudent.Id,
                Name = updatedStudent.Name,
                TeacherId = updatedStudent.TeacherId,
                TeacherName = teacher ?.Name
                // Map other properties as needed
            };
        }
    }
}
