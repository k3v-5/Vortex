using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertTripRouteDetailLegacyRequestValidator : AbstractValidator<UpsertTripRouteDetailLegacyRequest>
{
    public UpsertTripRouteDetailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BitacoraId).GreaterThan(0);
        RuleFor(x => x.TripReference).NotEmpty().MaximumLength(60);
        RuleFor(x => x.LoadedDriverPayKms).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.EmptyDriverPayKms).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        RuleForEach(x => x.Segments).ChildRules(seg =>
        {
            seg.RuleFor(s => s.SegmentName).NotEmpty().MaximumLength(180);
            seg.RuleFor(s => s.Kms).GreaterThanOrEqualTo(0m);
        });
        RuleForEach(x => x.Tolls).ChildRules(t =>
        {
            t.RuleFor(x => x.TollBoothName).NotEmpty().MaximumLength(180);
            t.RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
        });
    }
}

public sealed class UpsertClientDepositReturnLegacyRequestValidator : AbstractValidator<UpsertClientDepositReturnLegacyRequest>
{
    public UpsertClientDepositReturnLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DepositFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class CancelClientDepositReturnsLegacyRequestValidator : AbstractValidator<CancelClientDepositReturnsLegacyRequest>
{
    public CancelClientDepositReturnsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DepositIds).NotEmpty().WithMessage("Seleccione al menos un anticipo.");
        RuleFor(x => x.AccountingAccountId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SubmitWarehouseSupplierReturnLegacyRequestValidator : AbstractValidator<SubmitWarehouseSupplierReturnLegacyRequest>
{
    public SubmitWarehouseSupplierReturnLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CreditNoteId).GreaterThan(0);
        RuleFor(x => x.ReturnReason).NotEmpty().WithMessage("Es necesario un motivo de la devolución.").MaximumLength(300);
        RuleFor(x => x.Lines).NotEmpty().WithMessage("No se seleccionó ningún registro.");
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.EntryPendingReturnId).GreaterThan(0);
            line.RuleFor(l => l.ReturnQuantity).GreaterThan(0m);
            line.RuleFor(l => l.UnitPrice).GreaterThan(0m);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertEmployeeUniformTerminationReturnLegacyRequestValidator : AbstractValidator<UpsertEmployeeUniformTerminationReturnLegacyRequest>
{
    public UpsertEmployeeUniformTerminationReturnLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ItemDescription).NotEmpty().MaximumLength(180);
        RuleFor(x => x.ExpectedQuantity).GreaterThan(0);
        RuleFor(x => x.ReturnedQuantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.UnitReplacementCost).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertPneumaticAirLeakDiagnosticLegacyRequestValidator : AbstractValidator<UpsertPneumaticAirLeakDiagnosticLegacyRequest>
{
    private static readonly string[] AllowedStatuses = ["DETECTADA", "EN_REPARACION", "REPARADA"];

    public UpsertPneumaticAirLeakDiagnosticLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DiagnosticFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AxleOrCircuit).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ComponentLocation).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MinimumSafePsi).GreaterThan(0m);
        RuleFor(x => x.MeasuredPsi).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.PressureDropPsiPerMin).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.DiagnosticStatus)
            .NotEmpty()
            .Must(s => AllowedStatuses.Contains(s.Trim().ToUpperInvariant()));
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertInsuranceAdjusterDictamenLegacyRequestValidator : AbstractValidator<UpsertInsuranceAdjusterDictamenLegacyRequest>
{
    private static readonly string[] AllowedLiability = ["RESPONSABLE", "TERCERO_RESPONSABLE", "CONCURRENTE", "EN_ANALISIS"];
    private static readonly string[] AllowedDictamenStatuses = ["ABIERTO", "EN_DICTAMEN", "CERRADO"];

    public UpsertInsuranceAdjusterDictamenLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClaimFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.BitacoraFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.AdjusterName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.InsurerCompany).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PolicyNumber).NotEmpty().MaximumLength(80);
        RuleFor(x => x.LiabilityDetermination)
            .NotEmpty()
            .Must(l => AllowedLiability.Contains(l.Trim().ToUpperInvariant()));
        RuleFor(x => x.DictamenStatus)
            .NotEmpty()
            .Must(s => AllowedDictamenStatuses.Contains(s.Trim().ToUpperInvariant()));
        RuleFor(x => x.EstimatedDamageAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.DeductibleAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.RecoveredAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertWarehouseEntryPendingReturnLegacyRequestValidator : AbstractValidator<UpsertWarehouseEntryPendingReturnLegacyRequest>
{
    public UpsertWarehouseEntryPendingReturnLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EntryFolio).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.SupplierRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.OriginalQuantity).GreaterThan(0m);
        RuleFor(x => x.UnitPrice).GreaterThan(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
