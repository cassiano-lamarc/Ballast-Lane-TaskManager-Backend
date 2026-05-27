using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.DTO.Requests;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskRequest request)
        {
            var id = await _taskService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id }, new { success = true, data = new { id } });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null)
                return NotFound(new { success = false, message = "Task not found" });

            return Ok(new { success = true, data = task });
        }

        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var tasks = await _taskService.GetByUserIdAsync(userId);
            return Ok(new { success = true, data = tasks });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TaskRequest request)
        {
            if (id != request.Id && request.Id != Guid.Empty)
                return BadRequest(new { success = false, message = "Id mismatch" });

            request.Id = id;
            var updated = await _taskService.UpdateAsync(request);
            if (!updated)
                return NotFound(new { success = false, message = "Task not found" });

            return Ok(new { success = true });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { success = false, message = "Task not found" });

            return Ok(new { success = true });
        }
    }
}
