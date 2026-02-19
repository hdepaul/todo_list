using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TaskManager.API.DTOs;
using TaskManager.Application;
using TaskManager.Infrastructure;

namespace TaskManager.API
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {

        private readonly ITaskService _taskService;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ILogger<TasksController> logger, ITaskService taskService) 
        {
            _taskService = taskService;
            _logger = logger;
        }

        [HttpGet("filter")]
        public async Task<ActionResult> Filter([FromQuery] bool? completed)
        {
            var tasks = completed.HasValue ? 
                await _taskService.GetFilteredByStatus(completed.Value):
                await _taskService.GetAllAsync();

            return Ok(tasks);

        }

        [HttpGet("completedByUser")]
        public async Task<ActionResult> CompletedByUser()
        {
            var tasks =  await _taskService.GetTaskByUser();

            return Ok(tasks);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Get([Required] Guid id)
        {

            var task = await _taskService.GetByIdAsync(id);
            if (task == null) {
                
                _logger.LogWarning("Task {TaskId} not found", id);
                return NotFound();
            }
            return Ok(task);

        }

        [HttpPost("create")]
        public async Task<ActionResult> Create([FromBody] CreateTaskDTO task)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newTask = await _taskService.AddAsync(task);

            _logger.LogInformation("Task {title} Created", task.Title);

            return CreatedAtAction(nameof(Get), new { id = newTask.Id }, newTask );
        }

        [HttpPut("{id}/complete")]
        public async Task<ActionResult> Complete([FromRoute] Guid id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null)
            {

                _logger.LogWarning("Task {TaskId} not found", id);
                return NotFound();
            }

            await _taskService.Complete(id);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null)
            {

                _logger.LogWarning("Task {TaskId} not found", id);
                return NotFound();
            }

            await _taskService.DeleteAsync(id);
            return NoContent();
        }
    }
}
