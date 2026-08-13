using System.Text;
using DMS.DocumentGeneration.CountryModules;

namespace DMS.DocumentGeneration;

public sealed class HungaryModule : ICountryModule
{
    private readonly HungaryVatCalculator _vatCalculator;

    public string CountryCode => "HU";

    public HungaryModule() : this(new HungaryVatCalculator()) { }

    public HungaryModule(HungaryVatCalculator vatCalculator)
    {
        _vatCalculator = vatCalculator;
    }

    public Task<GenerationResult> GenerateAsync(GenerationRequest request, CancellationToken ct = default)
    {
        if (request.Records.Count == 0)
            return Task.FromResult(new GenerationResult { Success = false, ErrorMessage = "No records provided." });

        var totalNet = _vatCalculator.CalculateTotalNet(request.Records);
        var totalGross = _vatCalculator.CalculateTotalGross(request.Records);

        var sb = new StringBuilder();
        sb.AppendLine("=== Hungary Invoice ===");
        sb.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd}");
        sb.AppendLine($"Records: {request.Records.Count}");
        sb.AppendLine($"Total Net: {totalNet:F2}");
        sb.AppendLine($"Total Gross: {totalGross:F2}");
        sb.AppendLine();

        for (int i = 0; i < request.Records.Count; i++)
        {
            var r = request.Records[i];
            sb.AppendLine($"--- Record {i + 1} ---");
            sb.AppendLine($"Product: {r.ProduktName}");
            sb.AppendLine($"Quantity: {r.Ilosc}");
            sb.AppendLine($"Unit Price: {r.CenaJednostka:F2}");
            sb.AppendLine($"Gross Price: {r.CenaBrutto:F2}");
            sb.AppendLine($"Customer: {r.Name} {r.Surname}");
            sb.AppendLine($"Address: {r.Street}, {r.Zip} {r.City}, {r.Country}");
            sb.AppendLine();
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return Task.FromResult(new GenerationResult
        {
            Success = true,
            OutputBytes = bytes,
            RecordCount = request.Records.Count,
            TotalAmount = totalGross
        });
    }

    public Task<PreviewResult> PreviewAsync(GenerationRequest request, CancellationToken ct = default)
    {
        var totalNet = _vatCalculator.CalculateTotalNet(request.Records);
        var totalGross = _vatCalculator.CalculateTotalGross(request.Records);

        var preview = $"Hungary Invoice Preview\n" +
                      $"Records: {request.Records.Count}\n" +
                      $"Total Net: {totalNet:F2}\n" +
                      $"Total Gross: {totalGross:F2}";

        return Task.FromResult(new PreviewResult
        {
            Success = true,
            HtmlPreview = preview,
            RecordCount = request.Records.Count
        });
    }
}
