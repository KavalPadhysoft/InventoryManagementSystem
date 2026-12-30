using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.ViewModels;

namespace InventoryManagementSystem.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStockService _stockService;
        private readonly ILogger<PurchaseController> _logger;

        public PurchaseController(ApplicationDbContext context, IStockService stockService, ILogger<PurchaseController> logger)
        {
            _context = context;
            _stockService = stockService;
            _logger = logger;
        }

        // GET: Purchase
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate, int? supplierId, TransactionStatus? status)
        {
            var query = _context.Purchases
                .Include(p => p.Supplier)
                .AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(p => p.PurchaseDate >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(p => p.PurchaseDate <= toDate.Value.Date);

            if (supplierId.HasValue && supplierId.Value > 0)
                query = query.Where(p => p.SupplierId == supplierId.Value);

            if (status.HasValue)
                query = query.Where(p => p.Status == status.Value);

            var purchases = await query
                .OrderByDescending(p => p.PurchaseDate)
                .ThenByDescending(p => p.PurchaseId)
                .ToListAsync();

            ViewBag.Suppliers = await _context.Suppliers.OrderBy(s => s.SupplierName).ToListAsync();
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.SupplierId = supplierId;
            ViewBag.Status = status;

            return View(purchases);
        }

        // GET: Purchase/Create or Purchase/Create?id=123 (Edit Draft)
        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            PurchaseFormViewModel vm;

            if (id.HasValue && id.Value > 0)
            {
                var existing = await _context.Purchases
                    .Include(p => p.PurchaseDetails)
                        .ThenInclude(d => d.Product)
                    .FirstOrDefaultAsync(p => p.PurchaseId == id.Value);

                if (existing == null)
                    return NotFound();

                if (existing.Status != TransactionStatus.Draft)
                {
                    TempData["ErrorToast"] = "Only draft purchases can be edited.";
                    return RedirectToAction(nameof(Details), new { id = existing.PurchaseId });
                }

                vm = new PurchaseFormViewModel
                {
                    PurchaseId = existing.PurchaseId,
                    PurchaseNumber = existing.PurchaseNumber,
                    PurchaseDate = existing.PurchaseDate,
                    SupplierId = existing.SupplierId,
                    PaidAmount = existing.PaidAmount,
                    Notes = existing.Notes,
                    Status = existing.Status,
                    Items = existing.PurchaseDetails.Select(d => new PurchaseItemViewModel
                    {
                        ProductId = d.ProductId,
                        Unit = d.Product?.Unit,
                        Quantity = d.Quantity,
                        PurchasePrice = d.PurchasePrice,
                        DiscountAmount = d.DiscountAmount,
                        TaxPercentage = d.TaxPercentage
                    }).ToList()
                };
            }
            else
            {
                vm = new PurchaseFormViewModel
                {
                    PurchaseNumber = await _stockService.GeneratePurchaseNumberAsync(),
                    PurchaseDate = DateTime.Today,
                    Items = new List<PurchaseItemViewModel>()
                };
            }

            await PopulateDropdownsAsync(vm.SupplierId);
            return View(vm);
        }

        // POST: Purchase/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PurchaseFormViewModel vm)
        {
            var validItems = (vm.Items ?? new List<PurchaseItemViewModel>())
                .Where(i => i.ProductId > 0)
                .ToList();

            if (!validItems.Any())
            {
                ModelState.AddModelError(string.Empty, "Please add at least one product item.");
            }

            // Validate supplier exists
            if (vm.SupplierId > 0 && !await _context.Suppliers.AnyAsync(s => s.SupplierId == vm.SupplierId))
            {
                ModelState.AddModelError(nameof(vm.SupplierId), "Selected supplier does not exist.");
            }

            // Server-side recalculation of all line totals and header totals
            var productIds = validItems.Select(i => i.ProductId).Distinct().ToList();
            var existingProducts = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .Select(p => p.ProductId)
                .ToListAsync();

            decimal subTotal = 0m;
            decimal totalDiscount = 0m;
            decimal totalTax = 0m;
            decimal grandTotal = 0m;
            var details = new List<PurchaseDetail>();

            foreach (var item in validItems)
            {
                if (!existingProducts.Contains(item.ProductId))
                {
                    ModelState.AddModelError(string.Empty, "One or more selected products do not exist.");
                    break;
                }
                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError(string.Empty, "Item quantity must be greater than zero.");
                    break;
                }
                if (item.PurchasePrice < 0)
                {
                    ModelState.AddModelError(string.Empty, "Purchase price cannot be negative.");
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

                var itemTotal = decimal.Round(item.Quantity * item.PurchasePrice, 2, MidpointRounding.AwayFromZero);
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

                details.Add(new PurchaseDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PurchasePrice = item.PurchasePrice,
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
                await PopulateDropdownsAsync(vm.SupplierId);
                return View("Create", vm);
            }

            var balanceAmount = grandTotal - vm.PaidAmount;
            int savedId;

            try
            {
                if (vm.PurchaseId == 0)
                {
                    var purchaseNo = string.IsNullOrWhiteSpace(vm.PurchaseNumber)
                        ? await _stockService.GeneratePurchaseNumberAsync()
                        : vm.PurchaseNumber.Trim().ToUpperInvariant();

                    if (await _context.Purchases.AnyAsync(p => p.PurchaseNumber == purchaseNo))
                        purchaseNo = await _stockService.GeneratePurchaseNumberAsync();

                    var purchase = new Purchase
                    {
                        PurchaseNumber = purchaseNo,
                        PurchaseDate = vm.PurchaseDate.Date,
                        SupplierId = vm.SupplierId,
                        SubTotal = subTotal,
                        DiscountAmount = totalDiscount,
                        TaxAmount = totalTax,
                        GrandTotal = grandTotal,
                        PaidAmount = vm.PaidAmount,
                        BalanceAmount = balanceAmount,
                        Notes = string.IsNullOrWhiteSpace(vm.Notes) ? null : vm.Notes.Trim(),
                        Status = TransactionStatus.Draft,
                        CreatedAt = DateTime.UtcNow,
                        PurchaseDetails = details
                    };

                    _context.Purchases.Add(purchase);
                    await _context.SaveChangesAsync();
                    savedId = purchase.PurchaseId;
                }
                else
                {
                    var existing = await _context.Purchases
                        .Include(p => p.PurchaseDetails)
                        .FirstOrDefaultAsync(p => p.PurchaseId == vm.PurchaseId);

                    if (existing == null)
                        return NotFound();

                    if (existing.Status != TransactionStatus.Draft)
                    {
                        TempData["ErrorToast"] = "Only draft purchases can be edited.";
                        return RedirectToAction(nameof(Details), new { id = existing.PurchaseId });
                    }

                    existing.PurchaseDate = vm.PurchaseDate.Date;
                    existing.SupplierId = vm.SupplierId;
                    existing.SubTotal = subTotal;
                    existing.DiscountAmount = totalDiscount;
                    existing.TaxAmount = totalTax;
                    existing.GrandTotal = grandTotal;
                    existing.PaidAmount = vm.PaidAmount;
                    existing.BalanceAmount = balanceAmount;
                    existing.Notes = string.IsNullOrWhiteSpace(vm.Notes) ? null : vm.Notes.Trim();

                    _context.PurchaseDetails.RemoveRange(existing.PurchaseDetails);
                    existing.PurchaseDetails = details;

                    await _context.SaveChangesAsync();
                    savedId = existing.PurchaseId;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving purchase");
                ModelState.AddModelError(string.Empty, "Unable to save purchase. Please try again.");
                await PopulateDropdownsAsync(vm.SupplierId);
                return View("Create", vm);
            }

            if (vm.PostImmediately)
            {
                var postResult = await _stockService.PostPurchaseAsync(savedId);
                if (postResult.Success)
                    TempData["SuccessToast"] = postResult.Message;
                else
                    TempData["WarningToast"] = $"Saved as Draft. {postResult.Message}";
            }
            else
            {
                TempData["SuccessToast"] = vm.PurchaseId == 0
                    ? "Draft purchase saved successfully."
                    : "Draft purchase updated successfully.";
            }

            return RedirectToAction(nameof(Details), new { id = savedId });
        }

        // GET: Purchase/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null)
                return NotFound();

            return View(purchase);
        }

        // POST: Purchase/Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Post(int id)
        {
            var result = await _stockService.PostPurchaseAsync(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        // POST: Purchase/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _stockService.CancelPurchaseAsync(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        // POST: Purchase/Delete (Draft only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.PurchaseDetails)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null)
                return Json(new { success = false, message = "Purchase not found." });

            if (purchase.Status != TransactionStatus.Draft)
                return Json(new { success = false, message = "Only draft purchases can be deleted. Cancel posted purchases to reverse stock." });

            _context.Purchases.Remove(purchase);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Draft purchase {purchase.PurchaseNumber} deleted successfully." });
        }

        // GET: Purchase/GetProductInfo?id=5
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
                    p.PurchasePrice
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound();

            return Json(product);
        }

        private async Task PopulateDropdownsAsync(int selectedSupplierId = 0)
        {
            var suppliers = await _context.Suppliers
                .Where(s => s.IsActive || s.SupplierId == selectedSupplierId)
                .OrderBy(s => s.SupplierName)
                .Select(s => new { s.SupplierId, Text = $"{s.SupplierName} ({s.SupplierCode})" })
                .ToListAsync();

            ViewBag.SupplierList = new SelectList(suppliers, "SupplierId", "Text", selectedSupplierId);

            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductCode,
                    p.ProductName,
                    p.Unit,
                    p.PurchasePrice
                })
                .ToListAsync();

            ViewBag.Products = products;
        }
    }
}
