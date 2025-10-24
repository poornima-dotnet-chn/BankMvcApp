using System.ComponentModel.DataAnnotations;

namespace BankMvcApp.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, StringLength(20)]
        public string AccountNumber { get; set; } = "";

        [DataType(DataType.Currency)]
        public decimal Balance { get; set; } = 0m;

        // Navigation
        public ICollection<AccountTransaction> Transactions { get; set; } = new List<AccountTransaction>();
    }
}
