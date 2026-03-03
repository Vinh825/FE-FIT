using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class TrainingPlan
{
    public int PlanId { get; set; }

    public int? CoachId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public string? PlanType { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual CoachProfile? Coach { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
