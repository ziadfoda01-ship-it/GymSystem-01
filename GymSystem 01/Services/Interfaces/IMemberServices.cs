using GymSystem_01.ViewModels.Member;

namespace GymSystem_01.Services.Interfaces
{
    public interface IMemberServices
    {
        Task<IEnumerable< MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDeteilsViewModel> GetMemberDetailsAsync(int id , CancellationToken ct);
    }
}
