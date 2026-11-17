using Gym_Hub.Setting.MailSetting;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
namespace Gym_Hub.Serviceses.Mail
{
    public class MailServices : IMailServices
    {
        private readonly MailSettings _mailsettings;

        public MailServices(IOptions<MailSettings> mailsettings)
        {
            _mailsettings = mailsettings.Value;
        }

        public async  Task SendEmailAsync(string mailto, string subject, string body, IList<IFormFile> attachments =null!)
        {
            var Email = new MimeMessage()
            {
                Sender = MailboxAddress.Parse(_mailsettings.Email),
                Subject=subject
            };
            //email i will send to 
            Email.To.Add(MailboxAddress.Parse(mailto));
            Email.From.Add(new MailboxAddress(_mailsettings.DisplayName, _mailsettings.Email));
            var builder = new BodyBuilder();
            #region attac
            if (attachments is not null)
            {
                byte[] FileBytes;
                foreach(var file in attachments)
                {
                    if (file.Length > 0)
                    {
                        using var ms = new MemoryStream();
                        file.CopyTo(ms);
                        FileBytes = ms.ToArray();
                        builder.Attachments.Add(file.FileName, FileBytes, ContentType.Parse(file.ContentType));
                    }
                }
            }
            #endregion
            builder.HtmlBody = body;
            Email.Body = builder.ToMessageBody();
            //address that will be display in email 
            using var smtp = new SmtpClient();
            smtp.Connect(_mailsettings.Host, _mailsettings.Port, SecureSocketOptions.StartTls);
           smtp.Authenticate(_mailsettings.Email,_mailsettings.Password);
            await smtp.SendAsync(Email);
            smtp.Disconnect(true);
        }
    }
}
