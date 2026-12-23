using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.FinalMonolithCompletion.Validators;

public class CreateIncidentReportRequestValidator : AbstractValidator<CreateIncidentReportRequest>
{
    public CreateIncidentReportRequestValidator()
    {
        RuleFor(x => x.IncidentFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.IncidentType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SeverityLevel).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.TractorEconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.EstimatedDamageCostMxn).GreaterThanOrEqualTo(0);
    }
}

public class CreateInspectionChecklistRequestValidator : AbstractValidator<CreateInspectionChecklistRequest>
{
    public CreateInspectionChecklistRequestValidator()
    {
        RuleFor(x => x.ChecklistFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.InspectionType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TractorEconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CurrentOdometerKm).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CriticalDefectsCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.OverallAssessment).NotEmpty().MaximumLength(50);
    }
}

public class UploadEvidenceAttachmentRequestValidator : AbstractValidator<UploadEvidenceAttachmentRequest>
{
    public UploadEvidenceAttachmentRequestValidator()
    {
        RuleFor(x => x.ModuleName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AssociatedRecordFolio).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FileExtension).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FileSizeBytes).GreaterThan(0);
        RuleFor(x => x.Sha256Hash).NotEmpty().MaximumLength(64);
    }
}

public class EnrollEmployeeSavingsFundRequestValidator : AbstractValidator<EnrollEmployeeSavingsFundRequest>
{
    public EnrollEmployeeSavingsFundRequestValidator()
    {
        RuleFor(x => x.SavingsPeriodYear).InclusiveBetween(2020, 2050);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.EmployeeTaxIdRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.BiweeklyContributionAmountMxn).GreaterThan(0);
        RuleFor(x => x.CompanyMatchingPercentage).InclusiveBetween(0, 100);
    }
}

public class ConsolidateTravelAdvancesRequestValidator : AbstractValidator<ConsolidateTravelAdvancesRequest>
{
    public ConsolidateTravelAdvancesRequestValidator()
    {
        RuleFor(x => x.ConsolidationFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorId).GreaterThan(0);
        RuleFor(x => x.OperatorFullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.UnifiedRequestsCount).GreaterThan(0);
        RuleFor(x => x.TotalUnifiedAmountMxn).GreaterThan(0);
        RuleFor(x => x.DisbursementBankClabe).NotEmpty().Length(18);
    }
}

public class CreateAgreementSupplementRequestValidator : AbstractValidator<CreateAgreementSupplementRequest>
{
    public CreateAgreementSupplementRequestValidator()
    {
        RuleFor(x => x.BaseAgreementId).GreaterThan(0);
        RuleFor(x => x.SupplementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ClientBusinessName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SupplementType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AdjustedRateMxn).GreaterThan(0);
        RuleFor(x => x.ValidToUtc).GreaterThan(x => x.ValidFromUtc);
    }
}

public class CreateHelpArticleRequestValidator : AbstractValidator<CreateHelpArticleRequest>
{
    public CreateHelpArticleRequestValidator()
    {
        RuleFor(x => x.ArticleCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ModuleSection).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ContentHtml).NotEmpty();
        RuleFor(x => x.ReleaseVersion).NotEmpty().MaximumLength(20);
    }
}

public class SaveUnitOfMeasurementSatRequestValidator : AbstractValidator<SaveUnitOfMeasurementSatRequest>
{
    public SaveUnitOfMeasurementSatRequestValidator()
    {
        RuleFor(x => x.Clave).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NombreCorto).MaximumLength(50);
    }
}
