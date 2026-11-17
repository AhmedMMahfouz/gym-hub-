namespace Gym_Hub.Models.Entity
{
    public class Exsercise
    {
        public int Id { get; set; }
        public string Name {  get; set; }
        public int Group {  get; set; }
        public int RepsinGroup {  get; set; }
        public int TrainingPlaneID {  get; set; }
        public TrainingPlane plane { get; set; } = default!;
    }
}
