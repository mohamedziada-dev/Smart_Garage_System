using Microsoft.EntityFrameworkCore;
using SupermarketPOS.DataAccess.Context;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.DataAccess.Repositories;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetWithDetailsAsync(int id);
    Task<Customer?> GetByPhoneAsync(string phoneNumber);
    Task<IEnumerable<Customer>> GetActiveCustomersAsync();
    Task<IEnumerable<Customer>> GetCreditCustomersAsync();
    Task<IEnumerable<Customer>> GetByNameAsync(string name);
}

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(PosDbContext context) : base(context) { }

    public async Task<Customer?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Invoices)
            .Include(c => c.Payments)
            .Include(c => c.LedgerEntries)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Customer?> GetByPhoneAsync(string phoneNumber)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
    }

    public async Task<IEnumerable<Customer>> GetActiveCustomersAsync()
    {
        return await _dbSet
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Customer>> GetCreditCustomersAsync()
    {
        return await _dbSet
            .Where(c => c.IsActive && c.CreditLimit > 0)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Customer>> GetByNameAsync(string name)
    {
        return await _dbSet
            .Where(c => c.Name.Contains(name) && c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
