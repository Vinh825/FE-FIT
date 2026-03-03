using DAL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IOrderService
    {
        Task<List<CoachOrderDTO>> GetCoachOrdersAsync(int coachId);

        // Hàm xác nhận thanh toán
        Task ConfirmPaymentAsync(int orderId);
    }
}
