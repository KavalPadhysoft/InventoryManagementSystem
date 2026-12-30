using System.Data;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.ViewModels;

namespace InventoryManagementSystem.Services
{
    /// <summary>
    /// Centralizes all stock calculations and atomic posting/cancellation/adjustment logic.
    /// Stock Formula: CurrentStock = Product.OpeningStock + SUM(StockTransactions.QuantityIn) - SUM(StockTransactions.QuantityOut).
    /// OpeningStock is read directly from Products so it is never double-counted.
    /// </summary>
    public class StockService : IStockService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockService> _logger;

        public StockService(ApplicationDbContext context, ILogger<StockService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<decimal> GetCurrentStockAsync(int productId)
        {
            var opening = await _context.Products
                .Where(p => p.ProductId == productId)
                .Select(p => p.OpeningStock)
                .FirstOrDefaultAsync();

            var totals = await _context.StockTransactions
                .Where(t => t.ProductId == productId)
                .GroupBy(t => 1)
                .Select(g => new
                {
                    QtyIn = g.Sum(x => x.QuantityIn),
                    QtyOut = g.Sum(x => x.QuantityOut)
                })
                .FirstOrDefaultAsync();

            return opening + (totals?.QtyIn ?? 0m) - (totals?.QtyOut ?? 0m);
        }

        public async Task<Dictionary<int, decimal>> GetCurrentStockMapAsync(IEnumerable<int>? productIds = null)
        {
            var productsQuery = _context.Products.AsQueryable();
            var txQuery = _context.StockTransactions.AsQueryable();

            if (productIds != null)
            {
                var idList = productIds.Distinct().ToList();
                productsQuery = productsQuery.Where(p => idList.Contains(p.ProductId));
                txQuery = txQuery.Where(t => idList.Contains(t.ProductId));
            }

            var openings = await productsQuery
                .Select(p => new { p.ProductId, p.OpeningStock })
                .ToListAsync();

            var movements = await txQuery
                .GroupBy(t => t.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Net = g.Sum(x => x.QuantityIn - x.QuantityOut)
                })
                .ToDictionaryAsync(x => x.ProductId, x => x.Net);

            var map = new Dictionary<int, decimal>();
            foreach (var p in openings)
            {
                map[p.ProductId] = p.OpeningStock + (movements.TryGetValue(p.ProductId, out var net) ? net : 0m);
            }

            return map;
        }

        public async Task<List<StockSummaryRow>> GetStockSummariesAsync(int? productId = null, int? categoryId = null, string? status = null)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (productId.HasValue && productId.Value > 0)
                query = query.Where(p => p.ProductId == productId.Value);

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            var products = await query
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            var pIds = products.Select(p => p.ProductId).ToList();

