using System.ComponentModel.DataAnnotations;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.ViewModels
{
    public class PurchaseFormViewModel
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
        [Range(1, int.MaxValue, ErrorMessage = "Please select a supplier.")]
        public int SupplierId { get; set; }

        [Display(Name = "Paid Amount")]
        [Range(0, 999999999999.99, ErrorMessage = "Paid amount cannot be negative.")]
        public decimal PaidAmount { get; set; } = 0;

        [StringLength(500)]
        public string? Notes { get; set; }

        public bool PostImmediately { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Draft;

        public List<PurchaseItemViewModel> Items { get; set; } = new();
    }

    public class PurchaseItemViewModel
    {
        public int ProductId { get; set; }
        public string? Unit { get; set; }
        public decimal Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxPercentage { get; set; }
    }

    public class SaleFormViewModel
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
        [Range(1, int.MaxValue, ErrorMessage = "Please select a customer.")]
        public int CustomerId { get; set; }

        [Display(Name = "Paid Amount")]
        [Range(0, 999999999999.99, ErrorMessage = "Paid amount cannot be negative.")]
        public decimal PaidAmount { get; set; } = 0;

        [StringLength(500)]
        public string? Notes { get; set; }

        public bool PostImmediately { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Draft;

        public List<SaleItemViewModel> Items { get; set; } = new();
    }

    public class SaleItemViewModel
    {
        public int ProductId { get; set; }
        public string? Unit { get; set; }
        public decimal AvailableStock { get; set; }
        public decimal Quantity { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxPercentage { get; set; }
    }
}
