namespace Gym_Hub.ViewModels.Trainee
{
    public class ExploreCoachesViewModel
    {
        public int id {  get; set; }
        public string ImageUrl { get; set; } = default!;
        public string CertificationUrl {  get; set; } = default!;
        public string Name {  get; set; } = default!;
        public string Bio {  get; set; } = default!;
        public string Experance {  get; set; } = default!;
        public bool IsActive {  get; set; }
    }
}
