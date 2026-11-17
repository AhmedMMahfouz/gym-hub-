namespace Gym_Hub.ViewModels.Admin
{
    public class CoachApplicationAdminViewModeladmin
    {
        public int Id { get; set; }

        public string ApplicantName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Experience { get; set; } = null!;

        public string Qualifications { get; set; } = null!;

        public string? CertificateFilePath { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    
    
}
