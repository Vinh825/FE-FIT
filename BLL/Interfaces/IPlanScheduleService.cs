using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.DTOs;

namespace BLL.Interfaces
{
    public interface IPlanScheduleService
    {// Lấy lịch trả về DTO cho Web hiển thị
        Task<List<PlanScheduleDTO>> GetScheduleByOrderAsync(int orderId);

        // Nhận list DTO từ Web để lưu xuống
        Task SaveScheduleAsync(int orderId, List<PlanScheduleDTO> dtos);
        // --- THÊM DÒNG NÀY ---
        Task<bool> CheckOrderExists(int orderId);
    }
}
