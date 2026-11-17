namespace Gym_Hub.ViewModels.CoachApplications
{
    public class CoachApplicationViewModel
    {
        public string Experience { get; set; } = null!;

        public string Qualifications { get; set; } = null!;

        public IFormFile? Certificate { get; set; }
        public string CertificationGrade { get; set; } = default!;
        public string Description {  get; set; } = default!;
        public string Bio {  get; set; } = default!;
    }
}
