using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class BeneficiaryMasterEndpoints
{
    private static void MapBranchesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/branches/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBeneficiaryBranchCatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BeneficiaryMaster_GetBranchCatalogsLegacy");

        group.MapGet("/legacy/branches", async (
            [FromQuery] int? beneficiaryId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListBeneficiaryBranchesLegacyAsync(cid, beneficiaryId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BeneficiaryMaster_ListBranchesLegacy");

        group.MapGet("/legacy/branches/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBeneficiaryBranchLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("BeneficiaryMaster_GetBranchLegacyById");

        group.MapPost("/legacy/branches", async (
            [FromBody] SaveBeneficiaryBranchLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User)
                ? (tenantContext.CurrentUser ?? "SYSTEM")
                : request.User.Trim();
            var res = await service.SaveBeneficiaryBranchLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BeneficiaryMaster_SaveBranchLegacy");

        group.MapDelete("/legacy/branches/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteBeneficiaryBranchLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("BeneficiaryMaster_DeleteBranchLegacy");

        group.MapGet("/legacy/branch-accounting-accounts", async (
            [FromQuery] int branchId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListBranchAccountingAccountsLegacyAsync(cid, branchId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BeneficiaryMaster_ListBranchAccountingAccountsLegacy");

        group.MapGet("/legacy/branch-accounting-accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBranchAccountingAccountLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("BeneficiaryMaster_GetBranchAccountingAccountLegacyById");

        group.MapPost("/legacy/branch-accounting-accounts", async (
            [FromBody] SaveBeneficiaryBranchAccountingAccountLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User)
                ? (tenantContext.CurrentUser ?? "SYSTEM")
                : request.User.Trim();
            var res = await service.SaveBranchAccountingAccountLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BeneficiaryMaster_SaveBranchAccountingAccountLegacy");

        group.MapDelete("/legacy/branch-accounting-accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBeneficiaryMasterService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteBranchAccountingAccountLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("BeneficiaryMaster_DeleteBranchAccountingAccountLegacy");
    }
}
