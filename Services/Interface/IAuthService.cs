using StudentPortalApi.Models.Dtos;

namespace StudentPortalApi.Services.Interface;

public sealed record AuthResult<T>(bool Success, string Message, T? Data, IReadOnlyList<string>? Errors)
{
    public static AuthResult<T> Ok(T data, string message) => new(true, message, data, null);

    public static AuthResult<T> Fail(string message, IReadOnlyList<string>? errors = null) =>
        new(false, message, default, errors);
}

public interface IAuthService
{
    Task<AuthResult<RegisterResponseData>> RegisterAsync(RegisterRequest request, CancellationToken ct);

    Task<AuthResult<LoginResponseData>> LoginAsync(LoginRequest request, CancellationToken ct);
}
