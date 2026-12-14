using SendmailAPI.Models.DTOs;

namespace SendmailAPI.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDto sendMailDto);
        Task<object> SaveEmail(SendMailDto sendMailDto);
    }
}
