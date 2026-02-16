using Lateral.Domain.Entities;

namespace Lateral.Tests.Fixtures
{
    public class ProjectTaskFixture : IDisposable
    {
        public Guid TaskId { get; }
        public Guid CreatorUserId { get; }
        public Guid AssignedUserId { get; }

        public ProjectTaskFixture()
        {
            TaskId = Guid.NewGuid();
            CreatorUserId = Guid.NewGuid();
            AssignedUserId = Guid.NewGuid();
        }

        public ProjectTask CreateValidTask(
            string title = "Test Task",
            string description = "Test Description",
            Domain.Enums.TaskStatus status = Domain.Enums.TaskStatus.NotStarted,
            Domain.Enums.TaskPriority priority = Domain.Enums.TaskPriority.Medium)
        {
            return new ProjectTask
            {
                TaskId = TaskId,
                Title = title,
                Description = description,
                CreatedAt = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(7),
                CompletedAt = null,
                Status = status,
                TaskPriority = priority,
                CreatorUserId = CreatorUserId,
                CreatorUser = new UserTask
                {
                    Id = CreatorUserId,
                    Name = "Test Creator",
                    Email = "creator@test.com"
                },
                AssignedUserId = AssignedUserId,
                AssignedUser = new UserTask
                {
                    Id = AssignedUserId,
                    Name = "Test Assigned",
                    Email = "assigned@test.com"
                }
            };
        }

        public IEnumerable<ProjectTask> CreateMultipleTasks(int count = 3)
        {
            var tasks = new List<ProjectTask>();
            for (int i = 0; i < count; i++)
            {
                tasks.Add(new ProjectTask
                {
                    TaskId = Guid.NewGuid(),
                    Title = $"Test Task {i + 1}",
                    Description = $"Test Description {i + 1}",
                    CreatedAt = DateTime.UtcNow.AddDays(-i),
                    DueDate = DateTime.UtcNow.AddDays(7 - i),
                    CompletedAt = null,
                    Status = (Domain.Enums.TaskStatus)(i % 5),
                    TaskPriority = (Domain.Enums.TaskPriority)((i % 4) + 1),
                    CreatorUserId = CreatorUserId,
                    CreatorUser = new UserTask
                    {
                        Id = CreatorUserId,
                        Name = "Test Creator",
                        Email = "creator@test.com"
                    }
                });
            }
            return tasks;
        }

        public void Dispose()
        {
        }
    }
}
