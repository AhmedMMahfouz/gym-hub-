using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.ViewModels.Coach
{
    public class CreateTrainingPlaneDayVIewModel
    {
        [Required]
        [MaxLength(100)]
        public string Description { get; set; } = null!;

        [Required]
        [MinLength(1)]
        public List<CreateExserciseVIewModel> Exercises { get; set; }
         = new();


    }

}
