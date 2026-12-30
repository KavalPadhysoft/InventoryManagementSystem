using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Display(Name = "Product Code")]
        [Required(ErrorMessage = "Product code is required.")]
        [StringLength(30, ErrorMessage = "Product code cannot exceed 30 characters.")]
        public string ProductCode { get; set; } = string.Empty;

        [Display(Name = "Product Name")]
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(150, ErrorMessage = "Product name cannot exceed 150 characters.")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Category")]
        [Required(ErrorMessage = "Please select a category.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Display(Name = "Unit")]
        [Required(ErrorMessage = "Unit is required.")]
        [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters.")]
        public string Unit { get; set; } = "PCS";

        [Display(Name = "Purchase Price")]
        [Range(0, 999999999999.99, ErrorMessage = "Purchase price cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; } = 0;

        [Display(Name = "Selling Price")]
        [Range(0, 999999999999.99, ErrorMessage = "Selling price cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; } = 0;

        [Display(Name = "Opening Stock")]
        [Range(0, 999999999999.999, ErrorMessage = "Opening stock cannot be negative.")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal OpeningStock { get; set; } = 0;

        [Display(Name = "Minimum Stock")]
        [Range(0, 999999999999.999, ErrorMessage = "Minimum stock cannot be negative.")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal MinimumStock { get; set; } = 0;

        [Display(Name = "Status")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
