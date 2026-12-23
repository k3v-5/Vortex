using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.BorderCrossing;

public static class InternationalDispatchEndpoints
{
    public static IEndpointRouteBuilder MapInternationalDispatchEndpoints(this IEndpointRouteBuilder app)
    {
        var internationalDispatchGroup = app.MapGroup("/api/v1/international-dispatch")
            .WithTags("International Dispatch & Customs Crossing");

        internationalDispatchGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_GetSummary");

        internationalDispatchGroup.MapGet("/crossings", async (
            int? companyId,
            string? filter,
            TransferCrossingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            ITenantContext tenantContext, IInternationalDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCrossingsAsync(cid, filter, status, startDate, endDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_GetCrossings");

        internationalDispatchGroup.MapGet("/crossings/{id:int}", async (int id, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.GetCrossingByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("InternationalDispatch_GetCrossingById");

        internationalDispatchGroup.MapPost("/crossings", async (CreateTransferCrossingDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateCrossingAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-dispatch/crossings/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_CreateCrossing");

        internationalDispatchGroup.MapPut("/crossings/{id:int}/status", async (int id, UpdateTransferCrossingStatusDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID de la ruta no coincide con el payload.");
            var result = await service.UpdateCrossingStatusAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_UpdateCrossingStatus");

        internationalDispatchGroup.MapPost("/checkpoints", async (AddTransferCheckpointDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateCheckpointAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-dispatch/checkpoints/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_AddCheckpoint");

        internationalDispatchGroup.MapGet("/crossings/{crossingId:int}/checkpoints", async (int crossingId, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.GetCheckpointsByCrossingIdAsync(crossingId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_GetCheckpoints");

        internationalDispatchGroup.MapGet("/tariffs", async (int? companyId, string? bridge, ManeuverServiceType? serviceType, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTariffsAsync(cid, bridge, serviceType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_GetTariffs");

        internationalDispatchGroup.MapGet("/tariffs/{id:int}", async (int id, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.GetTariffByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("InternationalDispatch_GetTariffById");

        internationalDispatchGroup.MapPost("/tariffs", async (CreateBridgeCrossingTariffDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateTariffAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-dispatch/tariffs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_CreateTariff");

        internationalDispatchGroup.MapGet("/vouchers", async (
            int? companyId,
            string? filter,
            ManeuverVoucherStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            ITenantContext tenantContext, IInternationalDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetManeuverVouchersAsync(cid, filter, status, startDate, endDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_GetVouchers");

        internationalDispatchGroup.MapGet("/vouchers/{id:int}", async (int id, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.GetManeuverVoucherByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("InternationalDispatch_GetVoucherById");

        internationalDispatchGroup.MapPost("/vouchers", async (CreateCustomsManeuverVoucherDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateManeuverVoucherAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-dispatch/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_CreateVoucher");

        internationalDispatchGroup.MapPost("/vouchers/{id:int}/authorize", async (int id, AuthorizeManeuverVoucherDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            if (id != dto.VoucherId) return Results.BadRequest("El ID del voucher no coincide.");
            var result = await service.AuthorizeManeuverVoucherAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_AuthorizeVoucher");

        internationalDispatchGroup.MapPost("/vouchers/{id:int}/cancel", async (int id, CancelManeuverVoucherDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            if (id != dto.VoucherId) return Results.BadRequest("El ID del voucher no coincide.");
            var result = await service.CancelManeuverVoucherAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_CancelVoucher");

        internationalDispatchGroup.MapGet("/reconciliations", async (
            int? companyId,
            string? filter,
            VoucherReconciliationStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            ITenantContext tenantContext, IInternationalDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReconciliationsAsync(cid, filter, status, startDate, endDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_GetReconciliations");

        internationalDispatchGroup.MapPost("/reconciliations", async (CreateManeuverVoucherReconciliationDto dto, ITenantContext tenantContext, IInternationalDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateReconciliationAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-dispatch/reconciliations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("InternationalDispatch_CreateReconciliation");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
