namespace Gym_Hub.ViewModels.Trainee
{
    public class TraineeProfileViewModel
    {
        public string Name { get; set; } = default!;
        public string ImageUrl {  get; set; } = default!;
        public string Email {  get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateofBirth { get; set; }

    }
}
