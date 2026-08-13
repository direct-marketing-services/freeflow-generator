using DMS.DocumentGeneration.CountryModules;

namespace DMS.DocumentGeneration.Tests;

public class HungaryModuleTests
{
    [Fact]
    public async Task GenerateAsync_WithValidRecords_ReturnsSuccessResult()
    {
        var module = new HungaryModule();
        var request = new GenerationRequest
        {
            CountryCode = "HU",
            Records = new List<InvoiceRecord>
            {
                new()
                {
                    ProduktName = "Test Product 1",
                    CenaBrutto = 125.00m,
                    CenaJednostka = 100.00m,
                    Ilosc = 1,
                    Name = "John",
                    Surname = "Doe",
                    Street = "Main St 1",
                    Zip = "1234",
                    City = "Budapest",
                    Country = "Hungary"
                },
                new()
                {
                    ProduktName = "Test Product 2",
                    CenaBrutto = 250.00m,
                    CenaJednostka = 200.00m,
                    Ilosc = 2,
                    Name = "Jane",
                    Surname = "Smith",
                    Street = "Second St 5",
                    Zip = "5678",
                    City = "Debrecen",
                    Country = "Hungary"
                }
            }
        };

        var result = await module.GenerateAsync(request);

        Assert.True(result.Success);
        Assert.NotNull(result.OutputBytes);
        Assert.True(result.OutputBytes.Length > 0);
        Assert.Equal(2, result.RecordCount);
        Assert.Equal(625.00m, result.TotalAmount); // 125*1 + 250*2
    }

    [Fact]
    public async Task GenerateAsync_WithEmptyRecords_ReturnsFailure()
    {
        var module = new HungaryModule();
        var request = new GenerationRequest
        {
            CountryCode = "HU",
            Records = new List<InvoiceRecord>()
        };

        var result = await module.GenerateAsync(request);

        Assert.False(result.Success);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public async Task PreviewAsync_ReturnsPreviewText()
    {
        var module = new HungaryModule();
        var request = new GenerationRequest
        {
            CountryCode = "HU",
            Records = new List<InvoiceRecord>
            {
                new()
                {
                    ProduktName = "Test",
                    CenaBrutto = 100m,
                    CenaJednostka = 80m,
                    Ilosc = 1
                }
            }
        };

        var result = await module.PreviewAsync(request);

        Assert.True(result.Success);
        Assert.NotNull(result.HtmlPreview);
        Assert.Contains("Hungary Invoice Preview", result.HtmlPreview);
    }
}
