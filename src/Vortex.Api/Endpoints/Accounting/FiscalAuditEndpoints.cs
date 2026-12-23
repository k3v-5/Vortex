using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Accounting;

public static class FiscalAuditEndpoints
{
    public static IEndpointRouteBuilder MapFiscalAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var fiscalAuditGroup = app.MapGroup("/api/v1/fiscal-audit").WithTags("Auditoría Fiscal y Conciliación SAT");

        fiscalAuditGroup.MapGet("/download-requests", async (
            int? companyId,
            IFiscalAuditService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            var result = await service.GetDownloadRequestsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSatDownloadRequests");

        fiscalAuditGroup.MapPost("/download-requests", async (
            CreateSatDownloadRequestCommand command,
            IValidator<CreateSatDownloadRequestCommand> validator,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(command, ct);
            if (!val.IsValid)
                return Results.BadRequest(Result<SatDownloadRequestDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage))));

            var result = await service.CreateDownloadRequestAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CreateSatDownloadRequest");

        fiscalAuditGroup.MapGet("/metadata", async (
            int? companyId,
            int? year,
            int? month,
            string? rfc,
            string? satStatus,
            IFiscalAuditService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            var result = await service.GetMetadataRecordsAsync(cid, year, month, rfc, satStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSatMetadataRecords");

        fiscalAuditGroup.MapPost("/metadata/import", async (
            ImportMetadataPackageCommand command,
            IValidator<ImportMetadataPackageCommand> validator,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(command, ct);
            if (!val.IsValid)
                return Results.BadRequest(Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage))));

            var result = await service.ImportMetadataPackageAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ImportSatMetadataPackage");

        fiscalAuditGroup.MapPost("/reconciliations/run", async (
            RunFiscalReconciliationCommand command,
            IValidator<RunFiscalReconciliationCommand> validator,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(command, ct);
            if (!val.IsValid)
                return Results.BadRequest(Result<FiscalReconciliationDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage))));

            var result = await service.ProcessReconciliationAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("RunFiscalReconciliation");

        fiscalAuditGroup.MapGet("/reconciliations", async (
            int? companyId,
            IFiscalAuditService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            var result = await service.GetReconciliationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFiscalReconciliations");

        fiscalAuditGroup.MapGet("/reconciliations/{id:int}", async (
            int id,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.GetReconciliationByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFiscalReconciliationById");

        fiscalAuditGroup.MapPost("/reconciliations/{id:int}/evaluate", async (
            int id,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.EvaluateReconciliationWithPolicyAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("EvaluateFiscalReconciliationWithPolicy");

        fiscalAuditGroup.MapGet("/blacklist", async (
            string? rfc,
            string? listType,
            string? taxpayerSituation,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBlacklistRecordsAsync(rfc, listType, taxpayerSituation, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSatBlacklistRecords");

        fiscalAuditGroup.MapGet("/blacklist/check/{rfc}", async (
            string rfc,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var result = await service.CheckBlacklistByRfcAsync(rfc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CheckSatBlacklistByRfc");

        fiscalAuditGroup.MapPost("/blacklist", async (
            RegisterBlacklistRecordCommand command,
            IValidator<RegisterBlacklistRecordCommand> validator,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(command, ct);
            if (!val.IsValid)
                return Results.BadRequest(Result<SatBlacklistRecordDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage))));

            var result = await service.CreateBlacklistRecordAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("RegisterSatBlacklistRecord");

        fiscalAuditGroup.MapPost("/audit-vendor", async (
            AuditVendorRequestDto request,
            IValidator<AuditVendorRequestDto> validator,
            IFiscalAuditService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(Result<FiscalRiskAssessmentDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage))));

            var result = await service.AuditVendorRiskAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuditVendorRisk");

        fiscalAuditGroup.MapPost("/sat/verify-cfdi-status", async (
            SatCfdiStatusRequest request,
            ISatCfdiStatusClient satClient,
            CancellationToken ct) =>
        {
            var result = await satClient.QueryStatusAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("VerifySatCfdiStatusLive");

        fiscalAuditGroup.MapSatMassiveDownloadRoutes();

        return app;
    }
}
