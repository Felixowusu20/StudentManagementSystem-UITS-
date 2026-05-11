using StudentPortalApi.Models.Dtos;

namespace StudentPortalApi.Services.Interface;

public interface IStudentService
{
    Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken ct);

    // set the name for the method to GetByIdAsync to follow the convention of using "Async" suffix for asynchronous methods

    Task<StudentDto?> GetByIdAsync(int id, CancellationToken ct);

    Task<StudentDto> CreateAsync(StudentUpsertRequest request, CancellationToken ct);

    Task<StudentDto?> UpdateAsync(int id, StudentUpsertRequest request, CancellationToken ct);
// the patch was added to the interface to allow for partial updates of student records, which can be more efficient than sending the entire student object for an update when only a few fields need to be changed.
    Task<StudentDto?> PatchAsync(int id, StudentPatchRequest request, CancellationToken ct);

// the delete method was added to the interface to allow for the removal of student records from the system, which is a common operation in CRUD (Create, Read, Update, Delete) applications. It takes an integer id as a parameter to identify which student record to delete and returns a boolean indicating whether the deletion was successful or not.
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
