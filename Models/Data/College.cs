using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Models.Data;

public partial class College
{
    public int CollegeId { get; set; }
   
    public string CollegeName { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
