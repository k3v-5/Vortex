namespace Vortex.Api.Endpoints.Operations;

using Vortex.Application.Tenancy;

using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Application.Features.DriverTravelExpenses.Services;

public static class DriverExpensesEndpoints
{
    public static IEndpointRouteBuilder MapDriverExpensesEndpoints(this IEndpointRouteBuilder app)
    {
        var driverExpensesGroup = app.MapGroup("/api/v1/driver-expenses").WithTags("DriverTravelExpenses - Viáticos de Operadores y Comprobación de Gastos");

        driverExpensesGroup.MapGet("/summary", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSummaryAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_GetSummary");

        driverExpensesGroup.MapGet("/advances", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            string? status,
            int? operatorId,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAdvancesAsync(status, operatorId, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_GetAdvances");

        driverExpensesGroup.MapGet("/advances/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAdvanceDetailAsync(id, cid, ct);
            return result is not null ? Results.Ok(result) : Results.NotFound(new { message = $"No se encontró la solicitud de viático {id}" });
        }).WithName("DriverExpenses_GetAdvanceById");

        driverExpensesGroup.MapPost("/advances", async (
            CreateDriverAdvancePayload payload,
            IValidator<CreateDriverAdvancePayload> validator,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(payload, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateAdvanceAsync(payload, cid, ct);
            return Results.Created($"/api/v1/driver-expenses/advances/{result.Id}", result);
        }).WithName("DriverExpenses_CreateAdvance");

        driverExpensesGroup.MapPost("/advances/{id:int}/authorize", async (
            int id,
            AuthorizeDriverAdvancePayload payload,
            IValidator<AuthorizeDriverAdvancePayload> validator,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(payload, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizeAdvanceAsync(id, payload, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_AuthorizeAdvance");

        driverExpensesGroup.MapPost("/advances/{id:int}/disburse", async (
            int id,
            DisburseDriverAdvancePayload payload,
            IValidator<DisburseDriverAdvancePayload> validator,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(payload, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DisburseAdvanceAsync(id, payload, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_DisburseAdvance");

        driverExpensesGroup.MapPost("/advances/{id:int}/proofs", async (
            int id,
            RegisterExpenseProofPayload payload,
            IValidator<RegisterExpenseProofPayload> validator,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(payload, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterExpenseProofAsync(id, payload, cid, ct);
            return Results.Created($"/api/v1/driver-expenses/proofs/{result.Id}", result);
        }).WithName("DriverExpenses_RegisterExpenseProof");

        driverExpensesGroup.MapPost("/proofs/{id:int}/audit", async (
            int id,
            AuditExpenseProofPayload payload,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuditExpenseProofAsync(id, payload, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_AuditExpenseProof");

        driverExpensesGroup.MapPost("/advances/{id:int}/liquidate", async (
            int id,
            LiquidateAdvancePayload payload,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.LiquidateAdvanceAsync(id, payload, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_LiquidateAdvance");

        driverExpensesGroup.MapPost("/advances/{id:int}/cancel", async (
            int id,
            CancelAdvancePayload payload,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CancelAdvanceAsync(id, payload, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_CancelAdvance");

        driverExpensesGroup.MapPost("/advances/consolidate", async (
            ConsolidateAdvancesPayload payload,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ConsolidateAdvancesAsync(payload, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_ConsolidateAdvances");

        driverExpensesGroup.MapPost("/advances/{id:int}/partner-deductions", async (
            int id,
            CreatePartnerDeductionPayload payload,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePartnerDeductionAsync(id, payload, cid, ct);
            return Results.Created($"/api/v1/driver-expenses/advances/{id}/partner-deductions/{result.Id}", result);
        }).WithName("DriverExpenses_CreatePartnerDeduction");

        driverExpensesGroup.MapGet("/proofs/pending", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingExpenseProofsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_GetPendingExpenseProofs");

        driverExpensesGroup.MapGet("/lookups/{catalogType}", async (
            string catalogType,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetLookupsAsync(catalogType, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_GetLookups");

        driverExpensesGroup.MapGet("/advances/team-split", async (
            int conceptId,
            int operator1Id,
            int? operator2Id,
            string? tripLogIds,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.GetTeamAdvanceSplitDetailsAsync(conceptId, operator1Id, operator2Id, tripLogIds, cid, ct);
            return Results.Ok(result);
        }).WithName("DriverExpenses_GetTeamAdvanceSplitDetails");

        driverExpensesGroup.MapPost("/advances/team-split", async (
            [FromBody] SplitTeamAdvancePayload payload,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.SplitTeamAdvanceAsync(payload, cid, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(new { error = result.Message });
        }).WithName("DriverExpenses_SplitTeamAdvance");

        driverExpensesGroup.MapPost("/proofs/legacy-save", async (
            [FromBody] SaveExpenseProofLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.SaveExpenseProofLegacyAsync(request, cid, ct);
            return result.Id > 0 ? Results.Ok(result) : Results.BadRequest(new { error = result.Message });
        }).WithName("DriverExpenses_SaveExpenseProofLegacy");

        driverExpensesGroup.MapDelete("/proofs/legacy/{id:int}", async (
            int id,
            [FromQuery] bool? isWithoutTrip,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var msg = await service.DeleteExpenseProofLegacyAsync(id, isWithoutTrip ?? false, user ?? tenantContext.CurrentUser, cid, ct);
            return msg.Contains("Eliminado", StringComparison.OrdinalIgnoreCase)
                ? Results.Ok(new { message = msg })
                : Results.BadRequest(new { error = msg });
        }).WithName("DriverExpenses_DeleteExpenseProofLegacy");

        driverExpensesGroup.MapPost("/proofs/{id:int}/unlink-cfdi", async (
            int id,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var msg = await service.UnlinkCfdiFromExpenseProofAsync(id, user ?? tenantContext.CurrentUser, cid, ct);
            return Results.Ok(new { message = msg });
        }).WithName("DriverExpenses_UnlinkCfdiFromExpenseProof");

        driverExpensesGroup.MapPost("/proofs/taxes", async (
            [FromBody] AddExpenseProofTaxRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var (success, message, taxLine) = await service.AddExpenseProofTaxLineAsync(request, cid, ct);
            return success ? Results.Ok(new { message, taxLine }) : Results.BadRequest(new { error = message });
        }).WithName("DriverExpenses_AddExpenseProofTaxLine");

        driverExpensesGroup.MapDelete("/proofs/taxes/{taxId:int}", async (
            int taxId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var (success, message) = await service.DeleteExpenseProofTaxLineAsync(taxId, user ?? tenantContext.CurrentUser, cid, ct);
            return success ? Results.Ok(new { message }) : Results.BadRequest(new { error = message });
        }).WithName("DriverExpenses_DeleteExpenseProofTaxLine");

        DriverExpensesEndpointsComprobarParity.MapComprobarLegacyParity(driverExpensesGroup);
        driverExpensesGroup.MapViaticosConsolidationAndBalanceParity();
        driverExpensesGroup.MapWorkerExpensePoliciesD01110Parity();

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
