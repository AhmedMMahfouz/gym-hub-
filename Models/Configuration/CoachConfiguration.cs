using Gym_Hub.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class CoachConfiguration : IEntityTypeConfiguration<Coach>
    {
        public void Configure(EntityTypeBuilder<Coach> builder)
        {
            builder.HasKey(c => c.UserProfileId);
            builder.HasOne(c => c.UserProfile)
                .WithOne(u => u.Coach)
                .HasForeignKey<Coach>(c => c.UserProfileId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(c=>c.IsActive).HasDefaultValue(true);
            builder.Property(x => x.CertificateUrl).IsRequired().HasMaxLength(500);
            builder.ToTable("Coachs");
                
                
        }
    }
}
