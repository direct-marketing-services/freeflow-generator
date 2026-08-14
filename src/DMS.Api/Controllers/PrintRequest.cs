using DMS.Printing;
using FluentValidation;

namespace DMS.Api.Controllers;

public record PrintRequest
{
    public string FilePath { get; init; } = string.Empty;
    public string QueueKey { get; init; } = string.Empty;
}

public class PrintRequestValidator : AbstractValidator<PrintRequest>
{
    public PrintRequestValidator(PrintingOptions options)
    {
        RuleFor(x => x.FilePath)
            .NotEmpty().WithMessage("File path is required.")
            .Must(BeFullyQualified).WithMessage("File path must be fully qualified.")
            .Must((job, path) => BeWithinOutputDirectory(path, options.OutputDirectory))
            .WithMessage("File path must be within configured output directory.");

        RuleFor(x => x.QueueKey)
            .NotEmpty().WithMessage("Queue key is required.");
    }

    private static bool BeFullyQualified(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        return Path.IsPathRooted(path);
    }

    private static bool BeWithinOutputDirectory(string? path, string outputDirectory)
    {
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(outputDirectory))
            return false;

        try
        {
            var fullPath = Path.GetFullPath(path);
            var fullOutputDir = Path.GetFullPath(outputDirectory);
            return fullPath.StartsWith(fullOutputDir, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
