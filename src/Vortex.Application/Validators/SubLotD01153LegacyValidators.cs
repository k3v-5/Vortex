using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertTripAssignmentDetailLegacyRequestValidator : AbstractValidator<UpsertTripAssignmentDetailLegacyRequest>
{
    private static readonly string[] AllowedMovementTypes = ["CARGADO", "VACIO"];

    public UpsertTripAssignmentDetailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TripNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DriverAdvanceAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.AssistantAdvanceAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.DieselCost).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        RuleForEach(x => x.Segments).ChildRules(seg =>
        {
            seg.RuleFor(s => s.SegmentName).NotEmpty().MaximumLength(180);
            seg.RuleFor(s => s.Kms).GreaterThanOrEqualTo(0m);
            seg.RuleFor(s => s.MovementType)
                .NotEmpty()
                .Must(m => AllowedMovementTypes.Contains(m.Trim().ToUpperInvariant()))
                .WithMessage("El tipo de movimiento debe ser CARGADO o VACIO.");
        });
        RuleForEach(x => x.TollBooths).ChildRules(toll =>
        {
            toll.RuleFor(t => t.TollBoothName).NotEmpty().MaximumLength(180);
            toll.RuleFor(t => t.TollCost).GreaterThanOrEqualTo(0m);
        });
    }
}

public sealed class UpsertContainerSizeCatalogLegacyRequestValidator : AbstractValidator<UpsertContainerSizeCatalogLegacyRequest>
{
    public UpsertContainerSizeCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SizeCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(120);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertAuxiliaryAccountingLedgerEntryLegacyRequestValidator : AbstractValidator<UpsertAuxiliaryAccountingLedgerEntryLegacyRequest>
{
    public UpsertAuxiliaryAccountingLedgerEntryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PolicyNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.PolicyType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OriginSystem).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DebitAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.CreditAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class CalculateSavingsFundAmortizationLegacyRequestValidator : AbstractValidator<CalculateSavingsFundAmortizationLegacyRequest>
{
    private static readonly string[] AllowedPeriodTypes = ["SEMANAL", "QUINCENAL", "UNIDAD DE OBRA"];

    public CalculateSavingsFundAmortizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.PayrollPeriodType)
            .NotEmpty()
            .Must(p => AllowedPeriodTypes.Contains(p.Trim().ToUpperInvariant()))
            .WithMessage("El periodo debe ser SEMANAL, QUINCENAL o UNIDAD DE OBRA.");
        RuleFor(x => x.MaxAllowedAmount).GreaterThan(0m);
        RuleFor(x => x.RequestedAmount)
            .GreaterThan(0m)
            .Must((req, amt) => amt <= req.MaxAllowedAmount)
            .WithMessage("El monto solicitado supera el tope máximo permitido para el trabajador.");
        RuleFor(x => x.InterestRatePercent).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.InstallmentsCount).InclusiveBetween(1, 240);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertVoucherOriginDrilldownLegacyRequestValidator : AbstractValidator<UpsertVoucherOriginDrilldownLegacyRequest>
{
    private static readonly string[] AllowedOrigins = ["FACT. PROV", "DEP. LIQ", "DEP. PROVEE", "DEP. VIAT", "DEP. CAJA"];

    public UpsertVoucherOriginDrilldownLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OriginSystem)
            .NotEmpty()
            .Must(o => AllowedOrigins.Contains(o.Trim().ToUpperInvariant()))
            .WithMessage("Sistema origen inválido para detalle de póliza.");
        RuleFor(x => x.ReferenceId).GreaterThan(0);
        RuleFor(x => x.FolioOrSeries).NotEmpty().MaximumLength(80);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.DocumentStatus).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.PaidAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertPettyCashReplenishmentMovementLegacyRequestValidator : AbstractValidator<UpsertPettyCashReplenishmentMovementLegacyRequest>
{
    public UpsertPettyCashReplenishmentMovementLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReplenishmentFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.PettyCashName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.MovementFolio).GreaterThan(0);
        RuleFor(x => x.RequestedAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.NetAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MovementStatus).NotEmpty().MaximumLength(40);
        RuleFor(x => x.VoucherType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.VoucherFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
