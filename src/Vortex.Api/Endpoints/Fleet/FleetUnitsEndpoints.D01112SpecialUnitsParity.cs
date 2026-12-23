using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01112SpecialUnitsParity(RouteGroupBuilder fleetUnitsGroup)
    {
        fleetUnitsGroup.MapGet("/legacy/master-profile/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetUnitMasterProfileAsync(cid, unitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_GetMasterProfile");

        fleetUnitsGroup.MapPost("/legacy/master-profile", async (
            [FromBody] SaveUnitMasterProfileLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.SaveUnitMasterProfileAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_SaveMasterProfile");

        fleetUnitsGroup.MapDelete("/legacy/master-profile/{unitId:int}/verifications/{category}/{periodNumber:int}", async (
            int unitId,
            string category,
            int periodNumber,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.ClearUnitVerificationPeriodAsync(cid, unitId, category, periodNumber, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_ClearVerificationPeriod");

        fleetUnitsGroup.MapGet("/legacy/landfill", async (
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.ListLandfillUnitsAsync(cid, search, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_ListLandfillUnits");

        fleetUnitsGroup.MapGet("/legacy/landfill/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetLandfillUnitByIdAsync(cid, unitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_GetLandfillUnit");

        fleetUnitsGroup.MapPost("/legacy/landfill", async (
            [FromBody] SaveUnitLandfillLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.SaveLandfillUnitAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_SaveLandfillUnit");

        fleetUnitsGroup.MapPost("/legacy/landfill/{unitId:int}/workshop-status", async (
            int unitId,
            [FromQuery] bool isInWorkshop,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.ToggleLandfillWorkshopStatusAsync(cid, unitId, isInWorkshop, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_ToggleLandfillWorkshop");

        fleetUnitsGroup.MapDelete("/legacy/landfill/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteLandfillUnitAsync(cid, unitId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_DeleteLandfillUnit");

        fleetUnitsGroup.MapDelete("/legacy/landfill/{unitId:int}/attachments/{attachmentId:int}", async (
            int unitId,
            int attachmentId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteLandfillUnitAttachmentAsync(cid, unitId, attachmentId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_DeleteLandfillAttachment");

        fleetUnitsGroup.MapGet("/legacy/cfdi-stamping/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetCfdiStampingUnitAsync(cid, unitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_GetCfdiStampingUnit");

        fleetUnitsGroup.MapPost("/legacy/cfdi-stamping", async (
            [FromBody] SaveUnitCfdiStampingLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.SaveCfdiStampingUnitAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_SaveCfdiStampingUnit");

        fleetUnitsGroup.MapDelete("/legacy/cfdi-stamping/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteCfdiStampingUnitAsync(cid, unitId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_DeleteCfdiStampingUnit");

        fleetUnitsGroup.MapGet("/legacy/general/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetUnitGeneralFuelProfileAsync(cid, unitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_GetGeneralFuelProfile");

        fleetUnitsGroup.MapPost("/legacy/general/{unitId:int}/fuel-efficiency", async (
            int unitId,
            [FromBody] SaveUnitGeneralFuelEfficiencyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSpecialModesLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.SaveUnitGeneralFuelEfficiencyAsync(request with { CompanyId = cid, UnitId = unitId, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01112_SaveGeneralFuelEfficiency");
    }
}
