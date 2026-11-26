using Gym_Hub.Serviceses.TrainingPlanServices;

namespace Gym_Hub.Extensions
{
    public static class ServiceCollectionExtentions
    {
        public static IServiceCollection AddApplicationServices(
        this IServiceCollection Services)
        {
            Services.AddTransient<IMailServices, MailServices>();
            Services.AddScoped<ILogInService, LogInService>();
            Services.AddScoped<ICoachServices, CoachServices>();
            Services.AddScoped<ITraineeServices, TraineeServices>();
            Services.AddScoped<ITrainPlanService, TrainPlanService>();
            Services.AddScoped<ImageServices>();
            Services.AddScoped<ICoachAppicationServices, CoachApplicationServices>();
            Services.AddScoped<IArticleServices, ArticleService>();
            Services.AddScoped<IFeedbackservices, Feedbackservices>();
            Services.AddScoped<IAdminServices, AdminServices>();
            Services.AddScoped<IRegestraionService, RegistrationService>();

            return Services;
        }
    }
}
