using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class ExersiseConfiguration : IEntityTypeConfiguration<Exsercise>
    {
        public void Configure(EntityTypeBuilder<Exsercise> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.Sets).IsRequired();
            builder.Property(x => x.Repetitions).IsRequired();
            builder.Property(x => x.RestSeconds).IsRequired();
            builder.HasOne(x => x.TrainingPlaneDay)
                .WithMany(x => x.Exsercises)
                .HasForeignKey(x => x.TrainingPlaneDayId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
    
}
