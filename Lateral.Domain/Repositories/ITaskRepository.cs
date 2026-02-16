using Lateral.Domain.Entities;

namespace Lateral.Domain.Repositories
{
    public interface ITaskRepository
    {
        Task<ProjectTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<ProjectTask>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(ProjectTask projectTask, CancellationToken cancellationToken = default);
        Task UpdateAsync(ProjectTask projectTask, CancellationToken cancellationToken = default);
    }
}
