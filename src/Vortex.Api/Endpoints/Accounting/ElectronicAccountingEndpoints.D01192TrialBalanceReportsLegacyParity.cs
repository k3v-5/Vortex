using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.ElectronicAccounting.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class ElectronicAccountingEndpoints
{
    private static void MapD01192TrialBalanceReportsLegacyParity(RouteGroupBuilder group)
    {
        // Shared lookup: stp_Get_nivelCuentaByEmpresa
        group.MapGet("/legacy/account-levels", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ListElectronicAccountingAccountLevelsLegacyAsync(resolvedCompanyId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ElectronicAccounting_AccountLevelsD01192");

        // Shared lookup: stp_Reporte_BalanzaComprobacion_BuscaCuenta_v2
        group.MapGet("/legacy/account-lookup", async (
            [FromQuery] string? accountNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.FindElectronicAccountingAccountLegacyAsync(resolvedCompanyId, accountNumber ?? string.Empty, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ElectronicAccounting_AccountLookupD01192");

        // L1038 brwReporteBalanzaComprobacion.aspx
        group.MapGet("/legacy/trial-balance-comprobacion", async (
            [FromQuery] bool? isExtraordinaryPeriod,
            [FromQuery] int? fiscalYear,
            [FromQuery] int? periodNumber,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? accountStart,
            [FromQuery] string? accountEnd,
            [FromQuery] int? accountLevel,
            [FromQuery] bool? onlyAccountsWithMovement,
            [FromQuery] bool? includeInitialBalances,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetComprobacionTrialBalanceReportLegacyAsync(
                resolvedCompanyId,
                isExtraordinaryPeriod ?? false,
                fiscalYear,
                periodNumber,
                startDateUtc,
                endDateUtc,
                accountStart,
                accountEnd,
                accountLevel,
                onlyAccountsWithMovement ?? false,
                includeInitialBalances ?? true,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ElectronicAccounting_ComprobacionTrialBalanceD01192");

        // L1038 SAT XML export: stp_ContabilidadElectronica_Balanza_v3
        group.MapGet("/legacy/trial-balance-comprobacion/sat-xml", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? periodNumber,
            [FromQuery] string? sendType,
            [FromQuery] string? companyRfc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetComprobacionTrialBalanceSatXmlLegacyAsync(
                resolvedCompanyId,
                fiscalYear ?? DateTime.UtcNow.Year,
                periodNumber ?? DateTime.UtcNow.Month,
                sendType,
                companyRfc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ElectronicAccounting_ComprobacionTrialBalanceXmlD01192");

        // L1039 brwReporteBalanzaFiscal.aspx
        group.MapGet("/legacy/trial-balance-fiscal", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? voucherStatus,
            [FromQuery] string? accountStart,
            [FromQuery] string? accountEnd,
            [FromQuery] int? accountLevel,
            [FromQuery] bool? onlyAccountsWithMovement,
            [FromQuery] bool? includeInitialBalances,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetFiscalTrialBalanceReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                voucherStatus,
                accountStart,
                accountEnd,
                accountLevel,
                onlyAccountsWithMovement ?? false,
                includeInitialBalances ?? true,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ElectronicAccounting_FiscalTrialBalanceD01192");
    }
}
