using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sendmailapi.Models.Entities
{
    [Table("emails")]
    public class Email
    {
        private Email()
        {
        }

        public Email(Guid id, string toEmail, string subject, string body, DateTime regTime)
        {
            Id = id;
            ToEmail = toEmail;
            Subject = subject;
            Body = body;
            RegTime = regTime;
        }

        [Key]
        public Guid Id { get; set; }
        [MaxLength(320)]
        public string ToEmail { get; set; } = string.Empty;
        [MaxLength(998)]
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public DateTime RegTime { get; set; }




    }
}