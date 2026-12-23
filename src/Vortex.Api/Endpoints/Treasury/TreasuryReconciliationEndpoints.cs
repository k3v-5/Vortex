using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryReconciliationEndpoints
{
    public static IEndpointRouteBuilder MapTreasuryReconciliationEndpoints(this IEndpointRouteBuilder app)
    {
        var treasuryReconciliationGroup = app.MapGroup("/api/v1/treasury-reconciliation").WithTags("Tesorería, Conciliación Bancaria e Incapacidades Médicas IMSS");

        treasuryReconciliationGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTreasurySummaryKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetKpis");

        treasuryReconciliationGroup.MapGet("/accounts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetBankAccountsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetBankAccounts");

        treasuryReconciliationGroup.MapPost("/accounts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            CreateCorporateBankAccountRequest request,
            IValidator<CreateCorporateBankAccountRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateBankAccountAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury-reconciliation/accounts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_CreateBankAccount");

        treasuryReconciliationGroup.MapPut("/accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            UpdateCorporateBankAccountRequest request,
            IValidator<UpdateCorporateBankAccountRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.Id)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con el cuerpo de la petición." });

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateBankAccountAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_UpdateBankAccount");

        treasuryReconciliationGroup.MapGet("/movements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? accountId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetBankMovementsAsync(cid, accountId, fromDate, toDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetBankMovements");

        treasuryReconciliationGroup.MapPost("/movements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            RegisterBankMovementRequest request,
            IValidator<RegisterBankMovementRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateBankMovementAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury-reconciliation/movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_RegisterBankMovement");

        treasuryReconciliationGroup.MapPost("/transfers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            TransferBetweenAccountsRequest request,
            IValidator<TransferBetweenAccountsRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.TransferBetweenAccountsAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_TransferBetweenAccounts");

        treasuryReconciliationGroup.MapGet("/reconciliation-batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? accountId,
            [FromQuery] int? fiscalYear,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetReconciliationBatchesAsync(cid, accountId, fiscalYear, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetReconciliationBatches");

        treasuryReconciliationGroup.MapPost("/reconciliation-batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            CreateReconciliationBatchRequest request,
            IValidator<CreateReconciliationBatchRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateReconciliationBatchAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury-reconciliation/reconciliation-batches/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_CreateReconciliationBatch");

        treasuryReconciliationGroup.MapPost("/reconciliation-batches/{id:int}/approve", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ApproveReconciliationBatchRequest request,
            IValidator<ApproveReconciliationBatchRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.BatchId)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con el lote a aprobar." });

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ApproveReconciliationBatchAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_ApproveReconciliationBatch");

        treasuryReconciliationGroup.MapPost("/reconciliation-batches/{id:int}/match", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            MatchBankMovementsRequest request,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.BatchId)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con el lote de coincidencia." });

            var result = await service.MatchBankMovementsAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { matched = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_MatchBankMovements");

        treasuryReconciliationGroup.MapGet("/cash-flow", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCashFlowBudgetsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetCashFlow");

        treasuryReconciliationGroup.MapPost("/cash-flow", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            UpsertCashFlowBudgetRequest request,
            IValidator<UpsertCashFlowBudgetRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateCashFlowBudgetAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_UpsertCashFlowBudget");

        treasuryReconciliationGroup.MapGet("/layouts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTreasuryLayoutsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetTreasuryLayouts");

        treasuryReconciliationGroup.MapPost("/layouts/generate", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            GenerateTreasuryDispersalLayoutRequest request,
            IValidator<GenerateTreasuryDispersalLayoutRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.GenerateTreasuryLayoutAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury-reconciliation/layouts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GenerateTreasuryLayout");

        treasuryReconciliationGroup.MapPost("/layouts/{id:int}/disperse", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            DisperseTreasuryLayoutRequest request,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.LayoutBatchId)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con el layout a dispersar." });

            var result = await service.DisperseTreasuryLayoutAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_DisperseTreasuryLayout");

        treasuryReconciliationGroup.MapGet("/disabilities", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? employeeId,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetWorkerDisabilitiesAsync(cid, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_GetWorkerDisabilities");

        treasuryReconciliationGroup.MapPost("/disabilities", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            RegisterWorkerDisabilityRequest request,
            IValidator<RegisterWorkerDisabilityRequest> validator,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateWorkerDisabilityAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury-reconciliation/disabilities/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_RegisterWorkerDisability");

        treasuryReconciliationGroup.MapPost("/disabilities/{id:int}/sua", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            RegisterSuaDisabilityIncidentRequest request,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.DisabilityId)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con la incapacidad." });

            var result = await service.CreateSuaDisabilityIncidentAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_RegisterSuaDisabilityIncident");

        treasuryReconciliationGroup.MapPost("/movements/{id:int}/link-trip", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            LinkDepositToTripRequest request,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.MovementId)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con el movimiento." });

            var result = await service.LinkDepositToTripAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_LinkDepositToTrip");

        treasuryReconciliationGroup.MapPost("/movements/{id:int}/authorize-pension", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            AuthorizePensionDisbursementRequest request,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.MovementId)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con el movimiento de pensión." });

            var result = await service.AuthorizePensionDisbursementAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_AuthorizePensionDisbursement");

        treasuryReconciliationGroup.MapPost("/movements/{id:int}/resolve-spei", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ResolveSpeiReturnRequest request,
            ITenantContext tenantContext, ITreasuryReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (id != request.MovementId)
                return Results.BadRequest(new { error = "El identificador de ruta no coincide con el movimiento SPEI." });

            var result = await service.ResolveSpeiReturnAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TreasuryReconciliation_ResolveSpeiReturn");

        MapIncapacidadesTrabajadorLegacyParity(treasuryReconciliationGroup);
        MapTreasuryLayoutD01103LegacyParity(treasuryReconciliationGroup);
        TreasuryReconciliationEndpointsD01116ViaticosParity.Map(treasuryReconciliationGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
