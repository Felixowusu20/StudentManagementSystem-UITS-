using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Models.Dtos;

public sealed class RegisterRequest
{
    [Required] public string FirstName { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public sealed class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; set; }
}

public sealed record UserSummary(string Id, string Email, string? FirstName, string? LastName);

public sealed record StudentSummary(
    int StudentId,
    string FirstName,
    string LastName,
    DateOnly? BirthDate,
    string Phone,
    int GenderId,
    int CollegeId,
    int ProgrammeId,
    int DepartmentId,
    int FacultyId,
    int LevelId);

public sealed record RegisterResponseData(string AccessToken, DateTimeOffset ExpiresAtUtc, UserSummary User);

public sealed record LoginResponseData(
    string AccessToken,
    DateTimeOffset ExpiresAtUtc,
    UserSummary User,
    StudentSummary? Student);
