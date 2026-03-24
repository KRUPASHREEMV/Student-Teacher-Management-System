using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Queries;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;
using Student_teacher.Application.Dto;

namespace Student_teacher.Application.Handler
{
    // Change the handler to return StudentDto? instead of Student?
    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, StudentDto?>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentByIdQueryHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<StudentDto?> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _studentRepository.GetByIdAsync(request.Id);
            if (result == null)
            {
                return null;
            }
            return new StudentDto
            {
                Id = result.Id,
                Name = result.Name,
                TeacherId = result.TeacherId,
                TeacherName = result.Teacher?.Name

            };
        }
    }
}
