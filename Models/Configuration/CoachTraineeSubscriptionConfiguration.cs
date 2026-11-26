using Gym_Hub.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class CoachTraineeSubscriptionConfiguration : IEntityTypeConfiguration<CoachTraineeSubscription>
    {
        public void Configure(EntityTypeBuilder<CoachTraineeSubscription> builder)
        {
            builder.Property(c => c.Type)
                .HasConversion<string>()
                .HasMaxLength(15);
            builder.Property(x => x.State).HasConversion<string>();
            builder.HasIndex(x => x.TraineeId).IsUnique().HasFilter("[State]='pending'");
            builder.HasIndex(x => new { x.TraineeId, x.CoachId }).IsUnique().HasFilter("[State]='active'");
            builder.HasOne(c => c.Coach)
                .WithMany(c => c.Trainees)
                .HasForeignKey(c => c.CoachId)
                .IsRequired(false);
            builder.HasOne(c => c.Trainee)
                .WithMany(t => t.CoachSubscription)
                .HasForeignKey(c => c.TraineeId);
            builder.Property(x => x.State).HasConversion<string>();
            builder.ToTable("CoachTraineeSubscriptions");
        }
    }
}
