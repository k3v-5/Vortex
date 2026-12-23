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

public static class PayrollCompensationEndpointsAguinaldoTreasuryAndBonusesLegacyParity
{
    public static RouteGroupBuilder MapPayrollAguinaldoTreasuryAndBonusesLegacyParity(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/aguinaldo-treasury/{mode}", async (
            string mode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? idRecibo,
            [FromQuery] string? trabajador,
            [FromQuery] int? idBanco,
            [FromQuery] string? tipo,
            [FromQuery] string? periodo,
            [FromQuery] int? noNomina,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            if (!TryParseFiscalMode(mode, out bool esFiscal))
                return Results.BadRequest(new { error = "Modo de tesorería inválido (use fiscal o non-fiscal)." });

            var filter = new AguinaldoTreasuryFilterLegacyDto(cid, idRecibo, trabajador, idBanco, tipo, periodo, noNomina);
            var result = await service.ListAguinaldoTreasuryItemsLegacyAsync(esFiscal, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_ListAguinaldoTreasuryLegacy");

        group.MapPost("/legacy/aguinaldo-treasury/{mode}/generate-layout", async (
            string mode,
            [FromBody] GenerateAguinaldoTreasuryDepositLegacyRequest request,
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
            var result = await service.GenerateAguinaldoTreasuryDepositLayoutLegacyAsync(
                esFiscal, request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GenerateAguinaldoTreasuryLayoutLegacy");

        group.MapPost("/legacy/aguinaldo-treasury/{mode}/references", async (
            string mode,
            [FromBody] SaveAguinaldoTreasuryReferenceLegacyRequest request,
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
            var result = await service.SaveAguinaldoTreasuryReferenceLegacyAsync(
                esFiscal, request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_SaveAguinaldoTreasuryReferencesLegacy");

        group.MapDelete("/legacy/aguinaldo-treasury/{mode}/deposits/{depositId:int}", async (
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

            var result = await service.DeleteAguinaldoTreasuryDepositLegacyAsync(esFiscal, cid, depositId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_DeleteAguinaldoTreasuryDepositLegacy");

        group.MapDelete("/legacy/aguinaldo-treasury/{mode}/deposits/{depositId:int}/reference", async (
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

            var result = await service.DeleteAguinaldoTreasuryReferenceLegacyAsync(esFiscal, cid, depositId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_DeleteAguinaldoTreasuryReferenceLegacy");

        group.MapGet("/legacy/categories", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPayrollCategoriesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_ListCategoriesLegacy");

        group.MapPost("/legacy/categories", async (
            [FromBody] SavePayrollCategoryLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SavePayrollCategoryLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_SaveCategoryLegacy");

        group.MapDelete("/legacy/categories/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeletePayrollCategoryLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_DeleteCategoryLegacy");

        group.MapGet("/legacy/categories/{categoryId:int}/bonuses", async (
            int categoryId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPayrollCategoryBonusesLegacyAsync(cid, categoryId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_ListCategoryBonusesLegacy");

        group.MapPost("/legacy/categories/{categoryId:int}/bonuses", async (
            int categoryId,
            [FromBody] SavePayrollCategoryBonusLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SavePayrollCategoryBonusLegacyAsync(request with { CompanyId = cid, IdCategoria = categoryId, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_SaveCategoryBonusLegacy");

        group.MapDelete("/legacy/categories/bonuses/{bonusId:int}", async (
            int bonusId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeletePayrollCategoryBonusLegacyAsync(cid, bonusId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_DeleteCategoryBonusLegacy");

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
