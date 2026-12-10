namespace TaskTracker.Api.Contracts
{
    public record CreateUpdateTaskItemRequest(string Title, string? Description, int? AssignedUserId);
    public record UpdateTaskStatusRequest(TaskItemStatus Status);
    public record AssignUserRequest(int AssignedUserId);

}
