// —————————————————————————————————————————————————————————————————————————————
// <copyright file="CorporateGovernanceEndpoints.D01131SystemHelpLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security
{
    public static partial class CorporateGovernanceEndpoints
    {
        public static void MapD01131SystemHelpLegacyParity(RouteGroupBuilder group)
        {
            // L672: brwAyuda.aspx
            group.MapPost("/documentation/sections", async (
                SystemModuleHelpRequestDto request,
                ICorporateGovernanceService service,
                CancellationToken ct) =>
            {
                var result = await service.GetSystemModuleHelpDocumentationAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("CorporateGovernance_GetSystemModuleHelpDocumentation");

            group.MapGet("/documentation/assistant-id", async (
                string pageReference,
                ICorporateGovernanceService service,
                CancellationToken ct) =>
            {
                var result = await service.GetSystemModuleAssistantIdAsync(pageReference, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("CorporateGovernance_GetSystemModuleAssistantId");
        }
    }
}
