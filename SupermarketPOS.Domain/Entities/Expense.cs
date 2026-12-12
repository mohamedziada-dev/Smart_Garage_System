namespace SupermarketPOS.Domain.Entities;

public class Expense
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public ExpenseCategory Category { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;

    public int? ShiftId { get; set; }
    public virtual Shift? Shift { get; set; }

    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public bool IsApproved { get; set; } = true;
}

public enum ExpenseCategory
{
    Electricity = 1,
    Water = 2,
    Maintenance = 3,
    Supplies = 4,
    Cleaning = 5,
    Transportation = 6,
    Rent = 7,
    Utilities = 8,
    Insurance = 9,
    Salaries = 10,
    Miscellaneous = 11
}
