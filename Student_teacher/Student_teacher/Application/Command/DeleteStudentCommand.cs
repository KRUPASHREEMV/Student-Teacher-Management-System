using MediatR;

namespace Student_teacher.Application.Command
{
    public class DeleteStudentCommand : IRequest<bool>
    {
        public int Id { get; }

        public DeleteStudentCommand(int id)
        {
            Id = id;
        }
    }
}
