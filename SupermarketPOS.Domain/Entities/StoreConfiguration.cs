namespace SupermarketPOS.Domain.Entities;

public class StoreConfiguration
{
    public int Id { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string StoreNameArabic { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;

    public decimal TaxPercentage { get; set; } = 0;
    public bool ApplyTaxOnAllItems { get; set; } = false;

    public string ReceiptHeader { get; set; } = string.Empty;
    public string ReceiptFooter { get; set; } = string.Empty;

    public bool EnableElectronicScale { get; set; } = false;
    public string? ScaleBarcodeStartDigits { get; set; } = "20,21,22,23,27";
    public bool ScaleBarcodeIsWeight { get; set; } = true;

    public int MinPasswordLength { get; set; } = 6;
    public bool EnableBackupOnExit { get; set; } = true;
    public string? BackupPath { get; set; }

    public DateTime LastModified { get; set; } = DateTime.UtcNow;
}
