using Microsoft.Extensions.Logging;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Notifications;

namespace TaskTracker.Infrastructure.Notifications;

public sealed class LoggingNotificationPublisher(
    ILogger<LoggingNotificationPublisher> logger) : INotificationPublisher
{
    public Task TaskCreatedAsync(
        int taskId,
        int projectId,
        string title,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Mock notification: task {TaskId} titled {Title} was created in project {ProjectId}.",
            taskId, title, projectId);

        return Task.CompletedTask;
    }

    public Task TaskStatusChangedAsync(
        int taskId,
        TaskItemStatus status,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Mock notification: task {TaskId} status changed to {Status}.",
            taskId, status);

        return Task.CompletedTask;
    }
}