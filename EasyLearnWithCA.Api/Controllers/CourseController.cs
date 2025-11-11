using EasyLearnWithCA.Application.Course.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class CourseController : ControllerBase
{
    private readonly IMediator _mediator;
    public CourseController(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[HttpGet]
    //public async Task<IActionResult> GetAll(string search = "", int page = 1, int pageSize = 10)
    //{
    //    var result = await _mediator.Send(new GetAllCoursesQuery(search, page, pageSize));
    //    return Ok(result);
    //}

    //[HttpGet("{id}")]
    //public async Task<IActionResult> GetById(int id)
    //{
    //    var result = await _mediator.Send(new GetCourseByIdQuery(id));
    //    if (result == null) return NotFound();
    //    return Ok(result);
    //}

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCourseCommand command)
    {
        var id = await _mediator.Send(command);
        //return CreatedAtAction(nameof(GetById), new { id }, new { id });
        return Ok(new { message = "Course created successfully", id });
    }

    //[HttpPut("{id}")]
    //public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseCommand command)
    //{
    //    if (id != command.CourseId) return BadRequest();
    //    var result = await _mediator.Send(command);
    //    if (!result) return NotFound();
    //    return Ok();
    //}

    //[HttpDelete("{id}")]
    //public async Task<IActionResult> Delete(int id)
    //{
    //    var result = await _mediator.Send(new DeleteCourseCommand(id));
    //    if (!result) return NotFound();
    //    return Ok();
    //}
}