using Lateral.Application.Dtos;
using Lateral.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lateral.APIRest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IProjectTaskService _taskService;

        public TasksController(IProjectTaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTaskById(Guid id, CancellationToken cancellationToken)
        {
            var task = await _taskService.GetByIdAsync(id, cancellationToken);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TaskDto>>> GetAllTasks(CancellationToken cancellationToken)
        {
            var tasks = await _taskService.GetAllAsync(cancellationToken);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskDto createTaskDto, CancellationToken cancellationToken)
        {
            var task = await _taskService.CreateTaskAsync(createTaskDto, cancellationToken);
            return CreatedAtAction(nameof(GetTaskById), new { id = task.TaskId }, task);
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<TaskDto>> UpdateTaskStatus(Guid id, [FromBody] UpdateTaskStatusDto updateStatusDto, CancellationToken cancellationToken)
        {
            updateStatusDto.TaskId = id;
            var task = await _taskService.UpdateTaskStatusAsync(updateStatusDto, cancellationToken);

            if (task == null)
                return NotFound();

            return Ok(task);
        }
    }
}