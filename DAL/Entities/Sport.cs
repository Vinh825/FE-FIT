using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class Sport
{
    public int SportId { get; set; }

    public string? SportName { get; set; }

    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    public virtual ICollection<CoachProfile> Coaches { get; set; } = new List<CoachProfile>();
}
