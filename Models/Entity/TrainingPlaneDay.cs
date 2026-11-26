using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.Models.Entity
{
    public class TrainingPlaneDay
    {
        public int Id { get; set; }
        public int TrainingPlaneId { get; set; }
        public TrainingPlane TrainingPlane { get; set; } = null!;
        [Range (1,5)]
        public int DayNumber { get; set; }
        public ICollection<Exsercise> Exsercises { get; set; } = new List<Exsercise>();

    }
}
