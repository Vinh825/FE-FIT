using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTOs
{
    public class PlanScheduleDTO
    {
        public int ScheduleId { get; set; }
        public int OrderId { get; set; }
        public string DayOfWeek { get; set; } 
        public string Session { get; set; } 
        public string Activity { get; set; } = "";
    }
}
