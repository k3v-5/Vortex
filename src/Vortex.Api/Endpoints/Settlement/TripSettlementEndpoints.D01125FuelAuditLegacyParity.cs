using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Settlement.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripSettlementEndpoints
{
    public static void MapD01125FuelAuditLegacyParity(RouteGroupBuilder settlementFuelGroup)
    {
        settlementFuelGroup.MapGet("/audits", async (
            [FromQuery] int? companyId,
            [FromQuery] string? auditStatus,
            [FromQuery] string? unitEconomicNumber,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var filter = new FuelTripAuditFilterDto(
                CompanyId: cid,
                AuditStatus: auditStatus ?? "TODOS",
                UnitEconomicNumber: unitEconomicNumber,
                StartDate: startDate,
                EndDate: endDate
            );

            var result = await service.GetFuelTripAuditsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Settlement_GetFuelTripAudits").RequireAuthorization();

        settlementFuelGroup.MapPost("/audits", async (
            [FromBody] RegisterFuelTripAuditRequest request,
            IValidator<RegisterFuelTripAuditRequest> validator,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ClaimsPrincipal user,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var cid = request.CompanyId > 0 ? request.CompanyId : (headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;

            var result = await service.RegisterFuelTripAuditAsync(request with { CompanyId = cid }, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Settlement_RegisterFuelTripAudit").RequireAuthorization();

        settlementFuelGroup.MapGet("/audits/summary", async (
            [FromQuery] int? companyId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFuelAuditSummaryAsync(cid, startDate, endDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Settlement_GetFuelAuditSummary").RequireAuthorization();
    }
}
