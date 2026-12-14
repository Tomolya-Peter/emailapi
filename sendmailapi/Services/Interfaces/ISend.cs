using sendmailapi.Controllers.Models.DTOs;

namespace sendmailapi.Services.Interfaces
{
    public interface Send : ISend
    {
        public void SendEmail(SendMailDto sendMailDto) 
        {
            throw new NotImplementedException();
        }
    }
}
