namespace DMS.DocumentGeneration;

public record InvoiceRecord
{
    public string ProduktName { get; init; } = string.Empty;
    public decimal CenaBrutto { get; init; }
    public decimal CenaJednostka { get; init; }
    public int Ilosc { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Surname { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string Zip { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
}
