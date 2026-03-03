using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class CoachSubscriptionPlan
{
    public int PlanId { get; set; }

    public string? PlanName { get; set; }

    public string? Description { get; set; }

    public int? DurationDays { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<CoachSubscriptionPrice> CoachSubscriptionPrices { get; set; } = new List<CoachSubscriptionPrice>();

    public virtual ICollection<CoachSubscription> CoachSubscriptions { get; set; } = new List<CoachSubscription>();
}
