using Gym_Hub.Results;
using Gym_Hub.Serviceses.ImageService;
using Gym_Hub.Serviceses.Interfaces;
using Gym_Hub.Serviceses.Mail;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace Gym_Hub.Serviceses.RegestraionService
{
    public class RegistrationService : IRegestraionService
    {
        #region DI
        private readonly UserManager<UserProfile> _userManager;
        private readonly AppDbContext _context;
        private readonly ImageServices _imageServices;

        public RegistrationService(UserManager<UserProfile> userManager, AppDbContext appdbcontext, ImageServices imageServices)
        {
            _userManager = userManager;
            _context = appdbcontext;
            _imageServices = imageServices;
        }
        #endregion
        public async Task<RegistrationResult> Register (RegisterationViewModel model)
        {
            if (model is null)
                return new RegistrationResult
                {
                    Result = IdentityResult.Failed(
                    new IdentityError
                    {
                         Description = "Registration model cannot be null."
                    })
                };
            //transaction that i make the registration is added user and trainee 
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                //can uses auto mapper here 
                string imagepath = default!;
                if (model.ProfileImage is not null)
                {
                     imagepath = await _imageServices.SavePhotoAsync(model.ProfileImage, "Users");

                }

                var user = new UserProfile()
                {
                    Email = model.Email,
                    UserName = model.Email,
                    FullName = model.Name,
                    ProfileImageUrl = imagepath,
                };
                var resultofcreation = await _userManager.CreateAsync(user, model.Password);
                if (!resultofcreation.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return new RegistrationResult
                    {
                        Result = resultofcreation,
                        user = null

                    };
                }
                var trainee = new Trainee()
                {
                    UserProfileId = user.Id,
                    DateOfBirth = model.DateOfBirth,
                    PhoneNumber = model.PhoneNumber,

                };
                await _context.Trainee.AddAsync(trainee);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new RegistrationResult
                {
                    Result = resultofcreation,
                    user = user
                };

            }
            catch
            {
                await transaction.RollbackAsync();
                return new RegistrationResult
                {
                    Result = IdentityResult.Failed(new IdentityError
                    {
                        Description = "Something went wrong try again later "
                    })

                };
            }


        }

    }
}
