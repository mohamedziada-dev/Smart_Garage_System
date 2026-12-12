namespace SupermarketPOS.Domain.ValueObjects;

public record Money(decimal Amount, string Currency = "EGP")
{
    public static Money Zero => new(0);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("Cannot add money in different currencies");
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("Cannot subtract money in different currencies");
        return new Money(Amount - other.Amount, Currency);
    }

    public Money Multiply(decimal factor)
    {
        return new Money(Amount * factor, Currency);
    }
}

public record Barcode(string Value)
{
    public bool IsElectronicScale => Value.Length == 13 && "20,21,22,23,27".Split(',').Contains(Value[..2]);

    public static Barcode Generate()
    {
        return new Barcode(Guid.NewGuid().ToString("N")[..13].ToUpper());
    }
}

public record BarcodeParsingResult
{
    public bool IsValid { get; set; }
    public string? ItemPluCode { get; set; }
    public decimal? WeightOrPrice { get; set; }
    public string? ErrorMessage { get; set; }
}

public record TimeRange(DateTime StartTime, DateTime EndTime)
{
    public TimeSpan Duration => EndTime - StartTime;
    public bool IsValid => EndTime > StartTime;
}
