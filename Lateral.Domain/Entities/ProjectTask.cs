using Lateral.Domain.Enums;
using System.Reflection.Metadata;

namespace Lateral.Domain.Entities
{
    public class ProjectTask
    {
        public Guid TaskId { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }        

        public DateTime CreatedAt { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        public TaskPriority TaskPriority { get; set; }
        public Enums.TaskStatus Status { get; set; }

        public Guid CreatorUserId { get; set; }
        public UserTask CreatorUser { get; set; }

        public Guid? AssignedUserId { get; set; }
        public UserTask? AssignedUser { get; set; }
    }
}