            var txGroups = await _context.StockTransactions
                .Where(t => pIds.Contains(t.ProductId))
                .GroupBy(t => t.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalIn = g.Sum(x => x.QuantityIn),
                    TotalOut = g.Sum(x => x.QuantityOut),
                    TotalPurchased = g.Where(x => x.TransactionType == StockTransactionType.Purchase).Sum(x => x.QuantityIn - x.QuantityOut),
                    TotalSold = g.Where(x => x.TransactionType == StockTransactionType.Sale).Sum(x => x.QuantityOut - x.QuantityIn)
                })
                .ToDictionaryAsync(x => x.ProductId);

            var rows = new List<StockSummaryRow>();
            foreach (var p in products)
            {
                txGroups.TryGetValue(p.ProductId, out var agg);
                var totalIn = agg?.TotalIn ?? 0m;
                var totalOut = agg?.TotalOut ?? 0m;
                var current = p.OpeningStock + totalIn - totalOut;

                string stockStatus;
                if (current <= 0m)
                    stockStatus = "Out of Stock";
                else if (current <= p.MinimumStock)
                    stockStatus = "Low Stock";
                else
                    stockStatus = "In Stock";

                rows.Add(new StockSummaryRow
                {
                    ProductId = p.ProductId,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CategoryName = p.Category?.CategoryName ?? "—",
                    Unit = p.Unit,
                    OpeningStock = p.OpeningStock,
                    TotalPurchased = agg?.TotalPurchased ?? 0m,
                    TotalSold = agg?.TotalSold ?? 0m,
                    CurrentStock = current,
                    MinimumStock = p.MinimumStock,
                    StockStatus = stockStatus
                });
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                rows = rows
                    .Where(r => r.StockStatus.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return rows;
        }

        public async Task<string> GeneratePurchaseNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var prefix = $"PUR-{year}-";
            var last = await _context.Purchases
                .Where(p => p.PurchaseNumber.StartsWith(prefix))
                .OrderByDescending(p => p.PurchaseId)
                .Select(p => p.PurchaseNumber)
                .FirstOrDefaultAsync();

            var nextSeq = 1;
            if (!string.IsNullOrEmpty(last) && int.TryParse(last.Substring(prefix.Length), out var seq))
            {
                nextSeq = seq + 1;
            }

            return $"{prefix}{nextSeq:D4}";
        }

        public async Task<string> GenerateInvoiceNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var prefix = $"INV-{year}-";
            var last = await _context.Sales
                .Where(s => s.InvoiceNumber.StartsWith(prefix))
                .OrderByDescending(s => s.SaleId)
                .Select(s => s.InvoiceNumber)
                .FirstOrDefaultAsync();

            var nextSeq = 1;
            if (!string.IsNullOrEmpty(last) && int.TryParse(last.Substring(prefix.Length), out var seq))
            {
                nextSeq = seq + 1;
            }

            return $"{prefix}{nextSeq:D4}";
        }

        public async Task<ServiceResult> PostPurchaseAsync(int purchaseId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var purchase = await _context.Purchases
                    .Include(p => p.PurchaseDetails)
                    .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId);

                if (purchase == null)
                    return new ServiceResult(false, "Purchase not found.");

                if (purchase.Status == TransactionStatus.Posted)
                    return new ServiceResult(false, "This purchase is already posted.");

                if (purchase.Status == TransactionStatus.Cancelled)
                    return new ServiceResult(false, "Cancelled purchases cannot be posted.");

                if (!purchase.PurchaseDetails.Any())
                    return new ServiceResult(false, "Add at least one product before posting this purchase.");

                // Prevent duplicate ledger entries
                var alreadyPosted = await _context.StockTransactions.AnyAsync(t =>
                    t.TransactionType == StockTransactionType.Purchase &&
                    t.ReferenceId == purchase.PurchaseId &&
                    t.QuantityIn > 0);

                if (alreadyPosted)
                    return new ServiceResult(false, "Stock has already been posted for this purchase.");

                var runningBalance = await GetCurrentStockMapAsync(purchase.PurchaseDetails.Select(d => d.ProductId));

                foreach (var detail in purchase.PurchaseDetails)
                {
                    if (detail.Quantity <= 0)
                        return new ServiceResult(false, "All item quantities must be greater than zero.");

                    var current = runningBalance.TryGetValue(detail.ProductId, out var bal) ? bal : 0m;
                    var newBalance = current + detail.Quantity;
                    runningBalance[detail.ProductId] = newBalance;

                    _context.StockTransactions.Add(new StockTransaction
                    {
                        TransactionDate = purchase.PurchaseDate,
                        ProductId = detail.ProductId,
                        TransactionType = StockTransactionType.Purchase,
                        ReferenceId = purchase.PurchaseId,
                        ReferenceNumber = purchase.PurchaseNumber,
                        QuantityIn = detail.Quantity,
                        QuantityOut = 0,
                        BalanceAfterTransaction = newBalance,
                        Remarks = $"Purchase posted ({purchase.PurchaseNumber})",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                purchase.Status = TransactionStatus.Posted;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new ServiceResult(true, $"Purchase {purchase.PurchaseNumber} posted and stock updated successfully.");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "Error posting purchase {PurchaseId}", purchaseId);
                return new ServiceResult(false, "Unable to post purchase. Please try again.");
            }
        }

        public async Task<ServiceResult> CancelPurchaseAsync(int purchaseId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var purchase = await _context.Purchases
                    .Include(p => p.PurchaseDetails)
                        .ThenInclude(d => d.Product)
                    .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId);

                if (purchase == null)
                    return new ServiceResult(false, "Purchase not found.");

                if (purchase.Status == TransactionStatus.Cancelled)
                    return new ServiceResult(false, "This purchase is already cancelled.");

                if (purchase.Status == TransactionStatus.Draft)
                {
                    purchase.Status = TransactionStatus.Cancelled;
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    return new ServiceResult(true, $"Draft purchase {purchase.PurchaseNumber} cancelled.");
                }

                // Posted purchase: reverse stock movement with compensating QuantityOut entries
                var runningBalance = await GetCurrentStockMapAsync(purchase.PurchaseDetails.Select(d => d.ProductId));

                // Ensure reversing won't drive stock negative
                foreach (var grp in purchase.PurchaseDetails.GroupBy(d => d.ProductId))
                {
                    var totalToReverse = grp.Sum(d => d.Quantity);
                    var current = runningBalance.TryGetValue(grp.Key, out var bal) ? bal : 0m;
                    if (current < totalToReverse)
                    {
                        var productName = grp.First().Product?.ProductName ?? $"Product #{grp.Key}";
                        return new ServiceResult(false, $"Cannot cancel purchase: insufficient stock for {productName} (available: {current:0.###}, required to reverse: {totalToReverse:0.###}).");
                    }
                }

                foreach (var detail in purchase.PurchaseDetails)
                {
                    var current = runningBalance[detail.ProductId];
                    var newBalance = current - detail.Quantity;
                    runningBalance[detail.ProductId] = newBalance;

                    _context.StockTransactions.Add(new StockTransaction
                    {
                        TransactionDate = DateTime.Today,
                        ProductId = detail.ProductId,
                        TransactionType = StockTransactionType.Purchase,
                        ReferenceId = purchase.PurchaseId,
                        ReferenceNumber = purchase.PurchaseNumber,
                        QuantityIn = 0,
                        QuantityOut = detail.Quantity,
                        BalanceAfterTransaction = newBalance,
                        Remarks = $"Reversal: Purchase cancelled ({purchase.PurchaseNumber})",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                purchase.Status = TransactionStatus.Cancelled;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new ServiceResult(true, $"Purchase {purchase.PurchaseNumber} cancelled and stock reversed.");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "Error cancelling purchase {PurchaseId}", purchaseId);
                return new ServiceResult(false, "Unable to cancel purchase. Please try again.");
            }
        }

        public async Task<ServiceResult> PostSaleAsync(int saleId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var sale = await _context.Sales
                    .Include(s => s.SaleDetails)
                        .ThenInclude(d => d.Product)
                    .FirstOrDefaultAsync(s => s.SaleId == saleId);

                if (sale == null)
                    return new ServiceResult(false, "Sale invoice not found.");

                if (sale.Status == TransactionStatus.Posted)
                    return new ServiceResult(false, "This sale invoice is already posted.");

                if (sale.Status == TransactionStatus.Cancelled)
                    return new ServiceResult(false, "Cancelled sale invoices cannot be posted.");

                if (!sale.SaleDetails.Any())
                    return new ServiceResult(false, "Add at least one product before posting this sale.");

                var alreadyPosted = await _context.StockTransactions.AnyAsync(t =>
                    t.TransactionType == StockTransactionType.Sale &&
                    t.ReferenceId == sale.SaleId &&
                    t.QuantityOut > 0);

                if (alreadyPosted)
                    return new ServiceResult(false, "Stock has already been deducted for this sale.");

                var runningBalance = await GetCurrentStockMapAsync(sale.SaleDetails.Select(d => d.ProductId));

                // Validate aggregated quantity per product against available stock
                foreach (var grp in sale.SaleDetails.GroupBy(d => d.ProductId))
                {
                    var totalQty = grp.Sum(d => d.Quantity);
                    if (totalQty <= 0)
                        return new ServiceResult(false, "All item quantities must be greater than zero.");

                    var available = runningBalance.TryGetValue(grp.Key, out var bal) ? bal : 0m;
                    if (totalQty > available)
                    {
                        var productName = grp.First().Product?.ProductName ?? $"Product #{grp.Key}";
                        return new ServiceResult(false, $"Insufficient stock for {productName}. Available: {available:0.###}, Requested: {totalQty:0.###}.");
                    }
                }

                foreach (var detail in sale.SaleDetails)
                {
                    var current = runningBalance[detail.ProductId];
                    var newBalance = current - detail.Quantity;
                    runningBalance[detail.ProductId] = newBalance;

                    _context.StockTransactions.Add(new StockTransaction
                    {
                        TransactionDate = sale.SaleDate,
                        ProductId = detail.ProductId,
                        TransactionType = StockTransactionType.Sale,
                        ReferenceId = sale.SaleId,
                        ReferenceNumber = sale.InvoiceNumber,
                        QuantityIn = 0,
                        QuantityOut = detail.Quantity,
                        BalanceAfterTransaction = newBalance,
                        Remarks = $"Sale posted ({sale.InvoiceNumber})",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                sale.Status = TransactionStatus.Posted;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new ServiceResult(true, $"Invoice {sale.InvoiceNumber} posted and stock updated successfully.");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "Error posting sale {SaleId}", saleId);
                return new ServiceResult(false, "Unable to post sale invoice. Please try again.");
            }
        }

        public async Task<ServiceResult> CancelSaleAsync(int saleId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var sale = await _context.Sales
                    .Include(s => s.SaleDetails)
                    .FirstOrDefaultAsync(s => s.SaleId == saleId);

                if (sale == null)
                    return new ServiceResult(false, "Sale invoice not found.");

                if (sale.Status == TransactionStatus.Cancelled)
                    return new ServiceResult(false, "This sale invoice is already cancelled.");

                if (sale.Status == TransactionStatus.Draft)
                {
                    sale.Status = TransactionStatus.Cancelled;
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    return new ServiceResult(true, $"Draft invoice {sale.InvoiceNumber} cancelled.");
                }

                var runningBalance = await GetCurrentStockMapAsync(sale.SaleDetails.Select(d => d.ProductId));

                foreach (var detail in sale.SaleDetails)
                {
                    var current = runningBalance.TryGetValue(detail.ProductId, out var bal) ? bal : 0m;
                    var newBalance = current + detail.Quantity;
                    runningBalance[detail.ProductId] = newBalance;

                    _context.StockTransactions.Add(new StockTransaction
                    {
                        TransactionDate = DateTime.Today,
                        ProductId = detail.ProductId,
                        TransactionType = StockTransactionType.Sale,
                        ReferenceId = sale.SaleId,
                        ReferenceNumber = sale.InvoiceNumber,
                        QuantityIn = detail.Quantity,
                        QuantityOut = 0,
                        BalanceAfterTransaction = newBalance,
                        Remarks = $"Reversal: Sale cancelled ({sale.InvoiceNumber})",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                sale.Status = TransactionStatus.Cancelled;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new ServiceResult(true, $"Invoice {sale.InvoiceNumber} cancelled and stock restored.");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "Error cancelling sale {SaleId}", saleId);
                return new ServiceResult(false, "Unable to cancel sale invoice. Please try again.");
            }
        }

        public async Task<ServiceResult> AdjustStockAsync(int productId, DateTime adjustmentDate, bool isIncrease, decimal quantity, string remarks)
        {
            if (quantity <= 0)
                return new ServiceResult(false, "Adjustment quantity must be greater than zero.");

            await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
                if (product == null)
                    return new ServiceResult(false, "Selected product was not found.");

                var current = await GetCurrentStockAsync(productId);

                if (!isIncrease && quantity > current)
                    return new ServiceResult(false, $"Cannot decrease by {quantity:0.###}. Current stock for {product.ProductName} is {current:0.###}.");

                var newBalance = isIncrease ? current + quantity : current - quantity;
                var refNo = $"ADJ-{DateTime.UtcNow:yyyyMMddHHmmss}";

                _context.StockTransactions.Add(new StockTransaction
                {
                    TransactionDate = adjustmentDate.Date,
                    ProductId = productId,
                    TransactionType = StockTransactionType.Adjustment,
                    ReferenceId = null,
                    ReferenceNumber = refNo,
                    QuantityIn = isIncrease ? quantity : 0m,
                    QuantityOut = isIncrease ? 0m : quantity,
                    BalanceAfterTransaction = newBalance,
                    Remarks = string.IsNullOrWhiteSpace(remarks)
                        ? (isIncrease ? "Manual stock increase" : "Manual stock decrease")
                        : remarks.Trim(),
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new ServiceResult(true, $"Stock adjusted successfully for {product.ProductName}. New balance: {newBalance:0.###} {product.Unit}.");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "Error adjusting stock for product {ProductId}", productId);
                return new ServiceResult(false, "Unable to adjust stock. Please try again.");
            }
        }
    }
}
