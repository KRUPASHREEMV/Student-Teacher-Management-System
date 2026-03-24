using MediatR;
using Student_teacher.Application.Dto;
using System.Collections.Generic;

namespace Student_teacher.Application.Queries
{
    public class GetStudentsQuery : IRequest<List<StudentDto>>
    {
    }
}
