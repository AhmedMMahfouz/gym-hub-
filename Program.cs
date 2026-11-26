using Gym_Hub.Extensions;
using Gym_Hub.Serviceses.TrainingPlanServices;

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
        
            builder.Services.AddDbContext<AppDbContext>
                (op=>op.UseSqlServer(builder.Configuration.GetConnectionString("default")));
            builder.Services.AddValidatorsFromAssemblyContaining<RegistrationViewModelValidation>();
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddApplicationServices();
            builder.Services.IdentityService(builder.Configuration);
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
            app.UseAuthentication();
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
