namespace PaymentRequest.Models
{
    public class Payment
    {
        public int Id { get; set; } 
        public string UserId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string TransactionId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; }
    }
}
