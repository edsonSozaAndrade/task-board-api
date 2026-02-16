using Lateral.Domain.Entities;

namespace Lateral.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<UserTask>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(UserTask userTask, CancellationToken cancellationToken = default);
        Task UpdateAsync(UserTask userTask, CancellationToken cancellationToken = default);
        Task<UserTask?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}
