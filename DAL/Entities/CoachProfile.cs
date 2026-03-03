using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class CoachProfile
{
    public int CoachId { get; set; }

    public string? Experience { get; set; }

    public string? Certificates { get; set; }

    public string? TrainingType { get; set; }

    public string? Area { get; set; }

    public decimal? PriceFrom { get; set; }

    public bool? IsApproved { get; set; }

    public virtual User Coach { get; set; } = null!;

    public virtual CoachPaymentInfo? CoachPaymentInfo { get; set; }

    public virtual ICollection<CoachSubscription> CoachSubscriptions { get; set; } = new List<CoachSubscription>();

    public virtual ICollection<TrainingPlan> TrainingPlans { get; set; } = new List<TrainingPlan>();

    public virtual ICollection<Sport> Sports { get; set; } = new List<Sport>();
}
