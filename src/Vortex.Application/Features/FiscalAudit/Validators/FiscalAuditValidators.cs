using FluentValidation;
using Vortex.Application.Features.FiscalAudit.DTOs;

namespace Vortex.Application.Features.FiscalAudit.Validators;

public class CreateImssConfrontaBatchRequestValidator : AbstractValidator<CreateImssConfrontaBatchRequest>
{
    public CreateImssConfrontaBatchRequestValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 12);
        RuleFor(x => x.BatchType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ProcessedBy).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TotalRecordsProcessed).GreaterThanOrEqualTo(0);
    }
}

public class ResolveDiscrepancyRequestValidator : AbstractValidator<ResolveDiscrepancyRequest>
{
    public ResolveDiscrepancyRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.ResolutionNotes).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.ResolvedBy).NotEmpty().MaximumLength(150);
    }
}

public class CreateImssDeterminationCedulaRequestValidator : AbstractValidator<CreateImssDeterminationCedulaRequest>
{
    public CreateImssDeterminationCedulaRequestValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.FiscalBimester).InclusiveBetween(1, 6);
        RuleFor(x => x.EmployerRegistrationNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ActiveWorkersCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FixedPatronalQuotaMxn).GreaterThanOrEqualTo(0);
    }
}

public class CreateAnnualTaxAdjustmentRequestValidator : AbstractValidator<CreateAnnualTaxAdjustmentRequest>
{
    public CreateAnnualTaxAdjustmentRequestValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.TotalTaxableEarningsMxn).GreaterThanOrEqualTo(0);
    }
}

public class CreateGenericLayoutMasterRequestValidator : AbstractValidator<CreateGenericLayoutMasterRequest>
{
    public CreateGenericLayoutMasterRequestValidator()
    {
        RuleFor(x => x.LayoutCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().WithMessage("No capturó ningun Nombre de Layout").MaximumLength(150);
        RuleFor(x => x.Category).NotEmpty().WithMessage("No capturó ningun Tipo de Layout").MaximumLength(50);
        RuleFor(x => x.FileFormat).NotEmpty().WithMessage("No capturó ningun Nombre de archivo.").MaximumLength(20);
        RuleFor(x => x.Delimiter).NotEmpty().MaximumLength(5);
    }
}

public class CreateGenericLayoutFieldMappingRequestValidator : AbstractValidator<CreateGenericLayoutFieldMappingRequest>
{
    public CreateGenericLayoutFieldMappingRequestValidator()
    {
        RuleFor(x => x.LayoutMasterId).GreaterThan(0);
        RuleFor(x => x.FieldName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ColumnIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DataType).NotEmpty().MaximumLength(30);
    }
}

public class CreateFiscalVoucherConceptRequestValidator : AbstractValidator<CreateFiscalVoucherConceptRequest>
{
    public CreateFiscalVoucherConceptRequestValidator()
    {
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SatClaveProdServ).NotEmpty().Length(8);
        RuleFor(x => x.SatClaveUnidad).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DefaultVatRate).GreaterThanOrEqualTo(0);
    }
}

public class IngestXmlCfdiAuditRequestValidator : AbstractValidator<IngestXmlCfdiAuditRequest>
{
    public IngestXmlCfdiAuditRequestValidator()
    {
        RuleFor(x => x.Uuid).NotEmpty().Length(36);
        RuleFor(x => x.IssuerRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.ReceiverRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.TotalAmountMxn).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PacRfc).NotEmpty().Length(12, 13);
    }
}

public class CreateFiscalTaxMasterRequestValidator : AbstractValidator<CreateFiscalTaxMasterRequest>
{
    public CreateFiscalTaxMasterRequestValidator()
    {
        RuleFor(x => x.TaxCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TaxType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.SatTaxCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.RatePercentage).GreaterThanOrEqualTo(0);
    }
}

public class RegisterCedulaPaymentRequestValidator : AbstractValidator<RegisterCedulaPaymentRequest>
{
    public RegisterCedulaPaymentRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.BankPaymentReference).NotEmpty().MaximumLength(100);
    }
}

public class ReconcileSatCancellationRequestValidator : AbstractValidator<ReconcileSatCancellationRequest>
{
    public ReconcileSatCancellationRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.ReasonNotes).NotEmpty().MaximumLength(500);
    }
}

public class StageImssConfrontaExcelRequestValidator : AbstractValidator<StageImssConfrontaExcelRequest>
{
    public StageImssConfrontaExcelRequestValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.PeriodNumber).GreaterThan(0).WithMessage("Debe especificar el periodo de confronta.");
        RuleFor(x => x.PeriodKind).Must(k => k is "BIMESTRE" or "MES").WithMessage("El tipo de periodo debe ser BIMESTRE o MES.");
        RuleFor(x => x.Rows).Must(r => r != null && r.Count > 0).WithMessage("Seleccione un archivo con registros válidos.");
    }
}

public class ExecuteGenericLayoutUploadRequestValidator : AbstractValidator<ExecuteGenericLayoutUploadRequest>
{
    public ExecuteGenericLayoutUploadRequestValidator()
    {
        RuleFor(x => x)
            .Must(r => (r.LayoutId.HasValue && r.LayoutId.Value > 0) ||
                       !string.IsNullOrWhiteSpace(r.LayoutName) ||
                       !string.IsNullOrWhiteSpace(r.LayoutCategory))
            .WithMessage("Nombre de Layout es requerido");

        RuleFor(x => x.Rows)
            .Must(r => r != null && r.Count > 0)
            .WithMessage("Ocurrio un error al subir el archivo.");
    }
}
