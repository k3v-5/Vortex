using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateWeightsDimensionsAuditRequestValidator : AbstractValidator<CreateWeightsDimensionsAuditRequest>
{
    public CreateWeightsDimensionsAuditRequestValidator()
    {
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.ConfigurationType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.GrossWeightKg).GreaterThan(0);
        RuleFor(x => x.TotalLengthMeters).GreaterThan(0);
        RuleFor(x => x.AuditDate).NotEmpty();
    }
}

public class UpdateSupplierRiskStatusRequestValidator : AbstractValidator<UpdateSupplierRiskStatusRequest>
{
    public UpdateSupplierRiskStatusRequestValidator()
    {
        RuleFor(x => x.SatBlacklistStatus).NotEmpty().MaximumLength(40);
        RuleFor(x => x.RiskLevel).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Status).NotEmpty().MaximumLength(30);
    }
}

public class BatchSupplierRiskScanRequestValidator : AbstractValidator<BatchSupplierRiskScanRequest>
{
    public BatchSupplierRiskScanRequestValidator()
    {
        RuleFor(x => x.VendorIds).NotNull().NotEmpty();
        RuleForEach(x => x.VendorIds).GreaterThan(0);
    }
}

public class CreatePneumaticSystemAuditRequestValidator : AbstractValidator<CreatePneumaticSystemAuditRequest>
{
    public CreatePneumaticSystemAuditRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.AuditorTechnicianId).GreaterThan(0);
        RuleFor(x => x.SystemPressurePsi).GreaterThan(0);
        RuleFor(x => x.GovernorCutOutPressurePsi).GreaterThan(x => x.GovernorCutInPressurePsi)
            .WithMessage("El corte superior de presión debe ser mayor al corte inferior.");
        RuleFor(x => x.PressureLeakRatePsiPerMin).GreaterThanOrEqualTo(0);
    }
}

public class CreateYardFuelAdjustmentRequestValidator : AbstractValidator<CreateYardFuelAdjustmentRequest>
{
    public CreateYardFuelAdjustmentRequestValidator()
    {
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.FuelType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.AdjustmentDate).NotEmpty();
    }
}

public class AuthorizeVendorAdvanceLegacyRequestValidator : AbstractValidator<AuthorizeVendorAdvanceLegacyRequest>
{
    public AuthorizeVendorAdvanceLegacyRequestValidator()
    {
        RuleFor(x => x.AuthorizerEmail).NotEmpty().EmailAddress();
    }
}

public class RejectVendorAdvanceLegacyRequestValidator : AbstractValidator<RejectVendorAdvanceLegacyRequest>
{
    public RejectVendorAdvanceLegacyRequestValidator()
    {
        RuleFor(x => x.CancelerEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.RejectionReason).NotEmpty().MaximumLength(500);
    }
}

public class AuthorizePettyCashExpenseRequestValidator : AbstractValidator<AuthorizePettyCashExpenseRequest>
{
    public AuthorizePettyCashExpenseRequestValidator()
    {
        RuleFor(x => x.AuthorizeFlag).Must(f => f == 0 || f == 1)
            .WithMessage("La bandera de autorización debe ser 1 (autorizar) o 0 (rechazar).");
        RuleFor(x => x.AuthorizerUsername).NotEmpty().MaximumLength(100);
    }
}
