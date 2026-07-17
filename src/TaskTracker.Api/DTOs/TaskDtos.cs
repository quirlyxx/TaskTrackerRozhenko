using System.ComponentModel.DataAnnotations;
using TaskTracker.Core.Entities;

namespace TaskTracker.Api.DTOs
{
    public class CreateTaskRequest
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public Guid ProjectId { get; set; }
    }

    public class UpdateTaskRequest
    {
        [MaxLength(200)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        public TaskStatusEnum? Status { get; set; }
    }

    public class ProjectShortInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public class AssigneeShortInfo
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class TaskResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public ProjectShortInfo? Project { get; set; }
        public List<AssigneeShortInfo> Assignees { get; set; } = new();
    }
}
