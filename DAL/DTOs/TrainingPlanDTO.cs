using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTOs
{
    public class TrainingPlanDTO
    {
        public int PlanId { get; set; }
        public int CoachId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên gói")]
        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        public string PlanType { get; set; } = "";
    }
}
