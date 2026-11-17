namespace Gym_Hub.Models.Entity
{
    public class Coach
    {
        //it is the forign key for the userprofile 
        public int UserProfileId {  get; set; }
        public string Experience { get; set; } = default!;
        public string Qualifications { get; set; } = default!;
        public string Bio { get; set; } = default!;
        public bool IsActive {  get; set; }
        public UserProfile UserProfile { get; set; } = null!;
        public ICollection<Article>? Articles { get; set; }
        public string CertificateUrl { get; set; } = null!;
        public ICollection<CoachTraineeSubscription>? Trainees {  get; set; } 
    } 
}
