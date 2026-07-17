using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Core.Entities
{
    public class UserTaskAssignment
    {
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey(nameof(Task))]
        public Guid TaskId { get; set; }
        public TaskItem? Task { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
