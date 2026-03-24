using MediatR;
using Student_teacher.Application.Dto;

namespace Student_teacher.Application.Command
{
    public class UpdateTeacherCommand : IRequest<TeacherDto?>
    {
        public int Id { get; }
        public TeacherDto TeacherDto { get; }

        public UpdateTeacherCommand(int id, TeacherDto teacherDto)
        {
            Id = id;
            TeacherDto = teacherDto;
        }
    }
}
