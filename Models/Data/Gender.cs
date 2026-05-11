using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Models.Data;

public partial class Gender
{
    public int GenderId { get; set; }
  
    public string GenderName { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
