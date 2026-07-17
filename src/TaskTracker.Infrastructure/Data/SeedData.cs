using TaskTracker.Core.Entities;

namespace TaskTracker.Infrastructure.Data
{
    public static class SeedData
    {
        public static void EnsureSeeded(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Projects.Any())
            {
                return;
            }

            var projectApp = new Project
            {
                Id = Guid.NewGuid(),
                Name = "Rozhenko Mobile App",
                Code = "APP",
                CreatedAt = DateTime.UtcNow
            };

            var projectCms = new Project
            {
                Id = Guid.NewGuid(),
                Name = "Content Management System",
                Code = "CMS",
                CreatedAt = DateTime.UtcNow
            };

            var userOleg = new User { Id = Guid.NewGuid(), UserName = "oleksandr.rozhenko", Email = "oleksandr.rozhenko@example.com" };
            var userAnna = new User { Id = Guid.NewGuid(), UserName = "anna.kovalenko", Email = "anna.kovalenko@example.com" };

            var task1 = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "123123",
                Description = "123123",
                Status = TaskStatusEnum.InProgress,
                ProjectId = projectApp.Id
            };

            var task2 = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "gg",
                Description = "sfgsdfg",
                Status = TaskStatusEnum.InProgress,
                ProjectId = projectApp.Id
            };

            var task3 = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "sfgsgfs",
                Description = null,
                Status = TaskStatusEnum.Todo,
                ProjectId = projectCms.Id
            };

            context.Projects.AddRange(projectApp, projectCms);
            context.Users.AddRange(userOleg, userAnna);
            context.Tasks.AddRange(task1, task2, task3);

            context.UserTaskAssignments.Add(new UserTaskAssignment
            {
                UserId = userOleg.Id,
                TaskId = task1.Id,
                AssignedAt = DateTime.UtcNow
            });

            context.UserTaskAssignments.Add(new UserTaskAssignment
            {
                UserId = userAnna.Id,
                TaskId = task2.Id,
                AssignedAt = DateTime.UtcNow
            });

            context.SaveChanges();
        }
    }
}
