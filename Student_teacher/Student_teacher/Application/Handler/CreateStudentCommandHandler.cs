using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Student_teacher.Application.Command;
using Student_teacher.Application.Dto;
using Student_teacher.Application.Interface;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Application.Handler
{
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, StudentDto>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ITeacherRepository _teacherRepository; // Add teacher repository

        public CreateStudentCommandHandler(IStudentRepository studentRepository, ITeacherRepository teacherRepository)
        {
            _studentRepository = studentRepository;
            _teacherRepository = teacherRepository; // Initialize teacher repository
        }

        public async Task<StudentDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                Name = request.StudentDto.Name,
                TeacherId = request.StudentDto.TeacherId ?? 0
            };

            var createdStudent = await _studentRepository.AddAsync(student);

            // Fetch the teacher entity to get the name
            Teacher? teacher = null;
            if (createdStudent.TeacherId != 0)
            {
                // You need a teacher repository or a way to fetch the teacher by ID
                teacher = await _teacherRepository.GetByIdAsync(createdStudent.TeacherId);
            }

            return new StudentDto
            {
                Id = createdStudent.Id,
                Name = createdStudent.Name,
                TeacherId = createdStudent.TeacherId,
                TeacherName = teacher?.Name
            };
        }
    }
}
