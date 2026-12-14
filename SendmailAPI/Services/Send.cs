using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using MimeKit.Text;
using SendmailAPI.Models;
using SendmailAPI.Models.DTOs;
using SendmailAPI.Services.Interfaces;

namespace SendmailAPI.Services
{
    public class Send: ISend
    {
        private readonly IConfiguration _configuration;
        private readonly SendmailContext _context;

        public Send(IConfiguration configuration, SendmailContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<object> SaveEmail(SendMailDto sendMailDto)
        {
            var newEmail = new Email
            {
                Id = Guid.NewGuid(),
                To = sendMailDto.To,
                Subject = sendMailDto.Subject,
                Body = sendMailDto.Body,
                RegTime = DateTime.Now
            };

            await _context.Emails.AddAsync(newEmail);
            await _context.SaveChangesAsync();

            return newEmail;
        }

        public void SendMail(SendMailDto sendMailDto)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUserName").Value!));
            email.To.Add(MailboxAddress.Parse(sendMailDto.To));
            email.Subject = sendMailDto.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDto.Body };

            using var smtp = new SmtpClient();

            smtp.Connect(_configuration.GetSection("EmailSettings:EmailHost").Value!,587,SecureSocketOptions.StartTls);
            smtp.Authenticate(_configuration.GetSection("EmailSettings:EmailUserName").Value!, _configuration.GetSection("EmailSettings:EmailPassword").Value!);
            smtp.Send(email);

            smtp.Disconnect(true);

            SaveEmail(sendMailDto).GetAwaiter().GetResult();
        }
    }
}


