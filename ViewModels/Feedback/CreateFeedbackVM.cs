using System.ComponentModel.DataAnnotations;

namespace Gym_Hub.ViewModels.Feedback
{
    public class CreateFeedbackVM
    {
        [Required]
        [MaxLength(500)]
        public string Comment { get; set; } = default!;
        [Range(1,5)]
        [Required]
        public int Stars {  get; set; }
        public int ArticleId {  get; set; }
    }
}
