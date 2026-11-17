using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.ViewModels
{
    public class ForgetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
