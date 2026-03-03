using BLL.Interfaces;
using DAL.DTOs;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class PlanScheduleService : IPlanScheduleService

    {
        // 1. Khai báo Repository (Thay vì DbContext)
        private readonly IPlanScheduleRepository _repo;

        // 2. Constructor để tiêm Repository vào (Dependency Injection)
        public PlanScheduleService(IPlanScheduleRepository repo)
        {
            _repo = repo;
        }

        // CHỨC NĂNG 1: LẤY DỮ LIỆU
        public async Task<List<PlanScheduleDTO>> GetScheduleByOrderAsync(int orderId)
        {
            // Gọi Repository lấy Entity từ DB lên
            var entities = await _repo.GetByOrderIdAsync(orderId);

            // Chuyển đổi (Map) từ Entity sang DTO để trả về cho UI
            var dtos = entities.Select(e => new PlanScheduleDTO
            {
                // ScheduleId = e.ScheduleId, (Có thể bỏ qua hoặc map tùy logic)
                OrderId = e.OrderId,
                DayOfWeek = e.DayOfWeek,
                Session = e.Session,
                Activity = e.Activity
            }).ToList();

            return dtos;
        }

        // CHỨC NĂNG 2: LƯU DỮ LIỆU
        public async Task SaveScheduleAsync(int orderId, List<PlanScheduleDTO> dtos)
        {
            // Chuyển đổi (Map) từ DTO (UI gửi về) sang Entity (để lưu xuống DB)
            var entities = dtos.Select(d => new PlanSchedule
            {
                OrderId = orderId, // Đảm bảo OrderId đúng
                DayOfWeek = d.DayOfWeek,
                Session = d.Session,
                Activity = d.Activity
            }).ToList();

            // Gọi Repository để thực hiện việc lưu xuống DB
            // (Repository sẽ lo việc xóa cũ nạp mới)
            await _repo.SaveScheduleForOrderAsync(orderId, entities);
        }
        public async Task<bool> CheckOrderExists(int orderId)
        {
            return await _repo.IsOrderExistsAsync(orderId);
        }
    }


}
