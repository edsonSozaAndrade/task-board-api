using Lateral.Domain.Entities;
using Lateral.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Lateral.Infrastructure.Persistence
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DbContext _dbContext;

        public TaskRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProjectTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.ProjectTasks
                .Include(t => t.CreatorUser)
                .Include(t => t.AssignedUser)
                .FirstOrDefaultAsync(t => t.TaskId == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<ProjectTask>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.ProjectTasks
                .Include(t => t.CreatorUser)
                .Include(t => t.AssignedUser)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(ProjectTask projectTask, CancellationToken cancellationToken = default)
        {
            _dbContext.ProjectTasks.Add(projectTask);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(ProjectTask projectTask, CancellationToken cancellationToken = default)
        {
            _dbContext.ProjectTasks.Update(projectTask);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}