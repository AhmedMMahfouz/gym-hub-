namespace Gym_Hub
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //identity regestration 
            builder.Services.AddIdentity<UserProfile, Role>(options =>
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
            builder.Services.AddDbContext<AppDbContext>
                (op=>op.UseSqlServer(builder.Configuration.GetConnectionString("default")));
            builder.Services.AddValidatorsFromAssemblyContaining<RegistrationViewModelValidation>();
            builder.Services.AddScoped<IRegestraionService,RegistrationService>();
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddTransient<IMailServices, MailServices>();
            builder.Services.AddScoped<ILogInService, LogInService>();
            builder.Services.AddScoped<ICoachServices, CoachServices>();
            builder.Services.AddScoped<ITraineeServices , TraineeServices>();
            builder.Services.AddScoped<ImageServices>();
            builder.Services.AddScoped<ICoachAppicationServices,CoachApplicationServices>();
            builder.Services.AddScoped<IArticleServices, ArticleService>();
            builder.Services.AddScoped<IFeedbackservices, Feedbackservices>();
            builder.Services.AddScoped<IAdminServices, AdminServices>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
