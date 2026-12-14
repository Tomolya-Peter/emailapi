using Microsoft.AspNetCore.Mvc;
using sendmailapi.Controllers.Models.DTOs;
using sendmailapi.Services.Interfaces;

namespace sendmailapi.Controllers
{
    [Route("mail")]
    [ApiController]
    public class SendMailApiController : ControllerBase
    {
        private readonly ISend send;

        public SendMailApiController(ISend send)
        {
            this.send = send;
        }

        [HttpPost]

        public async Task<IActionResult> SendMail(
            SendMailDto sendMailDto,
            CancellationToken cancellationToken)
        {
            await send.SendEmailAsync(sendMailDto, cancellationToken);
            return StatusCode(200, "Email Sent Successfully");

        }
    }
}
