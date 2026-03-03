using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class Order
{
    public int OrderId { get; set; }

    public int? TraineeId { get; set; }

    public int? PlanId { get; set; }

    public DateTime? OrderDate { get; set; }

    public string? OrderStatus { get; set; }

    public string? PaymentStatus { get; set; }

    public string? PaymentNote { get; set; }

    public virtual TrainingPlan? Plan { get; set; }

    public virtual ICollection<PlanSchedule> PlanSchedules { get; set; } = new List<PlanSchedule>();

    public virtual User? Trainee { get; set; }
}
