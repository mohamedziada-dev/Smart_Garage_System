using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;
using SupermarketPOS.Domain.ValueObjects;

namespace SupermarketPOS.BusinessLogic.Services;

public interface IBarcodeParsingService
{
    BarcodeParsingResult ParseElectronicScaleBarcode(string barcode);
    bool IsValidEAN13(string barcode);
    string GenerateBarcode();
}

public class BarcodeParsingService : IBarcodeParsingService
{
    private readonly IUnitOfWork _unitOfWork;

    public BarcodeParsingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public BarcodeParsingResult ParseElectronicScaleBarcode(string barcode)
    {
        if (!IsValidEAN13(barcode))
        {
            return new BarcodeParsingResult
            {
                IsValid = false,
                ErrorMessage = "Invalid EAN-13 barcode format"
            };
        }

        // Check if it's an electronic scale barcode (starts with 20-27)
        var prefix = barcode[..2];
        var isScaleBarcode = "20,21,22,23,27".Split(',').Contains(prefix);

        if (!isScaleBarcode)
        {
            return new BarcodeParsingResult
            {
                IsValid = false,
                ErrorMessage = "Not an electronic scale barcode"
            };
        }

        // Extract PLU code (digits 2-7, 5 digits)
        var pluCode = barcode[2..7];

        // Extract weight/price (digits 7-12, 5 digits) + check digit
        var weightPriceStr = barcode[7..12];

        if (!int.TryParse(weightPriceStr, out var weightOrPrice))
        {
            return new BarcodeParsingResult
            {
                IsValid = false,
                ErrorMessage = "Invalid weight/price value"
            };
        }

        return new BarcodeParsingResult
        {
            IsValid = true,
            ItemPluCode = pluCode,
            WeightOrPrice = weightOrPrice / 100m // Convert to proper decimal (grams/price)
        };
    }

    public bool IsValidEAN13(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode) || barcode.Length != 13)
            return false;

        if (!barcode.All(char.IsDigit))
            return false;

        // Calculate EAN-13 check digit
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = barcode[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        int checkDigit = (10 - (sum % 10)) % 10;
        return checkDigit == (barcode[12] - '0');
    }

    public string GenerateBarcode()
    {
        // Generate a random 12-digit code and calculate check digit
        var random = new Random();
        string code = string.Empty;
        for (int i = 0; i < 12; i++)
        {
            code += random.Next(0, 10).ToString();
        }

        // Calculate checksum
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = code[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        int checkDigit = (10 - (sum % 10)) % 10;
        return code + checkDigit.ToString();
    }
}
