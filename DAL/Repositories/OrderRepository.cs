using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly FitConnectDbContext _context;

        public OrderRepository(FitConnectDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetOrdersByCoachIdAsync(int coachId)
        {
            // Logic: Tìm Order -> Mà Order đó mua gói tập (Plan) -> Của Coach có ID = coachId
            return await _context.Orders
                                 .Include(o => o.Trainee) // Lấy thông tin học viên
                                 .Include(o => o.Plan)    // Lấy thông tin gói tập
                                 .Where(o => o.Plan.CoachId == coachId)
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders.FindAsync(orderId);
        }

        public async Task UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
    }
}
