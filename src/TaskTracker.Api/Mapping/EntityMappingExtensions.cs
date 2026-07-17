using TaskTracker.Api.DTOs;
using TaskTracker.Core.Entities;

namespace TaskTracker.Api.Mapping
{
    public static class EntityMappingExtensions
    {
        public static ProjectResponse ToResponse(this Project project)
        {
            return new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                Code = project.Code,
                CreatedAt = project.CreatedAt
            };
        }

        public static TaskResponse ToResponse(this TaskItem task)
        {
            return new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status.ToString(),
                Project = task.Project is null
                    ? null
                    : new ProjectShortInfo
                    {
                        Id = task.Project.Id,
                        Name = task.Project.Name,
                        Code = task.Project.Code
                    },
                Assignees = task.Assignments
                    .Where(a => a.User is not null)
                    .Select(a => new AssigneeShortInfo { Id = a.User!.Id, UserName = a.User!.UserName })
                    .ToList()
            };
        }

        public static UserResponse ToResponse(this User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email
            };
        }
    }
}
