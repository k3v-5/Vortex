using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertExtraordinaryExpenseApprovalLegacyRequestValidator : AbstractValidator<UpsertExtraordinaryExpenseApprovalLegacyRequest>
{
    public UpsertExtraordinaryExpenseApprovalLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExpenseConceptId).GreaterThan(0);
        RuleFor(x => x.ExpenseConceptName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.OriginCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.RequestedAmount).GreaterThan(0m);
    }
}

public sealed class AuthorizeExtraordinaryExpensesBatchLegacyRequestValidator : AbstractValidator<AuthorizeExtraordinaryExpensesBatchLegacyRequest>
{
    public AuthorizeExtraordinaryExpensesBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExpenseIds).NotEmpty();
    }
}

public sealed class UpsertWarehouseRecoveryEntryLegacyRequestValidator : AbstractValidator<UpsertWarehouseRecoveryEntryLegacyRequest>
{
    public UpsertWarehouseRecoveryEntryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ArticleDescription).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Quantity).GreaterThan(0m);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertExtraordinaryExpenseForReceiptLegacyRequestValidator : AbstractValidator<UpsertExtraordinaryExpenseForReceiptLegacyRequest>
{
    public UpsertExtraordinaryExpenseForReceiptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExpenseTypeId).GreaterThan(0);
        RuleFor(x => x.ExpenseTypeName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public sealed class GenerateExtraordinaryExpenseReceiptLegacyRequestValidator : AbstractValidator<GenerateExtraordinaryExpenseReceiptLegacyRequest>
{
    public GenerateExtraordinaryExpenseReceiptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExpenseIds).NotEmpty();
    }
}

public sealed class SaveDynamicReportChartConfigLegacyRequestValidator : AbstractValidator<SaveDynamicReportChartConfigLegacyRequest>
{
    public SaveDynamicReportChartConfigLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReportGeneratorId).GreaterThan(0);
        RuleFor(x => x.ChartTitle).NotEmpty().MaximumLength(160);
        RuleFor(x => x.ChartType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Dimension).Must(d => d is "2D" or "3D");
        RuleFor(x => x.XAxisColumns).NotEmpty().MaximumLength(200);
        RuleFor(x => x.YAxisColumns).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpsertExecutiveKpiChartSeriesLegacyRequestValidator : AbstractValidator<UpsertExecutiveKpiChartSeriesLegacyRequest>
{
    public UpsertExecutiveKpiChartSeriesLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.StoredProcedureKey).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ChartTitle).NotEmpty().MaximumLength(160);
        RuleFor(x => x.CategoryLabel).NotEmpty().MaximumLength(120);
        RuleFor(x => x.SeriesName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.CurrencyCode).NotEmpty().MaximumLength(10);
    }
}

public sealed class AssignKpiChartsToUserLegacyRequestValidator : AbstractValidator<AssignKpiChartsToUserLegacyRequest>
{
    public AssignKpiChartsToUserLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TargetUserId).GreaterThan(0);
        RuleFor(x => x.TargetUserName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Charts).NotEmpty();
    }
}

public sealed class UnassignKpiChartsFromUserLegacyRequestValidator : AbstractValidator<UnassignKpiChartsFromUserLegacyRequest>
{
    public UnassignKpiChartsFromUserLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TargetUserId).GreaterThan(0);
        RuleFor(x => x.KpiChartIds).NotEmpty();
    }
}
