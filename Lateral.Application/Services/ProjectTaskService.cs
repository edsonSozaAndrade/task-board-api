using Lateral.Application.Dtos;
using Lateral.Domain.Entities;
using Lateral.Domain.Repositories;

namespace Lateral.Application.Services
{
    public class ProjectTaskService : IProjectTaskService
    {
        private readonly ITaskRepository _taskRepository;

        public ProjectTaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var task = await _taskRepository.GetByIdAsync(id, cancellationToken);
            return task != null ? MapToDto(task) : null;
        }

        public async Task<IReadOnlyCollection<TaskDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var tasks = await _taskRepository.GetAllAsync(cancellationToken);
            return tasks.Select(MapToDto).ToList();
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto, CancellationToken cancellationToken = default)
        {
            var projectTask = new ProjectTask
            {
                TaskId = Guid.NewGuid(),
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                CreatedAt = DateTime.UtcNow,
                DueDate = createTaskDto.DueDate,
                CompletedAt = DateTime.MinValue,
                TaskPriority = createTaskDto.TaskPriority,
                Status = Domain.Enums.TaskStatus.NotStarted,
                CreatorUserId = createTaskDto.CreatorUserId,
                AssignedUserId = createTaskDto.AssignedUser
            };

            await _taskRepository.AddAsync(projectTask, cancellationToken);
            return MapToDto(projectTask);
        }

        public async Task<TaskDto?> UpdateTaskStatusAsync(UpdateTaskStatusDto updateStatusDto, CancellationToken cancellationToken = default)
        {
            var task = await _taskRepository.GetByIdAsync(updateStatusDto.TaskId, cancellationToken);
            if (task == null)
                return null;

            task.Status = updateStatusDto.NewStatus;

            if (updateStatusDto.NewStatus == Domain.Enums.TaskStatus.Completed)
                task.CompletedAt = DateTime.UtcNow;

            await _taskRepository.UpdateAsync(task, cancellationToken);
            return MapToDto(task);
        }

        private static TaskDto MapToDto(ProjectTask task)
        {
            return new TaskDto
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate,
                CompletedAt = task.CompletedAt == DateTime.MinValue ? null : task.CompletedAt,
                TaskPriority = task.TaskPriority,
                Status = task.Status,
                CreatorUserId = task.CreatorUserId,
                CreatorUserName = task.CreatorUser?.Name,
                AssignedUserId = task.AssignedUserId,
                AssignedUserName = task.AssignedUser?.Name
            };
        }
    }
}
