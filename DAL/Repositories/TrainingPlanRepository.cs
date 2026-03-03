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
    public class TrainingPlanRepository : ITrainingPlanRepository
    {
        private readonly FitConnectDbContext _context;

        public TrainingPlanRepository(FitConnectDbContext context)
        {
            _context = context;
        }

        public async Task<List<TrainingPlan>> GetPlansByCoachIdAsync(int coachId)
        {
            return await _context.TrainingPlans
                                 .Where(x => x.CoachId == coachId)
                                 .OrderByDescending(x => x.CreatedAt)
                                 .ToListAsync();
        }

        public async Task<TrainingPlan?> GetPlanByIdAsync(int planId)
        {
            return await _context.TrainingPlans.FindAsync(planId);
        }

        public async Task AddPlanAsync(TrainingPlan plan)
        {
            await _context.TrainingPlans.AddAsync(plan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePlanAsync(TrainingPlan plan)
        {
            _context.TrainingPlans.Update(plan);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePlanAsync(int planId)
        {
            var plan = await _context.TrainingPlans.FindAsync(planId);
            if (plan != null)
            {
                _context.TrainingPlans.Remove(plan);
                await _context.SaveChangesAsync();
            }
        }
    }
}

