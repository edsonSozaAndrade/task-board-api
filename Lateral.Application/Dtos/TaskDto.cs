using Lateral.Domain.Enums;

namespace Lateral.Application.Dtos
{
    public class TaskDto
    {
        public Guid TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public TaskPriority TaskPriority { get; set; }
        public Domain.Enums.TaskStatus Status { get; set; }
        public Guid CreatorUserId { get; set; }
        public string? CreatorUserName { get; set; }
        public Guid? AssignedUserId { get; set; }
        public string? AssignedUserName { get; set; }
    }
}
