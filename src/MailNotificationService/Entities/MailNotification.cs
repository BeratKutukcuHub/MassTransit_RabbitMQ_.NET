using SharedBlocks.Shared.Domain;
namespace MailNotificationService.Entities
{
    public class MailNotification : BaseEntity
    {
        public string To { get; private set; }
        public string Subject { get; private set; }
        public string Body { get; private set; }
        public bool IsSent { get; private set; }
        public DateTime SentAt { get; private set; }

        private MailNotification()
        {
            To = string.Empty;
            Subject = string.Empty;
            Body = string.Empty;
        }

        public static MailNotification Create(string to, string subject, string body)
        {
            return new MailNotification
            {
                Id = Guid.NewGuid(),
                To = to,
                Subject = subject,
                Body = body,
                IsSent = false,
                SentAt = DateTime.MinValue,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public void Update(string to, string subject, string body, bool isSent)
        {
            To = to;
            Subject = subject;
            Body = body;
            IsSent = isSent;
            if (isSent && SentAt == DateTime.MinValue)
            {
                SentAt = DateTime.UtcNow;
            }
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsSent()
        {
            IsSent = true;
            SentAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
