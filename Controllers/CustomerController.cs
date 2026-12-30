using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Controllers
{
    public class CustomerController : Controller
    {
        private static readonly Regex MobileRegex = new(@"^[6-9][0-9]{9}$", RegexOptions.Compiled);
        private static readonly Regex GstRegex = new(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$", RegexOptions.Compiled);
        private static readonly Regex PincodeRegex = new(@"^[0-9]{6}$", RegexOptions.Compiled);

        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Customer
        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customers
                .OrderByDescending(c => c.CustomerId)
                .ToListAsync();

            return View(customers);
        }

        // GET: Customer/Form
        [HttpGet]
        public async Task<IActionResult> Form(int? id)
        {
            Customer? customer;

            if (id == null || id == 0)
            {
                customer = new Customer();
            }
            else
            {
                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.CustomerId == id);

                if (customer == null)
                {
                    return NotFound();
                }
            }

            return PartialView("_CustomerForm", customer);
        }

        // POST: Customer/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Customer customer)
        {
            NormalizeCustomer(customer);
            ValidateCustomer(customer);

            if (!ModelState.IsValid)
            {
                return PartialView("_CustomerForm", customer);
            }

            // Duplicate CustomerCode check
            var normalizedCode = customer.CustomerCode.ToLower();
            var isDuplicate = await _context.Customers.AnyAsync(c =>
                c.CustomerId != customer.CustomerId &&
                c.CustomerCode.ToLower() == normalizedCode);

            if (isDuplicate)
            {
                ModelState.AddModelError(
                    nameof(Customer.CustomerCode),
                    "A customer with this code already exists.");

                return PartialView("_CustomerForm", customer);
            }

            var isNew = customer.CustomerId == 0;

            if (isNew)
            {
                customer.CreatedAt = DateTime.UtcNow;
                _context.Customers.Add(customer);
            }
            else
            {
                var existing = await _context.Customers
                    .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

                if (existing == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Customer not found or was already deleted."
                    });
                }

                existing.CustomerCode = customer.CustomerCode;
                existing.CustomerName = customer.CustomerName;
                existing.ContactPerson = customer.ContactPerson;
                existing.MobileNumber = customer.MobileNumber;
                existing.AlternateMobileNumber = customer.AlternateMobileNumber;
                existing.Email = customer.Email;
                existing.GSTNumber = customer.GSTNumber;
                existing.Address = customer.Address;
                existing.City = customer.City;
                existing.State = customer.State;
                existing.Pincode = customer.Pincode;
                existing.CreditLimit = customer.CreditLimit;
                existing.OpeningBalance = customer.OpeningBalance;
                existing.IsActive = customer.IsActive;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to save customer. Please check that the customer code is unique and try again.");

                return PartialView("_CustomerForm", customer);
            }

            return Json(new
            {
                success = true,
                message = isNew
                    ? "Customer created successfully."
                    : "Customer updated successfully."
            });
        }

        // POST: Customer/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Customer not found or was already deleted."
                });
            }

            try
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Json(new
                {
                    success = false,
                    message = "Cannot delete this customer because it is referenced by existing records."
                });
            }

            return Json(new
            {
                success = true,
                message = "Customer deleted successfully."
            });
        }

        private static void NormalizeCustomer(Customer customer)
        {
            customer.CustomerCode = customer.CustomerCode?.Trim().ToUpperInvariant() ?? string.Empty;
            customer.CustomerName = customer.CustomerName?.Trim() ?? string.Empty;
            customer.ContactPerson = CleanOptional(customer.ContactPerson);
            customer.MobileNumber = customer.MobileNumber?.Trim() ?? string.Empty;
            customer.AlternateMobileNumber = CleanOptional(customer.AlternateMobileNumber);
            customer.Email = customer.Email?.Trim() ?? string.Empty;
            customer.GSTNumber = CleanOptional(customer.GSTNumber)?.ToUpperInvariant();
            customer.Address = CleanOptional(customer.Address);
            customer.City = CleanOptional(customer.City);
            customer.State = CleanOptional(customer.State);
            customer.Pincode = CleanOptional(customer.Pincode);
        }

        private void ValidateCustomer(Customer customer)
        {
            ModelState.Clear();
            TryValidateModel(customer);

            if (string.IsNullOrWhiteSpace(customer.CustomerCode))
                ModelState.AddModelError(nameof(Customer.CustomerCode), "Customer code is required.");

            if (string.IsNullOrWhiteSpace(customer.CustomerName))
                ModelState.AddModelError(nameof(Customer.CustomerName), "Customer name is required.");

            if (!MobileRegex.IsMatch(customer.MobileNumber))
                ModelState.AddModelError(nameof(Customer.MobileNumber), "Enter a valid 10-digit Indian mobile number starting with 6, 7, 8 or 9.");

            if (!string.IsNullOrEmpty(customer.AlternateMobileNumber) && !MobileRegex.IsMatch(customer.AlternateMobileNumber))
                ModelState.AddModelError(nameof(Customer.AlternateMobileNumber), "Enter a valid 10-digit Indian mobile number.");

            if (!string.IsNullOrEmpty(customer.GSTNumber) && !GstRegex.IsMatch(customer.GSTNumber))
                ModelState.AddModelError(nameof(Customer.GSTNumber), "Enter a valid 15-character GSTIN.");

            if (!string.IsNullOrEmpty(customer.Pincode) && !PincodeRegex.IsMatch(customer.Pincode))
                ModelState.AddModelError(nameof(Customer.Pincode), "Enter a valid 6-digit Indian PIN code.");

            if (customer.CreditLimit < 0)
                ModelState.AddModelError(nameof(Customer.CreditLimit), "Credit limit cannot be negative.");

            if (customer.OpeningBalance < 0)
                ModelState.AddModelError(nameof(Customer.OpeningBalance), "Opening balance cannot be negative.");
        }

        private static string? CleanOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
