namespace Gym_Hub.ViewModels.Coach
{
    public class CachDetailsVM
    {
        public string id {  get; set; } = default!;
        public string Fullname {  get; set; } = default!;
        public string phone {  get; set; } = default!;
        public string Email {  get; set; } = default!;
        public string ProfileImageUrl {  get; set; } = default!;
        public string CertificationUrl {  get; set; } = default!;
        public string Experiance {  get; set; } = default!;
        public string Bio { get; set; } = default!;
        public DateOnly DateofBirth {  get; set; }

    }
}
