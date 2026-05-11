using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPortalApi.Models;
using StudentPortalApi.Models.Dtos;
using StudentPortalApi.Services.Interface;

namespace StudentPortalApi.Controllers;

[ApiVersion("1.0")]
[ApiVersion("1.1")]
[ApiController]
[Route("api/v{version:apiVersion}/students")]
[Authorize]
public sealed class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    /// <summary>
    /// Gets all students.
    /// </summary>
    /// <response code="200">Returns the students list.</response>
    /// <response code="401">Missing or invalid access token.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StudentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var students = await _studentService.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return Ok(students);
    }

    /// <summary>
    /// Gets a student by id.
    /// </summary>
    /// <response code="200">Returns the student.</response>
    /// <response code="401">Missing or invalid access token.</response>
    /// <response code="404">Student was not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var student = await _studentService.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (student is null)
            return NotFound();
        return Ok(student);
    }

    /// <summary>
    /// Creates a new student.
    /// </summary>
    /// <response code="201">Student created successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Missing or invalid access token.</response>
    [HttpPost]
    [Consumes("application/x-www-form-urlencoded", "multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<StudentDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Create(
        [FromForm] StudentUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await _studentService.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        var version = RouteData.Values["version"]?.ToString() ?? "1.0";
        return CreatedAtAction(
            nameof(GetById),
            new { version, id = dto.StudentId },
            new ApiResponse<StudentDto>
            {
                Success = true,
                Message = "Student created successfully.",
                Data = dto,
            });
    }

    /// <summary>
    /// Partially updates a student. Only provided fields are changed.
    /// </summary>
    /// <response code="200">Student updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Missing or invalid access token.</response>
    /// <response code="404">Student was not found.</response>
    [HttpPatch("{id:int}")]
    [Consumes("application/x-www-form-urlencoded", "multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<StudentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Patch(
        int id,
        [FromForm] StudentPatchRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await _studentService.PatchAsync(id, request, cancellationToken).ConfigureAwait(false);
        if (dto is null)
            return NotFound();

        return Ok(new ApiResponse<StudentDto>
        {
            Success = true,
            Message = "Student updated successfully.",
            Data = dto,
        });
    }

    /// <summary>
    /// Fully updates (replaces) a student. Available in API version 1.1 only.
    /// </summary>
    /// <response code="200">Student updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Missing or invalid access token.</response>
    /// <response code="404">Student was not found.</response>
    [HttpPut("{id:int}")]
    [MapToApiVersion("1.1")]
    [Consumes("application/x-www-form-urlencoded", "multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<StudentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Update(int id, [FromForm] StudentUpsertRequest request, CancellationToken cancellationToken)
    {
        var dto = await _studentService.UpdateAsync(id, request, cancellationToken).ConfigureAwait(false);
        if (dto is null) return NotFound();

        return Ok(new ApiResponse<StudentDto>
        {
            Success = true,
            Message = "Student updated successfully.",
            Data = dto,
        });
    }

    /// <summary>
    /// Deletes a student.
    /// </summary>
    /// <response code="204">Student deleted successfully.</response>
    /// <response code="401">Missing or invalid access token.</response>
    /// <response code="404">Student was not found.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _studentService.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}
