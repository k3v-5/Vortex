using System;
using System.Text.RegularExpressions;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateSatDownloadRequestValidator : AbstractValidator<CreateSatDownloadRequestCommand>
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{3}$", RegexOptions.Compiled);

    public CreateSatDownloadRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("El identificador de empresa debe ser válido.");

        RuleFor(x => x.RequestType)
            .Must(t => t == "METADATA" || t == "CFDI_XML")
            .WithMessage("El tipo de solicitud debe ser METADATA o CFDI_XML.");

        RuleFor(x => x.Direction)
            .Must(d => d == "EMITIDOS" || d == "RECIBIDOS")
            .WithMessage("El sentido de los comprobantes debe ser EMITIDOS o RECIBIDOS.");

        RuleFor(x => x.StartDateUtc)
            .LessThanOrEqualTo(x => x.EndDateUtc)
            .WithMessage("La fecha inicial no puede ser posterior a la fecha final.");

        RuleFor(x => x.IssuerRfc)
            .Matches(RfcRegex)
            .When(x => !string.IsNullOrWhiteSpace(x.IssuerRfc))
            .WithMessage("El RFC emisor no tiene una estructura fiscal válida (12-13 caracteres).");

        RuleFor(x => x.ReceiverRfc)
            .Matches(RfcRegex)
            .When(x => !string.IsNullOrWhiteSpace(x.ReceiverRfc))
            .WithMessage("El RFC receptor no tiene una estructura fiscal válida (12-13 caracteres).");
    }
}

public class ImportMetadataPackageValidator : AbstractValidator<ImportMetadataPackageCommand>
{
    public ImportMetadataPackageValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("La empresa debe ser válida.");

        RuleFor(x => x.Records)
            .NotEmpty()
            .WithMessage("El paquete de metadatos no contiene registros.");

        RuleForEach(x => x.Records).ChildRules(item =>
        {
            item.RuleFor(r => r.Uuid)
                .NotEmpty()
                .Length(36)
                .WithMessage("El UUID del CFDI debe contar con 36 caracteres.");

            item.RuleFor(r => r.IssuerRfc)
                .NotEmpty()
                .MinimumLength(12)
                .MaximumLength(13)
                .WithMessage("El RFC emisor es requerido y debe tener 12 o 13 caracteres.");

            item.RuleFor(r => r.ReceiverRfc)
                .NotEmpty()
                .MinimumLength(12)
                .MaximumLength(13)
                .WithMessage("El RFC receptor es requerido y debe tener 12 o 13 caracteres.");

            item.RuleFor(r => r.TotalAmount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("El importe total no puede ser negativo.");
        });
    }
}

public class RunFiscalReconciliationValidator : AbstractValidator<RunFiscalReconciliationCommand>
{
    public RunFiscalReconciliationValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("La empresa debe ser válida.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2035)
            .WithMessage("El ejercicio fiscal debe situarse entre 2020 y 2035.");

        RuleFor(x => x.FiscalMonth)
            .InclusiveBetween(1, 12)
            .WithMessage("El mes fiscal debe estar comprendido entre 1 y 12.");

        RuleFor(x => x.Direction)
            .Must(d => d == "EMITIDOS" || d == "RECIBIDOS" || d == "GLOBAL")
            .WithMessage("El sentido debe ser EMITIDOS, RECIBIDOS o GLOBAL.");
    }
}

public class RegisterBlacklistRecordValidator : AbstractValidator<RegisterBlacklistRecordCommand>
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{3}$", RegexOptions.Compiled);

    public RegisterBlacklistRecordValidator()
    {
        RuleFor(x => x.Rfc)
            .NotEmpty()
            .Matches(RfcRegex)
            .WithMessage("El RFC debe tener un formato oficial del SAT (12 o 13 caracteres en mayúsculas).");

        RuleFor(x => x.LegalName)
            .NotEmpty()
            .MaximumLength(300)
            .WithMessage("La razón social es requerida.");

        RuleFor(x => x.ListType)
            .Must(t => t == "ART_69B_EFOS" || t == "ART_69_INCUMPLIDOS" || t == "ART_69_NO_LOCALIZADOS" || t == "ART_69_CONDONADOS")
            .WithMessage("El tipo de lista debe ser ART_69B_EFOS, ART_69_INCUMPLIDOS, ART_69_NO_LOCALIZADOS o ART_69_CONDONADOS.");

        RuleFor(x => x.TaxpayerSituation)
            .Must(s => s == "PRESUNTO" || s == "DEFINITIVO" || s == "DESVIRTUADO" || s == "SENTENCIA_FAVORABLE")
            .WithMessage("La situación jurídica debe ser PRESUNTO, DEFINITIVO, DESVIRTUADO o SENTENCIA_FAVORABLE.");
    }
}

public class AuditVendorRequestValidator : AbstractValidator<AuditVendorRequestDto>
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{3}$", RegexOptions.Compiled);

    public AuditVendorRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("La empresa debe ser válida.");

        RuleFor(x => x.Rfc)
            .NotEmpty()
            .Matches(RfcRegex)
            .WithMessage("El RFC a auditar debe ser válido.");
    }
}
