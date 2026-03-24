using MediatR;
using Student_teacher.Application.Dto;

namespace Student_teacher.Application.Command
{
    public class CreateStudentCommand : IRequest<StudentDto>
    {
        public StudentDto StudentDto { get; }

        public CreateStudentCommand(StudentDto studentDto)
        {
            StudentDto = studentDto;
        }
    }
}
