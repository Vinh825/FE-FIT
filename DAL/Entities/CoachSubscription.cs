using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class CoachSubscription
{
    public int SubscriptionId { get; set; }

    public int? CoachId { get; set; }

    public int? PlanId { get; set; }

    public decimal? PriceAtPurchase { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual CoachProfile? Coach { get; set; }

    public virtual CoachSubscriptionPlan? Plan { get; set; }
}
