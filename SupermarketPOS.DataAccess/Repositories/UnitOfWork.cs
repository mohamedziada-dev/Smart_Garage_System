using SupermarketPOS.DataAccess.Context;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.DataAccess.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Supplier> Suppliers { get; }
    IRepository<Customer> Customers { get; }
    IRepository<Product> Products { get; }
    IRepository<ProductUnit> ProductUnits { get; }
    IRepository<StockBatch> StockBatches { get; }
    IRepository<Invoice> Invoices { get; }
    IRepository<InvoiceLine> InvoiceLines { get; }
    IRepository<InvoicePayment> InvoicePayments { get; }
    IRepository<PurchaseInvoice> PurchaseInvoices { get; }
    IRepository<PurchaseInvoiceLine> PurchaseInvoiceLines { get; }
    IRepository<Shift> Shifts { get; }
    IRepository<Expense> Expenses { get; }
    IRepository<StoreConfiguration> StoreConfiguration { get; }
    IRepository<CustomerLedger> CustomerLedgers { get; }
    IRepository<SupplierLedger> SupplierLedgers { get; }
    IRepository<CustomerPayment> CustomerPayments { get; }
    IRepository<SupplierPayment> SupplierPayments { get; }

    // Specialized Repositories
    IProductRepository ProductRepository { get; }
    IInvoiceRepository InvoiceRepository { get; }
    IStockBatchRepository StockBatchRepository { get; }
    IShiftRepository ShiftRepository { get; }
    IUserRepository UserRepository { get; }
    ISupplierRepository SupplierRepository { get; }
    ICustomerRepository CustomerRepository { get; }

    Task SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

public class UnitOfWork : IUnitOfWork
{
    private readonly PosDbContext _context;
    private IRepository<User>? _users;
    private IRepository<Supplier>? _suppliers;
    private IRepository<Customer>? _customers;
    private IRepository<Product>? _products;
    private IRepository<ProductUnit>? _productUnits;
    private IRepository<StockBatch>? _stockBatches;
    private IRepository<Invoice>? _invoices;
    private IRepository<InvoiceLine>? _invoiceLines;
    private IRepository<InvoicePayment>? _invoicePayments;
    private IRepository<PurchaseInvoice>? _purchaseInvoices;
    private IRepository<PurchaseInvoiceLine>? _purchaseInvoiceLines;
    private IRepository<Shift>? _shifts;
    private IRepository<Expense>? _expenses;
    private IRepository<StoreConfiguration>? _storeConfiguration;
    private IRepository<CustomerLedger>? _customerLedgers;
    private IRepository<SupplierLedger>? _supplierLedgers;
    private IRepository<CustomerPayment>? _customerPayments;
    private IRepository<SupplierPayment>? _supplierPayments;

    private IProductRepository? _productRepository;
    private IInvoiceRepository? _invoiceRepository;
    private IStockBatchRepository? _stockBatchRepository;
    private IShiftRepository? _shiftRepository;
    private IUserRepository? _userRepository;
    private ISupplierRepository? _supplierRepository;
    private ICustomerRepository? _customerRepository;

    public UnitOfWork(PosDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Supplier> Suppliers => _suppliers ??= new Repository<Supplier>(_context);
    public IRepository<Customer> Customers => _customers ??= new Repository<Customer>(_context);
    public IRepository<Product> Products => _products ??= new Repository<Product>(_context);
    public IRepository<ProductUnit> ProductUnits => _productUnits ??= new Repository<ProductUnit>(_context);
    public IRepository<StockBatch> StockBatches => _stockBatches ??= new Repository<StockBatch>(_context);
    public IRepository<Invoice> Invoices => _invoices ??= new Repository<Invoice>(_context);
    public IRepository<InvoiceLine> InvoiceLines => _invoiceLines ??= new Repository<InvoiceLine>(_context);
    public IRepository<InvoicePayment> InvoicePayments => _invoicePayments ??= new Repository<InvoicePayment>(_context);
    public IRepository<PurchaseInvoice> PurchaseInvoices => _purchaseInvoices ??= new Repository<PurchaseInvoice>(_context);
    public IRepository<PurchaseInvoiceLine> PurchaseInvoiceLines => _purchaseInvoiceLines ??= new Repository<PurchaseInvoiceLine>(_context);
    public IRepository<Shift> Shifts => _shifts ??= new Repository<Shift>(_context);
    public IRepository<Expense> Expenses => _expenses ??= new Repository<Expense>(_context);
    public IRepository<StoreConfiguration> StoreConfiguration => _storeConfiguration ??= new Repository<StoreConfiguration>(_context);
    public IRepository<CustomerLedger> CustomerLedgers => _customerLedgers ??= new Repository<CustomerLedger>(_context);
    public IRepository<SupplierLedger> SupplierLedgers => _supplierLedgers ??= new Repository<SupplierLedger>(_context);
    public IRepository<CustomerPayment> CustomerPayments => _customerPayments ??= new Repository<CustomerPayment>(_context);
    public IRepository<SupplierPayment> SupplierPayments => _supplierPayments ??= new Repository<SupplierPayment>(_context);

    public IProductRepository ProductRepository => _productRepository ??= new ProductRepository(_context);
    public IInvoiceRepository InvoiceRepository => _invoiceRepository ??= new InvoiceRepository(_context);
    public IStockBatchRepository StockBatchRepository => _stockBatchRepository ??= new StockBatchRepository(_context);
    public IShiftRepository ShiftRepository => _shiftRepository ??= new ShiftRepository(_context);
    public IUserRepository UserRepository => _userRepository ??= new UserRepository(_context);
    public ISupplierRepository SupplierRepository => _supplierRepository ??= new SupplierRepository(_context);
    public ICustomerRepository CustomerRepository => _customerRepository ??= new CustomerRepository(_context);

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();
        }
        catch
        {
            await _context.Database.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        await _context.Database.RollbackTransactionAsync();
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}
