using Gym_Hub.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {

            builder.HasOne(x => x.Trainee)
                .WithMany(t => t.Attendance)
                .HasForeignKey(x => x.TraineeId);
            builder.ToTable("Attendances");

        }
    }
}
