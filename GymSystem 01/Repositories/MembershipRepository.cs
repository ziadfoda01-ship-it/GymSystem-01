using GymSystem.Context;
using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbcontext dbcontext1;
        public MembershipRepository(GymDbcontext dbcontext)
                {
            dbcontext1 = dbcontext;
        }

       

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> exception, CancellationToken ct)
        {
            return await dbcontext1.MemberShips.AnyAsync(exception,ct);
        }
    }
}
