using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.DataAccess.Context;

public class PosDbContext : DbContext
{
    public PosDbContext(DbContextOptions<PosDbContext> options) : base(options)
    {
    }

    // Users & Roles
    public DbSet<User> Users { get; set; }

    // Products & Inventory
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductUnit> ProductUnits { get; set; }
    public DbSet<StockBatch> StockBatches { get; set; }

    // Customers
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerPayment> CustomerPayments { get; set; }
    public DbSet<CustomerLedger> CustomerLedgers { get; set; }

    // Suppliers
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<SupplierPayment> SupplierPayments { get; set; }
    public DbSet<SupplierLedger> SupplierLedgers { get; set; }

    // Invoices (Sales)
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceLine> InvoiceLines { get; set; }
    public DbSet<InvoicePayment> InvoicePayments { get; set; }

    // Purchase Invoices
    public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
    public DbSet<PurchaseInvoiceLine> PurchaseInvoiceLines { get; set; }

    // Shifts & Operations
    public DbSet<Shift> Shifts { get; set; }
    public DbSet<Expense> Expenses { get; set; }

    // Configuration
    public DbSet<StoreConfiguration> StoreConfigurations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure decimal precision for currency columns
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                if (property.ClrType == typeof(decimal))
                {
                    property.SetPrecision(18);
                    property.SetScale(2);
                }
            }
        }

        ConfigureEntities(modelBuilder);
        SeedData(modelBuilder);
    }

    private void ConfigureEntities(ModelBuilder modelBuilder)
    {
        // User & Shift relationship
        modelBuilder.Entity<User>()
            .HasMany(u => u.Shifts)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasMany(u => u.InvoicesCreated)
            .WithOne(i => i.User)
            .HasForeignKey(i => i.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // Product & Units
        modelBuilder.Entity<Product>()
            .HasMany(p => p.Units)
            .WithOne(u => u.Product)
            .HasForeignKey(u => u.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasMany(p => p.Batches)
            .WithOne(b => b.Product)
            .HasForeignKey(b => b.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Barcode)
            .IsUnique();

        // Product Unit
        modelBuilder.Entity<ProductUnit>()
            .HasIndex(pu => new { pu.ProductId, pu.UnitType })
            .IsUnique();

        // Stock Batch relationships
        modelBuilder.Entity<StockBatch>()
            .HasOne(sb => sb.PurchaseInvoiceLine)
            .WithMany(pil => pil.Batches)
            .HasForeignKey(sb => sb.PurchaseInvoiceLineId)
            .OnDelete(DeleteBehavior.NoAction);

        // Customer
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Invoices)
            .WithOne(i => i.Customer)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Payments)
            .WithOne(cp => cp.Customer)
            .HasForeignKey(cp => cp.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.PhoneNumber);

        // Supplier
        modelBuilder.Entity<Supplier>()
            .HasMany(s => s.Products)
            .WithOne(p => p.Supplier)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supplier>()
            .HasMany(s => s.PurchaseInvoices)
            .WithOne(pi => pi.Supplier)
            .HasForeignKey(pi => pi.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        // Invoice
        modelBuilder.Entity<Invoice>()
            .HasMany(i => i.Lines)
            .WithOne(il => il.Invoice)
            .HasForeignKey(il => il.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Invoice>()
            .HasMany(i => i.Payments)
            .WithOne(ip => ip.Invoice)
            .HasForeignKey(ip => ip.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Invoice>()
            .HasIndex(i => i.InvoiceNumber)
            .IsUnique();

        // Invoice Line - use SetNull to avoid cascade paths through ProductUnit
        modelBuilder.Entity<InvoiceLine>()
            .HasOne(il => il.Unit)
            .WithMany()
            .HasForeignKey(il => il.ProductUnitId)
            .OnDelete(DeleteBehavior.SetNull);

        // Add explicit relationship from InvoiceLine to Product for potential future use
        modelBuilder.Entity<InvoiceLine>()
            .HasOne(il => il.Product)
            .WithMany()
            .HasForeignKey(il => il.ProductId)
            .OnDelete(DeleteBehavior.NoAction);

        // Purchase Invoice
        modelBuilder.Entity<PurchaseInvoice>()
            .HasMany(pi => pi.Lines)
            .WithOne(pil => pil.PurchaseInvoice)
            .HasForeignKey(pil => pil.PurchaseInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PurchaseInvoice>()
            .HasIndex(pi => pi.PurchaseInvoiceNumber)
            .IsUnique();

        // Shift
        modelBuilder.Entity<Shift>()
            .HasMany(s => s.Invoices)
            .WithOne(i => i.Shift)
            .HasForeignKey(i => i.ShiftId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Shift>()
            .HasIndex(s => s.ShiftNumber)
            .IsUnique();

        // Ledger configuration
        modelBuilder.Entity<CustomerLedger>()
            .HasOne(cl => cl.Invoice)
            .WithMany(i => i.LedgerEntries)
            .HasForeignKey(cl => cl.InvoiceId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SupplierLedger>()
            .HasOne(sl => sl.PurchaseInvoice)
            .WithMany(pi => pi.LedgerEntries)
            .HasForeignKey(sl => sl.PurchaseInvoiceId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Seed Users
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = "$2a$11$dMfPh38huYRi/5qZkaxL2uh0WO1kCNS7072gdyS7zEsN6HGuYZphG", // "Admin@123"
                FullName = "رئيس النظام",
                Email = "admin@supermarket.eg",
                PhoneNumber = "+201000000000",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = seedDate,
                LastLogin = seedDate,
                CommissionPercentage = 0
            },
            new User
            {
                Id = 2,
                Username = "supervisor",
                PasswordHash = "$2a$11$SALjIkZYpI3qmxKoSRIdKOReSLpA7Gc6NEMFz5SWp.0yDpG2H.29C", // "Supervisor@123"
                FullName = "المشرف",
                Email = "supervisor@supermarket.eg",
                PhoneNumber = "+201000000001",
                Role = UserRole.Supervisor,
                IsActive = true,
                CreatedAt = seedDate,
                LastLogin = seedDate,
                CommissionPercentage = 0
            }
        );

        // Seed Suppliers
        modelBuilder.Entity<Supplier>().HasData(
            new Supplier
            {
                Id = 1,
                Name = "شركة المصرية للمنتجات الغذائية",
                ContactPerson = "أحمد محمد",
                PhoneNumber = "+201001234567",
                Email = "contact@egyptian-food.eg",
                Address = "القاهرة، مصر",
                TaxId = "TAX123456",
                Balance = 0,
                IsActive = true,
                CreatedAt = seedDate
            },
            new Supplier
            {
                Id = 2,
                Name = "شركة النيل للواردات",
                ContactPerson = "فاطمة علي",
                PhoneNumber = "+201009876543",
                Email = "nile@imports.eg",
                Address = "الإسكندرية، مصر",
                TaxId = "TAX654321",
                Balance = 0,
                IsActive = true,
                CreatedAt = seedDate
            },
            new Supplier
            {
                Id = 3,
                Name = "مصنع الشرقية للألبان",
                ContactPerson = "محمود حسن",
                PhoneNumber = "+201002468135",
                Email = "sharkeya@dairy.eg",
                Address = "الشرقية، مصر",
                TaxId = "TAX111222",
                Balance = 0,
                IsActive = true,
                CreatedAt = seedDate
            }
        );

        // Seed Products (Egyptian Arabic names)
        var products = new List<Product>
        {
            new() { Id = 1, Barcode = "6281000100007", NameArabic = "حليب كامل الدسم", NameEnglish = "Full Cream Milk", Category = "ألبان", CostPrice = 7.50m, SellingPrice = 9.00m, StockQuantity = 100, MinimumStockLevel = 20, MaxStock = 200, SupplierId = 3, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 2, Barcode = "6281000200009", NameArabic = "الزبادي", NameEnglish = "Yogurt", Category = "ألبان", CostPrice = 4.50m, SellingPrice = 6.00m, StockQuantity = 80, MinimumStockLevel = 15, MaxStock = 150, SupplierId = 3, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 3, Barcode = "6281000300001", NameArabic = "جبن ابيض", NameEnglish = "White Cheese", Category = "ألبان", CostPrice = 12.00m, SellingPrice = 16.00m, StockQuantity = 50, MinimumStockLevel = 10, MaxStock = 100, SupplierId = 3, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 4, Barcode = "6281000400008", NameArabic = "زيت الذرة", NameEnglish = "Corn Oil", Category = "زيوت", CostPrice = 8.00m, SellingPrice = 11.00m, StockQuantity = 60, MinimumStockLevel = 12, MaxStock = 120, SupplierId = 1, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 5, Barcode = "6281000500005", NameArabic = "ملح الطعام", NameEnglish = "Table Salt", Category = "بهارات", CostPrice = 1.50m, SellingPrice = 2.50m, StockQuantity = 200, MinimumStockLevel = 50, MaxStock = 300, SupplierId = 1, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 6, Barcode = "6281000600002", NameArabic = "السكر", NameEnglish = "Sugar", Category = "حلويات", CostPrice = 5.00m, SellingPrice = 7.00m, StockQuantity = 150, MinimumStockLevel = 30, MaxStock = 250, SupplierId = 1, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 7, Barcode = "6281000700009", NameArabic = "الشاي", NameEnglish = "Tea", Category = "مشروبات", CostPrice = 3.00m, SellingPrice = 5.00m, StockQuantity = 120, MinimumStockLevel = 25, MaxStock = 200, SupplierId = 2, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 8, Barcode = "6281000800006", NameArabic = "القهوة", NameEnglish = "Coffee", Category = "مشروبات", CostPrice = 8.50m, SellingPrice = 12.00m, StockQuantity = 90, MinimumStockLevel = 15, MaxStock = 150, SupplierId = 2, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 9, Barcode = "6281000900003", NameArabic = "الأرز", NameEnglish = "Rice", Category = "حبوب", CostPrice = 6.00m, SellingPrice = 8.50m, StockQuantity = 200, MinimumStockLevel = 40, MaxStock = 400, SupplierId = 1, CreatedAt = seedDate, LastModified = seedDate },
            new() { Id = 10, Barcode = "6281000001000", NameArabic = "دقيق أبيض", NameEnglish = "White Flour", Category = "حبوب", CostPrice = 4.00m, SellingPrice = 6.00m, StockQuantity = 180, MinimumStockLevel = 35, MaxStock = 350, SupplierId = 1, CreatedAt = seedDate, LastModified = seedDate }
        };

        modelBuilder.Entity<Product>().HasData(products);

        // Seed Store Configuration
        modelBuilder.Entity<StoreConfiguration>().HasData(
            new StoreConfiguration
            {
                Id = 1,
                StoreName = "Super Market",
                StoreNameArabic = "السوبر ماركت",
                Address = "القاهرة، مصر",
                PhoneNumber = "+201000000000",
                Email = "info@supermarket.eg",
                TaxId = "TAX000000",
                TaxPercentage = 14,
                ApplyTaxOnAllItems = false,
                ReceiptHeader = "السوبر ماركت - Super Market",
                ReceiptFooter = "شكراً لتعاملك معنا - Thank you for your business",
                EnableElectronicScale = true,
                ScaleBarcodeStartDigits = "20,21,22,23,27",
                ScaleBarcodeIsWeight = true,
                MinPasswordLength = 6,
                EnableBackupOnExit = true,
                BackupPath = @"C:\SupermarketPOS\Backups",
                LastModified = seedDate
            }
        );
    }
}
