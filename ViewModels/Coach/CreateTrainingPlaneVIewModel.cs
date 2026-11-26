using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.ViewModels.Coach
{
    public class CreateTrainingPlaneVIewModel
    {
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = null!;
        public int SubscriptionId { get; set; }
  
        [Required]
        [MinLength(5)]
        [MaxLength(5)]
        public List<CreateTrainingPlaneDayVIewModel> Days { get; set; }
       = new();
    }

}
