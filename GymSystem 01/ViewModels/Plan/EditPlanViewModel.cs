using System.ComponentModel.DataAnnotations;

namespace GymSystem_01.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public String Name { get; set; }
        [Range(1,365, ErrorMessage ="Duration Must Between 1 and 365 days ")]
        public int DurationeDays { get; set; }
        [Display(Name ="Price (EGP)")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Description Is Required")]
        public string Description { get; set; }
    }
}
