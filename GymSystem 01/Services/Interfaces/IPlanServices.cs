using GymSystem.Entities;
using GymSystem_01.ViewModels.Plan;

namespace GymSystem_01.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanviewModels>> GetAllPlanAsync(CancellationToken ct);
        Task<PlanviewModels?> GetPlanToUpdateAsync(int id , CancellationToken ct);
        Task<bool> UpdatePlanAsync(int id, PlanviewModels planVM, CancellationToken ct);
        Task<bool> SetPlanActiveAsync(int id, bool isActive, CancellationToken ct);
        


    }
}
