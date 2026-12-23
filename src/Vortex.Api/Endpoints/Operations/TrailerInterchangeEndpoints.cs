using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrailerInterchangeEndpoints
{
    public static IEndpointRouteBuilder MapTrailerInterchangeEndpoints(this IEndpointRouteBuilder app)
    {
        var trailerInterchangeGroup = app.MapGroup("/api/v1/trailer-interchange").WithTags("TrailerInterchange");

        trailerInterchangeGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_GetSummary");

        trailerInterchangeGroup.MapGet("/interchanges", async (int? companyId, int? page, int? pageSize, string? search, string? type, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetInterchangesAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, search, type, ct);
            return Results.Ok(res);
        }).WithName("TrailerInterchange_GetInterchanges");

        trailerInterchangeGroup.MapGet("/interchanges/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetInterchangeByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("TrailerInterchange_GetInterchangeById");

        trailerInterchangeGroup.MapPost("/interchanges", async (CreateTrailerInterchangeDto dto, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.CreateInterchangeAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/trailer-interchange/interchanges/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_CreateInterchange");

        trailerInterchangeGroup.MapPost("/interchanges/{id:int}/close", async (int id, CloseTrailerInterchangeDto dto, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.CloseInterchangeAsync(dto with { InterchangeId = id }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_CloseInterchange");

        trailerInterchangeGroup.MapPost("/interchanges/{id:int}/damages", async (int id, AddTrailerDamageDto dto, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.CreateDamageAsync(dto with { TrailerInterchangeRecordId = id }, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/trailer-interchange/interchanges/{id}/damages/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_AddDamage");

        trailerInterchangeGroup.MapGet("/damages", async (int? companyId, int? page, int? pageSize, int? interchangeId, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetDamagesAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, interchangeId, ct);
            return Results.Ok(res);
        }).WithName("TrailerInterchange_GetDamages");

        trailerInterchangeGroup.MapGet("/lines", async (int? companyId, int? page, int? pageSize, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetTrailerLinesAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, ct);
            return Results.Ok(res);
        }).WithName("TrailerInterchange_GetTrailerLines");

        trailerInterchangeGroup.MapPost("/lines", async (CreateTrailerLineOwnerDto dto, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.CreateTrailerLineAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/trailer-interchange/lines/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_CreateTrailerLine");

        trailerInterchangeGroup.MapGet("/yard-movements", async (int? companyId, int? page, int? pageSize, string? trailerNumber, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetYardMovementsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, trailerNumber, ct);
            return Results.Ok(res);
        }).WithName("TrailerInterchange_GetYardMovements");

        trailerInterchangeGroup.MapPost("/yard-movements", async (RegisterYardMovementDto dto, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.CreateYardMovementAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/trailer-interchange/yard-movements/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_RegisterYardMovement");

        trailerInterchangeGroup.MapPost("/yard-movements/{id:int}/calculate-demurrage", async (int id, CalculateTrailerDemurrageDto dto, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.CalculateDemurrageAsync(dto with { MovementId = id }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_CalculateDemurrage");

        trailerInterchangeGroup.MapGet("/tractors", async (int? companyId, int? page, int? pageSize, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetAuthorizedTractorsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, ct);
            return Results.Ok(res);
        }).WithName("TrailerInterchange_GetAuthorizedTractors");

        trailerInterchangeGroup.MapPost("/tractors", async (RegisterAuthorizedTractorDto dto, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.CreateAuthorizedTractorAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/trailer-interchange/tractors/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_RegisterAuthorizedTractor");

        trailerInterchangeGroup.MapGet("/availability", async (int? companyId, ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var res = await service.GetTrailerAvailabilityAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return Results.Ok(res);
        }).WithName("TrailerInterchange_GetTrailerAvailability");

        MapInterchangeDamagesLegacyParity(trailerInterchangeGroup);
        MapBoxInspectionLegacyParityEndpoints(trailerInterchangeGroup);
        MapTrailerLinesLegacyParityEndpoints(trailerInterchangeGroup);
        MapForeignMovementsLegacyParityEndpoints(trailerInterchangeGroup);
        MapD01112ExchangeUnitsParity(trailerInterchangeGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
