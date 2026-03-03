using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTOs
{
    public class CoachOrderDTO
    {
        public int OrderId { get; set; }
        public string TraineeName { get; set; } = ""; // Tên học viên
        public string PlanTitle { get; set; } = "";   // Tên gói tập
        public decimal Price { get; set; }            // Giá tiền
        public DateTime OrderDate { get; set; }       // Ngày mua
        public string PaymentStatus { get; set; } = ""; // Trạng thái (Unpaid, Paid)
        public string OrderStatus { get; set; } = "";   // Trạng thái đơn (Pending, Confirmed)
    }
}
