using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertOvertimeAuthorizationLegacyRequestValidator : AbstractValidator<UpsertOvertimeAuthorizationLegacyRequest>
{
    public UpsertOvertimeAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.OvertimeType).Must(t => t is "SIMPLE" or "DOBLE" or "TRIPLE");
        RuleFor(x => x.Hours).GreaterThan(0m);
        RuleFor(x => x.HourlyRateMxn).GreaterThan(0m);
    }
}

public sealed class ProcessOvertimeAuthorizationLegacyRequestValidator : AbstractValidator<ProcessOvertimeAuthorizationLegacyRequest>
{
    public ProcessOvertimeAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestId).GreaterThan(0);
        RuleFor(x => x.ApprovalStage).Must(s => s is "JEFE" or "RH");
    }
}

public sealed class UpsertInsuranceIndemnityRecoveryLegacyRequestValidator : AbstractValidator<UpsertInsuranceIndemnityRecoveryLegacyRequest>
{
    public UpsertInsuranceIndemnityRecoveryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AccidentSiniestroRecordId).GreaterThan(0);
        RuleFor(x => x.InsuranceCarrierName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.PaymentConcept).NotEmpty().MaximumLength(180);
        RuleFor(x => x.IndemnifiedGrossAmount).GreaterThan(0m);
        RuleFor(x => x.DeductibleSubtractedAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.BankReferenceTrackingNumber).NotEmpty().MaximumLength(80);
    }
}

public sealed class UpsertTravelExpenseInformativeReportLegacyRequestValidator : AbstractValidator<UpsertTravelExpenseInformativeReportLegacyRequest>
{
    public UpsertTravelExpenseInformativeReportLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(180);
        RuleFor(x => x.RequestedAmount).GreaterThan(0m);
    }
}

public sealed class UpsertCtpatSecurityInspectionLegacyRequestValidator : AbstractValidator<UpsertCtpatSecurityInspectionLegacyRequest>
{
    public UpsertCtpatSecurityInspectionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TractorCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TrailerOrContainerCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SealNumberIso17712).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PointsCompliant).InclusiveBetween(0, 17);
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(160);
    }
}

public sealed class UpsertNom068PhysicalMechanicalInspectionLegacyRequestValidator : AbstractValidator<UpsertNom068PhysicalMechanicalInspectionLegacyRequest>
{
    public UpsertNom068PhysicalMechanicalInspectionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InspectionFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.OverallResult).Must(r => r is "APROBADO" or "CONDICIONADO" or "RECHAZADO");
    }
}
