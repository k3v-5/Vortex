using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsAndLoansEndpoints
{
    private static void MapD01198AgreementsReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1071 brwReporteConvenios.aspx
        group.MapGet("/legacy/agreements-report/concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetSupportAgreementConceptOptionsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_SupportAgreementConceptsD01198");

        group.MapGet("/legacy/agreements-report", async (
            [FromQuery] string? supportCode,
            [FromQuery] string? workerName,
            [FromQuery] string? concept,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QuerySupportAgreementsReportLegacyAsync(
                cid,
                supportCode,
                workerName,
                concept,
                null,
                null,
                startDateUtc,
                endDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_AgreementsReportD01198");

        // L1072 brwReporteConveniosApoyos.aspx
        group.MapGet("/legacy/support-agreements-report", async (
            [FromQuery] string? supportCode,
            [FromQuery] string? status,
            [FromQuery] string? concept,
            [FromQuery] string? beneficiary,
            [FromQuery] string? searchFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QuerySupportAgreementsReportLegacyAsync(
                cid,
                supportCode,
                beneficiary,
                concept,
                status,
                searchFilter,
                null,
                null,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_SupportAgreementsReportD01198");

        group.MapDelete("/legacy/support-agreements-report/{supportId:int}", async (
            int supportId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteSupportAgreementLegacyAsync(cid, supportId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_DeleteSupportAgreementD01198");
    }
}
