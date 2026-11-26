using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.ViewModels.Coach
{
    public class CreateExserciseVIewModel
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required]
        [MaxLength(700)]
        public string Description { get; set; } = null!;
        [Range(1, 5)]
        public int Sets { get; set; }
        [Range(5, 12)]
        public int Repetitions { get; set; }
        [Range(30, 90)]
        public int RestSeconds { get; set; }
        [MaxLength(500)]
        public string? Notes { get; set; }
    }

}
