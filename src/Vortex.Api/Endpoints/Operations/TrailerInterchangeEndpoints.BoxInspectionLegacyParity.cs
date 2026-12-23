using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrailerInterchangeEndpoints
{
    private static void MapBoxInspectionLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/box-inspections/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBoxInspectionCatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_GetLegacyBoxInspectionCatalogs");

        group.MapGet("/legacy/box-inspections", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListBoxInspectionsLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_ListLegacyBoxInspections");

        group.MapGet("/legacy/box-inspections/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBoxInspectionByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("TrailerInterchange_GetLegacyBoxInspectionById");

        group.MapPost("/legacy/box-inspections", async (
            [FromBody] SaveTrailerBoxInspectionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveBoxInspectionLegacyAsync(cid, request with { CompanyId = cid }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_SaveLegacyBoxInspection");

        group.MapDelete("/legacy/box-inspections/{id:int}/slots/{sectionReference}/{positionNumber:int}", async (
            int id,
            string sectionReference,
            int positionNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteBoxInspectionSlotMediaLegacyAsync(cid, id, sectionReference, positionNumber, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_DeleteLegacyBoxInspectionSlotMedia");

        group.MapDelete("/legacy/box-inspections/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteBoxInspectionLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_DeleteLegacyBoxInspection");
    }
}
