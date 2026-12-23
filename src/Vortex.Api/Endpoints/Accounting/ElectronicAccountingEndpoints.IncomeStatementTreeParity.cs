using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ElectronicAccounting.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static class ElectronicAccountingEndpointsIncomeStatementTreeParity
{
    public static void MapElectronicAccountingIncomeStatementTreeLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/income-statement/configurations/legacy/named", async (
            [FromBody] SaveIncomeStatementLayoutConfigurationLegacyRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveIncomeStatementNamedConfigurationLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_SaveIncomeStatementNamedConfigurationLegacy");

        group.MapPost("/income-statement/configurations/{id:int}/legacy/duplicate", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DuplicateIncomeStatementConfigurationLegacyAsync(cid, id, user ?? tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_DuplicateIncomeStatementConfigurationLegacy");

        group.MapGet("/income-statement/configurations/{id:int}/legacy/tree", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetIncomeStatementTreeLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_GetIncomeStatementTreeLegacy");

        group.MapPost("/income-statement/titles/legacy", async (
            [FromBody] SaveIncomeStatementTitleRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveIncomeStatementTitleLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_SaveIncomeStatementTitleLegacy");

        group.MapDelete("/income-statement/titles/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteIncomeStatementTitleLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_DeleteIncomeStatementTitleLegacy");

        group.MapPost("/income-statement/titles/{id:int}/legacy/move", async (
            int id,
            [FromBody] MoveIncomeStatementNodeRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.MoveIncomeStatementTitleLegacyAsync(cid, id, request.Direction, request.User ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_MoveIncomeStatementTitleLegacy");

        group.MapPost("/income-statement/subtitles/legacy", async (
            [FromBody] SaveIncomeStatementSubtitleRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveIncomeStatementSubtitleLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_SaveIncomeStatementSubtitleLegacy");

        group.MapDelete("/income-statement/subtitles/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteIncomeStatementSubtitleLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_DeleteIncomeStatementSubtitleLegacy");

        group.MapPost("/income-statement/subtitles/{id:int}/legacy/move", async (
            int id,
            [FromBody] MoveIncomeStatementNodeRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.MoveIncomeStatementSubtitleLegacyAsync(cid, id, request.Direction, request.User ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_MoveIncomeStatementSubtitleLegacy");

        group.MapPost("/income-statement/accounts/legacy", async (
            [FromBody] AddIncomeStatementAccountRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddIncomeStatementAccountLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_AddIncomeStatementAccountLegacy");

        group.MapDelete("/income-statement/accounts/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteIncomeStatementAccountLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_DeleteIncomeStatementAccountLegacy");

        group.MapPost("/income-statement/accounts/{id:int}/legacy/move", async (
            int id,
            [FromBody] MoveIncomeStatementNodeRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.MoveIncomeStatementAccountLegacyAsync(cid, id, request.Direction, request.User ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_MoveIncomeStatementAccountLegacy");

        group.MapPost("/income-statement/related-titles/legacy", async (
            [FromBody] AddIncomeStatementRelatedTitleRequest request,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddIncomeStatementRelatedTitleLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_AddIncomeStatementRelatedTitleLegacy");

        group.MapDelete("/income-statement/related-titles/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteIncomeStatementRelatedTitleLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_DeleteIncomeStatementRelatedTitleLegacy");
    }
}
