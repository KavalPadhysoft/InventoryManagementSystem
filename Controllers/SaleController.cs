using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.ViewModels;

namespace InventoryManagementSystem.Controllers
{
    public class SaleController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStockService _stockService;
        private readonly ILogger<SaleController> _logger;

        public SaleController(ApplicationDbContext context, IStockService stockService, ILogger<SaleController> logger)
        {
            _context = context;
            _stockService = stockService;
            _logger = logger;
        }

        // GET: Sale
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate, int? customerId, TransactionStatus? status)
        {
            var query = _context.Sales
                .Include(s => s.Customer)
                .AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(s => s.SaleDate >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(s => s.SaleDate <= toDate.Value.Date);

            if (customerId.HasValue && customerId.Value > 0)
                query = query.Where(s => s.CustomerId == customerId.Value);

            if (status.HasValue)
                query = query.Where(s => s.Status == status.Value);

            var sales = await query
                .OrderByDescending(s => s.SaleDate)
                .ThenByDescending(s => s.SaleId)
                .ToListAsync();

            ViewBag.Customers = await _context.Customers.OrderBy(c => c.CustomerName).ToListAsync();
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.CustomerId = customerId;
            ViewBag.Status = status;

            return View(sales);
        }

        // GET: Sale/Create or Sale/Create?id=123 (Edit Draft)
        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            SaleFormViewModel vm;

            if (id.HasValue && id.Value > 0)
            {
                var existing = await _context.Sales
                    .Include(s => s.SaleDetails)
                        .ThenInclude(d => d.Product)
                    .FirstOrDefaultAsync(s => s.SaleId == id.Value);

                if (existing == null)
                    return NotFound();

                if (existing.Status != TransactionStatus.Draft)
                {
                    TempData["ErrorToast"] = "Only draft sale invoices can be edited.";
                    return RedirectToAction(nameof(Details), new { id = existing.SaleId });
                }

                var stockMap = await _stockService.GetCurrentStockMapAsync(existing.SaleDetails.Select(d => d.ProductId));

                vm = new SaleFormViewModel
                {
                    SaleId = existing.SaleId,
                    InvoiceNumber = existing.InvoiceNumber,
                    SaleDate = existing.SaleDate,
                    CustomerId = existing.CustomerId,
                    PaidAmount = existing.PaidAmount,
                    Notes = existing.Notes,
                    Status = existing.Status,
                    Items = existing.SaleDetails.Select(d => new SaleItemViewModel
                    {
                        ProductId = d.ProductId,
                        Unit = d.Product?.Unit,
                        AvailableStock = stockMap.TryGetValue(d.ProductId, out var bal) ? bal : 0m,
                        Quantity = d.Quantity,
                        SellingPrice = d.SellingPrice,
                        DiscountAmount = d.DiscountAmount,
                        TaxPercentage = d.TaxPercentage
                    }).ToList()
                };
            }
            else
            {
                vm = new SaleFormViewModel
                {
                    InvoiceNumber = await _stockService.GenerateInvoiceNumberAsync(),
                    SaleDate = DateTime.Today,
                    Items = new List<SaleItemViewModel>()
                };
            }

            await PopulateDropdownsAsync(vm.CustomerId);
            return View(vm);
        }

        // POST: Sale/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SaleFormViewModel vm)
        {
            var validItems = (vm.Items ?? new List<SaleItemViewModel>())
                .Where(i => i.ProductId > 0)
                .ToList();

            if (!validItems.Any())
            {
                ModelState.AddModelError(string.Empty, "Please add at least one product item.");
            }

            if (vm.CustomerId > 0 && !await _context.Customers.AnyAsync(c => c.CustomerId == vm.CustomerId))
            {
                ModelState.AddModelError(nameof(vm.CustomerId), "Selected customer does not exist.");
            }

            var productIds = validItems.Select(i => i.ProductId).Distinct().ToList();
            var existingProducts = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);

            decimal subTotal = 0m;
            decimal totalDiscount = 0m;
            decimal totalTax = 0m;
            decimal grandTotal = 0m;
            var details = new List<SaleDetail>();

            foreach (var item in validItems)
            {
                if (!existingProducts.ContainsKey(item.ProductId))
                {
                    ModelState.AddModelError(string.Empty, "One or more selected products do not exist.");
                    break;
                }
                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError(string.Empty, "Item quantity must be greater than zero.");
                    break;
                }
                if (item.SellingPrice < 0)
                {
                    ModelState.AddModelError(string.Empty, "Selling price cannot be negative.");
                    break;
                }
                if (item.DiscountAmount < 0)
                {
                    ModelState.AddModelError(string.Empty, "Discount cannot be negative.");
                    break;
                }
                if (item.TaxPercentage < 0 || item.TaxPercentage > 100)
                {
                    ModelState.AddModelError(string.Empty, "Tax percentage must be between 0 and 100.");
                    break;
                }

                var itemTotal = decimal.Round(item.Quantity * item.SellingPrice, 2, MidpointRounding.AwayFromZero);
                if (item.DiscountAmount > itemTotal)
                {
                    ModelState.AddModelError(string.Empty, "Item discount cannot exceed the item amount.");
                    break;
                }

                var taxable = itemTotal - item.DiscountAmount;
                var taxAmount = decimal.Round(taxable * (item.TaxPercentage / 100m), 2, MidpointRounding.AwayFromZero);
                var lineTotal = taxable + taxAmount;

                subTotal += itemTotal;
                totalDiscount += item.DiscountAmount;
                totalTax += taxAmount;
                grandTotal += lineTotal;

                details.Add(new SaleDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    SellingPrice = item.SellingPrice,
                    DiscountAmount = item.DiscountAmount,
                    TaxPercentage = item.TaxPercentage,
                    TaxAmount = taxAmount,
                    TotalAmount = lineTotal
                });
            }

            if (vm.PaidAmount < 0)
                ModelState.AddModelError(nameof(vm.PaidAmount), "Paid amount cannot be negative.");
            else if (vm.PaidAmount > grandTotal && ModelState.IsValid)
                ModelState.AddModelError(nameof(vm.PaidAmount), $"Paid amount cannot exceed Grand Total ({grandTotal:N2}).");

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(vm.CustomerId);
                return View("Create", vm);
            }

            var balanceAmount = grandTotal - vm.PaidAmount;
            int savedId;

            try
            {
                if (vm.SaleId == 0)
                {
                    var invoiceNo = string.IsNullOrWhiteSpace(vm.InvoiceNumber)
                        ? await _stockService.GenerateInvoiceNumberAsync()
                        : vm.InvoiceNumber.Trim().ToUpperInvariant();

                    if (await _context.Sales.AnyAsync(s => s.InvoiceNumber == invoiceNo))
                        invoiceNo = await _stockService.GenerateInvoiceNumberAsync();

                    var sale = new Sale
                    {
                        InvoiceNumber = invoiceNo,
                        SaleDate = vm.SaleDate.Date,
                        CustomerId = vm.CustomerId,
                        SubTotal = subTotal,
                        DiscountAmount = totalDiscount,
                        TaxAmount = totalTax,
                        GrandTotal = grandTotal,
                        PaidAmount = vm.PaidAmount,
                        BalanceAmount = balanceAmount,
                        Notes = string.IsNullOrWhiteSpace(vm.Notes) ? null : vm.Notes.Trim(),
                        Status = TransactionStatus.Draft,
                        CreatedAt = DateTime.UtcNow,
                        SaleDetails = details
                    };

                    _context.Sales.Add(sale);
                    await _context.SaveChangesAsync();
                    savedId = sale.SaleId;
                }
                else
                {
                    var existing = await _context.Sales
                        .Include(s => s.SaleDetails)
                        .FirstOrDefaultAsync(s => s.SaleId == vm.SaleId);

                    if (existing == null)
                        return NotFound();

                    if (existing.Status != TransactionStatus.Draft)
                    {
                        TempData["ErrorToast"] = "Only draft sale invoices can be edited.";
                        return RedirectToAction(nameof(Details), new { id = existing.SaleId });
                    }

                    existing.SaleDate = vm.SaleDate.Date;
                    existing.CustomerId = vm.CustomerId;
                    existing.SubTotal = subTotal;
                    existing.DiscountAmount = totalDiscount;
                    existing.TaxAmount = totalTax;
                    existing.GrandTotal = grandTotal;
                    existing.PaidAmount = vm.PaidAmount;
                    existing.BalanceAmount = balanceAmount;
                    existing.Notes = string.IsNullOrWhiteSpace(vm.Notes) ? null : vm.Notes.Trim();

                    _context.SaleDetails.RemoveRange(existing.SaleDetails);
                    existing.SaleDetails = details;

                    await _context.SaveChangesAsync();
                    savedId = existing.SaleId;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving sale");
                ModelState.AddModelError(string.Empty, "Unable to save sale invoice. Please try again.");
                await PopulateDropdownsAsync(vm.CustomerId);
                return View("Create", vm);
            }

            if (vm.PostImmediately)
            {
                var postResult = await _stockService.PostSaleAsync(savedId);
                if (postResult.Success)
                    TempData["SuccessToast"] = postResult.Message;
                else
                    TempData["WarningToast"] = $"Saved as Draft. {postResult.Message}";
            }
            else
            {
                TempData["SuccessToast"] = vm.SaleId == 0
                    ? "Draft sale invoice saved successfully."
                    : "Draft sale invoice updated successfully.";
            }

            return RedirectToAction(nameof(Details), new { id = savedId });
        }

        // GET: Sale/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null)
                return NotFound();

            return View(sale);
        }

        // GET: Sale/Print/5
        public async Task<IActionResult> Print(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null)
                return NotFound();

            return View(sale);
        }

        // POST: Sale/Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Post(int id)
        {
            var result = await _stockService.PostSaleAsync(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        // POST: Sale/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _stockService.CancelSaleAsync(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        // POST: Sale/Delete (Draft only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.SaleDetails)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null)
                return Json(new { success = false, message = "Sale invoice not found." });

            if (sale.Status != TransactionStatus.Draft)
                return Json(new { success = false, message = "Only draft sale invoices can be deleted. Cancel posted invoices to restore stock." });

            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Draft invoice {sale.InvoiceNumber} deleted successfully." });
        }

        // GET: Sale/GetProductInfo?id=5
        [HttpGet]
        public async Task<IActionResult> GetProductInfo(int id)
        {
            var product = await _context.Products
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductCode,
                    p.ProductName,
                    p.Unit,
                    p.SellingPrice
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound();

            var availableStock = await _stockService.GetCurrentStockAsync(id);

            return Json(new
            {
                product.ProductId,
                product.ProductCode,
                product.ProductName,
                product.Unit,
                product.SellingPrice,
                availableStock
            });
        }

        private async Task PopulateDropdownsAsync(int selectedCustomerId = 0)
        {
            var customers = await _context.Customers
                .Where(c => c.IsActive || c.CustomerId == selectedCustomerId)
                .OrderBy(c => c.CustomerName)
                .Select(c => new { c.CustomerId, Text = $"{c.CustomerName} ({c.CustomerCode})" })
                .ToListAsync();

            ViewBag.CustomerList = new SelectList(customers, "CustomerId", "Text", selectedCustomerId);

            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            var stockMap = await _stockService.GetCurrentStockMapAsync(products.Select(p => p.ProductId));

            ViewBag.Products = products.Select(p => new
            {
                p.ProductId,
                p.ProductCode,
                p.ProductName,
                p.Unit,
                p.SellingPrice,
                AvailableStock = stockMap.TryGetValue(p.ProductId, out var bal) ? bal : 0m
            }).ToList();
        }
    }
}
