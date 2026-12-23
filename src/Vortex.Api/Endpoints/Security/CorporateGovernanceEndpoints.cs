using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    public static IEndpointRouteBuilder MapCorporateGovernanceEndpoints(this IEndpointRouteBuilder app)
    {
        var corporateGovernanceGroup = app.MapGroup("/api/v1/corporate-governance")
            .WithTags("Gobernanza Corporativa y Requisiciones de Personal")
            .RequireAuthorization();

        corporateGovernanceGroup.MapGet("/kpis", async (
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetKpis");

        corporateGovernanceGroup.MapGet("/shareholders", async (
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetShareholdersAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetShareholders");

        corporateGovernanceGroup.MapPost("/shareholders", async (
            [FromBody] CreateCorporateShareholderRequest request,
            IValidator<CreateCorporateShareholderRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateShareholderAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/shareholders/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateShareholder");

        corporateGovernanceGroup.MapGet("/company-groups", async (
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCompanyGroupsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetCompanyGroups");

        corporateGovernanceGroup.MapPost("/company-groups", async (
            [FromBody] CreateCorporateCompanyGroupRequest request,
            IValidator<CreateCorporateCompanyGroupRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCompanyGroupAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/company-groups/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateCompanyGroup");

        corporateGovernanceGroup.MapGet("/company-parameters", async (
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCompanyParametersAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetCompanyParameters");

        corporateGovernanceGroup.MapPost("/company-parameters", async (
            [FromBody] SaveCompanyParameterSettingRequest request,
            IValidator<SaveCompanyParameterSettingRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateCompanyParameterAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SaveCompanyParameter");

        corporateGovernanceGroup.MapGet("/base-parameters", async (
            [FromQuery] int? baseId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBaseParametersAsync(baseId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetBaseParameters");

        corporateGovernanceGroup.MapPost("/base-parameters", async (
            [FromBody] SaveOperatingBaseParameterRequest request,
            IValidator<SaveOperatingBaseParameterRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateBaseParameterAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SaveBaseParameter");

        corporateGovernanceGroup.MapGet("/operating-bases", async (
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOperatingBasesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetOperatingBases");

        corporateGovernanceGroup.MapGet("/operating-bases/{id:int}", async (
            int id,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOperatingBaseByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CorporateGovernance_GetOperatingBaseById");

        corporateGovernanceGroup.MapPost("/operating-bases", async (
            [FromBody] CreateOperatingBaseRequest request,
            IValidator<CreateOperatingBaseRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateOperatingBaseAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/operating-bases/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateOperatingBase");

        corporateGovernanceGroup.MapPut("/operating-bases/{id:int}", async (
            int id,
            [FromBody] UpdateOperatingBaseRequest request,
            IValidator<UpdateOperatingBaseRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateOperatingBaseAsync(id, request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_UpdateOperatingBase");

        corporateGovernanceGroup.MapDelete("/operating-bases/{id:int}", async (
            int id,
            string? user,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteOperatingBaseAsync(id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_DeleteOperatingBase");

        corporateGovernanceGroup.MapGet("/departments", async (
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDepartmentsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetDepartments");

        corporateGovernanceGroup.MapPost("/departments", async (
            [FromBody] CreateCorporateDepartmentRequest request,
            IValidator<CreateCorporateDepartmentRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDepartmentAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/departments/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateDepartment");

        corporateGovernanceGroup.MapGet("/job-positions", async (
            [FromQuery] int? departmentId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetJobPositionsAsync(departmentId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetJobPositions");

        corporateGovernanceGroup.MapPost("/job-positions", async (
            [FromBody] CreateCorporateJobPositionRequest request,
            IValidator<CreateCorporateJobPositionRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateJobPositionAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/job-positions/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateJobPosition");

        corporateGovernanceGroup.MapGet("/requisitions", async (
            [FromQuery] string? status,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRequisitionsAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetRequisitions");

        corporateGovernanceGroup.MapPost("/requisitions", async (
            [FromBody] CreatePersonnelRequisitionRequest request,
            IValidator<CreatePersonnelRequisitionRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateRequisitionAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/requisitions/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateRequisition");

        corporateGovernanceGroup.MapPost("/requisitions/{id:int}/approve-hr", async (
            int id,
            [FromBody] ApproveRequisitionByHrRequest request,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ApproveByHrAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ApproveByHr");

        corporateGovernanceGroup.MapPost("/requisitions/{id:int}/approve-dir", async (
            int id,
            [FromBody] ApproveRequisitionByDirectorRequest request,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ApproveByDirectorAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ApproveByDirector");

        corporateGovernanceGroup.MapPost("/requisitions/{id:int}/reject", async (
            int id,
            [FromBody] RejectRequisitionRequest request,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.RejectRequisitionAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_RejectRequisition");

        corporateGovernanceGroup.MapGet("/checklists", async (
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetChecklistSectionsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_GetChecklists");

        corporateGovernanceGroup.MapPost("/checklists/sections", async (
            [FromBody] CreatePersonnelChecklistSectionRequest request,
            IValidator<CreatePersonnelChecklistSectionRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateChecklistSectionAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/checklists/sections/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateChecklistSection");

        corporateGovernanceGroup.MapPost("/checklists/items", async (
            [FromBody] CreatePersonnelChecklistItemRequest request,
            IValidator<CreatePersonnelChecklistItemRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateChecklistItemAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/checklists/items/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_CreateChecklistItem");

        corporateGovernanceGroup.MapPost("/requisitions/{id:int}/evidences", async (
            int id,
            [FromBody] AttachRequisitionEvidenceRequest request,
            IValidator<AttachRequisitionEvidenceRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AttachRequisitionEvidenceAsync(id, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/requisitions/{id}/evidences/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_AttachEvidence");

        MapCorporateGovernanceLegacyParityGroups(corporateGovernanceGroup);
        MapWave03RoutesCatalogLegacyParity(corporateGovernanceGroup);
        MapWave15CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave19CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave20CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave21CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave22CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave23CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave24CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave25CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);
        MapWave26CorporateGovernanceOtherEndpoints(corporateGovernanceGroup);

        return app;
    }
}
