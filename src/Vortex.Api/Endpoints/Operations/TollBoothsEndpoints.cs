using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class TollBoothsEndpoints
{
    public static IEndpointRouteBuilder MapTollBoothsEndpoints(this IEndpointRouteBuilder app)
    {
        var tollBoothGroup = app.MapGroup("/api/v1/toll-booths-iave").WithTags("Toll Booths & IAVE Tags");

        tollBoothGroup.MapGet("/dashboard", async (int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardMetricsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_GetDashboardMetrics");

        tollBoothGroup.MapGet("/booths", async (int? companyId, string? search, string? concessionaire, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetTollBoothsAsync(ResolveCompanyId(companyId, tenantContext), search, concessionaire, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_GetBooths");

        tollBoothGroup.MapGet("/booths/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetTollBoothByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TollBooths_GetBoothById");

        tollBoothGroup.MapPost("/booths", async (CreateTollBoothMasterDto dto, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.CreateTollBoothAsync(dto, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/toll-booths-iave/booths/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_CreateBooth");

        tollBoothGroup.MapPut("/booths/{id:int}", async (int id, UpdateTollBoothMasterDto dto, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.UpdateTollBoothAsync(id, dto, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_UpdateBooth");

        tollBoothGroup.MapGet("/transactions", async (int? companyId, string? status, string? tagNumber, string? unitNumber, DateTime? fromUtc, DateTime? toUtc, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetTagTransactionsAsync(ResolveCompanyId(companyId, tenantContext), status, tagNumber, unitNumber, fromUtc, toUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_GetTransactions");

        tollBoothGroup.MapPost("/transactions/batch-import", async (List<ImportIaveTagTransactionDto> transactions, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.ImportTagTransactionsBatchAsync(transactions, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { importedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_BatchImport");

        tollBoothGroup.MapPost("/transactions/{id:int}/authorize", async (int id, AuthorizeTollTransactionDto dto, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeTransactionAsync(id, dto, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_AuthorizeTransaction");

        tollBoothGroup.MapPost("/reconciliations/cfdi", async (ReconcileTollWithCfdiDto dto, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileWithCfdiAsync(dto, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_ReconcileWithCfdi");

        tollBoothGroup.MapGet("/reconciliations/cfdi", async (int? companyId, string? status, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetCfdiReconciliationsAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_GetCfdiReconciliations");

        tollBoothGroup.MapPost("/disputes", async (RegisterTollDisputeDto dto, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.CreateDisputeAsync(dto, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_RegisterDispute");

        tollBoothGroup.MapPost("/disputes/{id:int}/resolve", async (int id, ResolveTollDisputeDto dto, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.ResolveDisputeAsync(id, dto, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_ResolveDispute");

        tollBoothGroup.MapGet("/disputes", async (int? companyId, string? status, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetDisputesAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_GetDisputes");

        tollBoothGroup.MapPost("/liquidations/assign", async (AssignTollToTripLiquidationDto dto, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.AssignToTripLiquidationAsync(dto, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_AssignToLiquidation");

        tollBoothGroup.MapGet("/liquidations/{tripId:int}", async (int tripId, int? companyId, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetTripLiquidationAssignmentsAsync(tripId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_GetTripAssignments");

        tollBoothGroup.MapGet("/audit-logs", async (int? companyId, int? entityId, string? entityType, ITenantContext tenantContext, ITollBoothAndIaveService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditLogsAsync(ResolveCompanyId(companyId, tenantContext), entityId, entityType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollBooths_GetAuditLogs");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
