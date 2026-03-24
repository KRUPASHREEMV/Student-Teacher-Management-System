using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Command;
using Student_teacher.Application.Dto;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Handler
{
    public class CreateTeacherCommandHandler : IRequestHandler<CreateTeacherCommand, TeacherDto>
    {
        private readonly ITeacherRepository _teacherRepository;

        public CreateTeacherCommandHandler(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public async Task<TeacherDto> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
        {
            
            var teacher = new Teacher
            {
                Name = request.TeacherDto.Name,
                // Map other properties as needed
            };

            var createdTeacher = await _teacherRepository.AddAsync(teacher);

            // Map Teacher entity back to TeacherDto
            return new TeacherDto
            {
                Id= createdTeacher.Id,
                Name = createdTeacher.Name
           

                // Map other properties as needed
            };
        }
    }
}
