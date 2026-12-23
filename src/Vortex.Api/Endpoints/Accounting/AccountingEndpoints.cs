using System;
using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using FluentValidation;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class AccountingEndpoints
{
    public static IEndpointRouteBuilder MapAccountingEndpoints(this IEndpointRouteBuilder app)
    {
        var accountingGroup = app.MapGroup("/api/v1/accounting").WithTags("Contabilidad Electrónica SAT");

        accountingGroup.MapGet("/accounts", async (
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAccountsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetAccountingAccounts");

        accountingGroup.MapPost("/accounts", async (
            CreateChartOfAccountRequest request,
            IValidator<CreateChartOfAccountRequest> validator,
            IAccountingService service,
            CancellationToken ct) =>
        {
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, request, ct) is { } validationError)
                return validationError;
            var result = await service.CreateAccountAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounting/accounts/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateAccountingAccount");

        accountingGroup.MapGet("/accounts/sat-xml", async (
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateSatAccountsCatalogXmlAsync(ct);
            return result.IsSuccess ? Results.Content(result.Value, "application/xml") : Results.BadRequest(result);
        }).WithName("GetSatAccountsCatalogXml");

        accountingGroup.MapPost("/trial-balance/generate", async (
            GenerateTrialBalanceRequest request,
            IValidator<GenerateTrialBalanceRequest> validator,
            IAccountingService service,
            CancellationToken ct) =>
        {
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, request, ct) is { } validationError)
                return validationError;
            var result = await service.GenerateTrialBalanceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GenerateTrialBalance");

        accountingGroup.MapGet("/trial-balance/{id:int}", async (
            int id,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTrialBalanceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTrialBalanceById");

        accountingGroup.MapGet("/trial-balance/{id:int}/evaluate", async (
            int id,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.EvaluateTrialBalanceAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("EvaluateTrialBalance");

        accountingGroup.MapGet("/trial-balance/{id:int}/sat-xml", async (
            int id,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateSatTrialBalanceXmlAsync(id, ct);
            return result.IsSuccess ? Results.Content(result.Value, "application/xml") : Results.BadRequest(result);
        }).WithName("GetSatTrialBalanceXml");

        accountingGroup.MapPost("/vouchers", async (
            CreateAccountingVoucherRequest request,
            IValidator<CreateAccountingVoucherRequest> validator,
            IAccountingService service,
            CancellationToken ct) =>
        {
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, request, ct) is { } validationError)
                return validationError;
            var result = await service.CreateVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounting/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateAccountingVoucher");

        accountingGroup.MapGet("/vouchers/{id:int}", async (
            int id,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVoucherByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetAccountingVoucherById");

        accountingGroup.MapGet("/vouchers/period", async (
            int year,
            int month,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVouchersByPeriodAsync(year, month, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetVouchersByPeriod");

        accountingGroup.MapPost("/vouchers/{id:int}/audit", async (
            int id,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.AuditVoucherAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuditAccountingVoucher");

        accountingGroup.MapGet("/vouchers/sat-xml", async (
            int year,
            int month,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateSatVouchersXmlAsync(year, month, ct);
            return result.IsSuccess ? Results.Content(result.Value, "application/xml") : Results.BadRequest(result);
        }).WithName("GetSatVouchersXml");

        accountingGroup.MapGet("/fiscal-periods", async (
            int year,
            IAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFiscalPeriodsAsync(year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFiscalPeriods");

        accountingGroup.MapPost("/fiscal-periods/close", async (
            ClosePeriodRequest request,
            IValidator<ClosePeriodRequest> validator,
            IAccountingService service,
            CancellationToken ct) =>
        {
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, request, ct) is { } validationError)
                return validationError;
            var result = await service.CloseFiscalPeriodAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CloseFiscalPeriod");

        accountingGroup.MapPost("/fiscal-periods/reopen", async (
            ReopenPeriodRequest request,
            IValidator<ReopenPeriodRequest> validator,
            ICurrentUserContext userContext,
            IAccountingService service,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated)
                return Results.Unauthorized();

            string? userRole = ResolveReopenPeriodRole(userContext);
            if (string.IsNullOrWhiteSpace(userRole))
            {
                return Results.Json(
                    new { error = "No cuenta con un rol autorizado para reabrir periodos fiscales.", code = "AUTH-403" },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            if (await EndpointTenantResolver.ValidateRequestAsync(validator, request, ct) is { } validationError)
                return validationError;

            var result = await service.ReopenFiscalPeriodAsync(request, userRole, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ReopenFiscalPeriod");

        MapImpuestosLegacyParity(accountingGroup);

        return app;
    }

    private static string? ResolveReopenPeriodRole(ICurrentUserContext userContext)
    {
        if (userContext.Roles.Any(r => string.Equals(r, "DIRECCION_FINANCIERA", StringComparison.OrdinalIgnoreCase)))
            return "DIRECCION_FINANCIERA";
        if (userContext.Roles.Any(r => string.Equals(r, "CONTRALOR", StringComparison.OrdinalIgnoreCase)))
            return "CONTRALOR";
        if (userContext.Roles.Any(r => string.Equals(r, "GERENTE_FINANZAS", StringComparison.OrdinalIgnoreCase)))
            return "GERENTE_FINANZAS";
        if (userContext.Roles.Any(r => string.Equals(r, "ADMIN", StringComparison.OrdinalIgnoreCase)))
            return "ADMIN";
        if (userContext.IsSuperAdmin || userContext.Roles.Any(r => string.Equals(r, "SUPER_ADMIN", StringComparison.OrdinalIgnoreCase)))
            return "ADMIN";
        return null;
    }
}
