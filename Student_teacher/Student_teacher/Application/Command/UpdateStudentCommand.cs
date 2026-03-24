using MediatR;
using Student_teacher.Application.Dto;

namespace Student_teacher.Application.Command
{
    public class UpdateStudentCommand : IRequest<StudentDto>
    {
        public int Id { get; }
        public StudentDto StudentDto { get; }

        public UpdateStudentCommand(int id, StudentDto studentDto)
        {
            Id = id;
            StudentDto = studentDto;
        }
    }
}
