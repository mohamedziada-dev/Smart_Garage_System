using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.BusinessLogic.Services;

public interface IReportingService
{
    Task<decimal> GetTotalSalesByDateAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetNetProfitAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<(Product Product, int Quantity)>> GetBestSellingProductsAsync(DateTime startDate, DateTime endDate, int topCount = 10);
    Task<IEnumerable<(Product Product, int Quantity)>> GetSlowMovingProductsAsync(DateTime startDate, DateTime endDate, int topCount = 10);
    Task<decimal> GetTotalDiscountsAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalTaxAsync(DateTime startDate, DateTime endDate);
    Task<(decimal Cash, decimal Card, decimal EWallet, decimal Credit)> GetPaymentMethodBreakdownAsync(DateTime startDate, DateTime endDate);
}

public class ReportingService : IReportingService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<decimal> GetTotalSalesByDateAsync(DateTime startDate, DateTime endDate)
    {
        var invoices = await _unitOfWork.InvoiceRepository.GetByDateRangeAsync(startDate, endDate);
        return invoices.Where(i => i.Status == InvoiceStatus.Completed).Sum(i => i.TotalAmount);
    }

    public async Task<decimal> GetNetProfitAsync(DateTime startDate, DateTime endDate)
    {
        var invoices = await _unitOfWork.InvoiceRepository.GetByDateRangeAsync(startDate, endDate);
        var expenses = await _unitOfWork.Expenses.FindAsync(e => e.ExpenseDate >= startDate && e.ExpenseDate <= endDate);

        decimal totalRevenue = invoices.Where(i => i.Status == InvoiceStatus.Completed).Sum(i => i.TotalAmount);
        decimal totalCost = 0;

        foreach (var invoice in invoices.Where(i => i.Status == InvoiceStatus.Completed && i.Lines != null))
        {
            foreach (var line in invoice.Lines!)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(line.ProductId);
                if (product != null)
                {
                    totalCost += line.Quantity * product.CostPrice;
                }
            }
        }

        decimal totalExpenses = expenses.Sum(e => e.Amount);
        return totalRevenue - totalCost - totalExpenses;
    }

    public async Task<IEnumerable<(Product Product, int Quantity)>> GetBestSellingProductsAsync(DateTime startDate, DateTime endDate, int topCount = 10)
    {
        var invoices = await _unitOfWork.InvoiceRepository.GetByDateRangeAsync(startDate, endDate);

        var productSales = new Dictionary<int, (Product Product, int Quantity)>();

        foreach (var invoice in invoices.Where(i => i.Status == InvoiceStatus.Completed && i.Lines != null))
        {
            foreach (var line in invoice.Lines!)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(line.ProductId);
                if (product != null)
                {
                    if (productSales.ContainsKey(product.Id))
                    {
                        var existing = productSales[product.Id];
                        productSales[product.Id] = (existing.Product, existing.Quantity + (int)line.Quantity);
                    }
                    else
                    {
                        productSales[product.Id] = (product, (int)line.Quantity);
                    }
                }
            }
        }

        return productSales.Values.OrderByDescending(x => x.Quantity).Take(topCount);
    }

    public async Task<IEnumerable<(Product Product, int Quantity)>> GetSlowMovingProductsAsync(DateTime startDate, DateTime endDate, int topCount = 10)
    {
        var allProducts = await _unitOfWork.Products.GetAllAsync();
        var invoices = await _unitOfWork.InvoiceRepository.GetByDateRangeAsync(startDate, endDate);

        var productSales = new Dictionary<int, int>();
        foreach (var product in allProducts)
        {
            productSales[product.Id] = 0;
        }

        foreach (var invoice in invoices.Where(i => i.Status == InvoiceStatus.Completed && i.Lines != null))
        {
            foreach (var line in invoice.Lines!)
            {
                if (productSales.ContainsKey(line.ProductId))
                {
                    productSales[line.ProductId] += (int)line.Quantity;
                }
            }
        }

        var slowMoving = new List<(Product, int)>();
        foreach (var kvp in productSales.Where(x => x.Value < 5).OrderBy(x => x.Value).Take(topCount))
        {
            var product = allProducts.FirstOrDefault(p => p.Id == kvp.Key);
            if (product != null)
            {
                slowMoving.Add((product, kvp.Value));
            }
        }

        return slowMoving;
    }

    public async Task<decimal> GetTotalDiscountsAsync(DateTime startDate, DateTime endDate)
    {
        var invoices = await _unitOfWork.InvoiceRepository.GetByDateRangeAsync(startDate, endDate);
        return invoices.Where(i => i.Status == InvoiceStatus.Completed).Sum(i => i.DiscountAmount);
    }

    public async Task<decimal> GetTotalTaxAsync(DateTime startDate, DateTime endDate)
    {
        var invoices = await _unitOfWork.InvoiceRepository.GetByDateRangeAsync(startDate, endDate);
        return invoices.Where(i => i.Status == InvoiceStatus.Completed).Sum(i => i.TaxAmount);
    }

    public async Task<(decimal Cash, decimal Card, decimal EWallet, decimal Credit)> GetPaymentMethodBreakdownAsync(DateTime startDate, DateTime endDate)
    {
        var invoices = await _unitOfWork.InvoiceRepository.GetByDateRangeAsync(startDate, endDate);

        decimal cash = 0, card = 0, ewallet = 0, credit = 0;

        foreach (var invoice in invoices.Where(i => i.Status == InvoiceStatus.Completed && i.Payments != null))
        {
            foreach (var payment in invoice.Payments!)
            {
                switch (payment.Method)
                {
                    case PaymentMethod.Cash:
                        cash += payment.Amount;
                        break;
                    case PaymentMethod.BankCard:
                        card += payment.Amount;
                        break;
                    case PaymentMethod.EWallet:
                    case PaymentMethod.InstaPay:
                        ewallet += payment.Amount;
                        break;
                    case PaymentMethod.CustomerCredit:
                        credit += payment.Amount;
                        break;
                }
            }
        }

        return (cash, card, ewallet, credit);
    }
}
