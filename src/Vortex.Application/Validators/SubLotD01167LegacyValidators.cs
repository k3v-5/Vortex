using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// =================================================================================================
// Sub-lot D-01.167 Validators (PARITY_MATRIX L884-L889)
// =================================================================================================

public class UpsertSystemModuleCatalogLegacyRequestValidator : AbstractValidator<UpsertSystemModuleCatalogLegacyRequest>
{
    public UpsertSystemModuleCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MenuId).GreaterThan(0);
        RuleFor(x => x.MainModule).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SubModule).NotEmpty().MaximumLength(80);
        RuleFor(x => x.OptionName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ComponentName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.AspxPath).NotEmpty().MaximumLength(160);
        RuleFor(x => x.WeightScore).GreaterThanOrEqualTo(0m);
    }
}

public class UpsertSatArt69BBlacklistEntryLegacyRequestValidator : AbstractValidator<UpsertSatArt69BBlacklistEntryLegacyRequest>
{
    public UpsertSatArt69BBlacklistEntryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TaxpayerRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.TaxpayerName).NotEmpty().MaximumLength(220);
        RuleFor(x => x.SatSituation).NotEmpty().Must(s =>
        {
            var n = s.Trim().ToUpperInvariant();
            return n is "DEFINITIVO" or "PRESUNTO" or "DESVIRTUADO" or "SENTENCIA_FAVORABLE";
        }).WithMessage("SatSituation debe ser DEFINITIVO, PRESUNTO, DESVIRTUADO o SENTENCIA_FAVORABLE.");
    }
}

public class UpsertTireTreadInventoryLegacyRequestValidator : AbstractValidator<UpsertTireTreadInventoryLegacyRequest>
{
    public UpsertTireTreadInventoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TireCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Size).NotEmpty().MaximumLength(40);
        RuleFor(x => x.CurrentTreadDepthMm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MinimumAllowedMm).GreaterThan(0m);
        RuleFor(x => x.RetreadCount).GreaterThanOrEqualTo(0);
    }
}

public class UpsertBiometricAttendancePunchLegacyRequestValidator : AbstractValidator<UpsertBiometricAttendancePunchLegacyRequest>
{
    public UpsertBiometricAttendancePunchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DeviceId).GreaterThan(0);
        RuleFor(x => x.DeviceUserId).GreaterThan(0);
        RuleFor(x => x.DeviceName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(30);
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.CheckType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.VerificationMethod).NotEmpty().MaximumLength(30);
    }
}

public class RecordSystemPageAccessAuditLegacyRequestValidator : AbstractValidator<RecordSystemPageAccessAuditLegacyRequest>
{
    public RecordSystemPageAccessAuditLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AccessReportType).InclusiveBetween(0, 2);
        RuleFor(x => x.ScreenAspxName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.MenuOptionName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(80);
        RuleFor(x => x.DurationMs).GreaterThanOrEqualTo(0);
    }
}

public class UpsertTrailerMaintenanceOrderBrowserRequestValidator : AbstractValidator<UpsertTrailerMaintenanceOrderBrowserRequest>
{
    public UpsertTrailerMaintenanceOrderBrowserRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TrailerType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.MaintenanceType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.TotalCost).GreaterThanOrEqualTo(0m);
    }
}
