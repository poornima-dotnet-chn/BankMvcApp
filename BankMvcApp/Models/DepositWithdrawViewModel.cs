using System.ComponentModel.DataAnnotations;

namespace BankMvcApp.Models
{
    public class DepositWithdrawViewModel
    {
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }

        [Required]
        [Range(0.01, 10000000)]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [StringLength(250)]
        public string? Remarks { get; set; }
    }
}
