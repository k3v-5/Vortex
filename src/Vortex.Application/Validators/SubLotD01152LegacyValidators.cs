using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L794 Validator
public class UpsertSatellitePatrimonialCustodyLegacyRequestValidator : AbstractValidator<UpsertSatellitePatrimonialCustodyLegacyRequest>
{
    public UpsertSatellitePatrimonialCustodyLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CustodyFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.BitacoraFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CustodianCompany).NotEmpty().MaximumLength(150);
        RuleFor(x => x.GuardianName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.GpsProvider).NotEmpty().MaximumLength(100);
        RuleFor(x => x.RouteOrigin).NotEmpty().MaximumLength(150);
        RuleFor(x => x.RouteDestination).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CustodyFee).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Status).NotEmpty().Must(s => s.Trim().ToUpperInvariant() is "ACTIVA" or "LIBERADA" or "INCIDENCIA");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L795 Validators
public class RegisterVehicleTransitDamageLegacyRequestValidator : AbstractValidator<RegisterVehicleTransitDamageLegacyRequest>
{
    public RegisterVehicleTransitDamageLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CorridorName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.OrderNumber).GreaterThan(0);
        RuleFor(x => x.BitacoraNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.VinCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DamageOrigin).NotEmpty().Must(o => o.Trim() is "Origen" or "Operativo");
        RuleFor(x => x.DamageArea).NotEmpty().MaximumLength(80);
        RuleFor(x => x.DamageType).NotEmpty().MaximumLength(80);
        RuleFor(x => x.DeductibleAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdateVehicleDamageCommentLegacyRequestValidator : AbstractValidator<UpdateVehicleDamageCommentLegacyRequest>
{
    public UpdateVehicleDamageCommentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DamageId).GreaterThan(0);
        RuleFor(x => x.SupervisorComments).NotEmpty().MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L796 Validator
public class SaveCrmExecutiveDashboardGoalLegacyRequestValidator : AbstractValidator<SaveCrmExecutiveDashboardGoalLegacyRequest>
{
    public SaveCrmExecutiveDashboardGoalLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.GoalYear).InclusiveBetween(2020, 2100);
        RuleFor(x => x.GoalMonth).InclusiveBetween(1, 12);
        RuleFor(x => x.MonthlySalesGoalAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MonthlyOpportunitiesTarget).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MonthlyProspectsTarget).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L797 Validators
public class CreateTreasuryDirectDepositLegacyRequestValidator : AbstractValidator<CreateTreasuryDirectDepositLegacyRequest>
{
    public CreateTreasuryDirectDepositLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BeneficiaryBankAccount).NotEmpty().MaximumLength(60);
        RuleFor(x => x.RequesterName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ExecuteTreasuryDirectDepositPaymentLegacyRequestValidator : AbstractValidator<ExecuteTreasuryDirectDepositPaymentLegacyRequest>
{
    public ExecuteTreasuryDirectDepositPaymentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class RegisterDirectDepositBankReferenceLegacyRequestValidator : AbstractValidator<RegisterDirectDepositBankReferenceLegacyRequest>
{
    public RegisterDirectDepositBankReferenceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestId).GreaterThan(0);
        RuleFor(x => x.ReferenceFolio).NotEmpty().MaximumLength(80);
        RuleFor(x => x.PaymentType).NotEmpty().Must(p => p.Trim().ToUpperInvariant() is "TRANSFERENCIA" or "CHEQUE");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L798 Validator
public class QueueApiFileDownloadLegacyRequestValidator : AbstractValidator<QueueApiFileDownloadLegacyRequest>
{
    public QueueApiFileDownloadLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestToken).NotEmpty().MaximumLength(120);
        RuleFor(x => x.SourceModule).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TargetBaseUrl).NotEmpty().MaximumLength(250);
        RuleFor(x => x.TenantVaultCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L799 Validators
public class SubmitSatBulkDownloadLegacyRequestValidator : AbstractValidator<SubmitSatBulkDownloadLegacyRequest>
{
    public SubmitSatBulkDownloadLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TaxpayerRfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.DownloadType).NotEmpty().Must(d => d.Trim() is "Emitidos" or "Recibidos");
        RuleFor(x => x.RequestKind).NotEmpty().Must(k => k.Trim() is "CFDI" or "Metadata");
        RuleFor(x => x.PeriodEndUtc).GreaterThanOrEqualTo(x => x.PeriodStartUtc);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class CompleteSatBulkDownloadLegacyRequestValidator : AbstractValidator<CompleteSatBulkDownloadLegacyRequest>
{
    public CompleteSatBulkDownloadLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestId).GreaterThan(0);
        RuleFor(x => x.Status).NotEmpty().Must(s => s.Trim().ToUpperInvariant() is "EN_PROCESO" or "TERMINADA" or "RECHAZADA");
        RuleFor(x => x.PackageCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CfdiCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
