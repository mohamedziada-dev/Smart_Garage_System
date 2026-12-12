using Microsoft.EntityFrameworkCore;
using SupermarketPOS.DataAccess.Context;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.DataAccess.Repositories;

public interface IStockBatchRepository : IRepository<StockBatch>
{
    Task<IEnumerable<StockBatch>> GetExpiringBatchesAsync(int days = 30);
    Task<IEnumerable<StockBatch>> GetExpiredBatchesAsync();
    Task<IEnumerable<StockBatch>> GetByProductAsync(int productId);
    Task<IEnumerable<StockBatch>> GetByBatchNumberAsync(string batchNumber);
}

public class StockBatchRepository : Repository<StockBatch>, IStockBatchRepository
{
    public StockBatchRepository(PosDbContext context) : base(context) { }

    public async Task<IEnumerable<StockBatch>> GetExpiringBatchesAsync(int days = 30)
    {
        var alertDate = DateTime.Now.AddDays(days);
        return await _dbSet
            .Include(b => b.Product)
            .Where(b => b.ExpiryDate <= alertDate && b.ExpiryDate > DateTime.Now && b.Quantity > 0)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<StockBatch>> GetExpiredBatchesAsync()
    {
        return await _dbSet
            .Include(b => b.Product)
            .Where(b => b.ExpiryDate <= DateTime.Now && b.Quantity > 0)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<StockBatch>> GetByProductAsync(int productId)
    {
        return await _dbSet
            .Where(b => b.ProductId == productId && b.Quantity > 0)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<StockBatch>> GetByBatchNumberAsync(string batchNumber)
    {
        return await _dbSet
            .Include(b => b.Product)
            .Where(b => b.BatchNumber == batchNumber)
            .ToListAsync();
    }
}
