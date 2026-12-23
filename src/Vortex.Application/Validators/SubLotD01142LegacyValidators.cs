using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L734 Validators
public class CfdiExpenseInvoiceSearchLegacyRequestValidator : AbstractValidator<CfdiExpenseInvoiceSearchLegacyRequest>
{
    public CfdiExpenseInvoiceSearchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.CfdiInvoiceFolio)
                    || !string.IsNullOrWhiteSpace(x.CfdiUuid)
                    || (x.VendorId.HasValue && x.VendorId.Value > 0)
                    || !string.IsNullOrWhiteSpace(x.VendorRfc)
                    || !string.IsNullOrWhiteSpace(x.VendorName)
                    || x.StartDateUtc.HasValue
                    || x.EndDateUtc.HasValue)
            .WithMessage("Debe proporcionar al menos un criterio de búsqueda para consultar comprobantes CFDI.");
    }
}

public class ReconcileCfdiWithExpensesLegacyRequestValidator : AbstractValidator<ReconcileCfdiWithExpensesLegacyRequest>
{
    public ReconcileCfdiWithExpensesLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CfdiInvoiceFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.CfdiUuid).NotEmpty().MaximumLength(80);
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("Debe seleccionar un proveedor válido.");
        RuleFor(x => x.VendorRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CfdiNetAmount).GreaterThan(0);
        RuleFor(x => x.TolerancePercent).InclusiveBetween(0m, 100m);
        RuleFor(x => x.Expenses).NotEmpty().WithMessage("Debe incluir al menos un gasto a conciliar.");
        RuleForEach(x => x.Expenses).ChildRules(item =>
        {
            item.RuleFor(i => i.LiquidationFolio).NotEmpty().MaximumLength(60);
            item.RuleFor(i => i.ExpenseAmount).GreaterThan(0);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class DeleteCfdiExpenseReconciliationLegacyRequestValidator : AbstractValidator<DeleteCfdiExpenseReconciliationLegacyRequest>
{
    public DeleteCfdiExpenseReconciliationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x)
            .Must(x => x.DeleteAllForCfdi ? !string.IsNullOrWhiteSpace(x.CfdiUuid) : (x.LinkRecordId.HasValue && x.LinkRecordId.Value > 0))
            .WithMessage("Debe especificar LinkRecordId o CfdiUuid cuando DeleteAllForCfdi es verdadero.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L735 Validators
public class FuelPeriodCxPReconciliationFilterRequestValidator : AbstractValidator<FuelPeriodCxPReconciliationFilterRequest>
{
    public FuelPeriodCxPReconciliationFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class ExecuteFuelPeriodCxPReconciliationRequestValidator : AbstractValidator<ExecuteFuelPeriodCxPReconciliationRequest>
{
    public ExecuteFuelPeriodCxPReconciliationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReconciliationFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VendorId).GreaterThan(0);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PeriodEndDateUtc).GreaterThanOrEqualTo(x => x.PeriodStartDateUtc);
        RuleFor(x => x.TotalInvoicedLiters).GreaterThan(0);
        RuleFor(x => x.TotalInvoicedAmount).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ApproveFuelPeriodCxPReconciliationRequestValidator : AbstractValidator<ApproveFuelPeriodCxPReconciliationRequest>
{
    public ApproveFuelPeriodCxPReconciliationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReconciliationId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L736 Validators
public class IaveTollReconciliationFilterRequestValidator : AbstractValidator<IaveTollReconciliationFilterRequest>
{
    public IaveTollReconciliationFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class ReconcileIaveCrossingMatchRequestValidator : AbstractValidator<ReconcileIaveCrossingMatchRequest>
{
    public ReconcileIaveCrossingMatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.IaveTagTransactionId).GreaterThan(0);
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ExpectedAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ChargeIaveCrossingToOperatorRequestValidator : AbstractValidator<ChargeIaveCrossingToOperatorRequest>
{
    public ChargeIaveCrossingToOperatorRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.IaveTagTransactionId).GreaterThan(0);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ChargeAmount).GreaterThan(0);
        RuleFor(x => x.Notes).NotEmpty().MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdateIaveCrossingBoothOrAmountRequestValidator : AbstractValidator<UpdateIaveCrossingBoothOrAmountRequest>
{
    public UpdateIaveCrossingBoothOrAmountRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.IaveTagTransactionId).GreaterThan(0);
        RuleFor(x => x)
            .Must(x => x.NewDebitedAmount.HasValue || !string.IsNullOrWhiteSpace(x.NewTollBoothName))
            .WithMessage("Debe especificar un nuevo importe o nombre de caseta.");
        RuleFor(x => x.NewDebitedAmount).GreaterThan(0).When(x => x.NewDebitedAmount.HasValue);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class CancelIaveCrossingReconciliationRequestValidator : AbstractValidator<CancelIaveCrossingReconciliationRequest>
{
    public CancelIaveCrossingReconciliationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MatchRecordId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AutoReconcileIaveCrossingsRequestValidator : AbstractValidator<AutoReconcileIaveCrossingsRequest>
{
    public AutoReconcileIaveCrossingsRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ToleranceAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L737 Validators
public class CreditNotePayableFilterRequestValidator : AbstractValidator<CreditNotePayableFilterRequest>
{
    public CreditNotePayableFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class ApplyCreditNoteToPayableInvoiceRequestValidator : AbstractValidator<ApplyCreditNoteToPayableInvoiceRequest>
{
    public ApplyCreditNoteToPayableInvoiceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CreditNoteId).GreaterThan(0);
        RuleFor(x => x.CreditNoteFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SupplierId).GreaterThan(0);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PayableInvoiceId).GreaterThan(0);
        RuleFor(x => x.PayableInvoiceFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AppliedAmount).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class DeleteCreditNotePayableApplicationRequestValidator : AbstractValidator<DeleteCreditNotePayableApplicationRequest>
{
    public DeleteCreditNotePayableApplicationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ApplicationId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L738 Validators
public class SupervisorUnitsUniverseFilterRequestValidator : AbstractValidator<SupervisorUnitsUniverseFilterRequest>
{
    public SupervisorUnitsUniverseFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SupervisorId).GreaterThan(0);
    }
}

public class AssignSupervisorTractorCellRequestValidator : AbstractValidator<AssignSupervisorTractorCellRequest>
{
    public AssignSupervisorTractorCellRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SupervisorId).GreaterThan(0);
        RuleFor(x => x.SupervisorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CellCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TractorPlate).NotEmpty().MaximumLength(30);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class RemoveSupervisorTractorCellRequestValidator : AbstractValidator<RemoveSupervisorTractorCellRequest>
{
    public RemoveSupervisorTractorCellRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L739 Validators
public class CorporateCardStatementFilterRequestValidator : AbstractValidator<CorporateCardStatementFilterRequest>
{
    public CorporateCardStatementFilterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class RegisterCorporateCardStatementLineRequestValidator : AbstractValidator<RegisterCorporateCardStatementLineRequest>
{
    public RegisterCorporateCardStatementLineRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CorporateExpenseCardId).GreaterThan(0);
        RuleFor(x => x.StatementPeriod).NotEmpty().MaximumLength(20);
        RuleFor(x => x.MerchantName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.AuthorizationCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ChargedAmount).GreaterThan(0);
        RuleFor(x => x.CurrencyCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ReconcileCorporateCardStatementLineRequestValidator : AbstractValidator<ReconcileCorporateCardStatementLineRequest>
{
    public ReconcileCorporateCardStatementLineRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.StatementLineId).GreaterThan(0);
        RuleFor(x => x.MatchedExpenseFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.MatchedExpenseAmount).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
