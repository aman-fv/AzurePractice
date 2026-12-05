namespace AzurePractice.Shared.Models
{
    public class OrderMessage
    {
        public string OrderId { get; set; } = Guid.NewGuid().ToString("N");
        public string CustomerId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
