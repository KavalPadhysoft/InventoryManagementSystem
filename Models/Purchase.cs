using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }

        [Display(Name = "Purchase Number")]
        [Required(ErrorMessage = "Purchase number is required.")]
        [StringLength(30)]
        public string PurchaseNumber { get; set; } = string.Empty;

        [Display(Name = "Purchase Date")]
        [Required(ErrorMessage = "Purchase date is required.")]
        public DateTime PurchaseDate { get; set; } = DateTime.Today;

        [Display(Name = "Supplier")]
        [Required(ErrorMessage = "Please select a supplier.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid supplier.")]
        public int SupplierId { get; set; }

        public Supplier? Supplier { get; set; }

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

        public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
    }
}
