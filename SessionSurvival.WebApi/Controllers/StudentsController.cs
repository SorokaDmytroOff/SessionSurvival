using MediatR;
using Microsoft.AspNetCore.Mvc;
using SessionSurvival.Application.Students.Commands.CreateStudent;

namespace SessionSurvival.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ISender _mediator;

    public StudentsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateStudentCommand command)
    {
        var studentId = await _mediator.Send(command);

        return Ok(studentId);
    }
}