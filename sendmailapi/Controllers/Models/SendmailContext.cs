using Microsoft.EntityFrameworkCore;
using sendmailapi.Models.Entities;

namespace sendmailapi.Controllers.Models
{
    public class SendmailContext : DbContext
    {
        public SendmailContext(DbContextOptions<SendmailContext> options) : base(options)
        {
        }

        public DbSet<Email> Emails { get; set; }
    }
}