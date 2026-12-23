using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static class CustomerAgreementsEndpointsCustomerDocumentsParity
{
    public static void MapCustomerDocumentsParity(RouteGroupBuilder customerAgreementsGroup)
    {
        customerAgreementsGroup.MapPost("/customer-documents/legacy-save", async (
            [FromBody] SaveCustomerDocumentLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICustomerAgreementService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveCustomerDocumentLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = "Guardado Correctamente", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerAgreements_SaveCustomerDocumentLegacy");

        customerAgreementsGroup.MapDelete("/customer-documents/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICustomerAgreementService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteCustomerDocumentLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerAgreements_DeleteCustomerDocumentLegacy");

        customerAgreementsGroup.MapGet("/customer-documents/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICustomerAgreementService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetCustomerDocumentByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerAgreements_GetCustomerDocumentByIdLegacy");

        customerAgreementsGroup.MapGet("/customer-documents/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICustomerAgreementService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetCustomerDocumentsLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerAgreements_GetCustomerDocumentsLegacy");
    }
}
