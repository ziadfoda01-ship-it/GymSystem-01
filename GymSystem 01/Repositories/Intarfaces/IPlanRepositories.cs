using GymSystem.Entities;

namespace GymSystem_01.Repositories.Intarfaces
{
    public interface IPlanRepositories
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetIdPlan(int? id,  CancellationToken ct =default   );
        Task<int> UpdateAsync(CancellationToken ct =default);
    }
}
