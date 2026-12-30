using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class PurchaseDetail
    {
        public int PurchaseDetailId { get; set; }

        public int PurchaseId { get; set; }

        public Purchase? Purchase { get; set; }

        [Required]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Range(0.001, 999999999999.999, ErrorMessage = "Quantity must be greater than zero.")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        [Range(0, 999999999999.99, ErrorMessage = "Purchase price cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Range(0, 999999999999.99, ErrorMessage = "Discount cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Range(0, 100, ErrorMessage = "Tax percentage must be between 0 and 100.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxPercentage { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0;
    }
}
