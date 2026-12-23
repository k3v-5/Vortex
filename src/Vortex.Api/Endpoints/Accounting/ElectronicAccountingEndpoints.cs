namespace Vortex.Api.Endpoints.Accounting;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Application.Features.ElectronicAccounting.Services;
using Vortex.Application.Tenancy;
using Vortex.Api.Extensions;

public static partial class ElectronicAccountingEndpoints
{
    public static IEndpointRouteBuilder MapElectronicAccountingEndpoints(this IEndpointRouteBuilder app)
    {
        var electronicAccountingGroup = app.MapGroup("/api/v1/accounting/electronic")
            .WithTags("Electronic Accounting");

        electronicAccountingGroup.MapPost("/accounts", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateAccountingAccountRequest request,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, request.CompanyId, tenantContext);
            var reqWithCid = request with { CompanyId = cid };
            var result = await service.CreateAccountAsync(reqWithCid, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_CreateAccount");

        electronicAccountingGroup.MapGet("/accounts", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, 0, tenantContext);
            var result = await service.GetAccountsAsync(cid, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_GetAccounts");

        electronicAccountingGroup.MapPost("/vouchers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateJournalVoucherRequest request,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, request.CompanyId, tenantContext);
            var reqWithCid = request with { CompanyId = cid };
            var result = await service.CreateJournalVoucherAsync(reqWithCid, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_CreateJournalVoucher");

        electronicAccountingGroup.MapGet("/vouchers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromQuery] int? periodNumber,
            [FromQuery] string? voucherType,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, 0, tenantContext);
            var result = await service.GetJournalVouchersAsync(cid, fiscalYear, periodNumber, voucherType, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_GetJournalVouchers");

        electronicAccountingGroup.MapGet("/vouchers/{id:int}", async (
            int id,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetJournalVoucherByIdAsync(id, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_GetJournalVoucherById");

        electronicAccountingGroup.MapPost("/periods/status", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ChangeAccountingPeriodStatusRequest request,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, request.CompanyId, tenantContext);
            var reqWithCid = request with { CompanyId = cid };
            var result = await service.ChangePeriodStatusAsync(reqWithCid, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_ChangePeriodStatus");

        electronicAccountingGroup.MapGet("/periods", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? fiscalYear,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, 0, tenantContext);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetPeriodsAsync(cid, year, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_GetPeriods");

        electronicAccountingGroup.MapGet("/trial-balance", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromQuery] int? periodNumber,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, 0, tenantContext);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var period = periodNumber ?? DateTime.UtcNow.Month;
            var result = await service.GetTrialBalanceAsync(cid, year, period, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_GetTrialBalance");

        electronicAccountingGroup.MapPost("/sat-xml", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            GenerateSatXmlRequest request,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, request.CompanyId, tenantContext);
            var reqWithCid = request with { CompanyId = cid };
            var result = await service.GenerateSatXmlAsync(reqWithCid, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_GenerateSatXml");

        electronicAccountingGroup.MapGet("/sat-xml", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? fiscalYear,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, 0, tenantContext);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetSatXmlBatchesAsync(cid, year, ct);
            return result.ToHttpResult();
        }).WithName("Accounting_GetSatXmlBatches");

        electronicAccountingGroup.MapGet("/summary", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? fiscalYear,
            ITenantContext tenantContext, IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, 0, tenantContext);
            var year = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetSummaryAsync(cid, year, ct);
            return Results.Ok(result);
        }).WithName("Accounting_GetSummary");

        MapAccountsLegacyParity(electronicAccountingGroup);
        electronicAccountingGroup.MapElectronicAccountingIncomeStatementLegacyEndpoints();
        MapD01192TrialBalanceReportsLegacyParity(electronicAccountingGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int fallbackCid, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (fallbackCid > 0 ? fallbackCid : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1));
}
