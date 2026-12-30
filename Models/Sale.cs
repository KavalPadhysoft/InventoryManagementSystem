using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Sale
    {
        public int SaleId { get; set; }

        [Display(Name = "Invoice Number")]
        [Required(ErrorMessage = "Invoice number is required.")]
        [StringLength(30)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Display(Name = "Sale Date")]
        [Required(ErrorMessage = "Sale date is required.")]
        public DateTime SaleDate { get; set; } = DateTime.Today;

        [Display(Name = "Customer")]
        [Required(ErrorMessage = "Please select a customer.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid customer.")]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; } = 0;

        [Display(Name = "Paid Amount")]
        [Range(0, 999999999999.99, ErrorMessage = "Paid amount cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal BalanceAmount { get; set; } = 0;

        [StringLength(500)]
        public string? Notes { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Draft;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    }
}
