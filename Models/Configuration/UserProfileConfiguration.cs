using Gym_Hub.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.HasIndex(u => u.NormalizedEmail)
                           .HasDatabaseName("EmailIndex")
                           .IsUnique()
                           .HasFilter("[NormalizedEmail] IS NOT NULL");
            builder.Property(x => x.ProfileImageUrl).HasMaxLength(500);
           
        }
    }
}
