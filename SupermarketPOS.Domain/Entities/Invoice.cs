namespace SupermarketPOS.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public int? CustomerId { get; set; }
    public virtual Customer? Customer { get; set; }

    public int? ShiftId { get; set; }
    public virtual Shift? Shift { get; set; }

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; } = 0;
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; } = 0;
    public decimal ChangeAmount { get; set; } = 0;

    public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
    public bool IsOnHold { get; set; } = false;
    public DateTime? HeldUntilDate { get; set; }
    public string? HoldNotes { get; set; }

    public virtual ICollection<InvoiceLine> Lines { get; set; } = [];
    public virtual ICollection<InvoicePayment> Payments { get; set; } = [];
    public virtual ICollection<CustomerLedger> LedgerEntries { get; set; } = [];
}

public enum InvoiceStatus
{
    Draft = 1,
    Completed = 2,
    Cancelled = 3,
    OnHold = 4,
    Returned = 5
}

public class InvoiceLine
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public virtual Invoice Invoice { get; set; } = null!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public int? ProductUnitId { get; set; }
    public virtual ProductUnit? Unit { get; set; }

    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineDiscount { get; set; } = 0;
    public decimal LineTotal { get; set; }

    public int? StockBatchId { get; set; }
    public virtual StockBatch? Batch { get; set; }

    public int? Sequence { get; set; }
}

public class InvoicePayment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public virtual Invoice Invoice { get; set; } = null!;

    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
}

public enum PaymentMethod
{
    Cash = 1,
    BankCard = 2,
    EWallet = 3,
    InstaPay = 4,
    Check = 5,
    CustomerCredit = 6,
    SplitPayment = 7
}
