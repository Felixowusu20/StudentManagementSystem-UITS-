using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StudentPortalApi.Models.Data;
using StudentPortalApi.Models.Dtos;
using StudentPortalApi.Services.Interface;

namespace StudentPortalApi.Services.Implementation;

public sealed class StudentService : IStudentService
{
    private readonly SmsContext _context;

    public StudentService(SmsContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken ct)
    {
        var students = await _context.Students.AsNoTracking().ToListAsync(ct).ConfigureAwait(false);
        return students.Select(ToDto).ToList();
    }

    public async Task<StudentDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentId == id, ct)
            .ConfigureAwait(false);
        return student is null ? null : ToDto(student);
    }

    public async Task<StudentDto> CreateAsync(StudentUpsertRequest request, CancellationToken ct)
    {
        var photo = await ResolvePhotoBytesAsync(request.Photo, ct).ConfigureAwait(false);
        var entity = new Student
        {
            FirstName = request.FirstName?.Trim() ?? string.Empty,
            LastName = request.LastName?.Trim() ?? string.Empty,
            BirthDate = request.BirthDate,
            Phone = request.Phone,
            Photo = photo,
            GenderId = request.GenderId,
            CollegeId = request.CollegeId,
            ProgrammeId = request.ProgrammeId,
            DepartmentId = request.DepartmentId,
            FacultyId = request.FacultyId,
            LevelId = request.LevelId,
            UserId = request.UserId,
        };

        _context.Students.Add(entity);
        await _context.SaveChangesAsync(ct).ConfigureAwait(false);

        return ToDto(entity);
    }

    public async Task<StudentDto?> UpdateAsync(int id, StudentUpsertRequest request, CancellationToken ct)
    {
        var entity = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == id, ct).ConfigureAwait(false);
        if (entity is null)
            return null;

        entity.FirstName = request.FirstName?.Trim() ?? string.Empty;
        entity.LastName = request.LastName?.Trim() ?? string.Empty;
        entity.BirthDate = request.BirthDate;
        entity.Phone = request.Phone;
        entity.Photo = await ResolvePhotoBytesAsync(request.Photo, ct).ConfigureAwait(false);
        entity.GenderId = request.GenderId;
        entity.CollegeId = request.CollegeId;
        entity.ProgrammeId = request.ProgrammeId;
        entity.DepartmentId = request.DepartmentId;
        entity.FacultyId = request.FacultyId;
        entity.LevelId = request.LevelId;
        entity.UserId = request.UserId;

        await _context.SaveChangesAsync(ct).ConfigureAwait(false);
        return ToDto(entity);
    }

    public async Task<StudentDto?> PatchAsync(int id, StudentPatchRequest request, CancellationToken ct)
    {
        var entity = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentId == id, ct)
            .ConfigureAwait(false);
        if (entity is null)
            return null;

        if (request.FirstName is not null)
            entity.FirstName = request.FirstName.Trim();
        if (request.LastName is not null)
            entity.LastName = request.LastName.Trim();
        if (request.BirthDate is not null)
            entity.BirthDate = request.BirthDate;
        if (request.Phone is not null)
            entity.Phone = request.Phone;
        if (request.Photo is { Length: > 0 })
            entity.Photo = await ResolvePhotoBytesAsync(request.Photo, ct).ConfigureAwait(false);
        if (request.GenderId is not null)
            entity.GenderId = request.GenderId.Value;
        if (request.CollegeId is not null)
            entity.CollegeId = request.CollegeId.Value;
        if (request.ProgrammeId is not null)
            entity.ProgrammeId = request.ProgrammeId.Value;
        if (request.DepartmentId is not null)
            entity.DepartmentId = request.DepartmentId.Value;
        if (request.FacultyId is not null)
            entity.FacultyId = request.FacultyId.Value;
        if (request.LevelId is not null)
            entity.LevelId = request.LevelId.Value;
        if (request.UserId is not null)
            entity.UserId = request.UserId;

        await _context.SaveChangesAsync(ct).ConfigureAwait(false);

        return ToDto(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentId == id, ct)
            .ConfigureAwait(false);
        if (entity is null)
            return false;

        _context.Students.Remove(entity);
        await _context.SaveChangesAsync(ct).ConfigureAwait(false);
//show message that the student was successfully deleted
        return true;
        
        
    }

    private static async Task<byte[]> ResolvePhotoBytesAsync(IFormFile? photo, CancellationToken cancellationToken)
    {
        if (photo is { Length: > 0 })
        {
            await using var ms = new MemoryStream();
            await photo.CopyToAsync(ms, cancellationToken).ConfigureAwait(false);
            return ms.ToArray();
        }

        return Array.Empty<byte>();
    }

    private static StudentDto ToDto(Student s) =>
        new(
            s.StudentId,
            s.FirstName,
            s.LastName,
            s.BirthDate,
            s.Phone,
            s.Photo is { Length: > 0 } ? Convert.ToBase64String(s.Photo) : string.Empty,
            s.GenderId,
            s.CollegeId,
            s.ProgrammeId,
            s.DepartmentId,
            s.FacultyId,
            s.LevelId,
            s.UserId
        );
}
