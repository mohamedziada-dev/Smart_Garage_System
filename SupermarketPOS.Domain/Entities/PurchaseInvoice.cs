namespace SupermarketPOS.Domain.Entities;

public class PurchaseInvoice
{
    public int Id { get; set; }
    public string PurchaseInvoiceNumber { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

    public int SupplierId { get; set; }
    public virtual Supplier Supplier { get; set; } = null!;

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal OtherCharges { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; } = 0;

    public PurchaseInvoiceStatus Status { get; set; } = PurchaseInvoiceStatus.Pending;

    public virtual ICollection<PurchaseInvoiceLine> Lines { get; set; } = [];
    public virtual ICollection<SupplierLedger> LedgerEntries { get; set; } = [];
}

public enum PurchaseInvoiceStatus
{
    Pending = 1,
    Received = 2,
    PartiallyReceived = 3,
    Cancelled = 4
}

public class PurchaseInvoiceLine
{
    public int Id { get; set; }
    public int PurchaseInvoiceId { get; set; }
    public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }

    public int ReceivedQuantity { get; set; } = 0;
    public DateTime? ReceiveDate { get; set; }

    public virtual ICollection<StockBatch> Batches { get; set; } = [];
}
