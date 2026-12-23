using System.Collections.Generic;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Application.Features.ImssAffiliation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ImssAffiliationEndpoints
{
    public static IEndpointRouteBuilder MapImssAffiliationEndpoints(this IEndpointRouteBuilder app)
    {
        var imssAffiliationGroup = app.MapGroup("/api/v1/imss-affiliation").WithTags("ImssAffiliation");

        imssAffiliationGroup.MapGet("/summary", async (
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetSummary");

        imssAffiliationGroup.MapGet("/movements", async (
            [FromQuery] string? movementType,
            [FromQuery] string? status,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMovementsAsync(movementType, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetMovements");

        imssAffiliationGroup.MapGet("/movements/{id:int}", async (
            int id,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMovementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ImssAffiliation_GetMovementById");

        imssAffiliationGroup.MapPost("/movements", async (
            [FromBody] CreateImssAffiliationMovementRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMovementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-affiliation/movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_CreateMovement");

        imssAffiliationGroup.MapPut("/movements/{id:int}/status", async (
            int id,
            [FromBody] UpdateImssMovementStatusRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateMovementStatusAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_UpdateMovementStatus");

        imssAffiliationGroup.MapPost("/movements/generate-idse", async (
            [FromBody] List<int> movementIds,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateIdseBatchAsync(movementIds, ct);
            return result.IsSuccess ? Results.Ok(new { batchFolio = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GenerateIdseBatch");

        imssAffiliationGroup.MapGet("/disabilities", async (
            [FromQuery] string? branch,
            [FromQuery] string? status,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDisabilitiesAsync(branch, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetDisabilities");

        imssAffiliationGroup.MapGet("/disabilities/{id:int}", async (
            int id,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDisabilityByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ImssAffiliation_GetDisabilityById");

        imssAffiliationGroup.MapPost("/disabilities", async (
            [FromBody] CreateMedicalDisabilityRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDisabilityAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-affiliation/disabilities/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_CreateDisability");

        imssAffiliationGroup.MapPut("/disabilities/{id:int}/audit", async (
            int id,
            [FromBody] AuditMedicalDisabilityRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.AuditDisabilityAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_AuditDisability");

        imssAffiliationGroup.MapGet("/salary-categories", async (
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSalaryCategoriesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetSalaryCategories");

        imssAffiliationGroup.MapPost("/salary-categories", async (
            [FromBody] CreateOperatorSalaryCategoryRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSalaryCategoryAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-affiliation/salary-categories/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_CreateSalaryCategory");

        imssAffiliationGroup.MapGet("/salary-categories/{id:int}", async (
            int id,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSalaryCategoryByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ImssAffiliation_GetSalaryCategoryById");

        imssAffiliationGroup.MapPost("/salary-categories/legacy-account", async (
            [FromBody] SaveLegacyOperatorSalaryAccountCategoryRequest request,
            IValidator<SaveLegacyOperatorSalaryAccountCategoryRequest> validator,
            ITenantContext tenantContext,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var adjusted = request with { User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveLegacySalaryAccountCategoryAsync(adjusted, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).WithName("ImssAffiliation_SaveLegacySalaryAccountCategory");

        imssAffiliationGroup.MapDelete("/salary-categories/{id:int}/legacy-account", async (
            int id,
            ITenantContext tenantContext,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteLegacySalaryAccountCategoryAsync(id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_DeleteLegacySalaryAccountCategory");

        imssAffiliationGroup.MapGet("/deduction-concepts", async (
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDeductionConceptsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetDeductionConcepts");

        imssAffiliationGroup.MapPost("/deduction-concepts", async (
            [FromBody] CreatePayrollDeductionConceptRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDeductionConceptAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-affiliation/deduction-concepts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_CreateDeductionConcept");

        imssAffiliationGroup.MapGet("/group-deduction-rules", async (
            [FromQuery] string? targetGroup,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetGroupDeductionRulesAsync(targetGroup, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetGroupDeductionRules");

        imssAffiliationGroup.MapPost("/group-deduction-rules", async (
            [FromBody] CreateGroupDeductionRuleRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateGroupDeductionRuleAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-affiliation/group-deduction-rules/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_CreateGroupDeductionRule");

        imssAffiliationGroup.MapGet("/minimum-wages", async (
            [FromQuery] int? year,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMinimumWageRatesAsync(year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetMinimumWages");

        imssAffiliationGroup.MapPost("/minimum-wages", async (
            [FromBody] CreateMinimumWageRateRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMinimumWageRateAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-affiliation/minimum-wages/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_CreateMinimumWage");

        imssAffiliationGroup.MapGet("/alimony-orders", async (
            [FromQuery] string? status,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAlimonyOrdersAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_GetAlimonyOrders");

        imssAffiliationGroup.MapGet("/alimony-orders/{id:int}", async (
            int id,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAlimonyOrderByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ImssAffiliation_GetAlimonyOrderById");

        imssAffiliationGroup.MapPost("/alimony-orders", async (
            [FromBody] CreateAlimonyPensionOrderRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAlimonyOrderAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/imss-affiliation/alimony-orders/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_CreateAlimonyOrder");

        imssAffiliationGroup.MapPut("/alimony-orders/{id:int}/status", async (
            int id,
            [FromBody] UpdateAlimonyPensionStatusRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAlimonyOrderStatusAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_UpdateAlimonyStatus");

        MapOperatorCategoriesParityEndpoints(imssAffiliationGroup);
        return app;
    }
}
