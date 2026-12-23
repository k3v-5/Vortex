using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    public static void MapD01125LowesCardsMassiveLegacyParity(RouteGroupBuilder treasuryAccountsGroup)
    {
        treasuryAccountsGroup.MapGet("/lowes-cards/assignments", async (
            [FromQuery] int? companyId,
            [FromQuery] string? filtro,
            [FromQuery] int? cardId,
            [FromQuery] string? workerSearch,
            [FromQuery] string? cardNumber,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var filter = new LowesCardWorkerAssignmentFilterDto(
                CompanyId: cid,
                Filtro: filtro ?? "TODOS",
                CardId: cardId,
                WorkerSearch: workerSearch,
                CardNumber: cardNumber
            );

            var result = await service.GetLowesCardWorkerAssignmentsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_GetLowesCardWorkerAssignments").RequireAuthorization();

        treasuryAccountsGroup.MapPost("/lowes-cards/assignments", async (
            [FromBody] SaveLowesCardAssignmentRequest request,
            IValidator<SaveLowesCardAssignmentRequest> validator,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ClaimsPrincipal user,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var cid = request.CompanyId > 0 ? request.CompanyId : (headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;

            var result = await service.SaveLowesCardAssignmentAsync(request with { CompanyId = cid }, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_SaveLowesCardAssignment").RequireAuthorization();

        treasuryAccountsGroup.MapPost("/lowes-cards/baja", async (
            [FromBody] LowesCardBajaRequest request,
            IValidator<LowesCardBajaRequest> validator,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.BajaLowesCardAsync(request, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_BajaLowesCard").RequireAuthorization();

        treasuryAccountsGroup.MapPut("/lowes-cards/assignments/{id:int}/end-date", async (
            int id,
            [FromBody] UpdateLowesCardAssignmentEndDateRequest request,
            IValidator<UpdateLowesCardAssignmentEndDateRequest> validator,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var command = request with { AssignmentId = id };
            var validation = await validator.ValidateAsync(command, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.UpdateLowesCardAssignmentEndDateAsync(command, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_UpdateLowesCardAssignmentEndDate").RequireAuthorization();

        treasuryAccountsGroup.MapPost("/lowes-cards/assignments/batch", async (
            [FromBody] BatchSaveLowesCardAssignmentRequest request,
            IValidator<BatchSaveLowesCardAssignmentRequest> validator,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ClaimsPrincipal user,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var cid = request.CompanyId > 0 ? request.CompanyId : (headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;

            var result = await service.BatchSaveLowesCardAssignmentsAsync(request with { CompanyId = cid }, username, ct);
            return result.IsSuccess ? Results.Ok(new { processedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_BatchSaveLowesCardAssignments").RequireAuthorization();
    }
}
