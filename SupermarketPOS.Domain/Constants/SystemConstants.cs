namespace SupermarketPOS.Domain.Constants;

public static class SystemConstants
{
    public const string DefaultCurrency = "EGP";
    public const string ElectronicScaleBarcodeStartDigits = "20,21,22,23,27";
    public const int ElectronicScaleBarcodeLength = 13;
    public const int ElectronicScalePluCodeStartDigit = 2;
    public const int ElectronicScalePluCodeLength = 5;
    public const int ElectronicScaleWeightOrPriceStartDigit = 7;
    public const int ElectronicScaleWeightOrPriceLength = 6;
    public const int ElectronicScaleCheckDigitLength = 1;

    public const decimal DefaultTaxPercentage = 14m;
    public const int DefaultShiftDurationMinutes = 840; // 14 hours

    public const int MinPasswordLength = 6;
    public const int MaxPasswordLength = 128;

    public const int BatchNumberMinLength = 3;
    public const int BatchNumberMaxLength = 50;

    public const int ExpiryAlertDays = 30;
    public const int MinimumStockLevelBuffer = 5;
}

public static class KeyboardShortcuts
{
    // F1-F9 shortcuts (int values from System.Windows.Forms.Keys)
    public const int NewInvoice = 112; // F1
    public const int SearchItem = 113; // F2
    public const int HoldInvoice = 114; // F3
    public const int RecallInvoice = 115; // F4
    public const int CashPayment = 116; // F5
    public const int CardPayment = 117; // F6
    public const int CreditPayment = 118; // F7
    public const int QuantityFocus = 119; // F8
    public const int Discount = 120; // F9
    public const int RemoveRow = 46; // Delete
    public const int Cancel = 27; // Escape
}

public static class RolePermissions
{
    public static class Admin
    {
        public const bool CanViewCost = true;
        public const bool CanDeleteInvoices = true;
        public const bool CanApplyUnlimitedDiscount = true;
        public const bool CanAccessReports = true;
        public const bool CanManageUsers = true;
        public const bool CanAccessSystemSettings = true;
    }

    public static class Supervisor
    {
        public const bool CanViewCost = true;
        public const bool CanDeleteInvoices = true;
        public const bool CanApplyUnlimitedDiscount = true;
        public const bool CanAccessReports = true;
        public const bool CanManageUsers = false;
        public const bool CanAccessSystemSettings = false;
    }

    public static class Cashier
    {
        public const bool CanViewCost = false;
        public const bool CanDeleteInvoices = false;
        public const bool CanApplyUnlimitedDiscount = false;
        public const bool CanAccessReports = false;
        public const bool CanManageUsers = false;
        public const bool CanAccessSystemSettings = false;
    }
}
