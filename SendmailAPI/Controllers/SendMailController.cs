using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendmailAPI.Models.DTOs;
using SendmailAPI.Services.Interfaces;

namespace SendmailAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost("send")]
        public IActionResult SendMail(SendMailDto sendMailDto)
        {
            send.SendMail(sendMailDto);
            return StatusCode(201, new { message = "Sikeres küldés" });
        }
    }
}
