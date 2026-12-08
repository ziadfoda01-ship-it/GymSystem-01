using GymSystem.Context;
using GymSystem.Entities;
using GymSystem_01.Repositories.Intarfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories.Class
{
    
    public class MemberRepositories : IMemberRepositories
    {
        private readonly GymDbcontext dbcontext;

        public MemberRepositories(GymDbcontext dbcontext)
                {
            this.dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
           return await dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbcontext.Members.FindAsync(id,ct);
        }
    }
}
