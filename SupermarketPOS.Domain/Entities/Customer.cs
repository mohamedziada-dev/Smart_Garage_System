namespace SupermarketPOS.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public bool IsCompany { get; set; }
    public string? RelatedCompanyId { get; set; }
    public decimal CreditLimit { get; set; } = 0;
    public decimal OutstandingBalance { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = [];
    public virtual ICollection<CustomerPayment> Payments { get; set; } = [];
    public virtual ICollection<CustomerLedger> LedgerEntries { get; set; } = [];
}

public class CustomerPayment
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; } = null!;

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}

public class CustomerLedger
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; } = null!;

    public decimal DebitAmount { get; set; } = 0;
    public decimal CreditAmount { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public int? InvoiceId { get; set; }
    public virtual Invoice? Invoice { get; set; }
    public string? ReferenceNumber { get; set; }
}
