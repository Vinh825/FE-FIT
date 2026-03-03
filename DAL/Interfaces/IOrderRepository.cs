using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IOrderRepository
    {
        // Lấy danh sách đơn hàng thuộc về các gói tập của Coach này
        Task<List<Order>> GetOrdersByCoachIdAsync(int coachId);

        // Lấy đơn hàng theo ID (để update)
        Task<Order?> GetOrderByIdAsync(int orderId);

        // Lưu thay đổi (Update trạng thái)
        Task UpdateOrderAsync(Order order);
    }
}
