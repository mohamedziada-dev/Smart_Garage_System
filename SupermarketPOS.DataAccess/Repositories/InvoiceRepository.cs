using Microsoft.EntityFrameworkCore;
using SupermarketPOS.DataAccess.Context;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.DataAccess.Repositories;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber);
    Task<IEnumerable<Invoice>> GetByCustomerAsync(int customerId);
    Task<IEnumerable<Invoice>> GetByShiftAsync(int shiftId);
    Task<IEnumerable<Invoice>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Invoice?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Invoice>> GetOnHoldInvoicesAsync();
}

public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(PosDbContext context) : base(context) { }

    public async Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber)
    {
        return await _dbSet
            .Include(i => i.Lines)
            .ThenInclude(il => il.Product)
            .Include(i => i.Payments)
            .Include(i => i.Customer)
            .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
    }

    public async Task<IEnumerable<Invoice>> GetByCustomerAsync(int customerId)
    {
        return await _dbSet
            .Where(i => i.CustomerId == customerId)
            .Include(i => i.Lines)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Invoice>> GetByShiftAsync(int shiftId)
    {
        return await _dbSet
            .Where(i => i.ShiftId == shiftId)
            .Include(i => i.Lines)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Invoice>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(i => i.InvoiceDate >= startDate && i.InvoiceDate <= endDate)
            .Include(i => i.Lines)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync();
    }

    public async Task<Invoice?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(i => i.Lines)
            .ThenInclude(il => il.Product)
            .Include(i => i.Lines)
            .ThenInclude(il => il.Unit)
            .Include(i => i.Payments)
            .Include(i => i.Customer)
            .Include(i => i.User)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<IEnumerable<Invoice>> GetOnHoldInvoicesAsync()
    {
        return await _dbSet
            .Where(i => i.IsOnHold && i.Status == Domain.Entities.InvoiceStatus.OnHold)
            .Include(i => i.Lines)
            .Include(i => i.Customer)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync();
    }
}
