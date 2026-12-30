using InventoryManagementSystem.ViewModels;

namespace InventoryManagementSystem.Services
{
    public record ServiceResult(bool Success, string Message);

    public interface IStockService
    {
        Task<decimal> GetCurrentStockAsync(int productId);
        Task<Dictionary<int, decimal>> GetCurrentStockMapAsync(IEnumerable<int>? productIds = null);
        Task<List<StockSummaryRow>> GetStockSummariesAsync(int? productId = null, int? categoryId = null, string? status = null);
        Task<string> GeneratePurchaseNumberAsync();
        Task<string> GenerateInvoiceNumberAsync();
        Task<ServiceResult> PostPurchaseAsync(int purchaseId);
        Task<ServiceResult> CancelPurchaseAsync(int purchaseId);
        Task<ServiceResult> PostSaleAsync(int saleId);
        Task<ServiceResult> CancelSaleAsync(int saleId);
        Task<ServiceResult> AdjustStockAsync(int productId, DateTime adjustmentDate, bool isIncrease, decimal quantity, string remarks);
    }
}
