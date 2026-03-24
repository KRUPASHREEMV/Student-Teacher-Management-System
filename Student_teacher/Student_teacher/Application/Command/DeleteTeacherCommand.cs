using MediatR;

namespace Student_teacher.Application.Command
{
    public class DeleteTeacherCommand : IRequest<bool>
    {
        public int Id { get; }

        public DeleteTeacherCommand(int id)
        {
            Id = id;
        }
    }
}
