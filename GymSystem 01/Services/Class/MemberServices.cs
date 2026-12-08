using GymSystem.Entities;
using GymSystem_01.Repositories.Intarfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModels.Member;

namespace GymSystem_01.Services.Class
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepositories memberRepo;

        public MemberServices(IMemberRepositories MemberRepo)
         {
            memberRepo = MemberRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            // member -> MemberVM
            var MemberVM = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Gender = m.Gender.ToString(),
                Phone = m.Phone,
                Email = m.Email
            });
            return MemberVM;
        }

        public async Task<MemberDeteilsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;
            var memberVM = new MemberDeteilsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuildingNumber}-{member.Address.City}-{member.Address.Country}",
                DateOfBirth = member.DOB.ToString()
            };
            return memberVM;
        }
    }
 }

