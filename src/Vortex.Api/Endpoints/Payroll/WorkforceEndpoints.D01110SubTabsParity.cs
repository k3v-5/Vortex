using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workforce.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class WorkforceEndpointsD01110SubTabsParity
{
    public static RouteGroupBuilder MapWorkforceD01110SubTabsParity(this RouteGroupBuilder workforceGroup)
    {
        workforceGroup.MapGet("/employees/{employeeId:int}/phones/legacy", async (
            int employeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListEmployeePhonesLegacyAsync(cid, employeeId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_ListEmployeePhonesLegacy");

        workforceGroup.MapPost("/employees/phones/legacy", async (
            [FromBody] SaveEmployeePhoneContactRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.AddEmployeePhoneLegacyAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_AddEmployeePhoneLegacy");

        workforceGroup.MapDelete("/employees/phones/legacy/{phoneId:int}", async (
            int phoneId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteEmployeePhoneLegacyAsync(cid, phoneId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_DeleteEmployeePhoneLegacy");

        workforceGroup.MapGet("/employees/{employeeId:int}/accounting-accounts/legacy", async (
            int employeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListEmployeeAccountingAccountsLegacyAsync(cid, employeeId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_ListEmployeeAccountingAccountsLegacy");

        workforceGroup.MapPost("/employees/accounting-accounts/legacy", async (
            [FromBody] SaveEmployeeAccountingAccountLinkRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.AddEmployeeAccountingAccountLegacyAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_AddEmployeeAccountingAccountLegacy");

        workforceGroup.MapDelete("/employees/accounting-accounts/legacy/{linkId:int}", async (
            int linkId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteEmployeeAccountingAccountLegacyAsync(cid, linkId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_DeleteEmployeeAccountingAccountLegacy");

        workforceGroup.MapGet("/employees/{employeeId:int}/infonavit/legacy", async (
            int employeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListEmployeeInfonavitSchedulesLegacyAsync(cid, employeeId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_ListEmployeeInfonavitSchedulesLegacy");

        workforceGroup.MapPost("/employees/infonavit/legacy", async (
            [FromBody] AddEmployeeInfonavitScheduleRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<AddEmployeeInfonavitScheduleRequest> validator,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.CalculateAndAddInfonavitScheduleLegacyAsync(normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_CalculateAndAddInfonavitScheduleLegacy");

        workforceGroup.MapGet("/employees/{employeeId:int}/attachments/legacy", async (
            int employeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListEmployeeAttachmentsLegacyAsync(cid, employeeId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_ListEmployeeAttachmentsLegacy");

        workforceGroup.MapPost("/employees/attachments/legacy", async (
            [FromBody] SaveEmployeeDocumentAttachmentRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.AddEmployeeAttachmentLegacyAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_AddEmployeeAttachmentLegacy");

        workforceGroup.MapDelete("/employees/attachments/legacy/{attachmentId:int}", async (
            int attachmentId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteEmployeeAttachmentLegacyAsync(cid, attachmentId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_DeleteEmployeeAttachmentLegacy");

        workforceGroup.MapPost("/employees/{employeeId:int}/media/clear", async (
            int employeeId,
            [FromQuery] string assetKind,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.ClearEmployeeMediaAssetLegacyAsync(cid, employeeId, assetKind, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workforce_ClearEmployeeMediaAssetLegacy");

        return workforceGroup;
    }
}
