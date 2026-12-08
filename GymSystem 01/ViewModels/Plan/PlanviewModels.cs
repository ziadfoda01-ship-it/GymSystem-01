using System.ComponentModel.DataAnnotations;

namespace GymSystem_01.ViewModels.Plan
{
    public class PlanviewModels
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(1, 356)]
        public int DurationeDays { get; set; }

        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Price must be greater than zero")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Description Is Required")]
        public string Description { get; set; } = string.Empty;
        public  bool  IsActive{ get; set; }
    }
}
