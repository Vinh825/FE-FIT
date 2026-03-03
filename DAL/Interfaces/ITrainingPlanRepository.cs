using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ITrainingPlanRepository
    {
        Task<List<TrainingPlan>> GetPlansByCoachIdAsync(int coachId);
        Task<TrainingPlan?> GetPlanByIdAsync(int planId);
        Task AddPlanAsync(TrainingPlan plan);
        Task UpdatePlanAsync(TrainingPlan plan);
        Task DeletePlanAsync(int planId);
    }
}
