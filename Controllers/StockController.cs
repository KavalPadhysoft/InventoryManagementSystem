using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.ViewModels;

namespace InventoryManagementSystem.Controllers
{
    public class StockController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStockService _stockService;

        public StockController(ApplicationDbContext context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
        }

        // GET: Stock (Stock Summary)
        public async Task<IActionResult> Index(int? productId, int? categoryId, string? status)
        {
            var summary = await _stockService.GetStockSummariesAsync(productId, categoryId, status);

            ViewBag.Products = await _context.Products.OrderBy(p => p.ProductName).ToListAsync();
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            ViewBag.ProductId = productId;
            ViewBag.CategoryId = categoryId;
            ViewBag.Status = status;

            return View(summary);
        }

        // GET: Stock/Ledger
        public async Task<IActionResult> Ledger(int? productId, StockTransactionType? transactionType, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.StockTransactions
                .Include(t => t.Product)
                .AsQueryable();

            if (productId.HasValue && productId.Value > 0)
                query = query.Where(t => t.ProductId == productId.Value);

            if (transactionType.HasValue)
                query = query.Where(t => t.TransactionType == transactionType.Value);

            if (fromDate.HasValue)
                query = query.Where(t => t.TransactionDate >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(t => t.TransactionDate <= toDate.Value.Date);

            var transactions = await query
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.StockTransactionId)
                .ToListAsync();

            ViewBag.Products = await _context.Products.OrderBy(p => p.ProductName).ToListAsync();
            ViewBag.ProductId = productId;
            ViewBag.TransactionType = transactionType;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(transactions);
        }

        // GET: Stock/Adjustment
        [HttpGet]
        public async Task<IActionResult> Adjustment(int? productId)
        {
            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .Select(p => new { p.ProductId, Text = $"{p.ProductName} ({p.ProductCode})" })
                .ToListAsync();

            ViewBag.ProductList = new SelectList(products, "ProductId", "Text", productId ?? 0);

            var vm = new StockAdjustmentViewModel
            {
                ProductId = productId ?? 0,
                AdjustmentDate = DateTime.Today,
                AdjustmentType = "Increase"
            };

            if (productId.HasValue && productId.Value > 0)
            {
                ViewBag.CurrentStock = await _stockService.GetCurrentStockAsync(productId.Value);
            }

            return View(vm);
        }

        // POST: Stock/Adjustment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Adjustment(StockAdjustmentViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Please review the form fields.";

                return Json(new { success = false, message = firstError });
            }

            var isIncrease = vm.AdjustmentType.Equals("Increase", StringComparison.OrdinalIgnoreCase);
            var result = await _stockService.AdjustStockAsync(
                vm.ProductId,
                vm.AdjustmentDate,
                isIncrease,
                vm.Quantity,
                vm.Remarks);

            return Json(new { success = result.Success, message = result.Message });
        }

        // GET: Stock/GetCurrentStock?productId=5
        [HttpGet]
        public async Task<IActionResult> GetCurrentStock(int productId)
        {
            var product = await _context.Products
                .Where(p => p.ProductId == productId)
                .Select(p => new { p.ProductId, p.ProductName, p.Unit })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound();

            var stock = await _stockService.GetCurrentStockAsync(productId);
            return Json(new { product.ProductId, product.ProductName, product.Unit, currentStock = stock });
        }
    }
}
