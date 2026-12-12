using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.BusinessLogic.Services;

public interface IShiftService
{
    Task<Shift> OpenShiftAsync(int userId, decimal openingBalance);
    Task<Shift> CloseShiftAsync(int shiftId, decimal actualCashBalance);
    Task<Shift?> GetCurrentShiftAsync(int userId);
    Task<List<Shift>> GetShiftHistoryAsync(int userId, int days = 30);
    Task<decimal> CalculateExpectedCashAsync(int shiftId);
}

public class ShiftService : IShiftService
{
    private readonly IUnitOfWork _unitOfWork;

    public ShiftService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Shift> OpenShiftAsync(int userId, decimal openingBalance)
    {
        // Check if user already has an open shift
        var existingShift = await _unitOfWork.ShiftRepository.GetCurrentOpenShiftAsync(userId);
        if (existingShift != null)
            throw new InvalidOperationException("User already has an open shift");

        var shift = new Shift
        {
            ShiftNumber = GenerateShiftNumber(),
            UserId = userId,
            OpenedAt = DateTime.UtcNow,
            Status = ShiftStatus.Open,
            OpeningCashBalance = openingBalance,
            ExpectedCashBalance = openingBalance
        };

        await _unitOfWork.Shifts.AddAsync(shift);
        await _unitOfWork.Shifts.SaveChangesAsync();

        return shift;
    }

    public async Task<Shift> CloseShiftAsync(int shiftId, decimal actualCashBalance)
    {
        var shift = await _unitOfWork.ShiftRepository.GetWithDetailsAsync(shiftId);
        if (shift == null)
            throw new InvalidOperationException("Shift not found");

        if (shift.Status != ShiftStatus.Open)
            throw new InvalidOperationException("Only open shifts can be closed");

        shift.ClosedAt = DateTime.UtcNow;
        shift.Status = ShiftStatus.Closed;
        shift.ActualCashBalance = actualCashBalance;

        // Calculate variance
        shift.ExpectedCashBalance = await CalculateExpectedCashAsync(shiftId);
        shift.CashVariance = actualCashBalance - shift.ExpectedCashBalance;

        // Calculate totals
        if (shift.Invoices != null)
        {
            shift.TotalTransactions = shift.Invoices.Count;
            shift.TotalSales = shift.Invoices.Sum(i => i.TotalAmount);
            shift.TotalDiscounts = shift.Invoices.Sum(i => i.DiscountAmount);
            shift.TotalTax = shift.Invoices.Sum(i => i.TaxAmount);

            // Group by payment method
            var allPayments = shift.Invoices.SelectMany(i => i.Payments);
            shift.CardTotal = allPayments
                .Where(p => p.Method == PaymentMethod.BankCard)
                .Sum(p => p.Amount);
            shift.EWalletTotal = allPayments
                .Where(p => p.Method == PaymentMethod.EWallet || p.Method == PaymentMethod.InstaPay)
                .Sum(p => p.Amount);
            shift.CreditTotal = allPayments
                .Where(p => p.Method == PaymentMethod.CustomerCredit)
                .Sum(p => p.Amount);
        }

        _unitOfWork.Shifts.Update(shift);
        await _unitOfWork.Shifts.SaveChangesAsync();

        return shift;
    }

    public async Task<Shift?> GetCurrentShiftAsync(int userId)
    {
        return await _unitOfWork.ShiftRepository.GetCurrentOpenShiftAsync(userId);
    }

    public async Task<List<Shift>> GetShiftHistoryAsync(int userId, int days = 30)
    {
        var startDate = DateTime.UtcNow.AddDays(-days);
        var shifts = await _unitOfWork.ShiftRepository.GetByDateRangeAsync(startDate, DateTime.UtcNow);
        return shifts.Where(s => s.UserId == userId).OrderByDescending(s => s.OpenedAt).ToList();
    }

    public async Task<decimal> CalculateExpectedCashAsync(int shiftId)
    {
        var shift = await _unitOfWork.ShiftRepository.GetWithDetailsAsync(shiftId);
        if (shift == null)
            return 0;

        decimal expectedCash = shift.OpeningCashBalance;

        if (shift.Invoices != null)
        {
            foreach (var invoice in shift.Invoices)
            {
                var cashPayments = invoice.Payments.Where(p => p.Method == PaymentMethod.Cash).Sum(p => p.Amount);
                expectedCash += cashPayments;
            }
        }

        return expectedCash;
    }

    private string GenerateShiftNumber()
    {
        return $"SH-{DateTime.Now:yyyyMMdd-HHmm}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
    }
}
