using DAL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface ITrainingPlanService
    {
        Task<List<TrainingPlanDTO>> GetPlansByCoachAsync(int coachId);
        Task CreatePlanAsync(TrainingPlanDTO dto);
        Task UpdatePlanAsync(TrainingPlanDTO dto);
        Task DeletePlanAsync(int planId);
    }
}
