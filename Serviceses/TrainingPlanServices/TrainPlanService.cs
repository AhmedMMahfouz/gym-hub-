using Gym_Hub.ViewModels.Coach;

namespace Gym_Hub.Serviceses.TrainingPlanServices
{
    public class TrainPlanService:ITrainPlanService
    {
        #region DI
        private readonly AppDbContext _context;
        public TrainPlanService(AppDbContext context)
        {
            _context = context;
        }
#endregion

        public async Task<bool> CreateTrainingPlanAsync(
            CreateTrainingPlaneVIewModel model)
        {
            if (model is null || model.Days is null || model.Days.Count != 5)
                return false;

            if (model.Days.Any(day =>
                day.Exercises is null || !day.Exercises.Any()))
                return false;

            var now = DateTime.UtcNow;

            var trainingPlan = new TrainingPlane
            {
                Description = model.Description,
                CreatedAt = now,
                FinishAt = now.AddDays(7),
                IsActive = true,
                 CoachTraineeSubscriptionId = model.SubscriptionId,

                TrainingPlaneDays = model.Days
                    .Select((day, index) => new TrainingPlaneDay
                    {
                        DayNumber = index + 1,

                        Exsercises = day.Exercises.Select(exercise =>
                            new Exsercise
                            {
                                Name = exercise.Name,
                                Sets = exercise.Sets,
                                Repetitions = exercise.Repetitions,
                                RestSeconds = exercise.RestSeconds,
                                Description = exercise.Description,
                                Notes = exercise.Notes
                            }).ToList()
                    }).ToList()
            };

            await _context.AddAsync(trainingPlan);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<TrainingPlane?> GetActiveTrainingPlanByTraineeIdAsync(int TraineeId)
        {
            return await _context.TrainingPlane
                .Include(tp => tp.TrainingPlaneDays)
                    .ThenInclude(day => day.Exsercises)
                .FirstOrDefaultAsync(tp => tp.CoachTraineeSubscription.TraineeId == TraineeId 
                && tp.CoachTraineeSubscription.State == SubscriptionStatue.active&&tp.IsActive==true);
        }


    }
}
