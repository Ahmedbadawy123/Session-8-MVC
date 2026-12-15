using System.ComponentModel.DataAnnotations;

namespace GymSystemDemo.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage ="Description is Required")] // Client Side Validation NOT Database. [Live] 
        public string Description { get; set; }
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1 , 365 , ErrorMessage = "Duration must be between 1 and 365 days")]
        [Required(ErrorMessage = "Duration is Required")]
        public int DurationDays { get; set; }

    }
}
