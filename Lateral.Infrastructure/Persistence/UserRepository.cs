using Lateral.Domain.Entities;
using Lateral.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Lateral.Infrastructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly DbContext _dbContext;

        public UserRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserTasks
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<UserTask>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserTasks
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(UserTask userTask, CancellationToken cancellationToken = default)
        {
            _dbContext.UserTasks.Add(userTask);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(UserTask userTask, CancellationToken cancellationToken = default)
        {
            _dbContext.UserTasks.Update(userTask);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<UserTask?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserTasks
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }
    }
}