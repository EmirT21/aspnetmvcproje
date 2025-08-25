using System;

namespace hizmetkapınızda.Models
{
    public class BalanceTransaction
    {
        public int TransactionId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
