using Lateral.Domain.Enums;

namespace Lateral.Application.Dtos
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public TaskPriority TaskPriority { get; set; }
        public Guid CreatorUserId { get; set; }
        public Guid? AssignedUser { get; set; }
    }
}
