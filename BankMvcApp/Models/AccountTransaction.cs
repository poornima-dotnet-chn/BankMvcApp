using System.ComponentModel.DataAnnotations;

namespace BankMvcApp.Models
{
    public enum TransactionType
    {
        Deposit,
        Withdraw
    }

    public class AccountTransaction
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public TransactionType Type { get; set; }

        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        [StringLength(250)]
        public string? Remarks { get; set; }
    }
}
