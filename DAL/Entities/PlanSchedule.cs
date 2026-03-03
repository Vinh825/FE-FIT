using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class PlanSchedule
{
    public int ScheduleId { get; set; }

    public int OrderId { get; set; }

    public string? DayOfWeek { get; set; }

    public string? Session { get; set; }

    public string? Activity { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
