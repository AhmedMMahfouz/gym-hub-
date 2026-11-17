namespace Gym_Hub.Serviceses.Mail
{
    public interface IMailServices
    {
        Task SendEmailAsync(string mailto,string subject, string body,IList<IFormFile> attachments=null!);
    }
}
