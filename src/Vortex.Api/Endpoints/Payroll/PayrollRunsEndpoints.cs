using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Application.Features.PayrollRuns.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollRunsEndpoints
{
    public static IEndpointRouteBuilder MapPayrollRunsEndpoints(this IEndpointRouteBuilder app)
    {
        var payrollRunGroup = app.MapGroup("/api/v1/payroll-runs").WithTags("PayrollRuns");

        payrollRunGroup.MapGet("/kpi-summary", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpiSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_GetKpiSummary");

        payrollRunGroup.MapGet("/headers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            IPayrollRunService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPayrollRunsPagedAsync(cid, page, pageSize, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetHeadersPaged");

        payrollRunGroup.MapPost("/headers", async (
            [FromBody] CreatePayrollRunRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<CreatePayrollRunRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreatePayrollRunAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-runs/headers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_CreateHeader");

        payrollRunGroup.MapPost("/headers/{id:int}/calculate", async (
            int id,
            [FromBody] CalculatePayrollRunRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<CalculatePayrollRunRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var reqWithId = request with { RunHeaderId = id };
            var val = await validator.ValidateAsync(reqWithId, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CalculatePayrollRunAsync(cid, reqWithId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_Calculate");

        payrollRunGroup.MapPost("/headers/{id:int}/authorize", async (
            int id,
            [FromBody] AuthorizePayrollRunRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<AuthorizePayrollRunRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var reqWithId = request with { RunHeaderId = id };
            var val = await validator.ValidateAsync(reqWithId, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AuthorizePayrollRunAsync(cid, reqWithId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_Authorize");

        payrollRunGroup.MapPost("/headers/{id:int}/disperse", async (
            int id,
            [FromBody] DispersePayrollRunRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<DispersePayrollRunRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var reqWithId = request with { RunHeaderId = id };
            var val = await validator.ValidateAsync(reqWithId, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.DispersePayrollRunAsync(cid, reqWithId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_Disperse");

        payrollRunGroup.MapGet("/headers/{id:int}/receipts", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            IPayrollRunService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetReceiptsByRunPagedAsync(cid, id, page, pageSize, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetReceiptsPaged");

        payrollRunGroup.MapPost("/receipts/{id:int}/stamp", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.StampReceiptCfdiAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_StampReceipt");

        payrollRunGroup.MapGet("/variability", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromQuery] int fiscalYear = 2026,
            [FromQuery] int biMonth = 1,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 15,
            IPayrollRunService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetVariabilityRecordsPagedAsync(cid, fiscalYear, biMonth, page, pageSize, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetVariabilityPaged");

        payrollRunGroup.MapPost("/variability/calculate", async (
            [FromBody] CalculateVariabilityRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<CalculateVariabilityRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CalculateVariabilityAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_CalculateVariability");

        payrollRunGroup.MapGet("/confronta", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromQuery] int fiscalYear = 2026,
            [FromQuery] int month = 1,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 15,
            IPayrollRunService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetConfrontaPagedAsync(cid, fiscalYear, month, page, pageSize, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetConfrontaPaged");

        payrollRunGroup.MapPost("/confronta/import", async (
            [FromBody] ImportSuaConfrontaRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<ImportSuaConfrontaRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ImportSuaConfrontaAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { importedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_ImportConfronta");

        payrollRunGroup.MapGet("/state-tax-configs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetStateTaxConfigsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetStateTaxConfigs");

        payrollRunGroup.MapPost("/state-tax-configs", async (
            [FromBody] UpsertStateTaxConfigRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<UpsertStateTaxConfigRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateStateTaxConfigAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_UpsertStateTaxConfig");

        payrollRunGroup.MapGet("/cross-border/batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            IPayrollRunService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCrossBorderBatchesPagedAsync(cid, page, pageSize, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetCrossBorderBatchesPaged");

        payrollRunGroup.MapPost("/cross-border/batches", async (
            [FromBody] GenerateCrossBorderBatchRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<GenerateCrossBorderBatchRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.GenerateCrossBorderBatchAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-runs/cross-border/batches/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_GenerateCrossBorderBatch");

        payrollRunGroup.MapGet("/operator-bands", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetOperatorSalaryBandsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetOperatorSalaryBands");

        payrollRunGroup.MapPost("/operator-bands", async (
            [FromBody] UpsertOperatorSalaryBandRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IValidator<UpsertOperatorSalaryBandRequest> validator,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateOperatorSalaryBandAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollRuns_UpsertOperatorSalaryBand");

        payrollRunGroup.MapGet("/cost-centers/distribution", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IPayrollRunService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCostCenterDistributionAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("PayrollRuns_GetCostCenterDistribution");

        MapOperatorSalaryClassificationParity(payrollRunGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
