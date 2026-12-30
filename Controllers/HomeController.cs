using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.ViewModels;

namespace InventoryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStockService _stockService;

        public HomeController(ApplicationDbContext context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
        }

        public async Task<IActionResult> Index()
        {
            var stockSummaries = await _stockService.GetStockSummariesAsync();

            var dashboard = new DashboardViewModel
            {
                TotalProducts = await _context.Products.CountAsync(),
                ActiveProducts = await _context.Products.CountAsync(p => p.IsActive),
                TotalSuppliers = await _context.Suppliers.CountAsync(),
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalPurchases = await _context.Purchases.CountAsync(p => p.Status != TransactionStatus.Cancelled),
                TotalSales = await _context.Sales.CountAsync(s => s.Status != TransactionStatus.Cancelled),

                TotalStockQuantity = stockSummaries.Sum(s => s.CurrentStock),
                LowStockProductsCount = stockSummaries.Count(s => s.StockStatus == "Low Stock"),
                OutOfStockProductsCount = stockSummaries.Count(s => s.StockStatus == "Out of Stock"),

                RecentPurchases = await _context.Purchases
                    .Include(p => p.Supplier)
                    .OrderByDescending(p => p.PurchaseDate)
                    .ThenByDescending(p => p.PurchaseId)
                    .Take(5)
                    .ToListAsync(),

                RecentSales = await _context.Sales
                    .Include(s => s.Customer)
                    .OrderByDescending(s => s.SaleDate)
                    .ThenByDescending(s => s.SaleId)
                    .Take(5)
                    .ToListAsync(),

                LowStockProducts = stockSummaries
                    .Where(s => s.StockStatus == "Low Stock" || s.StockStatus == "Out of Stock")
                    .OrderBy(s => s.CurrentStock)
                    .Take(6)
                    .ToList(),

                RecentProducts = await _context.Products
                    .Include(p => p.Category)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboard);
        }
    }
}
