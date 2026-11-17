
namespace Gym_Hub.Models.Entity
{
    public class CoachApplications
    {
      
        public int Id { get; set; }

        public int UserProfileId { get; set; }

        public UserProfile UserProfile { get; set; } = null!;

        public string Experience { get; set; } = default!;

        public string Qualifications { get; set; } = default!;
        
        public string? CertificateFilePath { get; set; }

        public ApplicationStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public string Bio {  get; set; }=default!;
        
    }
}
