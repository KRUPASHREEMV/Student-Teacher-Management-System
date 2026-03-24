using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Student_teacher.Application.Command;
using Student_teacher.Application.Queries;
using Student_teacher.Application.Dto;

namespace Student_teacher.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TeacherController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTeachersQuery(), cancellationToken);
            return Ok(result); // result should be IEnumerable<TeacherDto>
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTeacherByIdQuery(id), cancellationToken);
            if (result is null) return NotFound();
            return Ok(result); // result should be TeacherDto
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TeacherDto teacherDto, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateTeacherCommand(teacherDto), cancellationToken);
            // If TeacherDto does not have Id, use Created(string.Empty, result)
            return Created(string.Empty, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TeacherDto teacherDto, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateTeacherCommand(id, teacherDto), cancellationToken);
            if (result is null) return NotFound();
            return Ok(result); // result should be TeacherDto
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var success = await _mediator.Send(new DeleteTeacherCommand(id), cancellationToken);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
