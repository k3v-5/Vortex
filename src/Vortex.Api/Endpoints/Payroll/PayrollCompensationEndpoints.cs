using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollCompensationEndpoints
{
    public static IEndpointRouteBuilder MapPayrollCompensationEndpoints(this IEndpointRouteBuilder app)
    {
        var payrollCompGroup = app.MapGroup("/api/v1/payroll-compensation").WithTags("PayrollCompensation");

        payrollCompGroup.MapGet("/kpi-summary", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpiSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_GetKpis");

        payrollCompGroup.MapGet("/bonuses/batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var p = page > 0 ? page : 1;
            var ps = pageSize > 0 ? pageSize : 20;
            var result = await service.GetBonusBatchesAsync(cid, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetBonusBatches");

        payrollCompGroup.MapGet("/bonuses/receipts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? batchId,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var p = page > 0 ? page : 1;
            var ps = pageSize > 0 ? pageSize : 50;
            var result = await service.GetBonusReceiptsAsync(cid, batchId, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetBonusReceipts");

        payrollCompGroup.MapPost("/bonuses/calculate", async (
            [FromBody] CalculateBonusBatchRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CalculateBonusBatchRequest> validator,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CalculateAnnualBonusBatchAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-compensation/bonuses/batches/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_CalculateBonusBatch");

        payrollCompGroup.MapPost("/bonuses/batches/{id:int}/authorize", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? authorizedBy,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var approver = authorizedBy ?? "GERENCIA_NOMINA";
            var result = await service.AuthorizeAnnualBonusBatchAsync(cid, id, approver, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_AuthorizeBonusBatch");

        payrollCompGroup.MapPost("/bonuses/batches/{id:int}/stamp", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.StampAnnualBonusBatchAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_StampBonusBatch");

        payrollCompGroup.MapPut("/bonuses/receipts/{id:int}/adjust", async (
            int id,
            [FromBody] AdjustBonusReceiptRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<AdjustBonusReceiptRequest> validator,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AdjustBonusReceiptAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_AdjustBonusReceipt");

        payrollCompGroup.MapGet("/severance/settlements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var p = page > 0 ? page : 1;
            var ps = pageSize > 0 ? pageSize : 20;
            var result = await service.GetSeveranceSettlementsAsync(cid, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetSeveranceSettlements");

        payrollCompGroup.MapPost("/severance/calculate", async (
            [FromBody] CalculateSeveranceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CalculateSeveranceRequest> validator,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CalculateSeveranceSettlementAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-compensation/severance/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_CalculateSeverance");

        payrollCompGroup.MapPost("/severance/settlements/{id:int}/approve", async (
            int id,
            [FromBody] ApproveSeveranceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<ApproveSeveranceRequest> validator,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ApproveSeveranceSettlementAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_ApproveSeverance");

        payrollCompGroup.MapPost("/severance/settlements/{id:int}/disperse", async (
            int id,
            [FromBody] DisperseSeveranceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DisperseSeveranceSettlementAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DisperseSeverance");

        payrollCompGroup.MapGet("/deductions/scheduled", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var p = page > 0 ? page : 1;
            var ps = pageSize > 0 ? pageSize : 20;
            var result = await service.GetScheduledDeductionsAsync(cid, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetScheduledDeductions");

        payrollCompGroup.MapPut("/deductions/scheduled/{id:int}/balance", async (
            int id,
            [FromBody] UpdateDeductionBalanceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.UpdateDeductionBalanceAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_UpdateDeductionBalance");

        payrollCompGroup.MapGet("/retentions/alimony", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var p = page > 0 ? page : 1;
            var ps = pageSize > 0 ? pageSize : 20;
            var result = await service.GetAlimonyRetentionsAsync(cid, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetAlimonyRetentions");

        payrollCompGroup.MapPost("/retentions/alimony", async (
            [FromBody] CreateAlimonyRetentionRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateAlimonyRetentionRequest> validator,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAlimonyRetentionAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-compensation/retentions/alimony/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_CreateAlimonyRetention");

        payrollCompGroup.MapGet("/fonacot/credits", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var p = page > 0 ? page : 1;
            var ps = pageSize > 0 ? pageSize : 20;
            var result = await service.GetFonacotCreditsAsync(cid, p, ps, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetFonacotCredits");

        payrollCompGroup.MapPost("/fonacot/import-layout", async (
            [FromBody] ImportFonacotLayoutRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<ImportFonacotLayoutRequest> validator,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ImportFonacotLayoutAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { importedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_ImportFonacotLayout");

        payrollCompGroup.MapGet("/seniority-matrix", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetSeniorityMatrixAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetSeniorityMatrix");

        payrollCompGroup.MapPayrollCompensationLegacyDeductionsParity();
        payrollCompGroup.MapPayrollGroupDeductionsAndAnnualCollectionParity();
        payrollCompGroup.MapPayrollTraineeSchoolConceptsLegacyEndpoints();
        payrollCompGroup.MapPayrollAguinaldoTreasuryAndBonusesLegacyParity();
        payrollCompGroup.MapPayrollCatalogAndDeductionsLegacyParity();
        payrollCompGroup.MapPayrollFiniquitoTreasuryAndTaxLegacyParity();
        payrollCompGroup.MapPayrollPerceptionsAndPeriodsLegacyParity();
        payrollCompGroup.MapPayrollBenefitsProvisionsAndWorkspacesLegacyParity();
        payrollCompGroup.MapPayrollReceiptEditorLegacyParity();
        payrollCompGroup.MapPayrollSpecialReceiptsLegacyParity();
        payrollCompGroup.MapPayrollUsaAndStatutoryTablesLegacyParity();
        payrollCompGroup.MapPayrollTaxAndGeneralTreasuryLegacyParity();
        payrollCompGroup.MapPayrollUmaUmiAndPeriodTypeLegacyParity();
        payrollCompGroup.MapPayrollSimpleMinimumWageLegacyParity();
        MapMinimumWageV2LegacyParity(payrollCompGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
