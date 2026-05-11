using System;
using System.Collections.Generic;

namespace StudentPortalApi.Models.Data;

public partial class Student
{
    public int StudentId { get; set; }

public string FirstName { get; set; } = string.Empty;
public string LastName { get; set; } = string.Empty;

    public DateOnly? BirthDate { get; set; } // IMPORTANT

    public string Phone { get; set; } = null!;

    public byte[] Photo { get; set; } = null!;

    public int GenderId { get; set; }

    public int CollegeId { get; set; }

    public int ProgrammeId { get; set; }

    public int DepartmentId { get; set; }

    public int FacultyId { get; set; }

    public int LevelId { get; set; }

    public virtual College College { get; set; } = null!;

    public virtual Department Department { get; set; } = null!;

    public virtual Faculty Faculty { get; set; } = null!;

    public virtual Gender Gender { get; set; } = null!;

    public virtual Level Level { get; set; } = null!;

    public virtual Programme Programme { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;

}
