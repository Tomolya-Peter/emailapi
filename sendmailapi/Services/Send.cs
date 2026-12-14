

using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using sendmailapi.Controllers.Models.DTOs;
using sendmailapi.Controllers.Models;
using sendmailapi.Models.Entities;
using sendmailapi.Services.Interfaces;


namespace SendMailApi.Services
{
    public class Send : ISend
    {

        private readonly IConfiguration _configuration;
        private readonly SendmailContext _context;

        public Send(IConfiguration configuration, SendmailContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task SendEmailAsync(SendMailDto sendMailDto, CancellationToken cancellationToken = default)
        {
            var username = _configuration["EmailSettings:EmailUsername"]
                ?? throw new InvalidOperationException("Az EmailSettings:EmailUsername konfiguráció hiányzik.");
            var password = _configuration["EmailSettings:EmailPassword"]
                ?? throw new InvalidOperationException("Az EmailSettings:EmailPassword konfiguráció hiányzik.");
            var host = _configuration["EmailSettings:EmailHost"]
                ?? throw new InvalidOperationException("Az EmailSettings:EmailHost konfiguráció hiányzik.");
            var port = _configuration.GetValue<int?>("EmailSettings:EmailPort") ?? 587;

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(username));
            email.To.Add(MailboxAddress.Parse(sendMailDto.To));
            email.Subject = sendMailDto.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDto.Body };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls, cancellationToken);
            await smtp.AuthenticateAsync(username, password, cancellationToken);
            await smtp.SendAsync(email, cancellationToken);

            await smtp.DisconnectAsync(true, cancellationToken);

            var savedEmail = new Email(
                Guid.NewGuid(),
                sendMailDto.To,
                sendMailDto.Subject,
                sendMailDto.Body,
                DateTime.UtcNow);

            _context.Emails.Add(savedEmail);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
