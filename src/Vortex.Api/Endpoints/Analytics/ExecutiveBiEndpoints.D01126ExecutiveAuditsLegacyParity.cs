using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    public static void MapD01126ExecutiveAuditsLegacyParity(RouteGroupBuilder group)
    {
        // 1. NOM-012 Weights and Dimensions Audit (brwauditoriapesosdimensiones.aspx)
        group.MapGet("/audits/weights-dimensions", async (
            [AsParameters] WeightsDimensionsAuditFilterDto filter,
            IExecutiveBiService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.ListWeightsDimensionsAuditsLegacyAsync(companyId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("ExecutiveBi_ListWeightsDimensionsAuditsLegacy")
        .RequireAuthorization();

        group.MapPost("/audits/weights-dimensions", async (
            [FromBody] CreateWeightsDimensionsAuditRequest request,
            IValidator<CreateWeightsDimensionsAuditRequest> validator,
            IExecutiveBiService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<WeightsDimensionsAuditDto>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.CreateWeightsDimensionsAuditLegacyAsync(companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/executive-bi/audits/weights-dimensions/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        })
        .WithName("ExecutiveBi_CreateWeightsDimensionsAuditLegacy")
        .RequireAuthorization();

        group.MapPost("/audits/weights-dimensions/validate-config", async (
            [FromQuery] string configType,
            [FromQuery] decimal grossWeightKg,
            [FromQuery] decimal totalLengthMeters,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateNom012ConfigurationLegacyAsync(configType, grossWeightKg, totalLengthMeters, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("ExecutiveBi_ValidateNom012ConfigLegacy")
        .RequireAuthorization();

        // 2. Supplier Fiscal Risk SAT 69-B Audit (brwauditoriariesgoproveedoresfiscal.aspx)
        group.MapGet("/audits/supplier-fiscal-risk", async (
            [AsParameters] SupplierFiscalRiskFilterDto filter,
            IExecutiveBiService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.ListSupplierFiscalRiskAuditsLegacyAsync(companyId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("ExecutiveBi_ListSupplierFiscalRiskAuditsLegacy")
        .RequireAuthorization();

        group.MapPut("/audits/supplier-fiscal-risk/{id:long}", async (
            long id,
            [FromBody] UpdateSupplierRiskStatusRequest request,
            IValidator<UpdateSupplierRiskStatusRequest> validator,
            IExecutiveBiService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<SupplierFiscalRiskAuditDto>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.UpdateSupplierFiscalRiskStatusLegacyAsync(id, companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("ExecutiveBi_UpdateSupplierFiscalRiskStatusLegacy")
        .RequireAuthorization();

        group.MapPost("/audits/supplier-fiscal-risk/batch-scan", async (
            [FromBody] BatchSupplierRiskScanRequest request,
            IValidator<BatchSupplierRiskScanRequest> validator,
            IExecutiveBiService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<IReadOnlyList<SupplierFiscalRiskAuditDto>>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.BatchScanSupplierFiscalRiskLegacyAsync(companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("ExecutiveBi_BatchScanSupplierFiscalRiskLegacy")
        .RequireAuthorization();
    }
}
