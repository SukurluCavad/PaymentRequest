using System.Security.Principal;

namespace PaymentRequest.Models
{
    public class PaymentRQST
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
    }
}
