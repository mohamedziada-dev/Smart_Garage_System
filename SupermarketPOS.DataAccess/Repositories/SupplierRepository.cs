using Microsoft.EntityFrameworkCore;
using SupermarketPOS.DataAccess.Context;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.DataAccess.Repositories;

public interface ISupplierRepository : IRepository<Supplier>
{
    Task<Supplier?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Supplier>> GetActiveSuppliesAsync();
    Task<IEnumerable<Supplier>> GetByCategoryAsync(string category);
}

public class SupplierRepository : Repository<Supplier>, ISupplierRepository
{
    public SupplierRepository(PosDbContext context) : base(context) { }

    public async Task<Supplier?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(s => s.Products)
            .Include(s => s.PurchaseInvoices)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Supplier>> GetActiveSuppliesAsync()
    {
        return await _dbSet
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Supplier>> GetByCategoryAsync(string category)
    {
        return await _dbSet
            .Where(s => s.IsActive)
            .Include(s => s.Products)
            .Where(s => s.Products.Any(p => p.Category == category))
            .ToListAsync();
    }
}
