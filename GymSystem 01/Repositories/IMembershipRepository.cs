using GymSystem.Entities;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> exception, CancellationToken ca);
    }
}
