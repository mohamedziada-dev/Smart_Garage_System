using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.BusinessLogic.Services;

public interface IPaymentService
{
    Task<bool> ProcessPaymentAsync(Invoice invoice, InvoicePayment payment);
    Task<bool> ProcessSplitPaymentAsync(Invoice invoice, decimal cashAmount, decimal cardAmount);
    Task<bool> ProcessCustomerCreditPaymentAsync(Invoice invoice, Customer customer);
    Task<List<InvoicePayment>> GetInvoicePaymentsAsync(int invoiceId);
    Task<decimal> GetCustomerBalanceAsync(int customerId);
    Task<bool> RecordCustomerPaymentAsync(int customerId, decimal amount, PaymentMethod method, string? reference = null);
}

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<bool> ProcessPaymentAsync(Invoice invoice, InvoicePayment payment)
    {
        if (invoice == null)
            throw new ArgumentNullException(nameof(invoice));
        if (payment == null)
            throw new ArgumentNullException(nameof(payment));

        if (payment.Amount <= 0)
            throw new InvalidOperationException("Payment amount must be greater than zero");

        if (payment.Amount > invoice.TotalAmount - invoice.AmountPaid)
            throw new InvalidOperationException("Payment amount exceeds outstanding balance");

        // Record the payment
        payment.InvoiceId = invoice.Id;
        payment.PaymentDate = DateTime.UtcNow;

        await _unitOfWork.InvoicePayments.AddAsync(payment);

        // Update invoice amount paid
        invoice.AmountPaid += payment.Amount;
        invoice.ChangeAmount = invoice.AmountPaid - invoice.TotalAmount;

        // Update status if fully paid
        if (Math.Abs(invoice.AmountPaid - invoice.TotalAmount) < 0.01m)
        {
            invoice.Status = InvoiceStatus.Completed;
        }

        _unitOfWork.Invoices.Update(invoice);

        // If credit payment, update customer balance
        if (payment.Method == PaymentMethod.CustomerCredit && invoice.CustomerId.HasValue)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(invoice.CustomerId.Value);
            if (customer != null)
            {
                customer.OutstandingBalance += payment.Amount;
                _unitOfWork.Customers.Update(customer);
            }
        }

        return await _unitOfWork.InvoicePayments.SaveChangesAsync();
    }

    public async Task<bool> ProcessSplitPaymentAsync(Invoice invoice, decimal cashAmount, decimal cardAmount)
    {
        if (Math.Abs(cashAmount + cardAmount - invoice.TotalAmount) > 0.01m)
            throw new InvalidOperationException("Split payment amounts must equal invoice total");

        await BeginTransactionAsync();
        try
        {
            var cashPayment = new InvoicePayment
            {
                InvoiceId = invoice.Id,
                Method = PaymentMethod.Cash,
                Amount = cashAmount,
                PaymentDate = DateTime.UtcNow
            };

            var cardPayment = new InvoicePayment
            {
                InvoiceId = invoice.Id,
                Method = PaymentMethod.BankCard,
                Amount = cardAmount,
                PaymentDate = DateTime.UtcNow
            };

            await _unitOfWork.InvoicePayments.AddAsync(cashPayment);
            await _unitOfWork.InvoicePayments.AddAsync(cardPayment);

            invoice.AmountPaid = cashAmount + cardAmount;
            invoice.Status = InvoiceStatus.Completed;

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CommitTransactionAsync();

            return true;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<bool> ProcessCustomerCreditPaymentAsync(Invoice invoice, Customer customer)
    {
        if (invoice == null || customer == null)
            throw new ArgumentNullException();

        if (customer.OutstandingBalance + invoice.TotalAmount > customer.CreditLimit)
            throw new InvalidOperationException("Credit limit exceeded");

        var payment = new InvoicePayment
        {
            InvoiceId = invoice.Id,
            Method = PaymentMethod.CustomerCredit,
            Amount = invoice.TotalAmount,
            PaymentDate = DateTime.UtcNow
        };

        await _unitOfWork.InvoicePayments.AddAsync(payment);
        invoice.AmountPaid = invoice.TotalAmount;
        invoice.Status = InvoiceStatus.Completed;

        customer.OutstandingBalance += invoice.TotalAmount;
        _unitOfWork.Invoices.Update(invoice);
        _unitOfWork.Customers.Update(customer);

        return await _unitOfWork.InvoicePayments.SaveChangesAsync();
    }

    public async Task<List<InvoicePayment>> GetInvoicePaymentsAsync(int invoiceId)
    {
        var payments = await _unitOfWork.InvoicePayments.FindAsync(p => p.InvoiceId == invoiceId);
        return payments.ToList();
    }

    public async Task<decimal> GetCustomerBalanceAsync(int customerId)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
        return customer?.OutstandingBalance ?? 0;
    }

    public async Task<bool> RecordCustomerPaymentAsync(int customerId, decimal amount, PaymentMethod method, string? reference = null)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
        if (customer == null)
            throw new InvalidOperationException("Customer not found");

        var payment = new CustomerPayment
        {
            CustomerId = customerId,
            Amount = amount,
            Method = method,
            ReferenceNumber = reference,
            PaymentDate = DateTime.UtcNow
        };

        customer.OutstandingBalance -= amount;

        await _unitOfWork.CustomerPayments.AddAsync(payment);
        _unitOfWork.Customers.Update(customer);

        return await _unitOfWork.CustomerPayments.SaveChangesAsync();
    }

    private async Task BeginTransactionAsync() => await _unitOfWork.BeginTransactionAsync();
}
