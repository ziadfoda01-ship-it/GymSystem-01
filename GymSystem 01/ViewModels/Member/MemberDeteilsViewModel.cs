namespace GymSystem_01.ViewModels.Member
{
    public class MemberDeteilsViewModel:MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        public string? PlanName { get; set; }
        public string? MemberShipStutus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }
    }
}
