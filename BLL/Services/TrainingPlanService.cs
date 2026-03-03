using BLL.Interfaces;
using DAL.DTOs;
using DAL.Entities;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class TrainingPlanService : ITrainingPlanService
    
    {
        private readonly ITrainingPlanRepository _repo;

        public TrainingPlanService(ITrainingPlanRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<TrainingPlanDTO>> GetPlansByCoachAsync(int coachId)
        {
            var list = await _repo.GetPlansByCoachIdAsync(coachId);
            return list.Select(x => new TrainingPlanDTO
            {
                PlanId = x.PlanId,
                CoachId = x.CoachId ?? 0,
                Title = x.Title,
                Description = x.Description,
                Price = x.Price ?? 0,
                PlanType = x.PlanType
            }).ToList();
        }

        public async Task CreatePlanAsync(TrainingPlanDTO dto)
        {
            var entity = new TrainingPlan
            {
                CoachId = dto.CoachId,
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                PlanType = dto.PlanType,
                // CreatedAt được tạo tự động trong DB hoặc Constructor
            };
            await _repo.AddPlanAsync(entity);
        }

        public async Task UpdatePlanAsync(TrainingPlanDTO dto)
        {
            var entity = await _repo.GetPlanByIdAsync(dto.PlanId);
            if (entity != null)
            {
                entity.Title = dto.Title;
                entity.Description = dto.Description;
                entity.Price = dto.Price;
                entity.PlanType = dto.PlanType;
                await _repo.UpdatePlanAsync(entity);
            }
        }

        public async Task DeletePlanAsync(int planId)
        {
            await _repo.DeletePlanAsync(planId);
        }
    
}
}
