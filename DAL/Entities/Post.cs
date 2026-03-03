using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class Post
{
    public int PostId { get; set; }

    public int? UserId { get; set; }

    public string? Title { get; set; }

    public string? Content { get; set; }

    public string? PostType { get; set; }

    public int? SportId { get; set; }

    public string? Area { get; set; }

    public decimal? Price { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Sport? Sport { get; set; }

    public virtual User? User { get; set; }
}
