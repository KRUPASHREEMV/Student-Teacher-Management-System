using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Command;
using Student_teacher.Application.Interface;

namespace Student_teacher.Application.Handler
{
    public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;

        public DeleteStudentCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            return await _studentRepository.DeleteAsync(request.Id);
        }
    }
}
