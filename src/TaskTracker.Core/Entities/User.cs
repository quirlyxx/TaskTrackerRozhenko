using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Core.Entities
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public ICollection<UserTaskAssignment> Assignments { get; set; } = new List<UserTaskAssignment>();
    }
}
