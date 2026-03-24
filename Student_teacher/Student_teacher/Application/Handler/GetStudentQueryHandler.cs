using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Queries;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;

using Student_teacher.Application.Dto;

namespace Student_teacher.Application.Handler
{
    public class GetStudentQueryHandler : IRequestHandler<GetStudentsQuery, List<StudentDto>>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentQueryHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<StudentDto>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _studentRepository.GetAllAsync();
            var result = students.Select(s => new StudentDto
            {
                Id=s.Id,
                Name = s.Name,
                TeacherId = s.TeacherId,
                TeacherName=s.Teacher.Name

            }).ToList();

            return result;
        }
    }
}
