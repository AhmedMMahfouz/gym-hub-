using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.ViewModels.Trainee
{
    public class SubscripeToCoach
    {
        public int CoachId { get; set; }

        [Required(ErrorMessage = "Please select a subscription type.")]
        [EnumDataType(typeof(SubscriptionType),
         ErrorMessage = "Invalid subscription type.")]
        public SubscriptionType SubscriptionType { get; set; } 
       
        public string? CoachName { get; set; } 
        public string? CoachImageUrl {  get; set; } 
        public string? Bio { get; set; } 
    }
}
