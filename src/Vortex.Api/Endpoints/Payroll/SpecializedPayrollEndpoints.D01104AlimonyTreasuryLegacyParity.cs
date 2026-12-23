using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SpecializedPayrollEndpoints
{
    private static void MapAlimonyTreasuryLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/alimony-treasury/items", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? receiptId,
            [FromQuery] string? workerOrBeneficiary,
            [FromQuery] int? bankId,
            [FromQuery] string? status,
            [FromQuery] string? periodCode,
            [FromQuery] int? payrollNumber,
            ITenantContext tenantContext,
            ISpecializedPayrollService service) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var filter = new AlimonyTreasuryFilterDto(cid, receiptId, workerOrBeneficiary, bankId, status, periodCode, payrollNumber);
            var result = await service.ListAlimonyTreasuryItemsLegacyAsync(filter);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("SpecializedPayroll_ListAlimonyTreasuryLegacy");

        group.MapPost("/legacy/alimony-treasury/stage", async (
            [FromBody] StageAlimonyTreasuryDepositRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<StageAlimonyTreasuryDepositRequest> validator,
            ITenantContext tenantContext,
            ISpecializedPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.StageAlimonyTreasuryDepositLegacyAsync(normalized);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("SpecializedPayroll_StageAlimonyTreasuryDepositLegacy");

        group.MapGet("/legacy/alimony-treasury/bank-accounts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedPayrollService service) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetAlimonyCompanyBankAccountsLegacyAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("SpecializedPayroll_GetAlimonyTreasuryBankAccountsLegacy");

        group.MapPost("/legacy/alimony-treasury/generate-layout", async (
            [FromBody] GenerateAlimonyTreasuryLayoutRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<GenerateAlimonyTreasuryLayoutRequest> validator,
            ITenantContext tenantContext,
            ISpecializedPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.GenerateAlimonyTreasuryLayoutLegacyAsync(normalized);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("SpecializedPayroll_GenerateAlimonyTreasuryLayoutLegacy");

        group.MapPost("/legacy/alimony-treasury/references", async (
            [FromBody] SaveAlimonyTreasuryReferencesRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<SaveAlimonyTreasuryReferencesRequest> validator,
            ITenantContext tenantContext,
            ISpecializedPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.SaveAlimonyTreasuryReferencesLegacyAsync(normalized);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("SpecializedPayroll_SaveAlimonyTreasuryReferencesLegacy");

        group.MapDelete("/legacy/alimony-treasury/deposits/{depositId:int}", async (
            int depositId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedPayrollService service) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteAlimonyTreasuryDepositLegacyAsync(cid, depositId, actor);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("SpecializedPayroll_DeleteAlimonyTreasuryDepositLegacy");

        group.MapDelete("/legacy/alimony-treasury/deposits/{depositId:int}/reference", async (
            int depositId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedPayrollService service) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var result = await service.DeleteAlimonyTreasuryReferenceLegacyAsync(cid, depositId, actor);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).WithName("SpecializedPayroll_DeleteAlimonyTreasuryReferenceLegacy");
    }
}
