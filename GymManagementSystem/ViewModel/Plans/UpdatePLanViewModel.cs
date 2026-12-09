using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModel.Plans
{
    public class UpdatePLanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage = "Descrption is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Descript must be between 5 and 200 characters")]

        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Duration is required")]
        [Range(1 , 365 , ErrorMessage ="Duration must be between 1 and 365")]
        [Display (Name ="Duration (Days)")]

        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01 , 10000 , ErrorMessage ="  price must be greater than Zero")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }


    }
}
