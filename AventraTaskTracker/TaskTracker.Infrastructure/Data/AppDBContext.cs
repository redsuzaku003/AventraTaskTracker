using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Identity;

namespace TaskTracker.Infrastructure.Data
{
    public class AppDbContext(
    DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>(options)
    {
        public DbSet<Project> Project => Set<Project>();
        public DbSet<TaskItem> TaskItem => Set<TaskItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(task => task.AssignedUserId)
                .OnDelete(DeleteBehavior.SetNull);

            DataSeed(modelBuilder);
        }

        private void DataSeed(ModelBuilder modelBuilder)
        {
            var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Project>().HasData(
            new Project
            {
                Id = 1,
                Name = "Website Redesign",
                Description = "Refresh the company website.",
                CreatedAtUtc = createdAt
            },
            new Project
            {
                Id = 2,
                Name = "Mobile App",
                Description = "Build the companion mobile app.",
                CreatedAtUtc = createdAt
            });

            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    ProjectId = 1,
                    Title = "Create wireframes",
                    Description = "Draft the main page layouts.",
                    Status = TaskItemStatus.Todo,
                    CreatedAtUtc = createdAt
                },
                new TaskItem
                {
                    Id = 2,
                    ProjectId = 1,
                    Title = "Implement landing page",
                    Description = "Build the approved landing page design.",
                    Status = TaskItemStatus.InProgress,
                    CreatedAtUtc = createdAt
                },
                new TaskItem
                {
                    Id = 3,
                    ProjectId = 2,
                    Title = "Set up app navigation",
                    Description = "Create the initial navigation structure.",
                    Status = TaskItemStatus.Todo,
                    CreatedAtUtc = createdAt
                });
        }
    }


}
