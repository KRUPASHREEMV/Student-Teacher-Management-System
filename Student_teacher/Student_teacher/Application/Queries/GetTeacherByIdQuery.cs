using MediatR;
using Student_teacher.Application.Dto;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Queries
{
    public class GetTeacherByIdQuery : IRequest<TeacherDto?>  
    {
        public int Id { get; }

        public GetTeacherByIdQuery(int id)
        {
            Id = id;
        }
    }
}
