using Gym_Hub.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class RolesConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasData(new Role
            {
                Id=1,
                        Name = "Admin",
                        NormalizedName = "ADMIN",
                ConcurrencyStamp = "admin-role-stamp"

            },
            new Role
            {Id=2,
                Name = "Coach",
                NormalizedName = "COACH",
                ConcurrencyStamp = "coach-role-stamp"

            },
            new Role
            {Id =3,
                Name = "Trainee",
                NormalizedName = "TRAINEE",
                ConcurrencyStamp = "Trainee-role-stamp"

            });
        }
    }
}
