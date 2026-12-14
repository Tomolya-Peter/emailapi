using System.ComponentModel.DataAnnotations;

namespace sendmailapi.Controllers.Models.DTOs
{
    public class SendMailDto
    {
        [Required]
        [EmailAddress]
        public string To { get; set; } = string.Empty;

        [Required]
        [MaxLength(998)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Body { get; set; } = string.Empty;
    }
}
