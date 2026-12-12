namespace SupermarketPOS.Domain.Entities;

public class Shift
{
    public int Id { get; set; }
    public string ShiftNumber { get; set; } = string.Empty;
    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public ShiftStatus Status { get; set; } = ShiftStatus.Open;

    public decimal OpeningCashBalance { get; set; }
    public decimal ExpectedCashBalance { get; set; } = 0;
    public decimal ActualCashBalance { get; set; } = 0;
    public decimal CashVariance { get; set; } = 0;
    public decimal CardTotal { get; set; } = 0;
    public decimal EWalletTotal { get; set; } = 0;
    public decimal CreditTotal { get; set; } = 0;

    public int TotalTransactions { get; set; } = 0;
    public decimal TotalSales { get; set; } = 0;
    public decimal TotalDiscounts { get; set; } = 0;
    public decimal TotalTax { get; set; } = 0;

    public string? Notes { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = [];
}

public enum ShiftStatus
{
    Open = 1,
    Closed = 2,
    Cancelled = 3
}
