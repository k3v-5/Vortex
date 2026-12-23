using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Application.Features.ElectronicAccounting.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class ElectronicAccountingEndpoints
{
    private static void MapAccountsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/accounts/legacy/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IElectronicAccountingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictAccountingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.RefreshAndGetAccountCatalogTypesAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Accounting_GetLegacyAccountCatalogs");

        group.MapGet("/accounts/legacy/catalogs/{groupCode}", async (
            string groupCode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IElectronicAccountingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictAccountingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetAccountCatalogTypesByGroupAsync(cid, groupCode, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Accounting_GetLegacyAccountCatalogGroup");

        group.MapGet("/accounts/legacy", async (
            [FromQuery] int? id,
            [FromQuery] string? accountNumber,
            [FromQuery] string? parentAccountName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IElectronicAccountingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictAccountingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SearchAccountingAccountsLegacyAsync(cid, id, accountNumber, parentAccountName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Accounting_SearchAccountsLegacy");

        group.MapGet("/accounts/legacy/lookup", async (
            [FromQuery] int? id,
            [FromQuery] string? accountNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IElectronicAccountingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictAccountingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetAccountingAccountLegacyByIdOrCodeAsync(cid, id, accountNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("Accounting_LookupAccountLegacy");

        group.MapPost("/accounts/legacy", async (
            [FromBody] SaveAccountingAccountLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IElectronicAccountingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictAccountingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveAccountingAccountLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Accounting_SaveAccountLegacy");

        group.MapPut("/accounts/legacy/mass-update", async (
            [FromBody] AccountingAccountMassUpdateRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IElectronicAccountingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictAccountingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.MassUpdateAccountingAccountsLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Accounting_MassUpdateAccountsLegacy");

        group.MapDelete("/accounts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IElectronicAccountingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictAccountingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteAccountingAccountLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Accounting_DeleteAccountLegacy");
    }

    private static int ResolveStrictAccountingCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
