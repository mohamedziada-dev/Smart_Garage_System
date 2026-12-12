using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.BusinessLogic.Services;

public interface IPosService
{
    Task<Invoice> CreateNewInvoiceAsync(int userId, int? customerId = null, int? shiftId = null);
    Task<bool> AddLineItemAsync(int invoiceId, int productId, decimal quantity, decimal? unitPrice = null);
    Task<bool> RemoveLineItemAsync(int invoiceLineId);
    Task<bool> UpdateLineQuantityAsync(int invoiceLineId, decimal newQuantity);
    Task<Invoice?> GetInvoiceDraftAsync(int invoiceId);
    Task<bool> ApplyDiscountAsync(int invoiceId, decimal discountAmount, string reason = "");
    Task<bool> CompleteInvoiceAsync(int invoiceId);
    Task<bool> HoldInvoiceAsync(int invoiceId, string? notes = null);
    Task<bool> RecallInvoiceAsync(int invoiceId);
    Task<bool> CancelInvoiceAsync(int invoiceId);
    Task<List<Invoice>> GetPendingHeldInvoicesAsync();
}

public class PosService : IPosService
{
    private readonly IUnitOfWork _unitOfWork;

    public PosService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Invoice> CreateNewInvoiceAsync(int userId, int? customerId = null, int? shiftId = null)
    {
        var invoice = new Invoice
        {
            InvoiceNumber = GenerateInvoiceNumber(),
            InvoiceDate = DateTime.UtcNow,
            UserId = userId,
            CustomerId = customerId,
            ShiftId = shiftId,
            Status = InvoiceStatus.Draft,
            SubTotal = 0,
            TotalAmount = 0
        };

        await _unitOfWork.Invoices.AddAsync(invoice);
        await _unitOfWork.Invoices.SaveChangesAsync();

        return invoice;
    }

