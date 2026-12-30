using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class StockTransaction
    {
        public int StockTransactionId { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; } = DateTime.Today;

        [Required]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public StockTransactionType TransactionType { get; set; }

        public int? ReferenceId { get; set; }

        [Required]
        [StringLength(50)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,3)")]
        public decimal QuantityIn { get; set; } = 0;

        [Column(TypeName = "decimal(18,3)")]
        public decimal QuantityOut { get; set; } = 0;

        [Column(TypeName = "decimal(18,3)")]
        public decimal BalanceAfterTransaction { get; set; } = 0;

        [StringLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
