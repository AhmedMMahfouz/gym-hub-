using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.ViewModels
{
    public class ResetPasswordViewModel
    {
        [EmailAddress]
        public string Email {  get; set; }
        [DataType(DataType.Password)]
        public string Password {  get; set; }
        [Compare("Password")]
        [Display(Name ="Confirm Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword {  get; set; }
        public string Token {  get; set; }

    }
}
