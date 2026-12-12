using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;
using SupermarketPOS.Domain.ValueObjects;

namespace SupermarketPOS.BusinessLogic.Services;

public interface IInventoryService
{
    Task<Product?> GetProductByBarcodeAsync(string barcode);
    Task<IEnumerable<Product>> GetLowStockProductsAsync();
    Task<IEnumerable<StockBatch>> GetExpiringProductsAsync(int daysThreshold = 30);
    Task UpdateProductStockAsync(int productId, int quantityChange);
    Task AdjustStockAsync(int productId, int newQuantity, string reason);
    Task<bool> CreateProductAsync(Product product);
    Task<bool> UpdateProductAsync(Product product);
    Task<decimal> CalculateAverageCostAsync(int productId);
}

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<Product?> GetProductByBarcodeAsync(string barcode)
    {
        return await _unitOfWork.ProductRepository.GetByBarcodeAsync(barcode);
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        return await _unitOfWork.ProductRepository.GetLowStockProductsAsync();
    }

    public async Task<IEnumerable<StockBatch>> GetExpiringProductsAsync(int daysThreshold = 30)
    {
        return await _unitOfWork.StockBatchRepository.GetExpiringBatchesAsync(daysThreshold);
    }

    public async Task UpdateProductStockAsync(int productId, int quantityChange)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null)
            throw new InvalidOperationException($"Product with ID {productId} not found");

        product.StockQuantity += quantityChange;
        product.LastModified = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AdjustStockAsync(int productId, int newQuantity, string reason)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null)
            throw new InvalidOperationException($"Product with ID {productId} not found");

        int oldQuantity = product.StockQuantity;
        product.StockQuantity = newQuantity;
        product.LastModified = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> CreateProductAsync(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Barcode))
            throw new InvalidOperationException("Product barcode cannot be empty");

        var existingProduct = await _unitOfWork.ProductRepository.GetByBarcodeAsync(product.Barcode);
        if (existingProduct != null)
            throw new InvalidOperationException("Product with this barcode already exists");

        product.CreatedAt = DateTime.UtcNow;
        product.LastModified = DateTime.UtcNow;

        await _unitOfWork.Products.AddAsync(product);
        return await _unitOfWork.Products.SaveChangesAsync();
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        product.LastModified = DateTime.UtcNow;
        _unitOfWork.Products.Update(product);
        return await _unitOfWork.Products.SaveChangesAsync();
    }

    public async Task<decimal> CalculateAverageCostAsync(int productId)
    {
        var batches = await _unitOfWork.StockBatchRepository.GetByProductAsync(productId);

        if (!batches.Any())
            return 0;

        decimal totalCost = batches.Sum(b => b.Quantity * b.CostPricePerUnit);
        int totalQuantity = batches.Sum(b => b.Quantity);

        return totalQuantity > 0 ? totalCost / totalQuantity : 0;
    }
}
