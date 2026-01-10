using tasksApi.Enums;

namespace tasksApi.Models
{
    public class Tasks
    {
        public required string Id { get; set; }
        
        public string? Title { get; set; }

        public string? Description { get; set; }

        public StatusEnum Status { get; set; }

        public required DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
