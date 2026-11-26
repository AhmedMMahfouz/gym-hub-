using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.Models.Entity
{
    public class Exsercise
    {
        public int Id { get; set; }
        public string Name {  get; set; }= default!;
        public string Description { get; set; }=default!;
        [Range(1,5)]
        public int Sets { get; set; }
        [Range(5,12)]
        public int Repetitions { get; set; }
        [Range(30, 90)]
        public int RestSeconds { get; set; }
        public string? Notes { get; set; }
        public int TrainingPlaneDayId { get; set; }
        public TrainingPlaneDay TrainingPlaneDay { get; set; } = null!;
    }
}
