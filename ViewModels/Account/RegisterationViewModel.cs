namespace Gym_Hub.ViewModels
{
    public class RegisterationViewModel
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password {  get; set; } = null!;
        public string ConfirmePassword {  get; set; } = null!;
        public DateOnly DateOfBirth {  get; set; } 
        public string PhoneNumber {  get; set; } = null!;
        public IFormFile? ProfileImage {  get; set; }
    }
}
