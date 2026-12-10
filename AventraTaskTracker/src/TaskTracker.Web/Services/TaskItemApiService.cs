using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TaskTracker.Web.Services;

public sealed record TaskItemDto(
    int Id,
    string Title,
    string? Description,
    int Status,
    int ProjectId,
    int? AssignedUserId);

public sealed record UserDto(
    int Id,
    string Name,
    string? UserName,
    string? Email);

public sealed class TaskItemApiService(
    IHttpClientFactory clients,
    AuthService auth)
{
    private readonly HttpClient _client = clients.CreateClient("TaskTrackerApi");

    public async Task<IReadOnlyList<TaskItemDto>> GetByProjectIdAsync(
        int projectId,
        CancellationToken cancellationToken = default)
    {
        if (!auth.IsLoggedIn)
            throw new UnauthorizedAccessException("Please log in to view tasks.");

        using var request = new HttpRequestMessage(
            HttpMethod.Get, $"TaskItem/project/{projectId}");
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        using var response = await _client.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var details = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(details)
                    ? $"Task API request failed ({(int)response.StatusCode})."
                    : details,
                inner: null,
                statusCode: response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<List<TaskItemDto>>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty task response.");
    }

    public async Task<TaskItemDto> CreateAsync(
    int projectId,
    string title,
    string? description,
    CancellationToken cancellationToken = default)
    {
        if (!auth.IsLoggedIn)
            throw new UnauthorizedAccessException("Please log in to create tasks.");

        using var request = new HttpRequestMessage(
            HttpMethod.Post, $"TaskItem/project/{projectId}")
        {
            Content = JsonContent.Create(new
            {
                Title = title,
                Description = description,
                AssignedUserId = (int?)null
            })
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TaskItemDto>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty created-task response.");
    }

    public async Task<TaskItemDto> AssignUserAsync(
    int taskId,
    int assignedUserId,
    CancellationToken cancellationToken = default)
    { 
        using var request = CreateAuthorizedRequest(HttpMethod.Patch, $"TaskItem/{taskId}/assignUser");
        request.Content = JsonContent.Create(new { AssignedUserId = assignedUserId });


        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TaskItemDto>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty assignment response.");
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(
    CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(HttpMethod.Get, "api/users");
        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<UserDto>>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty users response.");
    }

    public async Task<TaskItemDto> UpdateAsync(
        int id,
        string title,
        string? description,
        int? assignedUserId,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(HttpMethod.Put, $"TaskItem/{id}");
        request.Content = JsonContent.Create(new { Title = title, Description = description, AssignedUserId = assignedUserId });

        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TaskItemDto>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty updated-task response.");
    }

    public async Task<TaskItemDto> UpdateStatusAsync(
        int id,
        int status,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(HttpMethod.Patch, $"TaskItem/{id}/status");
        request.Content = JsonContent.Create(new { Status = status });

        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TaskItemDto>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty status response.");
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(HttpMethod.Delete, $"TaskItem/{id}");
        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string uri)
    {
        if (!auth.IsLoggedIn)
            throw new UnauthorizedAccessException("Please log in to manage tasks.");

        var request = new HttpRequestMessage(method, uri);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        return request;
    }
    private static async Task EnsureSuccessAsync(
    HttpResponseMessage response,
    CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        var details = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(details)
                ? $"Task API request failed ({(int)response.StatusCode})."
                : details,
            inner: null,
            statusCode: response.StatusCode);
    }
}