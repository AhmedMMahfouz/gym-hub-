using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class TrainigPlaneConfiguration:IEntityTypeConfiguration<TrainingPlane>
    {
        public void Configure(EntityTypeBuilder<TrainingPlane> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.IsActive).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.FinishAt).IsRequired();
            builder.HasMany(x => x.TrainingPlaneDays)
                .WithOne(x => x.TrainingPlane)
                .HasForeignKey(x => x.TrainingPlaneId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x=>x.CoachTraineeSubscriptionId).IsUnique()
                .HasFilter("[IsActive] = 1");
        }

      
    }
    
}
