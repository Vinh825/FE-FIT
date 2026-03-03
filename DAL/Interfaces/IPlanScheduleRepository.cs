using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IPlanScheduleRepository
    {// 1. Lấy danh sách lịch theo OrderId
        Task<List<PlanSchedule>> GetByOrderIdAsync(int orderId);

        // 2. Lưu (hoặc cập nhật) danh sách lịch cho OrderId đó
        Task SaveScheduleForOrderAsync(int orderId, List<PlanSchedule> schedules);

        // --- THÊM DÒNG NÀY ---
        Task<bool> IsOrderExistsAsync(int orderId);
    }
}
