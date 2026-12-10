namespace TaskTracker.Domain.Notifications;

public interface INotificationPublisher
{
    Task TaskCreatedAsync(
        int taskId,
        int projectId,
        string title,
        CancellationToken cancellationToken);

    Task TaskStatusChangedAsync(
        int taskId,
        TaskItemStatus status,
        CancellationToken cancellationToken);
}