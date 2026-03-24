using MediatR;
using Student_teacher.Application.Dto;

namespace Student_teacher.Application.Command
{
    public class CreateTeacherCommand : IRequest<TeacherDto>
    {
        public TeacherDto TeacherDto { get; }

        public CreateTeacherCommand(TeacherDto teacherDto)
        {
            TeacherDto = teacherDto;
        }
    }
}
