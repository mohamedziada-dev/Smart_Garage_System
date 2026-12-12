namespace SupermarketPOS.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastLogin { get; set; }
    public decimal CommissionPercentage { get; set; } = 0;

    public virtual ICollection<Shift> Shifts { get; set; } = [];
    public virtual ICollection<Invoice> InvoicesCreated { get; set; } = [];
}

public enum UserRole
{
    Admin = 1,
    Supervisor = 2,
    Cashier = 3
}
