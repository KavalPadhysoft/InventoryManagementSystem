using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalSuppliers { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveProducts { get; set; }

        public decimal TotalStockQuantity { get; set; }
        public int LowStockProductsCount { get; set; }
        public int OutOfStockProductsCount { get; set; }
        public int TotalPurchases { get; set; }
        public int TotalSales { get; set; }

        public List<Product> RecentProducts { get; set; } = new();
        public List<Purchase> RecentPurchases { get; set; } = new();
        public List<Sale> RecentSales { get; set; } = new();
        public List<StockSummaryRow> LowStockProducts { get; set; } = new();
    }
}
