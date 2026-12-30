using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.ViewModels
{
    public class StockSummaryRow
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal OpeningStock { get; set; }
        public decimal TotalPurchased { get; set; }
        public decimal TotalSold { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal MinimumStock { get; set; }
        public string StockStatus { get; set; } = string.Empty;
    }

    public class StockAdjustmentViewModel
    {
        [Required(ErrorMessage = "Please select a product.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a product.")]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Adjustment date is required.")]
        [Display(Name = "Adjustment Date")]
        public DateTime AdjustmentDate { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Adjustment Type")]
        public string AdjustmentType { get; set; } = "Increase"; // Increase | Decrease

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0.001, 999999999999.999, ErrorMessage = "Quantity must be greater than zero.")]
        [Display(Name = "Quantity")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Please enter a reason or remarks.")]
        [StringLength(500)]
        [Display(Name = "Reason / Remarks")]
        public string Remarks { get; set; } = string.Empty;
    }
}
