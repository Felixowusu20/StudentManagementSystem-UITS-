using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace StudentPortalApi.Models.Dtos;

public sealed record StudentDto(
    int StudentId,
    string FirstName,
    string LastName,
    DateOnly? BirthDate,
    string Phone,
    string PhotoBase64,
    int GenderId,
    int CollegeId,
    int ProgrammeId,
    int DepartmentId,
    int FacultyId,
    int LevelId,
    string UserId);

public sealed class StudentPatchRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string? Phone { get; set; }
    public IFormFile? Photo { get; set; }
    public int? GenderId { get; set; }
    public int? CollegeId { get; set; }
    public int? ProgrammeId { get; set; }
    public int? DepartmentId { get; set; }
    public int? FacultyId { get; set; }
    public int? LevelId { get; set; }
    public string? UserId { get; set; }
}

public sealed class StudentUpsertRequest
{
    [Required] public string FirstName { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }

    [Required] public string Phone { get; set; } = string.Empty;

    // Optional multipart file; if omitted or empty, photo is stored as empty bytes.
    public IFormFile? Photo { get; set; }

    [Required] public int GenderId { get; set; }
    [Required] public int CollegeId { get; set; }
    [Required] public int ProgrammeId { get; set; }
    [Required] public int DepartmentId { get; set; }
    [Required] public int FacultyId { get; set; }
    [Required] public int LevelId { get; set; }

    // Identity user id owning this student record
    [Required] public string UserId { get; set; } = string.Empty;
}

