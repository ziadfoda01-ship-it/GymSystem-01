using GymSystem.Entities;
using GymSystem_01.Repositories;
using GymSystem_01.Repositories.Intarfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModels.Plan;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymSystem_01.Services.Class
{
    public class PlanServices : IPlanServices
    {
        private readonly IPlanRepositories planRepo;
        private readonly IMembershipRepository memberShipRepo;

        public PlanServices(IPlanRepositories PlanRepo, IMembershipRepository MemberShipRepo)
        {
            planRepo = PlanRepo;
            memberShipRepo = MemberShipRepo;
        }

        

        public async Task<IEnumerable<PlanviewModels>> GetAllPlanAsync(CancellationToken ct)
        {
            var plans = await planRepo.GetAllAsync(ct);
            return plans.Select(p => new PlanviewModels
            {
                Id = p.Id,
                Description = p.Description,
                DurationeDays = p.DurationeDays,
                Name = p.Name,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();
        }

        public async Task<PlanviewModels?> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {
            var planDB = await planRepo.GetIdPlan(id, ct);
            if (planDB is null || !planDB.IsActive) return null;
           
            var hasMemberships = await memberShipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMemberships) return null;

            PlanviewModels planVM = new PlanviewModels()
            {
                Id = planDB.Id,
                Name = planDB.Name,
                Description = planDB.Description,
                DurationeDays = planDB.DurationeDays,
                Price = planDB.Price,
                IsActive = planDB.IsActive

            };
            return planVM;

        }

        public async Task<bool> UpdatePlanAsync(int id, PlanviewModels planVM, CancellationToken ct)
        {
            
            if (planVM.Id != id)
            {
                return false;
            }

            var plan = await planRepo.GetIdPlan(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            var hasMemberships = await memberShipRepo.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMemberships)
            {
                return false;
            }

            plan.Price = planVM.Price;
            plan.Description = planVM.Description;
            plan.DurationeDays = planVM.DurationeDays;
            plan.UpdateAt = DateTime.Now;

            try
            {
                await planRepo.UpdateAsync(ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<bool> SetPlanActiveAsync(int id, bool isActive, CancellationToken ct)
        {
            var plan = await planRepo.GetIdPlan(id, ct);
            if (plan is null)
            {
                return false;
            }

            if (!isActive)
            {
                var hasMemberships = await memberShipRepo.AnyAsync(
                    m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
                if (hasMemberships)
                {
                    return false;
                }
            }

            if (plan.IsActive == isActive)
            {
                return true;
            }

            plan.IsActive = isActive;
            try
            {
                await planRepo.UpdateAsync(ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }
    }
}
