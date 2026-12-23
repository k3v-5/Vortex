using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class ThirdPartyCarrierEndpoints
{
    private static void MapFleetOwnersSubSectionsParity(RouteGroupBuilder carrierGroup)
    {
        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}/additional-concepts", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOwnerAdditionalConceptsAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ListOwnerAdditionalConcepts");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/additional-concepts", async (
            int id, [FromBody] SaveFleetOwnerAdditionalConceptRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.AddOwnerAdditionalConceptAsync(cid, request with { FleetOwnerProfileId = id }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_AddOwnerAdditionalConcept");

        carrierGroup.MapDelete("/legacy/fleet-owners/additional-concepts/{conceptId:int}", async (
            int conceptId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteOwnerAdditionalConceptAsync(cid, conceptId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_DeleteOwnerAdditionalConcept");

        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}/local-trips", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOwnerLocalTripRatesAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ListOwnerLocalTrips");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/local-trips", async (
            int id, [FromBody] SaveFleetOwnerLocalTripRateRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.AddOwnerLocalTripRateAsync(cid, request with { FleetOwnerProfileId = id }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_AddOwnerLocalTrip");

        carrierGroup.MapDelete("/legacy/fleet-owners/local-trips/{localTripId:int}", async (
            int localTripId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteOwnerLocalTripRateAsync(cid, localTripId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_DeleteOwnerLocalTrip");

        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}/bank-accounts", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOwnerBankAccountsAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ListOwnerBankAccounts");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/bank-accounts", async (
            int id, [FromBody] SaveFleetOwnerBankAccountRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.AddOwnerBankAccountAsync(cid, request with { FleetOwnerProfileId = id }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_AddOwnerBankAccount");

        carrierGroup.MapDelete("/legacy/fleet-owners/bank-accounts/{accountId:int}", async (
            int accountId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteOwnerBankAccountAsync(cid, accountId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_DeleteOwnerBankAccount");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/csd/cer", async (
            int id, [FromBody] UploadFleetOwnerCsdFileRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.UploadOwnerCerAsync(cid, id, request, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_UploadOwnerCer");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/csd/key", async (
            int id, [FromBody] UploadFleetOwnerCsdFileRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.UploadOwnerKeyAsync(cid, id, request, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_UploadOwnerKey");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/csd/password", async (
            int id, [FromBody] SaveFleetOwnerCsdPasswordRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveOwnerCsdPasswordAsync(cid, id, request, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_SaveOwnerCsdPassword");

        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}/csd/download/{fileType}", async (
            int id, string fileType, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DownloadOwnerCsdFileAsync(cid, id, fileType, ct);
            return res.IsSuccess
                ? Results.File(res.Value.Bytes, "application/octet-stream", res.Value.FileName)
                : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_DownloadOwnerCsd");

        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}/templates", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOwnerTemplateLinksAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ListOwnerTemplates");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/templates", async (
            int id, [FromBody] AddFleetOwnerTemplateRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.AddOwnerTemplateLinkAsync(cid, request with { FleetOwnerProfileId = id }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_AddOwnerTemplate");

        carrierGroup.MapDelete("/legacy/fleet-owners/templates/{linkId:int}", async (
            int linkId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteOwnerTemplateLinkAsync(cid, linkId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_DeleteOwnerTemplate");

        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}/rules", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOwnerRulesAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ListOwnerRules");

        carrierGroup.MapPost("/legacy/fleet-owners/{id:int}/rules", async (
            int id, [FromBody] ToggleFleetOwnerRuleRequest request,
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ToggleOwnerRuleAsync(cid, id, request, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ToggleOwnerRule");

        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}/attachments", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOwnerAttachmentsAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ListOwnerAttachments");

        carrierGroup.MapDelete("/legacy/fleet-owners/attachments/{attachmentId:int}", async (
            int attachmentId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteOwnerAttachmentAsync(cid, attachmentId, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_DeleteOwnerAttachment");
    }
}
