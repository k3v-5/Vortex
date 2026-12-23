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

public static class PayrollCompensationTaxAndGeneralTreasuryLegacyParityEndpoints
{
    public static RouteGroupBuilder MapPayrollTaxAndGeneralTreasuryLegacyParity(this RouteGroupBuilder group)
    {
        // ─── abcNominaTablaISR.aspx (L368) ───

        group.MapGet("/legacy/statutory-tables/isr", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? periodicidad,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListIsrBracketsLegacyAsync(cid, periodicidad, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_ListIsrBracketsLegacy");

        group.MapGet("/legacy/statutory-tables/isr/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetIsrBracketByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GetIsrBracketByIdLegacy");

        group.MapPost("/legacy/statutory-tables/isr", async (
            [FromBody] SavePayrollTaxIsrBracketLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SaveIsrBracketLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_SaveIsrBracketLegacy");

        group.MapDelete("/legacy/statutory-tables/isr/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteIsrBracketLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_DeleteIsrBracketLegacy");

        group.MapGet("/legacy/statutory-tables/isr/can-modify", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var u = string.IsNullOrWhiteSpace(user) ? (tenantContext.CurrentUser ?? "SYSTEM") : user;
            var result = await service.CanUserModifyIsrLegacyAsync(cid, u, ct);
            return result.IsSuccess ? Results.Ok(new { canModify = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_CanUserModifyIsrLegacy");

        // ─── abcNominaTablaSubsidioEmpleo.aspx (L369) ───

        group.MapGet("/legacy/statutory-tables/employment-subsidies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? periodicidad,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListEmploymentSubsidiesLegacyAsync(cid, periodicidad, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_ListEmploymentSubsidiesLegacy");

        group.MapGet("/legacy/statutory-tables/employment-subsidies/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetEmploymentSubsidyByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GetEmploymentSubsidyByIdLegacy");

        group.MapPost("/legacy/statutory-tables/employment-subsidies", async (
            [FromBody] SavePayrollEmploymentSubsidyBracketLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SaveEmploymentSubsidyLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_SaveEmploymentSubsidyLegacy");

        group.MapDelete("/legacy/statutory-tables/employment-subsidies/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteEmploymentSubsidyLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_DeleteEmploymentSubsidyLegacy");

        // ─── abcNominaTesoreriaFiscal.aspx (L370) & abcNominaTesoreriaNoFiscal.aspx (L371) ───

        group.MapGet("/legacy/general-treasury/{mode}", async (
            string mode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? idRecibo,
            [FromQuery] string? trabajador,
            [FromQuery] int? idBanco,
            [FromQuery] string? tipo,
            [FromQuery] string? noNomina,
            [FromQuery] string? referencia,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            bool esFiscal = string.Equals(mode, "fiscal", StringComparison.OrdinalIgnoreCase);

            var filter = new GeneralTreasuryFilterLegacyDto(
                cid, idRecibo, trabajador, idBanco, null, null, tipo, null, noNomina, referencia);
            var result = await service.ListGeneralTreasuryReceiptsLegacyAsync(esFiscal, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_ListGeneralTreasuryReceiptsLegacy");

        group.MapPost("/legacy/general-treasury/{mode}/generate-deposit", async (
            string mode,
            [FromBody] GenerateGeneralTreasuryDepositLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            bool esFiscal = string.Equals(mode, "fiscal", StringComparison.OrdinalIgnoreCase);

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.GenerateGeneralTreasuryDepositLegacyAsync(
                esFiscal, request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(new { generatedIds = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GenerateGeneralTreasuryDepositLegacy");

        group.MapGet("/legacy/general-treasury/{mode}/alerts", async (
            string mode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            bool esFiscal = string.Equals(mode, "fiscal", StringComparison.OrdinalIgnoreCase);

            var result = await service.GetGeneralTreasuryAlertLegacyAsync(esFiscal, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GetGeneralTreasuryAlertLegacy");

        // ─── abcNominaTesoreriaNoFiscalCXP.aspx (L372) ───

        group.MapPost("/legacy/general-treasury/non-fiscal/generate-cxp", async (
            [FromBody] GenerateNoFiscalCxpLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.GenerateNoFiscalCxpLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("Payroll_GenerateNoFiscalCxpLegacy");

        return group;
    }
}
