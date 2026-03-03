using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class CoachSubscriptionPrice
{
    public int PriceId { get; set; }

    public int? PlanId { get; set; }

    public decimal? Price { get; set; }

    public DateTime? EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    public virtual CoachSubscriptionPlan? Plan { get; set; }
}
