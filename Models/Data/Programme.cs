using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Models.Data;

public partial class Programme
{
    public int ProgrammeId { get; set; }
  
    public string ProgrammeName { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
