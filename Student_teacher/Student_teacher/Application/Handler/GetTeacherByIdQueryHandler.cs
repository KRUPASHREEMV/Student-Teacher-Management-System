using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Queries;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;
using Student_teacher.Application.Dto;

namespace Student_teacher.Application.Handler
{
    // Change to use TeacherDto
    public class GetTeacherByIdQueryHandler : IRequestHandler<GetTeacherByIdQuery, TeacherDto?>
    {
        private readonly ITeacherRepository _teacherRepository;

        public GetTeacherByIdQueryHandler(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public async Task<TeacherDto?> Handle(GetTeacherByIdQuery request, CancellationToken cancellationToken)
        {
            var teacher = await _teacherRepository.GetByIdAsync(request.Id);
            if (teacher == null)
                return null;

            return new TeacherDto
            {
                Id = teacher.Id,
                Name = teacher.Name,
                Student = teacher.Students != null && teacher.Students.Any()
                    ? teacher.Students.Select(s => new StudentDto
                        {
                            Id = s.Id,
                            Name = s.Name,
                            TeacherId = s.TeacherId,
                            TeacherName = teacher.Name
                        }).ToList()
                    : new List<StudentDto>()
                // Map other properties as needed
            };
        }
    }
}