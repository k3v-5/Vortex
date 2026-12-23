using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class EcmTelematicsEndpoints
{
    private static void MapLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/downloads", async (
            [FromBody] SaveEcmTelematicsDownloadLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveEcmTelematicsDownloadLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_SaveLegacyDownload");

        group.MapGet("/legacy/downloads/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.GetEcmTelematicsDownloadByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess && result.Value != null ? Results.Ok(result.Value) : Results.NotFound(new { error = "Descarga no encontrada." });
        }).WithName("EcmTelematics_GetLegacyDownloadById");

        group.MapDelete("/legacy/downloads/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.DeleteEcmTelematicsDownloadLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_DeleteLegacyDownload");

        group.MapPost("/legacy/downloads/links", async (
            [FromBody] LinkEcmDieselChargeLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.LinkEcmDieselChargeLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_LinkLegacyDieselCharge");

        group.MapDelete("/legacy/downloads/links/{linkId:int}", async (
            int linkId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.UnlinkEcmDieselChargeLegacyAsync(cid, linkId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_UnlinkLegacyDieselCharge");

        group.MapGet("/legacy/downloads/{downloadId:int}/links", async (
            int downloadId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.GetLinkedDieselChargesByDownloadIdLegacyAsync(cid, downloadId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_GetLinkedLegacyCharges");

        group.MapPost("/legacy/measurement-devices", async (
            [FromBody] SaveMeasurementDeviceLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveMeasurementDeviceLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_SaveLegacyMeasurementDevice");

        group.MapGet("/legacy/measurement-devices/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.GetMeasurementDeviceByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess && result.Value != null ? Results.Ok(result.Value) : Results.NotFound(new { error = "Dispositivo no encontrado." });
        }).WithName("EcmTelematics_GetLegacyMeasurementDeviceById");

        group.MapGet("/legacy/measurement-devices", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.GetMeasurementDevicesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_GetLegacyMeasurementDevices");

        group.MapDelete("/legacy/measurement-devices/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.DeleteMeasurementDeviceLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_DeleteLegacyMeasurementDevice");

        MapD0190GpsPositionLegacyParity(group);
    }
}
