using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentPortalApi.Models.Data;

public partial class Level
{
    public int LevelId { get; set; }
   
    public string LevelName { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
