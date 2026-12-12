namespace SupermarketPOS.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string NameArabic { get; set; } = string.Empty;
    public string NameEnglish { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinimumStockLevel { get; set; }
    public int MaxStock { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastModified { get; set; } = DateTime.UtcNow;

    public int? PrimaryUnitId { get; set; }
    public virtual ProductUnit? PrimaryUnit { get; set; }

    public int SupplierId { get; set; }
    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<ProductUnit> Units { get; set; } = [];
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = [];
    public virtual ICollection<StockBatch> Batches { get; set; } = [];
    public virtual ICollection<PurchaseInvoiceLine> PurchaseInvoiceLines { get; set; } = [];
}

public class ProductUnit
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public ItemUnitType UnitType { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public decimal ConversionFactor { get; set; }
    public decimal Price { get; set; }
    public bool IsDefault { get; set; }
    public int Sequence { get; set; }
}

public enum ItemUnitType
{
    Piece = 1,
    Pack = 2,
    Carton = 3,
    Box = 4,
    Kilogram = 5,
    Liter = 6,
    Meter = 7,
    Dozen = 8
}
