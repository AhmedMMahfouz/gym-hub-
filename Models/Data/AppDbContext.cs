using Gym_Hub.Models.Entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gym_Hub.Models.Data
{
    public class AppDbContext : IdentityDbContext<UserProfile, Role, int>
    {
        public DbSet<Article> Articles { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Coach> Coachs { get; set; }
        public DbSet<CoachTraineeSubscription> CoachTraineeSubscriptions { get; set; }
        public DbSet<FeedBack> FeedBacks { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PersonalProgress> PersonalProgress { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Trainee> Trainee { get; set; }
        public DbSet<TrainingPlane> TrainingPlane { get; set; }
        public DbSet<CoachApplications> CoachApplications { get; set; }
        public DbSet<Exsercise> Exsercises { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
              
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
       
    }


}
