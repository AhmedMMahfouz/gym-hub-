namespace Gym_Hub.ViewModels.Trainee
{
    public class UpdateTraineeDetailsViewModel
    {
        public int id {  get; set; }
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public IFormFile? ProfileImage{ get; set; }
        public string? CurrentImageUrl {  get; set; }
        public DateOnly DateOfBirth {  get; set; }


    }
}
