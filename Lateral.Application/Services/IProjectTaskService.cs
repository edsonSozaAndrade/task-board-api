using Lateral.Application.Dtos;
using Lateral.Domain.Entities;
using Lateral.Domain.Repositories;

namespace Lateral.Application.Services
{
    public interface IProjectTaskService
    {
        public Task<TaskDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        public Task<IReadOnlyCollection<TaskDto>> GetAllAsync(CancellationToken cancellationToken = default);

        public Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto, CancellationToken cancellationToken = default);

        public Task<TaskDto?> UpdateTaskStatusAsync(UpdateTaskStatusDto updateStatusDto, CancellationToken cancellationToken = default);
    }
}
