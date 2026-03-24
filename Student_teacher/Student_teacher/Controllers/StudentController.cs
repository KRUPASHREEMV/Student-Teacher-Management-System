using MediatR;
using Microsoft.AspNetCore.Mvc;
using Student_teacher.Application.Command;
using Student_teacher.Application.Queries;
using Student_teacher.Application.Dto;
using Student_teacher.Domain.Entities;

namespace Student_teacher.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStudentsQuery(), cancellationToken);
            return Ok(result); // result should be IEnumerable<StudentDto>
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStudentByIdQuery(id), cancellationToken);

            if (result is null)
                return NotFound();

            return Ok(result); // result should be StudentDto
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentDto studentDto, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateStudentCommand(studentDto), cancellationToken);
            return Created(string.Empty, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentDto studentDto, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateStudentCommand(id, studentDto), cancellationToken);

            if (result is null)
                return NotFound();

            return Ok(result); // result should be StudentDto
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteStudentCommand(id), cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}