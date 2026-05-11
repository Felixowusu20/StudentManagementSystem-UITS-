using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Models.Data;

public partial class Faculty
{
    public int FacultyId { get; set; }
  
    public string FacultyName { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
