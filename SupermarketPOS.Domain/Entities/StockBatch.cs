namespace SupermarketPOS.Domain.Entities;

public class StockBatch
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public string BatchNumber { get; set; } = string.Empty;
    public DateTime ManufacturingDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int Quantity { get; set; }
    public decimal CostPricePerUnit { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? PurchaseInvoiceLineId { get; set; }
    public virtual PurchaseInvoiceLine? PurchaseInvoiceLine { get; set; }

    public bool IsExpired => ExpiryDate <= DateTime.Now;
    public bool IsExpiringSoon => ExpiryDate <= DateTime.Now.AddDays(30) && !IsExpired;
}
