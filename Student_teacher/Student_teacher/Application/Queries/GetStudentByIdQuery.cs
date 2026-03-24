using MediatR;
using Student_teacher.Application.Dto;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Queries
{
    public class GetStudentByIdQuery : IRequest<StudentDto?>
    {
        public int Id { get; }

        public GetStudentByIdQuery(int id)
        {
            Id = id;
        }
    }
}
