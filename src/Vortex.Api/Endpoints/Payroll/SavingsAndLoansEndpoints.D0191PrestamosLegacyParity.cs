using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

internal static class SavingsAndLoansEndpointsD0191PrestamosLegacyParity
{
    internal static void MapD0191PrestamosLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/prestamos/types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetLoanAgreementTypesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetLoanTypesLegacy");

        group.MapGet("/legacy/prestamos/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetPrestamoLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetPrestamoLegacyById");

        group.MapPost("/legacy/prestamos/save", async (
            [FromBody] SavePrestamoLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.SavePrestamoLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_SavePrestamoLegacy");

        group.MapDelete("/legacy/prestamos/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.DeletePrestamoLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_DeletePrestamoLegacy");
    }

    private static int ResolveStrictCompanyId(int? queryCid, int? headerCid, ITenantContext ctx)
    {
        if (queryCid.HasValue && queryCid.Value > 0) return queryCid.Value;
        if (headerCid.HasValue && headerCid.Value > 0) return headerCid.Value;
        return ctx.CurrentCompanyId;
    }
}
