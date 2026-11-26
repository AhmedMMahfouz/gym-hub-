namespace Gym_Hub.Extensions
{
    public static class IdentityExtentions

    {
        public static IServiceCollection IdentityService(this IServiceCollection Services, IConfiguration configuration)
        {
           Services.AddIdentity<UserProfile, Role>(options =>
            {
                options.SignIn.RequireConfirmedEmail = true;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 7;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(1);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();
            return Services;
        }
    }
}
