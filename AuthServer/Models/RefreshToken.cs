namespace AuthServer.Models
{
    public class RefreshToken
    {
        public Guid Id { get; set; }

        public string Token { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public DateTime ExpiryDate { get; set; }

        public bool IsRevoked { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}