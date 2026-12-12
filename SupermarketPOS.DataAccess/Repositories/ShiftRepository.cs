using Microsoft.EntityFrameworkCore;
using SupermarketPOS.DataAccess.Context;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.DataAccess.Repositories;

public interface IShiftRepository : IRepository<Shift>
{
    Task<Shift?> GetCurrentOpenShiftAsync(int userId);
    Task<Shift?> GetByShiftNumberAsync(string shiftNumber);
    Task<IEnumerable<Shift>> GetByUserAsync(int userId);
    Task<Shift?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Shift>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}

public class ShiftRepository : Repository<Shift>, IShiftRepository
{
    public ShiftRepository(PosDbContext context) : base(context) { }

    public async Task<Shift?> GetCurrentOpenShiftAsync(int userId)
    {
        return await _dbSet
            .Where(s => s.UserId == userId && s.Status == Domain.Entities.ShiftStatus.Open)
            .Include(s => s.Invoices)
            .FirstOrDefaultAsync();
    }

    public async Task<Shift?> GetByShiftNumberAsync(string shiftNumber)
    {
        return await _dbSet
            .Include(s => s.Invoices)
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.ShiftNumber == shiftNumber);
    }

    public async Task<IEnumerable<Shift>> GetByUserAsync(int userId)
    {
        return await _dbSet
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.OpenedAt)
            .ToListAsync();
    }

    public async Task<Shift?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(s => s.User)
            .Include(s => s.Invoices)
            .ThenInclude(i => i.Lines)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Shift>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(s => s.OpenedAt >= startDate && s.OpenedAt <= endDate)
            .Include(s => s.User)
            .OrderByDescending(s => s.OpenedAt)
            .ToListAsync();
    }
}
