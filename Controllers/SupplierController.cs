using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Controllers
{
    public class SupplierController : Controller
    {
        private static readonly Regex MobileRegex = new(@"^[6-9][0-9]{9}$", RegexOptions.Compiled);
        private static readonly Regex GstRegex = new(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$", RegexOptions.Compiled);
        private static readonly Regex PincodeRegex = new(@"^[0-9]{6}$", RegexOptions.Compiled);

        private readonly ApplicationDbContext _context;

        public SupplierController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Supplier
        public async Task<IActionResult> Index()
        {
            var suppliers = await _context.Suppliers
                .OrderByDescending(s => s.SupplierId)
                .ToListAsync();

            return View(suppliers);
        }

        // GET: Supplier/Form
        [HttpGet]
        public async Task<IActionResult> Form(int? id)
        {
            Supplier? supplier;

            if (id == null || id == 0)
            {
                supplier = new Supplier();
            }
            else
            {
                supplier = await _context.Suppliers
                    .FirstOrDefaultAsync(s => s.SupplierId == id);

                if (supplier == null)
                {
                    return NotFound();
                }
            }

            return PartialView("_SupplierForm", supplier);
        }

        // POST: Supplier/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Supplier supplier)
        {
            NormalizeSupplier(supplier);
            ValidateSupplier(supplier);

            if (!ModelState.IsValid)
            {
                return PartialView("_SupplierForm", supplier);
            }

            // Duplicate SupplierCode check
            var normalizedCode = supplier.SupplierCode.ToLower();
            var isDuplicate = await _context.Suppliers.AnyAsync(s =>
                s.SupplierId != supplier.SupplierId &&
                s.SupplierCode.ToLower() == normalizedCode);

            if (isDuplicate)
            {
                ModelState.AddModelError(
                    nameof(Supplier.SupplierCode),
                    "A supplier with this code already exists.");

                return PartialView("_SupplierForm", supplier);
            }

            var isNew = supplier.SupplierId == 0;

            if (isNew)
            {
                supplier.CreatedAt = DateTime.UtcNow;
                _context.Suppliers.Add(supplier);
            }
            else
            {
                var existing = await _context.Suppliers
                    .FirstOrDefaultAsync(s => s.SupplierId == supplier.SupplierId);

                if (existing == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Supplier not found or was already deleted."
                    });
                }

                existing.SupplierCode = supplier.SupplierCode;
                existing.SupplierName = supplier.SupplierName;
                existing.ContactPerson = supplier.ContactPerson;
                existing.MobileNumber = supplier.MobileNumber;
                existing.AlternateMobileNumber = supplier.AlternateMobileNumber;
                existing.Email = supplier.Email;
                existing.GSTNumber = supplier.GSTNumber;
                existing.Address = supplier.Address;
                existing.City = supplier.City;
                existing.State = supplier.State;
                existing.Pincode = supplier.Pincode;
                existing.OpeningBalance = supplier.OpeningBalance;
                existing.IsActive = supplier.IsActive;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to save supplier. Please check that the supplier code is unique and try again.");

                return PartialView("_SupplierForm", supplier);
            }

            return Json(new
            {
                success = true,
                message = isNew
                    ? "Supplier created successfully."
                    : "Supplier updated successfully."
            });
        }

        // POST: Supplier/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);

            if (supplier == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Supplier not found or was already deleted."
                });
            }

            try
            {
                _context.Suppliers.Remove(supplier);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Json(new
                {
                    success = false,
                    message = "Cannot delete this supplier because it is referenced by existing records."
                });
            }

            return Json(new
            {
                success = true,
                message = "Supplier deleted successfully."
            });
        }

        private static void NormalizeSupplier(Supplier supplier)
        {
            supplier.SupplierCode = supplier.SupplierCode?.Trim().ToUpperInvariant() ?? string.Empty;
            supplier.SupplierName = supplier.SupplierName?.Trim() ?? string.Empty;
            supplier.ContactPerson = CleanOptional(supplier.ContactPerson);
            supplier.MobileNumber = supplier.MobileNumber?.Trim() ?? string.Empty;
            supplier.AlternateMobileNumber = CleanOptional(supplier.AlternateMobileNumber);
            supplier.Email = supplier.Email?.Trim() ?? string.Empty;
            supplier.GSTNumber = CleanOptional(supplier.GSTNumber)?.ToUpperInvariant();
            supplier.Address = CleanOptional(supplier.Address);
            supplier.City = CleanOptional(supplier.City);
            supplier.State = CleanOptional(supplier.State);
            supplier.Pincode = CleanOptional(supplier.Pincode);
        }

        private void ValidateSupplier(Supplier supplier)
        {
            ModelState.Clear();
            TryValidateModel(supplier);

            if (string.IsNullOrWhiteSpace(supplier.SupplierCode))
                ModelState.AddModelError(nameof(Supplier.SupplierCode), "Supplier code is required.");

            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
                ModelState.AddModelError(nameof(Supplier.SupplierName), "Supplier name is required.");

            if (!MobileRegex.IsMatch(supplier.MobileNumber))
                ModelState.AddModelError(nameof(Supplier.MobileNumber), "Enter a valid 10-digit Indian mobile number starting with 6, 7, 8 or 9.");

            if (!string.IsNullOrEmpty(supplier.AlternateMobileNumber) && !MobileRegex.IsMatch(supplier.AlternateMobileNumber))
                ModelState.AddModelError(nameof(Supplier.AlternateMobileNumber), "Enter a valid 10-digit Indian mobile number.");

            if (!string.IsNullOrEmpty(supplier.GSTNumber) && !GstRegex.IsMatch(supplier.GSTNumber))
                ModelState.AddModelError(nameof(Supplier.GSTNumber), "Enter a valid 15-character GSTIN.");

            if (!string.IsNullOrEmpty(supplier.Pincode) && !PincodeRegex.IsMatch(supplier.Pincode))
                ModelState.AddModelError(nameof(Supplier.Pincode), "Enter a valid 6-digit Indian PIN code.");

            if (supplier.OpeningBalance < 0)
                ModelState.AddModelError(nameof(Supplier.OpeningBalance), "Opening balance cannot be negative.");
        }

        private static string? CleanOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
