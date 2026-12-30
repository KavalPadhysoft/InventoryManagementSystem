using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStockService _stockService;

        public ReportController(ApplicationDbContext context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
        }

        // GET: Report/PurchaseReport
        public async Task<IActionResult> PurchaseReport(DateTime? fromDate, DateTime? toDate, int? supplierId)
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

            var data = await query
                .OrderByDescending(p => p.PurchaseDate)
                .ThenByDescending(p => p.PurchaseId)
                .ToListAsync();

            ViewBag.Suppliers = await _context.Suppliers.OrderBy(s => s.SupplierName).ToListAsync();
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.SupplierId = supplierId;

            return View(data);
        }

        // GET: Report/SalesReport
        public async Task<IActionResult> SalesReport(DateTime? fromDate, DateTime? toDate, int? customerId)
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

            var data = await query
                .OrderByDescending(s => s.SaleDate)
                .ThenByDescending(s => s.SaleId)
                .ToListAsync();

            ViewBag.Customers = await _context.Customers.OrderBy(c => c.CustomerName).ToListAsync();
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.CustomerId = customerId;

            return View(data);
        }

        // GET: Report/StockReport
        public async Task<IActionResult> StockReport(int? categoryId, int? productId, string? status)
        {
            var data = await _stockService.GetStockSummariesAsync(productId, categoryId, status);

            ViewBag.Categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            ViewBag.Products = await _context.Products.OrderBy(p => p.ProductName).ToListAsync();
            ViewBag.CategoryId = categoryId;
            ViewBag.ProductId = productId;
            ViewBag.Status = status;

            return View(data);
        }
    }
}
