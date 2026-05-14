namespace NotificationModelLibrary
{
    public class Notification
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        
        // EF CORE NAVIGATION PROPERTY
        public User? User { get; set; }

        public string RecipientName { get; set; } = string.Empty;
        public string Recipient { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; 
        public DateTime SentAt { get; set; }
 
        public override string ToString()
        {
            return $"[{Type}] To: {RecipientName} | Message: {Message} | Sent: {SentAt:yyyy-MM-dd HH:mm:ss}";
        }
    }
}