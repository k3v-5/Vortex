using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapD01122SettledAndAnnualAdjLegacyParity(RouteGroupBuilder payrollGroup)
    {
        payrollGroup.MapGet("/legacy/settled-support-concepts/catalog", async (
            [FromQuery] int? companyId,
            [FromQuery] string? movementType,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListSettledSupportConceptsCatalogLegacyAsync(cid, movementType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_ListSettledSupportConceptsCatalog");

        payrollGroup.MapGet("/legacy/settled-support-concepts", async (
            [FromQuery] int? companyId,
            [FromQuery] string? conceptCode,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? operatorName,
            [FromQuery] string? unionSupport,
            [FromQuery] string? beneficiary,
            [FromQuery] string? agreementName,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.QuerySettledSupportConceptsLegacyAsync(
                cid, conceptCode, startDate, endDate, operatorName, unionSupport, beneficiary, agreementName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_QuerySettledSupportConcepts");

        payrollGroup.MapGet("/legacy/annual-adjustment/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetAnnualAdjustmentCatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_GetAnnualAdjustmentCatalogs");

        payrollGroup.MapGet("/legacy/annual-adjustment", async (
            [FromQuery] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromQuery] string? employeeName,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            int year = fiscalYear.GetValueOrDefault(DateTime.UtcNow.Year);
            var res = await service.ListAnnualAdjustmentsLegacyAsync(cid, year, employeeName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_ListAnnualAdjustments");

        payrollGroup.MapPost("/legacy/annual-adjustment/recalculate", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AnnualAdjustmentRecalcRequest request,
            IValidator<AnnualAdjustmentRecalcRequest> validator,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.RecalculateAnnualAdjustmentsLegacyAsync(cid, normalized.FiscalYear, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_RecalculateAnnualAdjustments");

        payrollGroup.MapPost("/legacy/annual-adjustment/{id:int}/applies", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] UpdateAnnualAdjustmentAppliesRequest request,
            IValidator<UpdateAnnualAdjustmentAppliesRequest> validator,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.UpdateAnnualAdjustmentAppliesLegacyAsync(cid, id, normalized.AppliesCalculation, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_UpdateAnnualAdjustmentApplies");

        payrollGroup.MapPost("/legacy/annual-adjustment/{id:int}/cause", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] UpdateAnnualAdjustmentCauseRequest request,
            IValidator<UpdateAnnualAdjustmentCauseRequest> validator,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.UpdateAnnualAdjustmentCauseLegacyAsync(cid, id, normalized.CauseCode, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_UpdateAnnualAdjustmentCause");

        payrollGroup.MapPost("/legacy/annual-adjustment/{id:int}/taxable-base", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] UpdateAnnualAdjustmentTaxableBaseRequest request,
            IValidator<UpdateAnnualAdjustmentTaxableBaseRequest> validator,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.UpdateAnnualAdjustmentTaxableBaseLegacyAsync(cid, id, normalized.TaxableBaseAmount, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_UpdateAnnualAdjustmentTaxableBase");

        payrollGroup.MapGet("/legacy/annual-adjustment/export", async (
            [FromQuery] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromQuery] string? employeeName,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            int year = fiscalYear.GetValueOrDefault(DateTime.UtcNow.Year);
            var res = await service.ExportAnnualAdjustmentsLegacyAsync(cid, year, employeeName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01122_ExportAnnualAdjustments");
    }
}
