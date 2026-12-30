using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Display(Name = "Customer Code")]
        [Required(ErrorMessage = "Customer code is required.")]
        [StringLength(30, ErrorMessage = "Customer code cannot exceed 30 characters.")]
        public string CustomerCode { get; set; } = string.Empty;

        [Display(Name = "Customer Name")]
        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(150, ErrorMessage = "Customer name cannot exceed 150 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [Display(Name = "Contact Person")]
        [StringLength(100, ErrorMessage = "Contact person cannot exceed 100 characters.")]
        public string? ContactPerson { get; set; }

        [Display(Name = "Mobile Number")]
        [Required(ErrorMessage = "Mobile number is required.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Enter a valid 10-digit Indian mobile number starting with 6, 7, 8 or 9.")]
        [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "Enter a valid 10-digit Indian mobile number starting with 6, 7, 8 or 9.")]
        public string MobileNumber { get; set; } = string.Empty;

        [Display(Name = "Alternate Mobile Number")]
        [StringLength(10, ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        public string? AlternateMobileNumber { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email address is required.")]
        [StringLength(254, ErrorMessage = "Email address cannot exceed 254 characters.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "GST Number")]
        [StringLength(15, ErrorMessage = "Enter a valid 15-character GSTIN.")]
        [RegularExpression(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$", ErrorMessage = "Enter a valid 15-character GSTIN.")]
        public string? GSTNumber { get; set; }

        [Display(Name = "Address")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string? Address { get; set; }

        [Display(Name = "City")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        public string? City { get; set; }

        [Display(Name = "State")]
        [StringLength(100, ErrorMessage = "State cannot exceed 100 characters.")]
        public string? State { get; set; }

        [Display(Name = "Pincode")]
        [StringLength(6, ErrorMessage = "Enter a valid 6-digit Indian PIN code.")]
        [RegularExpression(@"^[0-9]{6}$", ErrorMessage = "Enter a valid 6-digit Indian PIN code.")]
        public string? Pincode { get; set; }

        [Display(Name = "Credit Limit")]
        [Range(0, 999999999999.99, ErrorMessage = "Credit limit cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CreditLimit { get; set; } = 0;

        [Display(Name = "Opening Balance")]
        [Range(0, 999999999999.99, ErrorMessage = "Opening balance cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OpeningBalance { get; set; } = 0;

        [Display(Name = "Status")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
