namespace Lateral.Application.Dtos
{
    public class UpdateTaskStatusDto
    {
        public Guid TaskId { get; set; }
        public Domain.Enums.TaskStatus NewStatus { get; set; }
    }
}
