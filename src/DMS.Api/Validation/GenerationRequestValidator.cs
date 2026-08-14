using DMS.DocumentGeneration;
using FluentValidation;

namespace DMS.Api.Validation;

public class GenerationRequestValidator : AbstractValidator<GenerationRequest>
{
    public GenerationRequestValidator()
    {
        RuleFor(x => x.CountryCode)
            .NotEmpty().WithMessage("Country code is required.");

        RuleFor(x => x.Records)
            .NotNull()
            .Must(r => r.Count > 0).WithMessage("At least one record is required.");

        RuleForEach(x => x.Records).SetValidator(new InvoiceRecordValidator());
    }
}

public class InvoiceRecordValidator : AbstractValidator<InvoiceRecord>
{
    public InvoiceRecordValidator()
    {
        RuleFor(x => x.ProduktName)
            .NotEmpty().WithMessage("Produkt name is required.");

        RuleFor(x => x.Ilosc)
            .GreaterThan(0).WithMessage("Ilosc must be greater than 0.");

        RuleFor(x => x.CenaJednostka)
            .GreaterThanOrEqualTo(0).WithMessage("Cena Jednostka must be >= 0.");

        RuleFor(x => x.CenaBrutto)
            .GreaterThanOrEqualTo(0).WithMessage("Cena Brutto must be >= 0.");
    }
}
