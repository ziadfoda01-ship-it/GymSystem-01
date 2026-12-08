using GymSystem.Context;
using GymSystem.Entities;
using GymSystem_01.Repositories.Intarfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01.Repositories.Class
{
    public class PlanRepository : IPlanRepositories
    {
        private readonly GymDbcontext Dbcontext;
        public PlanRepository(GymDbcontext dbcontext)
               {
            Dbcontext = dbcontext;
        }

        

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await Dbcontext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetIdPlan(int? id, CancellationToken ct = default)
        {
            return await Dbcontext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await Dbcontext.SaveChangesAsync(ct);
        }
    }
}
