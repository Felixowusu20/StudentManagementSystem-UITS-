namespace StudentPortalApi.Models;

public sealed record ApiResponse<T>
{
    public required bool Success { get; init; }
    public required string Message { get; init; }
    public T? Data { get; init; }
    public object? Errors { get; init; }
}