    public async Task<bool> AddLineItemAsync(int invoiceId, int productId, decimal quantity, decimal? unitPrice = null)
    {
        var invoice = await _unitOfWork.InvoiceRepository.GetWithDetailsAsync(invoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        var product = await _unitOfWork.ProductRepository.GetWithUnitsAndBatchesAsync(productId);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        if (product.StockQuantity < quantity)
            throw new InvalidOperationException("Insufficient stock");

        var price = unitPrice ?? product.SellingPrice;

        var lineItem = new InvoiceLine
        {
            InvoiceId = invoiceId,
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = price,
            LineTotal = quantity * price,
            Sequence = (invoice.Lines?.Count ?? 0) + 1
        };

        await _unitOfWork.InvoiceLines.AddAsync(lineItem);

        // Update invoice subtotal
        invoice.SubTotal += lineItem.LineTotal;
        invoice.TotalAmount = invoice.SubTotal - invoice.DiscountAmount + invoice.TaxAmount;

        _unitOfWork.Invoices.Update(invoice);
        return await _unitOfWork.InvoiceLines.SaveChangesAsync();
    }

    public async Task<bool> RemoveLineItemAsync(int invoiceLineId)
    {
        var lineItem = await _unitOfWork.InvoiceLines.GetByIdAsync(invoiceLineId);
        if (lineItem == null)
            throw new InvalidOperationException("Line item not found");

        var invoice = await _unitOfWork.InvoiceRepository.GetWithDetailsAsync(lineItem.InvoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        // Update invoice totals
        invoice.SubTotal -= lineItem.LineTotal;
        invoice.TotalAmount = invoice.SubTotal - invoice.DiscountAmount + invoice.TaxAmount;

        _unitOfWork.InvoiceLines.Delete(lineItem);
        _unitOfWork.Invoices.Update(invoice);

        return await _unitOfWork.InvoiceLines.SaveChangesAsync();
    }

    public async Task<bool> UpdateLineQuantityAsync(int invoiceLineId, decimal newQuantity)
    {
        var lineItem = await _unitOfWork.InvoiceLines.GetByIdAsync(invoiceLineId);
        if (lineItem == null)
            throw new InvalidOperationException("Line item not found");

        var product = await _unitOfWork.Products.GetByIdAsync(lineItem.ProductId);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        if (product.StockQuantity < newQuantity)
            throw new InvalidOperationException("Insufficient stock for requested quantity");

        var invoice = await _unitOfWork.InvoiceRepository.GetWithDetailsAsync(lineItem.InvoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        // Recalculate line total
        decimal oldTotal = lineItem.LineTotal;
        lineItem.Quantity = newQuantity;
        lineItem.LineTotal = newQuantity * lineItem.UnitPrice;

        // Update invoice subtotal
        invoice.SubTotal = invoice.SubTotal - oldTotal + lineItem.LineTotal;
        invoice.TotalAmount = invoice.SubTotal - invoice.DiscountAmount + invoice.TaxAmount;

        _unitOfWork.InvoiceLines.Update(lineItem);
        _unitOfWork.Invoices.Update(invoice);

        return await _unitOfWork.InvoiceLines.SaveChangesAsync();
    }

    public async Task<Invoice?> GetInvoiceDraftAsync(int invoiceId)
    {
        return await _unitOfWork.InvoiceRepository.GetWithDetailsAsync(invoiceId);
    }

    public async Task<bool> ApplyDiscountAsync(int invoiceId, decimal discountAmount, string reason = "")
    {
        var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        if (discountAmount < 0 || discountAmount > invoice.SubTotal)
            throw new InvalidOperationException("Invalid discount amount");

        invoice.DiscountAmount = discountAmount;
        invoice.TotalAmount = invoice.SubTotal - invoice.DiscountAmount + invoice.TaxAmount;

        _unitOfWork.Invoices.Update(invoice);
        return await _unitOfWork.Invoices.SaveChangesAsync();
    }

    public async Task<bool> CompleteInvoiceAsync(int invoiceId)
    {
        var invoice = await _unitOfWork.InvoiceRepository.GetWithDetailsAsync(invoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        if (invoice.Lines == null || !invoice.Lines.Any())
            throw new InvalidOperationException("Cannot complete invoice without items");

        // Deduct from stock
        foreach (var line in invoice.Lines)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(line.ProductId);
            if (product != null)
            {
                product.StockQuantity -= (int)line.Quantity;
                _unitOfWork.Products.Update(product);
            }
        }

        invoice.Status = InvoiceStatus.Completed;
        _unitOfWork.Invoices.Update(invoice);

        return await _unitOfWork.Invoices.SaveChangesAsync();
    }

    public async Task<bool> HoldInvoiceAsync(int invoiceId, string? notes = null)
    {
        var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        invoice.IsOnHold = true;
        invoice.Status = InvoiceStatus.OnHold;
        invoice.HeldUntilDate = DateTime.UtcNow.AddHours(4);
        invoice.HoldNotes = notes;

        _unitOfWork.Invoices.Update(invoice);
        return await _unitOfWork.Invoices.SaveChangesAsync();
    }

    public async Task<bool> RecallInvoiceAsync(int invoiceId)
    {
        var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        if (!invoice.IsOnHold)
            throw new InvalidOperationException("Invoice is not on hold");

        invoice.IsOnHold = false;
        invoice.Status = InvoiceStatus.Draft;
        invoice.HeldUntilDate = null;
        invoice.HoldNotes = null;

        _unitOfWork.Invoices.Update(invoice);
        return await _unitOfWork.Invoices.SaveChangesAsync();
    }

    public async Task<bool> CancelInvoiceAsync(int invoiceId)
    {
        var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);
        if (invoice == null)
            throw new InvalidOperationException("Invoice not found");

        invoice.Status = InvoiceStatus.Cancelled;
        _unitOfWork.Invoices.Update(invoice);
        return await _unitOfWork.Invoices.SaveChangesAsync();
    }

    public async Task<List<Invoice>> GetPendingHeldInvoicesAsync()
    {
        var invoices = await _unitOfWork.InvoiceRepository.GetOnHoldInvoicesAsync();
        return invoices.ToList();
    }

    private string GenerateInvoiceNumber()
    {
        return $"INV-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
    }
}
