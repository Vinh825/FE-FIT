using BLL.Interfaces;
using DAL.DTOs;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;

        public OrderService(IOrderRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CoachOrderDTO>> GetCoachOrdersAsync(int coachId)
        {
            var orders = await _repo.GetOrdersByCoachIdAsync(coachId);

            // Map từ Entity sang DTO
            return orders.Select(x => new CoachOrderDTO
            {
                OrderId = x.OrderId,
                TraineeName = x.Trainee?.FullName ?? "Ẩn danh",
                PlanTitle = x.Plan?.Title ?? "Gói đã xóa",
                Price = x.Plan?.Price ?? 0,
                OrderDate = x.OrderDate ?? DateTime.Now,
                PaymentStatus = x.PaymentStatus ?? "Unpaid",
                OrderStatus = x.OrderStatus ?? "Pending"
            }).ToList();
        }

        public async Task ConfirmPaymentAsync(int orderId)
        {
            var order = await _repo.GetOrderByIdAsync(orderId);
            if (order != null)
            {
                // Logic xác nhận thanh toán
                order.PaymentStatus = "Paid";       // Đã trả tiền
                order.OrderStatus = "Confirmed";    // Đơn hàng đã xác nhận

                await _repo.UpdateOrderAsync(order);
            }
        }
    }
}
