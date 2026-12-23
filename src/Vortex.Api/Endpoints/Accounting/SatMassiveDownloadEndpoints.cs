using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Accounting;

public static class SatMassiveDownloadEndpoints
{
    public static RouteGroupBuilder MapSatMassiveDownloadRoutes(this RouteGroupBuilder fiscalAuditGroup)
    {
        fiscalAuditGroup.MapPost("/sat/massive-download/authenticate", async (
            SatFielCredentials credentials,
            ISatMassiveDownloadClient satClient,
            CancellationToken ct) =>
        {
            var result = await satClient.AuthenticateAsync(credentials, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).RequireAuthorization().WithName("SatMassiveDownload_Authenticate");

        fiscalAuditGroup.MapPost("/sat/massive-download/submit", async (
            SatMassiveDownloadSubmitRequest request,
            ISatMassiveDownloadOrchestrator orchestrator,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            if (tenantContext.CurrentCompanyId <= 0)
                return Results.BadRequest(Result.Failure("Empresa requerida en contexto tenant.", "INVALID_TENANT_ID"));

            string actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await orchestrator.SubmitAndTrackAsync(tenantContext.CurrentCompanyId, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).RequireAuthorization().WithName("SatMassiveDownload_Submit");

        fiscalAuditGroup.MapPost("/sat/massive-download/{id:int}/verify", async (
            int id,
            SatFielCredentials credentials,
            ISatMassiveDownloadOrchestrator orchestrator,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            if (tenantContext.CurrentCompanyId <= 0)
                return Results.BadRequest(Result.Failure("Empresa requerida en contexto tenant.", "INVALID_TENANT_ID"));

            string actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await orchestrator.VerifyAndSyncAsync(tenantContext.CurrentCompanyId, id, credentials, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).RequireAuthorization().WithName("SatMassiveDownload_Verify");

        fiscalAuditGroup.MapPost("/sat/massive-download/{id:int}/download-and-import", async (
            int id,
            SatFielCredentials credentials,
            ISatMassiveDownloadOrchestrator orchestrator,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            if (tenantContext.CurrentCompanyId <= 0)
                return Results.BadRequest(Result.Failure("Empresa requerida en contexto tenant.", "INVALID_TENANT_ID"));

            string actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await orchestrator.DownloadAndImportPackagesAsync(tenantContext.CurrentCompanyId, id, credentials, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).RequireAuthorization().WithName("SatMassiveDownload_DownloadAndImport");

        return fiscalAuditGroup;
    }
}
