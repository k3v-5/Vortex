using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CustomerPaymentApplicationsEndpoints
{
    public static RouteGroupBuilder MapCustomerDepositsParity(this RouteGroupBuilder group)
    {
        group.MapPost("/legacy/customer-deposits", async (
            [FromBody] SaveCustomerBankDepositLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : (request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId);
            var user = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.SaveCustomerBankDepositLegacyAsync(request, cid, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_SaveCustomerDepositLegacy");

        group.MapDelete("/legacy/customer-deposits/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var res = await service.DeleteCustomerBankDepositLegacyAsync(id, cid, user ?? tenantContext.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CustomerPayment_DeleteCustomerDepositLegacy");

        group.MapGet("/legacy/customer-deposits/pick", async (
            [FromQuery] string? filter,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var res = await service.PickCustomerBankDepositsLegacyAsync(filter, cid, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(res);
        }).WithName("CustomerPayment_PickCustomerDepositsLegacy");

        return group;
    }
}
