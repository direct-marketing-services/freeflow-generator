namespace DMS.DocumentGeneration.CountryModules;

public sealed class HungaryVatCalculator
{
    public decimal CalculateVat(decimal netAmount, decimal vatRate)
    {
        if (netAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(netAmount), "Net amount cannot be negative.");

        return netAmount * vatRate / 100m;
    }

    public decimal CalculateGross(decimal netAmount, decimal vatRate)
    {
        return netAmount + CalculateVat(netAmount, vatRate);
    }

    public decimal CalculateTotalNet(IEnumerable<InvoiceRecord> records)
    {
        return records.Sum(r => r.CenaJednostka * r.Ilosc);
    }

    public decimal CalculateTotalGross(IEnumerable<InvoiceRecord> records)
    {
        return records.Sum(r => r.CenaBrutto * r.Ilosc);
    }
}
