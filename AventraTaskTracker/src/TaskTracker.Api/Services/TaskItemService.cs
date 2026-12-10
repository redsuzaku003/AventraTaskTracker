using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Notifications;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Api.Services
{
    public interface ITaskItemService 
    {
        Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken);

        Task<IReadOnlyList<TaskItem>?> GetByProjectIdAsync(
            int projectId,
            CancellationToken cancellationToken);

        Task<TaskItem?> CreateAsync(
            int projectId,
            string title,
            string? description,
            int? assignedUserId,
            CancellationToken cancellationToken);

        Task<TaskItem?> UpdateAsync(
            int id,
            string title,
            string? description,
            int? assignedUserId,
            CancellationToken cancellationToken);

        Task<TaskItem?> UpdateStatusAsync(
            int id,
            TaskItemStatus status,
            CancellationToken cancellationToken);

        Task<TaskItem?> AssignUserAsync(
            int id,
            int assignedUserId,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> IsAssignedUserValidAsync(
            int? userId,
            CancellationToken cancellationToken);
    }

    public class TaskItemService : ITaskItemService
    {
        private readonly AppDbContext _db;
        private readonly INotificationPublisher _notificationPublisher;

        public TaskItemService(AppDbContext db, INotificationPublisher notificationPublisher)
        {
            _db = db;
            _notificationPublisher = notificationPublisher;
        }

        public async Task<IReadOnlyList<TaskItem>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _db.TaskItem
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<TaskItem>?> GetByProjectIdAsync(
            int projectId,
            CancellationToken cancellationToken)
        {
            var projectExists = await _db.Project
                .AnyAsync(p => p.Id == projectId, cancellationToken);

            if (!projectExists)
                return null;

            return await _db.TaskItem
                .AsNoTracking()
                .Where(task => task.ProjectId == projectId)
                .ToListAsync(cancellationToken);
        }

        public async Task<TaskItem?> CreateAsync(
            int projectId,
            string title,
            string? description,
            int? assignedUserId,
            CancellationToken cancellationToken)
        {
            var projectExists = await _db.Project
                .AnyAsync(p => p.Id == projectId, cancellationToken);

            if (!projectExists)
                return null;

            if (assignedUserId is not null)
            {
                var userExists = await _db.Users.AnyAsync(u => u.Id == assignedUserId, cancellationToken);

                if (!userExists)
                    return null;
            }

            var task = new TaskItem
            {
                ProjectId = projectId,
                Title = title,
                Description = description,
                AssignedUserId = assignedUserId
            };

            _db.TaskItem.Add(task);
            await _db.SaveChangesAsync(cancellationToken);

            // AW: mock notification
            await _notificationPublisher.TaskCreatedAsync(task.Id, projectId, title, cancellationToken);

            return task;
        }

        public async Task<TaskItem?> UpdateAsync(
            int id,
            string title,
            string? description,
            int? assignedUserId,
            CancellationToken cancellationToken)
        {
            var task = await _db.TaskItem
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

            if (task is null)
                return null;

            if (assignedUserId is not null)
            {
                var userExists = await _db.Users.AnyAsync(u => u.Id == assignedUserId, cancellationToken);

                if (!userExists)
                    return null;
            }

            task.Title = title;
            task.Description = description;
            task.AssignedUserId = assignedUserId;
            task.UpdatedAtUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);
            return task;
        }

        public async Task<TaskItem?> UpdateStatusAsync(
            int id,
            TaskItemStatus status,
            CancellationToken cancellationToken)
        {
            var task = await _db.TaskItem
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

            if (task is null)
                return null;

            task.Status = status;
            task.UpdatedAtUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);

            // AW: mock notification
            await _notificationPublisher.TaskStatusChangedAsync(task.Id, status, cancellationToken);

            return task;
        }

        public async Task<TaskItem?> AssignUserAsync(
           int id,
           int assignedUserId,
           CancellationToken cancellationToken)
        {
            var task = await _db.TaskItem
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

            if (task is null)
                return null;

            task.AssignedUserId = assignedUserId;
            task.UpdatedAtUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);
            return task;
        }

        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var task = await _db.TaskItem
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

            if (task is null)
                return false;

            _db.TaskItem.Remove(task);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }

        public Task<bool> IsAssignedUserValidAsync(
            int? userId,
            CancellationToken cancellationToken)
        {
            return userId is null
                ? Task.FromResult(true)
                : _db.Users.AnyAsync(u => u.Id == userId.Value, cancellationToken);
        }
    }
}
