using EasyLearnWithCA.Application.Category.Commands;
using EasyLearnWithCA.Application.Category.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace EasyLearnWithCA.Api.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var categories = await _mediator.Send(new GetAllCategoryCoursesQuery());
                return Ok(categories);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while fetching categories");
                return StatusCode(500, new { message = "Error fetching categories" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var category = await _mediator.Send(new GetCategoryCourseByIdQuery(id));
                if (category == null) return NotFound();
                return Ok(category);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while fetching category by ID");
                return StatusCode(500, new { message = "Error fetching category" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
        {
            try
            {
                var newCategoryId = await _mediator.Send(command);
                //return CreatedAtAction(nameof(GetById), new { id = newCategoryId }, new { id = newCategoryId });
                return Ok(new { message = "Category created successfully", id = newCategoryId });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while creating category");
                return StatusCode(500, new { message = "Error creating category" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryCourseCommand command)
        {
            if (id != command.Id)
                return BadRequest(new { message = "Id mismatch" });

            try
            {
                var result = await _mediator.Send(command);
                if (!result) return NotFound();
                return Ok(new { message = "Category updated successfully" });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while updating category");
                return StatusCode(500, new { message = "Error updating category" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new DeleteCategoryCourseCommand(id));
                if (!result) return NotFound();
                return Ok(new { message = "Category deleted successfully" });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while deleting category");
                return StatusCode(500, new { message = "Error deleting category" });
            }
        }
    }
}
