using GymSystem.Entities;

namespace GymSystem_01.Repositories.Intarfaces
{
    public interface IMemberRepositories
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct= default);
        Task<Member?> GetByIdAsync(int id , CancellationToken ct =default );
    }
}
