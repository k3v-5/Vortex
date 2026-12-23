using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class InvoicesEndpoints
{
    private static void MapD01120MassiveWorkerSalaryLegacyParity(RouteGroupBuilder billingGroup)
    {
        billingGroup.MapGet("/legacy/massive-worker-salaries/tokens", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListMassiveSalaryUploadTokensLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Invoices_D01120_ListMassiveSalaryTokens");

        billingGroup.MapPost("/legacy/massive-worker-salaries/stage", async (
            [FromBody] StageMassiveWorkerSalariesRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<StageMassiveWorkerSalariesRequest> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            string actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var clean = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.StageMassiveWorkerSalariesLegacyAsync(cid, clean, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Invoices_D01120_StageMassiveWorkerSalaries");

        billingGroup.MapGet("/legacy/massive-worker-salaries/staged", async (
            [FromQuery] int? companyId,
            [FromQuery] string? token,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListStagedWorkerSalariesByTokenLegacyAsync(cid, token ?? string.Empty, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Invoices_D01120_ListStagedWorkerSalaries");

        billingGroup.MapPost("/legacy/massive-worker-salaries/apply", async (
            [FromBody] ApplyMassiveWorkerSalariesRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ApplyMassiveWorkerSalariesRequest> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            string actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var clean = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.ApplyMassiveWorkerSalariesLegacyAsync(cid, clean, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Invoices_D01120_ApplyMassiveWorkerSalaries");
    }
}
