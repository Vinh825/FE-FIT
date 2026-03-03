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
    public class PlanScheduleRepository : IPlanScheduleRepository
    {

        private readonly FitConnectDbContext _context;
        public PlanScheduleRepository(FitConnectDbContext context)
        {

            _context = context;
        }
        public async Task<List<PlanSchedule>> GetByOrderIdAsync(int orderId)
        {
            return await _context.PlanSchedules
                                 .Where(x => x.OrderId == orderId)
                                 .ToListAsync();
        }

        public async Task SaveScheduleForOrderAsync(int orderId, List<PlanSchedule> newSchedules)
        {
            // Xóa lịch cũ của Order này (để tránh trùng lặp khi update)
            var oldSchedules = _context.PlanSchedules.Where(x => x.OrderId == orderId);
            _context.PlanSchedules.RemoveRange(oldSchedules);

            // Thêm lịch mới
            await _context.PlanSchedules.AddRangeAsync(newSchedules);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsOrderExistsAsync(int orderId)
        {
            // Kiểm tra trong bảng Orders xem có ID này không
            return await _context.Orders.AnyAsync(x => x.OrderId == orderId);
        }
    }
}
