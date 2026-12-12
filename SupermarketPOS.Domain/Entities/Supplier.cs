namespace SupermarketPOS.Domain.Entities;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public decimal Balance { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public virtual ICollection<Product> Products { get; set; } = [];
    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = [];
    public virtual ICollection<SupplierPayment> Payments { get; set; } = [];
    public virtual ICollection<SupplierLedger> LedgerEntries { get; set; } = [];
}

public class SupplierPayment
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public virtual Supplier Supplier { get; set; } = null!;

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}

public class SupplierLedger
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public virtual Supplier Supplier { get; set; } = null!;

    public decimal DebitAmount { get; set; } = 0;
    public decimal CreditAmount { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public int? PurchaseInvoiceId { get; set; }
    public virtual PurchaseInvoice? PurchaseInvoice { get; set; }
    public string? ReferenceNumber { get; set; }
}
