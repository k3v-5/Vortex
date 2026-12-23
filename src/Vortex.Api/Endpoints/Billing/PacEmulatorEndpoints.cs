using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Services;

namespace Vortex.Api.Endpoints.Billing;

public static class PacEmulatorEndpoints
{
    private const int BillingInvoicesMenuNodeId = 311;

    public static IEndpointRouteBuilder MapPacEmulatorEndpoints(this IEndpointRouteBuilder app)
    {
        var pacGroup = app.MapGroup("/api/v1/pac-emulator")
            .WithTags("PAC Emulator (Offline SAT)")
            .RequireAuthorization();

        pacGroup.MapPost("/stamp-cfdi", async (
            PacTimbradoRequest request,
            IPacTimbradoService pacService,
            ICurrentUserContext userContext,
            VortexDbContext dbContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.CompanyId is not > 0)
                return ForbiddenTenantMismatch("Valid tenant company context is required.");

            int activeCompanyId = userContext.CompanyId.Value;
            var company = await dbContext.Companies
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == activeCompanyId && !c.IsDeleted, ct);

            if (company == null && !userContext.IsSuperAdmin)
                return ForbiddenTenantMismatch("Empresa autorizada no encontrada o inactiva.");

            if (company != null && !string.IsNullOrWhiteSpace(company.Rfc))
            {
                string expectedRfc = company.Rfc.Trim().ToUpperInvariant();
                string providedRfc = (request.RfcEmisor ?? string.Empty).Trim().ToUpperInvariant();
                if (!string.Equals(providedRfc, expectedRfc, StringComparison.OrdinalIgnoreCase))
                    return ForbiddenTenantMismatch("El RFC emisor no corresponde a la empresa autorizada.");
            }

            var result = await pacService.TimbrarCfdiAsync(request, ct);
            if (result.IsSuccess && result.Value != null)
            {
                PacTimbradoEngine.RegisterTenantOwnership(result.Value.Uuid, activeCompanyId, request.RfcEmisor ?? string.Empty);
                return Results.Ok(result.Value);
            }

            return Results.BadRequest(result);
        })
        .AddEndpointFilter((ctx, next) => RequireBillingPermissionAsync(ctx, next, Permissions.Execute))
        .WithName("PacEmulatorStampCfdi");

        pacGroup.MapPost("/cancel", async (
            PacCancelacionRequest request,
            IPacTimbradoService pacService,
            ICurrentUserContext userContext,
            VortexDbContext dbContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.CompanyId is not > 0)
                return ForbiddenTenantMismatch("Valid tenant company context is required.");

            int activeCompanyId = userContext.CompanyId.Value;
            string normalizedUuid = (request.Uuid ?? string.Empty).Trim().ToUpperInvariant();
            string providedRfc = (request.RfcEmisor ?? string.Empty).Trim().ToUpperInvariant();

            (int? CompanyId, string RfcEmisor) ownership = default;
            bool hasOwnership = !string.IsNullOrEmpty(normalizedUuid) &&
                PacTimbradoEngine.SharedOwnershipRegistry.TryGetValue(normalizedUuid, out ownership);

            if (hasOwnership)
            {
                if (ownership.CompanyId.HasValue &&
                    ownership.CompanyId.Value != activeCompanyId &&
                    !userContext.IsSuperAdmin)
                {
                    return ForbiddenTenantMismatch("El comprobante pertenece a otra empresa.");
                }

                if (!string.IsNullOrWhiteSpace(ownership.RfcEmisor) &&
                    !string.Equals(providedRfc, ownership.RfcEmisor, StringComparison.OrdinalIgnoreCase))
                {
                    return ForbiddenTenantMismatch("El RFC emisor no coincide con el emisor del comprobante.");
                }
            }

            var company = await dbContext.Companies
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == activeCompanyId && !c.IsDeleted, ct);

            if (company == null && !userContext.IsSuperAdmin)
                return ForbiddenTenantMismatch("Empresa autorizada no encontrada o inactiva.");

            bool enforceCompanyRfc = company != null && !string.IsNullOrWhiteSpace(company.Rfc) &&
                (!userContext.IsSuperAdmin ||
                 !hasOwnership ||
                 !ownership.CompanyId.HasValue ||
                 ownership.CompanyId.Value == activeCompanyId);

            if (enforceCompanyRfc &&
                !string.Equals(providedRfc, company!.Rfc.Trim().ToUpperInvariant(), StringComparison.OrdinalIgnoreCase))
            {
                return ForbiddenTenantMismatch("El RFC emisor no corresponde a la empresa autorizada.");
            }

            var result = await pacService.CancelarCfdiAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .AddEndpointFilter((ctx, next) => RequireBillingPermissionAsync(ctx, next, Permissions.Create))
        .WithName("PacEmulatorCancel");

        pacGroup.MapGet("/status/{uuid}", async (
            string uuid,
            IPacTimbradoService pacService,
            ICurrentUserContext userContext,
            VortexDbContext dbContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.CompanyId is not > 0)
                return ForbiddenTenantMismatch("Valid tenant company context is required.");

            int activeCompanyId = userContext.CompanyId.Value;
            string normalizedUuid = (uuid ?? string.Empty).Trim().ToUpperInvariant();

            if (!string.IsNullOrEmpty(normalizedUuid) &&
                PacTimbradoEngine.SharedOwnershipRegistry.TryGetValue(normalizedUuid, out var ownership))
            {
                if (ownership.CompanyId.HasValue &&
                    ownership.CompanyId.Value != activeCompanyId &&
                    !userContext.IsSuperAdmin)
                {
                    return ForbiddenTenantMismatch("El comprobante pertenece a otra empresa.");
                }

                if (!ownership.CompanyId.HasValue &&
                    !userContext.IsSuperAdmin &&
                    !string.IsNullOrWhiteSpace(ownership.RfcEmisor))
                {
                    var company = await dbContext.Companies
                        .IgnoreQueryFilters()
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.Id == activeCompanyId && !c.IsDeleted, ct);

                    if (company != null && !string.IsNullOrWhiteSpace(company.Rfc) &&
                        !string.Equals(ownership.RfcEmisor, company.Rfc.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return ForbiddenTenantMismatch("El comprobante pertenece a otra empresa.");
                    }
                }
            }

            var result = await pacService.ConsultarEstatusAsync(normalizedUuid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .AddEndpointFilter((ctx, next) => RequireBillingPermissionAsync(ctx, next, Permissions.View))
        .WithName("PacEmulatorStatus");

        pacGroup.MapGet("/provider", (IPacProviderInfoService providerInfoService) =>
        {
            return Results.Ok(providerInfoService.GetActiveProviderInfo());
        })
        .AddEndpointFilter((ctx, next) => RequireBillingPermissionAsync(ctx, next, Permissions.View))
        .WithName("PacProviderInfo");

        return app;
    }

    private static IResult ForbiddenTenantMismatch(string detail) =>
        Results.Json(
            new { error = detail, errorCode = "TENANT_MISMATCH", code = "AUTH-403" },
            statusCode: StatusCodes.Status403Forbidden);

    private static async ValueTask<object?> RequireBillingPermissionAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next,
        string requiredPermission)
    {
        var httpContext = context.HttpContext;
        if (httpContext.User?.Identity?.IsAuthenticated != true)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Unauthorized",
                detail: "Valid authenticated JWT is required.");
        }

        var userContext = httpContext.RequestServices.GetRequiredService<ICurrentUserContext>();
        if (!userContext.IsAuthenticated || !userContext.UserId.HasValue || userContext.CompanyId is not > 0)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: "Valid tenant company context is required.");
        }

        if (!userContext.IsSuperAdmin)
        {
            bool hasCompanyAccess = await userContext.HasCompanyAccessAsync(userContext.CompanyId.Value, httpContext.RequestAborted);
            if (!hasCompanyAccess)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Forbidden",
                    detail: "User does not have access to the specified company.");
            }

            var permissionService = httpContext.RequestServices.GetRequiredService<IPermissionService>();
            var permResult = await permissionService.HasNodePermissionAsync(
                userContext.UserId.Value,
                userContext.CompanyId.Value,
                BillingInvoicesMenuNodeId,
                requiredPermission,
                httpContext.RequestAborted);

            if (permResult.IsFailure || !permResult.Value)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Forbidden",
                    detail: $"Billing permission '{requiredPermission}' on node {BillingInvoicesMenuNodeId} is required.");
            }
        }

        return await next(context);
    }
}
