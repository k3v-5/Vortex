using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class PayrollCompensationFiniquitoTreasuryAndTaxLegacyParityEndpoints
{
    public static RouteGroupBuilder MapPayrollFiniquitoTreasuryAndTaxLegacyParity(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/finiquito-treasury/{mode}", async (
            string mode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? idRecibo,
            [FromQuery] int? categoria,
            [FromQuery] string? trabajador,
            [FromQuery] int? idBanco,
            [FromQuery] string? tipo,
            [FromQuery] int? noNomina,
            [FromQuery] string? periodo,
            [FromQuery] string? referenciaFilter,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            if (!TryParseFiscalMode(mode, out bool esFiscal))
                return Results.BadRequest(new { error = "Modo de tesorería inválido (use fiscal o non-fiscal)." });

            var filter = new FiniquitoTreasuryFilterLegacyDto(
                cid, idRecibo, categoria, trabajador, idBanco, tipo, noNomina, periodo, referenciaFilter);
            var result = await service.ListFiniquitoTreasuryItemsLegacyAsync(esFiscal, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_ListFiniquitoTreasuryLegacy");

        group.MapPost("/legacy/finiquito-treasury/{mode}/generate-layout", async (
            string mode,
            [FromBody] GenerateFiniquitoTreasuryDepositLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            if (!TryParseFiscalMode(mode, out bool esFiscal))
                return Results.BadRequest(new { error = "Modo de tesorería inválido (use fiscal o non-fiscal)." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(
                esFiscal, request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GenerateFiniquitoTreasuryLayoutLegacy");

        group.MapPost("/legacy/finiquito-treasury/{mode}/reference", async (
            string mode,
            [FromBody] SaveFiniquitoTreasuryReferenceLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            if (!TryParseFiscalMode(mode, out bool esFiscal))
                return Results.BadRequest(new { error = "Modo de tesorería inválido (use fiscal o non-fiscal)." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SaveFiniquitoTreasuryReferenceLegacyAsync(
                esFiscal, request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_SaveFiniquitoTreasuryReferenceLegacy");

        group.MapPost("/legacy/finiquito-treasury/{mode}/reference-massive", async (
            string mode,
            [FromBody] SaveFiniquitoTreasuryMassiveReferenceLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            if (!TryParseFiscalMode(mode, out bool esFiscal))
                return Results.BadRequest(new { error = "Modo de tesorería inválido (use fiscal o non-fiscal)." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SaveFiniquitoTreasuryMassiveReferenceLegacyAsync(
                esFiscal, request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_SaveFiniquitoTreasuryMassiveReferenceLegacy");

        group.MapDelete("/legacy/finiquito-treasury/{mode}/deposits/{depositId:int}", async (
            string mode,
            int depositId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            if (!TryParseFiscalMode(mode, out bool esFiscal))
                return Results.BadRequest(new { error = "Modo de tesorería inválido (use fiscal o non-fiscal)." });

            var result = await service.DeleteFiniquitoTreasuryDepositLegacyAsync(
                esFiscal, cid, depositId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_DeleteFiniquitoTreasuryDepositLegacy");

        group.MapDelete("/legacy/finiquito-treasury/{mode}/deposits/{depositId:int}/reference", async (
            string mode,
            int depositId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            if (!TryParseFiscalMode(mode, out bool esFiscal))
                return Results.BadRequest(new { error = "Modo de tesorería inválido (use fiscal o non-fiscal)." });

            var result = await service.DeleteFiniquitoTreasuryReferenceLegacyAsync(
                esFiscal, cid, depositId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_DeleteFiniquitoTreasuryReferenceLegacy");

        group.MapPost("/legacy/finiquito-treasury/deposits/{depositId:int}/regenerate-policy", async (
            int depositId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.RegenerateFiniquitoTreasuryPolicyLegacyAsync(
                cid, depositId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { idPoliza = result.Value, message = "Se regeneró la poliza." })
                : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_RegenerateFiniquitoTreasuryPolicyLegacy");

        group.MapGet("/legacy/fonacot-workers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? noFonacot,
            [FromQuery] string? trabajador,
            [FromQuery] string? rfc,
            [FromQuery] string? noCredito,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListFonacotWorkersLegacyAsync(cid, noFonacot, trabajador, rfc, noCredito, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_ListFonacotWorkersLegacy");

        group.MapGet("/legacy/company-state-tax", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? id,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetCompanyStateTaxLegacyAsync(cid, id ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GetCompanyStateTaxLegacy");

        group.MapPost("/legacy/company-state-tax", async (
            [FromBody] SaveCompanyStateTaxLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SaveCompanyStateTaxLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_SaveCompanyStateTaxLegacy");

        group.MapDelete("/legacy/company-state-tax/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteCompanyStateTaxLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_DeleteCompanyStateTaxLegacy");

        return group;
    }

    private static bool TryParseFiscalMode(string mode, out bool esFiscal)
    {
        if (string.Equals(mode, "fiscal", StringComparison.OrdinalIgnoreCase))
        {
            esFiscal = true;
            return true;
        }
        if (string.Equals(mode, "non-fiscal", StringComparison.OrdinalIgnoreCase))
        {
            esFiscal = false;
            return true;
        }
        esFiscal = false;
        return false;
    }
}
