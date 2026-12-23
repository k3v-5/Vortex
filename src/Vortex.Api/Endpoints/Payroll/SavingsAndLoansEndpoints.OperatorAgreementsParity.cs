using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsAndLoansEndpoints
{
    private static void MapOperatorAgreementsParityEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/operator-agreements/calculate-notes", async (
            [FromBody] CalculatePromissoryNotesRequest request,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculatePromissoryNotesLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_CalculatePromissoryNotes");

        group.MapGet("/operator-agreements", async (
            [FromQuery] int? operatorId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            var result = await service.ListOperatorLoanAgreementsLegacyAsync(cid, operatorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_ListOperatorAgreements");

        group.MapGet("/operator-agreements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetOperatorLoanAgreementByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetOperatorAgreementById");

        group.MapPost("/operator-agreements", async (
            [FromBody] SaveOperatorLoanAgreementLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var result = await service.SaveOperatorLoanAgreementLegacyAsync(request, cid, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_SaveOperatorAgreement");

        group.MapPost("/operator-agreements/{id:int}/suspend", async (
            int id,
            [FromBody] SuspendOrReactivateOperatorAgreementRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var result = await service.SuspendOrReactivateOperatorAgreementLegacyAsync(request with { Id = id }, cid, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_SuspendOperatorAgreement");

        group.MapPost("/operator-agreements/{id:int}/authorize", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            var actor = !string.IsNullOrWhiteSpace(user) ? user : ResolveUser(tenantContext);
            var result = await service.AuthorizeOperatorAgreementLegacyAsync(id, cid, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_AuthorizeOperatorAgreement");

        group.MapDelete("/operator-agreements/{id:int}", async (
            int id,
            [FromQuery] string? reason,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveAgreementCid(companyId, companyIdHeader, tenantContext);
            var actor = !string.IsNullOrWhiteSpace(user) ? user : ResolveUser(tenantContext);
            var result = await service.DeleteOperatorLoanAgreementLegacyAsync(new DeleteOperatorLoanAgreementLegacyRequest(id, reason, actor, cid), cid, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_DeleteOperatorAgreement");
    }

    private static int ResolveAgreementCid(int? companyId, int? companyIdHeader, ITenantContext tenantContext) =>
        companyId is > 0 ? companyId.Value
        : (companyIdHeader is > 0 ? companyIdHeader.Value
        : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0));
}
