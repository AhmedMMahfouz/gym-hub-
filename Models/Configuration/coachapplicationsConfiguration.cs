using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class coachapplicationsConfiguration : IEntityTypeConfiguration<CoachApplications>
    {
        public void Configure(EntityTypeBuilder<CoachApplications> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasConversion<string>();
            builder.HasIndex(x => x.UserProfileId).IsUnique().HasFilter($"[Status]=={ApplicationStatus.Pending.ToString()}");
            builder.Property(x => x.Bio).IsRequired().HasMaxLength(2000);
            builder.ToTable("CoachApplications");
        }
    }
}
