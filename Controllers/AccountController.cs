using Gym_Hub.Serviceses.ImageService;
using Gym_Hub.Serviceses.Interfaces;
using Gym_Hub.Serviceses.LogInService;
using Gym_Hub.Serviceses.Mail;
using Gym_Hub.Serviceses.TraineePersonalDetails;
using Gym_Hub.ViewModels.Trainee;
using MailKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Claims;
using System.Text;

namespace Gym_Hub.Controllers
{
    public class AccountController : Controller
    {
        #region DI
        private readonly SignInManager<UserProfile> _signinmanager;
        private readonly IRegestraionService _regestraionservice;
        private readonly ILogInService _loginservice;
        private readonly IValidator<RegisterationViewModel> _validator;
        private readonly IValidator<LogInViewModel> _loginvalidator;
        private readonly IValidator<UpdateTraineeDetailsViewModel> _updatetraineeprofileValidator;
        private readonly IMailServices _mailServices;
        private readonly UserManager<UserProfile> _usermanager;
        private readonly ITraineeServices _traineedetails;
        private readonly ImageServices _imageservices;
        private readonly AppDbContext _context;

        public AccountController(SignInManager<UserProfile> signinmanager, IRegestraionService regestraionservice, IMailServices mailServices, UserManager<UserProfile> usermanager, IValidator<RegisterationViewModel> validator, IValidator<LogInViewModel> loginvalidator, ILogInService loginservice, ImageServices imageservices, ITraineeServices traineedetails, IValidator<UpdateTraineeDetailsViewModel> updatetraineeprofile, AppDbContext context)
        {
            _signinmanager = signinmanager;
            _regestraionservice = regestraionservice;
            _mailServices = mailServices;
            _usermanager = usermanager;
            _validator = validator;
            _loginvalidator = loginvalidator;
            _loginservice = loginservice;
            _imageservices = imageservices;
            _traineedetails = traineedetails;
            _updatetraineeprofileValidator = updatetraineeprofile;
            _context = context;
        }
        #endregion
        [Authorize]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View("Register");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterationViewModel model)
        {
            var Fluentvalidationresult = await _validator.ValidateAsync(model);
            if (!Fluentvalidationresult.IsValid)
            {
                foreach (var error in Fluentvalidationresult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            if (ModelState.IsValid)
            {
                var resultofregistration = await _regestraionservice.Register(model);
                if (resultofregistration.Result.Succeeded)
                {
                    if (resultofregistration.user is not null)
                    {
                        var Token = await _usermanager.GenerateEmailConfirmationTokenAsync(resultofregistration.user);
                        var EncodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(Token));
                        var ConfirmationLink = Url.Action(action: nameof(ConfirmEmail), controller: "Account", values: new
                        {
                            UserId = resultofregistration.user.Id,
                            Code = EncodedToken
                        }, protocol: Request.Scheme);

                        var body = $"""
                                    <h2>Welcome to GymHub!</h2>
                                    <p>Please confirm your email by clicking the link below:</p>
                                    <a href="{ConfirmationLink}">Confirm Email</a>
                                    """;
                        await _mailServices.SendEmailAsync(
                                    resultofregistration.user!.Email!,
                                    "Confirm your GymHub account",
                                    body);
                        await _usermanager.AddToRoleAsync(resultofregistration.user, nameof(Roles.Trainee));
                        return RedirectToAction("CheckYourMail");
                    }
                }
                else
                {
                    foreach (var error in resultofregistration.Result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            return View("Register", model);
        }
        [HttpGet]
        public IActionResult LogIn()
        {
            return View("LogIn");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogIn(LogInViewModel model)
        {
            var validationresult = await _loginvalidator.ValidateAsync(model);
            if (!validationresult.IsValid)
            {
                foreach (var error in validationresult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            if (!ModelState.IsValid)
                return View("LogIn", model);

            var result = await _loginservice.LogIn(model);

            if (result.Succeeded)
                return RedirectToAction(nameof(Index),"Home");

            if (result.IsNotAllowed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please confirm your email before logging in.");
            }
            else if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Your account is temporarily locked. Try again later.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");
            }

            return View("LogIn", model);
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(code))
                return BadRequest();
            var user = await _usermanager.FindByIdAsync(userId);
            if (user is null)
                return NotFound();
            var DecodeToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _usermanager.ConfirmEmailAsync(user, DecodeToken);
            if (!result.Succeeded)
                return BadRequest("Confirmation Failed");
            return RedirectToAction("LogIn", "Account");
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> LogOut()
        {
            await _signinmanager.SignOutAsync();
            return RedirectToAction(nameof(LogIn));
        }
        [HttpGet]
        public IActionResult CheckYourMail()
        {
            return View("CheckYourMail");
        }
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View("ForgetPassword");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("ForgetPassword", model);
            var user = await _usermanager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                return RedirectToAction("LogIn");
            }
            if (!await _usermanager.IsEmailConfirmedAsync(user))
            {
                ModelState.AddModelError("", "Confirm Your Email First ");
                return View("ForgetPassword", model);
            }
            var token = await _usermanager.GeneratePasswordResetTokenAsync(user);
            var EnecodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var url = Url.Action(action: nameof(ResetPassword), controller: "Account", values: new
            {
                Token = EnecodedToken,
                Email = model.Email
            }, protocol: Request.Scheme);
            string body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #111a35;'>
                        <h2 style='color: #2457e6;'>Reset Your GymHub Password</h2>

                        <p>We received a request to reset your GymHub account password.</p>

                        <p>Click the link below to create a new password:</p>

                        <a href='{url}' style='color: #2457e6; font-weight: bold;'>
                            Reset Password
                        </a>

                        <p>If you didn't request a password reset, you can safely ignore this email.</p>

                        <p>Best regards,<br />The GymHub Team</p>
                    </body>
                    </html>";
            await _mailServices.SendEmailAsync(model.Email, "Reset You Password", body);
            return RedirectToAction("LogIn");
        }
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string Token, string Email)
        {
            //i can send data come from action with hidden field to view model 
            if (String.IsNullOrEmpty(Token)||String.IsNullOrEmpty(Email))
                return RedirectToAction(nameof(ForgetPassword));
            var model = new ResetPasswordViewModel
            {
                Email = Email,
                Token = Token
            };
            return View("ResetPassword",model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("ResetPassword", model);
            var user = await _usermanager.FindByEmailAsync(model.Email);
            if (user is null)
                return BadRequest();
            var DecodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
            var result = await _usermanager.ResetPasswordAsync(user, DecodedToken, model.Password);
            if (result.Succeeded)
                return RedirectToAction("LogIn");
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateTraineePersonalInfo()
        {
            var id = int.Parse(User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)!.Value);
            var TraineeDetails= await _traineedetails.GetDEtailsAsync(id);
            var TraineeDetailsToUpdate = new UpdateTraineeDetailsViewModel()
            {
                 DateOfBirth=TraineeDetails.DateofBirth,
                 FullName=TraineeDetails.Name,
                 Phone=TraineeDetails.Phone,
                 CurrentImageUrl=TraineeDetails.ImageUrl
               
            };
            return View(TraineeDetailsToUpdate);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles =nameof(Roles.Trainee))]
        public async Task<IActionResult> UpdateTraineePersonalInfo(UpdateTraineeDetailsViewModel model)
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (id == null)
                return Unauthorized();
            var userprofile = await _usermanager.FindByIdAsync(id);
            if (userprofile == null)
                return NotFound();
            var trainee = await _context.Trainee.FirstOrDefaultAsync(x => x.UserProfileId == userprofile.Id);
            if (trainee == null)
                return NotFound();
            model.id = userprofile.Id;
            var result = await _updatetraineeprofileValidator.ValidateAsync(model);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            if (!ModelState.IsValid)
                return View(model);

            
           

            userprofile.FullName = model.FullName!;
            trainee.DateOfBirth = model.DateOfBirth;
            trainee.PhoneNumber = model.Phone;
            string? oldImagePath = userprofile.ProfileImageUrl;
            string? newImagePath = null;
            if (model.ProfileImage != null)
            {
                newImagePath = await _imageservices.SavePhotoAsync(model.ProfileImage, "Users");
                userprofile.ProfileImageUrl = newImagePath;
            }
           var UpdateResult= await _usermanager.UpdateAsync(userprofile);
            if (!UpdateResult.Succeeded)
            {
                userprofile.ProfileImageUrl = oldImagePath;
                if (newImagePath != null)
                {
                    await _imageservices.DeletePhotoAsync(newImagePath, "Users");
                }
                foreach (var error in UpdateResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }
            if(newImagePath != null && !string.IsNullOrEmpty(oldImagePath))
            {
                await _imageservices.DeletePhotoAsync(oldImagePath, "Users");
            }
            return RedirectToAction("PersonalDetails","Trainee");
        }


    }
}
