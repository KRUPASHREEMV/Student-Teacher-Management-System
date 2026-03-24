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
    public class GetTeacherQueryHandler : IRequestHandler<GetTeachersQuery, List<TeacherDto>>
    {
        private readonly ITeacherRepository _teacherRepository;

        public GetTeacherQueryHandler(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public async Task<List<TeacherDto>> Handle(GetTeachersQuery request, CancellationToken cancellationToken)
        {
            var teachers = await _teacherRepository.GetAllAsync();
            var result = teachers.Select(t => new TeacherDto
            {
                Id = t.Id,
                Name = t.Name,
                Student = t.Students != null && t.Students.Any()
                    ? t.Students.Select(s => new StudentDto
                        {
                            Id = s.Id,
                            Name = s.Name,
                            TeacherId = s.TeacherId,
                            TeacherName = t.Name
                        }).ToList()
                    : new List<StudentDto>()
                // Add other property mappings as needed
            }).ToList();

            return result;
        }
    }
}
