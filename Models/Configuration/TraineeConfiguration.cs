using Gym_Hub.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class TraineeConfiguration : IEntityTypeConfiguration<Trainee>
    {
        public void Configure(EntityTypeBuilder<Trainee> builder)
        {
            builder.HasKey(t => t.UserProfileId);
            builder.HasOne(t => t.UserProfile)
                .WithOne(u => u.Trainee)
                .HasForeignKey<Trainee>(t=>t.UserProfileId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => x.PhoneNumber).IsUnique();
            
            builder.ToTable("Trainees");

        }
    }
}
