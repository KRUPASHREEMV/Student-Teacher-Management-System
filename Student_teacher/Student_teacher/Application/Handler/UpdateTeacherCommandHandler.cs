using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Command;
using Student_teacher.Application.Dto;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Handler
{
    public class UpdateTeacherCommandHandler : IRequestHandler<UpdateTeacherCommand, TeacherDto?>
    {
        private readonly ITeacherRepository _teacherRepository;

        public UpdateTeacherCommandHandler(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public async Task<TeacherDto?> Handle(UpdateTeacherCommand request, CancellationToken cancellationToken)
        {
            // Map TeacherDto to Teacher entity
            var teacher = new Teacher
            {
                Name = request.TeacherDto.Name,
                Students = new List<Student>()
                // Map other properties as needed
            };

            var updatedTeacher = await _teacherRepository.UpdateAsync(request.Id, teacher);

            if (updatedTeacher is null)
                return null;

            // Map Teacher entity back to TeacherDto
            return new TeacherDto
            {
                Name = updatedTeacher.Name,
                Student = updatedTeacher.Students != null && updatedTeacher.Students.Any()
                    ? updatedTeacher.Students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                TeacherId = s.TeacherId,
                TeacherName = updatedTeacher.Name
            }).ToList()
                    : new List<StudentDto>()

                // Map other properties as needed
            };
        }
    }
}
