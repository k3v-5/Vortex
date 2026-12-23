using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using FluentValidation;
using Vortex.Common.Results;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Lookups.Services;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Browsers.Services;
using Vortex.Application.Features.AreaTrabajo.DTOs;
using Vortex.Application.Features.AreaTrabajo.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints;

public static class ModularEngineEndpoints
{
    private const int MaxExportRows = 5000;

    public static IEndpointRouteBuilder MapModularEngineEndpoints(this IEndpointRouteBuilder app)
    {
        var lookupsGroup = app.MapGroup("/api/v1/lookups").WithTags("Modular Lookups");

        lookupsGroup.MapGet("/", (ILookupService lookupService) =>
            Results.Ok(lookupService.GetAvailableLookupKeys()))
            .WithName("GetAvailableLookups");

        lookupsGroup.MapGet("/{key}/metadata", async (string key, ILookupService lookupService, CancellationToken ct) =>
        {
            var result = await lookupService.GetMetadataAsync(key, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(FailurePayload(result));
        }).WithName("GetLookupMetadata");

        lookupsGroup.MapGet("/{key}", async (
            string key,
            string? filter,
            int? companyId,
            int? limit,
            ILookupService lookupService,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(companyId, userContext, ct);
            if (errorResult != null) return errorResult;

            var request = new LookupQueryRequest
            {
                LookupKey = key,
                Filter = filter,
                CompanyId = effectiveCompanyId,
                Limit = limit.GetValueOrDefault(50)
            };

            var result = await lookupService.SearchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(FailurePayload(result));
        }).WithName("SearchLookup");

        var browsersGroup = app.MapGroup("/api/v1/browsers").WithTags("Modular Browsers");

        browsersGroup.MapGet("/", (IBrowserService browserService) =>
            Results.Ok(browserService.GetAvailableBrowserKeys()))
            .WithName("GetAvailableBrowsers");

        browsersGroup.MapGet("/{key}/metadata", async (string key, IBrowserService browserService, CancellationToken ct) =>
        {
            var result = await browserService.GetMetadataAsync(key, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(FailurePayload(result));
        }).WithName("GetBrowserMetadata");

        browsersGroup.MapPost("/{key}/query", async (
            string key,
            BrowserQueryRequest request,
            IBrowserService browserService,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(request.CompanyId, userContext, ct);
            if (errorResult != null) return errorResult;

            var normalized = request with
            {
                BrowserKey = string.Equals(request.BrowserKey, key, StringComparison.OrdinalIgnoreCase) ? request.BrowserKey : key,
                CompanyId = effectiveCompanyId,
                Filters = SanitizeBrowserFilters(request.Filters)
            };

            var result = await browserService.QueryAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(FailurePayload(result));
        }).WithName("QueryBrowser");

        browsersGroup.MapPost("/{key}/export", async (
            string key,
            BrowserQueryRequest? request,
            IBrowserService browserService,
            ICurrentUserContext userContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var baseRequest = request ?? new BrowserQueryRequest { BrowserKey = key };
            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(baseRequest.CompanyId, userContext, ct);
            if (errorResult != null) return errorResult;

            var exportRequest = baseRequest with
            {
                BrowserKey = key,
                CompanyId = effectiveCompanyId,
                Filters = SanitizeBrowserFilters(baseRequest.Filters),
                PageIndex = 1,
                PageSize = MaxExportRows
            };

            var firstPage = await browserService.QueryAsync(exportRequest, ct);
            if (firstPage.IsFailure)
                return Results.BadRequest(FailurePayload(firstPage));

            var collected = new List<IDictionary<string, object?>>(firstPage.Value.Items);
            int totalCount = firstPage.Value.TotalCount;
            int nextPage = 2;
            while (collected.Count < totalCount
                && collected.Count < MaxExportRows
                && firstPage.Value.Items.Count > 0
                && firstPage.Value.PageSize < MaxExportRows)
            {
                var nextResult = await browserService.QueryAsync(
                    exportRequest with { PageIndex = nextPage++, PageSize = firstPage.Value.PageSize }, ct);
                if (nextResult.IsFailure || nextResult.Value.Items.Count == 0) break;
                collected.AddRange(nextResult.Value.Items);
            }

            if (collected.Count > MaxExportRows)
                collected = collected.Take(MaxExportRows).ToList();

            bool wantsCsv = string.Equals(httpContext.Request.Query["format"], "csv", StringComparison.OrdinalIgnoreCase)
                || httpContext.Request.Headers.Accept.Any(a => a?.Contains("text/csv", StringComparison.OrdinalIgnoreCase) == true);

            if (wantsCsv)
            {
                var metaRes = await browserService.GetMetadataAsync(key, ct);
                var bytes = BuildCsvBytes(collected, metaRes.IsSuccess ? metaRes.Value : null);
                var safeKey = new string(key.Select(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_' ? ch : '_').ToArray());
                return Results.File(bytes, "text/csv; charset=utf-8", $"{safeKey}_{DateTime.UtcNow:yyyyMMdd}.csv");
            }

            var exportPayload = PagedResult<IDictionary<string, object?>>.Create(
                collected, totalCount, 1, Math.Max(1, collected.Count));
            return Results.Ok(exportPayload);
        }).WithName("ExportBrowser");

        var crudGroup = app.MapGroup("/api/v1/areas-trabajo").WithTags("Areas de Trabajo");

        crudGroup.MapGet("/{id:int}", async (
            int id,
            IAreaTrabajoService service,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(null, userContext, ct);
            if (errorResult != null) return errorResult;

            var result = await service.GetByIdAsync(id, ct);
            if (!result.IsSuccess) return Results.NotFound(FailurePayload(result));

            if (result.Value.IdEmpresa > 0)
            {
                var (ownerErr, _) = await ResolveAuthorizedCompanyAsync(result.Value.IdEmpresa, userContext, ct);
                if (ownerErr != null) return ownerErr;
                if (effectiveCompanyId.HasValue && result.Value.IdEmpresa != effectiveCompanyId.Value && !userContext.IsSuperAdmin)
                    return ForbiddenCompanyResult();
            }

            return Results.Ok(result.Value);
        }).WithName("GetAreaTrabajoById");

        crudGroup.MapGet("/empresa/{companyId:int}", async (
            int companyId,
            IAreaTrabajoService service,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(companyId, userContext, ct);
            if (errorResult != null) return errorResult;

            var result = await service.ListByCompanyAsync(effectiveCompanyId ?? companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(FailurePayload(result));
        }).WithName("ListAreasTrabajoByCompany");

        crudGroup.MapPost("/", async (
            CreateAreaTrabajoRequest request,
            IValidator<CreateAreaTrabajoRequest> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAreaTrabajoService service,
            CancellationToken ct) =>
        {
            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(
                request.IdEmpresa > 0 ? request.IdEmpresa : null, userContext, ct);
            if (errorResult != null) return errorResult;

            var normalized = request with { IdEmpresa = effectiveCompanyId ?? request.IdEmpresa };
            var validation = await validator.ValidateAsync(normalized, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(FailurePayload(Result<int>.Failure(errors, "VALIDATION_FAILED")));
            }

            var currentUser = !string.IsNullOrWhiteSpace(userContext.Username)
                ? userContext.Username.Trim()
                : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            var result = await service.CreateAsync(normalized, currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/areas-trabajo/{result.Value}", result.Value) : Results.BadRequest(FailurePayload(result));
        }).WithName("CreateAreaTrabajo");

        crudGroup.MapPut("/{id:int}", async (
            int id,
            UpdateAreaTrabajoRequest request,
            IValidator<UpdateAreaTrabajoRequest> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAreaTrabajoService service,
            CancellationToken ct) =>
        {
            if (id != request.Id)
                return Results.BadRequest(FailurePayload(Result<bool>.Failure("El ID de la ruta no coincide con el cuerpo.", "ID_MISMATCH")));

            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(
                request.IdEmpresa > 0 ? request.IdEmpresa : null, userContext, ct);
            if (errorResult != null) return errorResult;

            var existing = await service.GetByIdAsync(id, ct);
            if (existing.IsSuccess && existing.Value.IdEmpresa > 0)
            {
                var (ownerErr, _) = await ResolveAuthorizedCompanyAsync(existing.Value.IdEmpresa, userContext, ct);
                if (ownerErr != null) return ownerErr;
                if (effectiveCompanyId.HasValue && existing.Value.IdEmpresa != effectiveCompanyId.Value && !userContext.IsSuperAdmin)
                    return ForbiddenCompanyResult();
            }

            var normalized = request with { IdEmpresa = effectiveCompanyId ?? request.IdEmpresa };
            var validation = await validator.ValidateAsync(normalized, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(FailurePayload(Result<bool>.Failure(errors, "VALIDATION_FAILED")));
            }

            var currentUser = !string.IsNullOrWhiteSpace(userContext.Username)
                ? userContext.Username.Trim()
                : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            var result = await service.UpdateAsync(normalized, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(FailurePayload(result));
        }).WithName("UpdateAreaTrabajo");

        crudGroup.MapDelete("/{id:int}", async (
            int id,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            IAreaTrabajoService service,
            CancellationToken ct) =>
        {
            var (errorResult, effectiveCompanyId) = await ResolveAuthorizedCompanyAsync(null, userContext, ct);
            if (errorResult != null) return errorResult;

            var existing = await service.GetByIdAsync(id, ct);
            if (!existing.IsSuccess)
                return Results.NotFound(FailurePayload(existing));

            if (existing.Value.IdEmpresa > 0)
            {
                var (ownerErr, _) = await ResolveAuthorizedCompanyAsync(existing.Value.IdEmpresa, userContext, ct);
                if (ownerErr != null) return ownerErr;
                if (effectiveCompanyId.HasValue && existing.Value.IdEmpresa != effectiveCompanyId.Value && !userContext.IsSuperAdmin)
                    return ForbiddenCompanyResult();
            }

            var currentUser = !string.IsNullOrWhiteSpace(userContext.Username)
                ? userContext.Username.Trim()
                : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            var result = await service.DeleteAsync(id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = "Se ha eliminado correctamente." }) : Results.BadRequest(FailurePayload(result));
        }).WithName("DeleteAreaTrabajo");

        return app;
    }

    private static Dictionary<string, string?> SanitizeBrowserFilters(Dictionary<string, string?>? filters)
    {
        var sanitized = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (filters == null) return sanitized;
        foreach (var (key, value) in filters)
        {
            var clean = key.Trim().TrimStart('@');
            if (string.Equals(clean, "CompanyId", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(clean, "idEmpresa", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(clean, "company_id", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(clean, "p_company_id", StringComparison.OrdinalIgnoreCase))
                continue;
            sanitized[key] = value;
        }
        return sanitized;
    }

    private static IResult ForbiddenCompanyResult() => Results.Json(
        new { error = "User does not have access to the specified company.", code = "AUTH-403", errorCode = "AUTH-403" },
        statusCode: StatusCodes.Status403Forbidden);

    private static async Task<(IResult? ErrorResult, int? EffectiveCompanyId)> ResolveAuthorizedCompanyAsync(
        int? requestedCompanyId,
        ICurrentUserContext userContext,
        CancellationToken ct)
    {
        if (!userContext.IsAuthenticated)
            return (Results.Unauthorized(), null);

        if (!requestedCompanyId.HasValue || requestedCompanyId.Value <= 0)
        {
            if (userContext.CompanyId.HasValue && userContext.CompanyId.Value > 0)
                return (null, userContext.CompanyId.Value);

            return (ForbiddenCompanyResult(), null);
        }

        if (userContext.IsSuperAdmin)
            return (null, requestedCompanyId.Value);

        if (userContext.CompanyId.HasValue && requestedCompanyId.Value == userContext.CompanyId.Value)
            return (null, requestedCompanyId.Value);

        if (await userContext.HasCompanyAccessAsync(requestedCompanyId.Value, ct))
            return (null, requestedCompanyId.Value);

        return (ForbiddenCompanyResult(), null);
    }

    private static object FailurePayload(Result result) => new
    {
        isSuccess = false,
        isFailure = true,
        error = result.Error,
        code = result.ErrorCode ?? "MODULAR_ENGINE_ERROR",
        errorCode = result.ErrorCode ?? "MODULAR_ENGINE_ERROR"
    };

    private static byte[] BuildCsvBytes(IReadOnlyList<IDictionary<string, object?>> rows, BrowserMetadataDto? metadata)
    {
        var columns = metadata?.Columns is { Count: > 0 }
            ? metadata.Columns.Select(c => (c.Field, c.Header)).ToList()
            : (rows.Count > 0 ? rows[0].Keys.Select(k => (k, k)).ToList() : new List<(string, string)>());

        static string EscapeCsv(object? value) =>
            $"\"{(value?.ToString() ?? string.Empty).Replace("\"", "\"\"")}\"";

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", columns.Select(c => EscapeCsv(c.Item2))));
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(",", columns.Select(c => EscapeCsv(row.TryGetValue(c.Item1, out var val) ? val : null))));
        }
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }
}
