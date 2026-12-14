using sendmailapi.Controllers.Models.DTOs;

namespace sendmailapi.Services.Interfaces
{
    public interface  ISend
    {
      Task SendEmailAsync(SendMailDto sendMailDto, CancellationToken cancellationToken = default);
    }
}
