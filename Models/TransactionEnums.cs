namespace InventoryManagementSystem.Models
{
    public enum TransactionStatus
    {
        Draft = 0,
        Posted = 1,
        Cancelled = 2
    }

    public enum StockTransactionType
    {
        Opening = 0,
        Purchase = 1,
        Sale = 2,
        PurchaseReturn = 3,
        SalesReturn = 4,
        Adjustment = 5
    }
}
