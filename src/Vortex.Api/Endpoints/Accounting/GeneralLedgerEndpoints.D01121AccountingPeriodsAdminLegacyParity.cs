using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class GeneralLedgerEndpoints
{
    private static void MapD01121AccountingPeriodsAdminLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/accounting-periods-admin", async (
            [FromQuery] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListAccountingPeriodsAdminLegacyAsync(cid, fiscalYear, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("GeneralLedger_D01121_ListAccountingPeriodsAdmin");

        group.MapPost("/legacy/accounting-periods-admin/{periodId:int}/recalculate", (
            int periodId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AccountingPeriodStatusActionRequest request,
            IValidator<AccountingPeriodStatusActionRequest> validator,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
            ExecutePeriodActionAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, actor, token) => service.RecalculateAccountingPeriodBalancesLegacyAsync(cid, periodId, actor, token), ct))
            .RequireAuthorization().WithName("GeneralLedger_D01121_RecalculateAccountingPeriodBalances");

        group.MapPost("/legacy/accounting-periods-admin/{periodId:int}/toggle-status", (
            int periodId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AccountingPeriodStatusActionRequest request,
            IValidator<AccountingPeriodStatusActionRequest> validator,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
            ExecutePeriodActionAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, actor, token) => service.ToggleAccountingPeriodStatusLegacyAsync(cid, periodId, actor, token), ct))
            .RequireAuthorization().WithName("GeneralLedger_D01121_ToggleAccountingPeriodStatus");

        group.MapPost("/legacy/accounting-periods-admin/{periodId:int}/close-all-modules", (
            int periodId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AccountingPeriodStatusActionRequest request,
            IValidator<AccountingPeriodStatusActionRequest> validator,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
            ExecuteBulkPeriodModulesAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, actor, token) => service.BulkChangeAccountingPeriodModulesStatusLegacyAsync(cid, periodId, closeAll: true, actor, token), ct))
            .RequireAuthorization().WithName("GeneralLedger_D01121_CloseAllModules");

        group.MapPost("/legacy/accounting-periods-admin/{periodId:int}/open-all-modules", (
            int periodId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AccountingPeriodStatusActionRequest request,
            IValidator<AccountingPeriodStatusActionRequest> validator,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
            ExecuteBulkPeriodModulesAsync(companyId, headerCompanyId, request, validator, tenantContext,
                (cid, actor, token) => service.BulkChangeAccountingPeriodModulesStatusLegacyAsync(cid, periodId, closeAll: false, actor, token), ct))
            .RequireAuthorization().WithName("GeneralLedger_D01121_OpenAllModules");

        group.MapGet("/legacy/accounting-period-modules", async (
            [FromQuery] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromQuery] int? periodNumber,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListAccountingPeriodModulesLegacyAsync(cid, fiscalYear, periodNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("GeneralLedger_D01121_ListAccountingPeriodModules");

        group.MapPost("/legacy/accounting-period-modules/toggle", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] ToggleAccountingPeriodModuleStatusRequest request,
            IValidator<ToggleAccountingPeriodModuleStatusRequest> validator,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.ToggleAccountingPeriodModuleStatusLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("GeneralLedger_D01121_ToggleAccountingPeriodModuleStatus");
    }

    private static async Task<IResult> ExecutePeriodActionAsync<TResponse>(
        int? companyId,
        int? headerCompanyId,
        AccountingPeriodStatusActionRequest request,
        IValidator<AccountingPeriodStatusActionRequest> validator,
        ITenantContext tenantContext,
        Func<int, string, CancellationToken, Task<Result<TResponse>>> action,
        CancellationToken ct)
    {
        var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
        var normalized = request with { CompanyId = cid };
        var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
        if (validationError is not null) return validationError;

        var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
        var res = await action(cid, actor, ct);
        return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
    }

    private static async Task<IResult> ExecuteBulkPeriodModulesAsync(
        int? companyId,
        int? headerCompanyId,
        AccountingPeriodStatusActionRequest request,
        IValidator<AccountingPeriodStatusActionRequest> validator,
        ITenantContext tenantContext,
        Func<int, string, CancellationToken, Task<Result<string>>> action,
        CancellationToken ct)
    {
        var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
        var normalized = request with { CompanyId = cid };
        var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
        if (validationError is not null) return validationError;

        var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
        var res = await action(cid, actor, ct);
        return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
    }
}
