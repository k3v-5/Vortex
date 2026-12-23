// —————————————————————————————————————————————————————————————————————————————
// <copyright file="PayrollEndpoints.D01131ProfitSharingLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;

namespace Vortex.Api.Endpoints.Payroll
{
    public static partial class PayrollEndpoints
    {
        public static void MapD01131ProfitSharingLegacyParity(RouteGroupBuilder group)
        {
            group.MapPost("/brw-autorizar-ptu/receipts", async (
                ProfitSharingFilterRequestDto request,
                IPayrollService service,
                CancellationToken ct) =>
            {
                var result = await service.GetProfitSharingReceiptsAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Payroll_GetProfitSharingReceipts");

            group.MapPost("/brw-autorizar-ptu/summary", async (
                ProfitSharingFilterRequestDto request,
                IPayrollService service,
                CancellationToken ct) =>
            {
                var result = await service.GetProfitSharingSummaryAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Payroll_GetProfitSharingSummary");

            group.MapPost("/brw-autorizar-ptu/authorize", async (
                AuthorizeProfitSharingRequestDto request,
                IValidator<AuthorizeProfitSharingRequestDto> validator,
                IPayrollService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.AuthorizeProfitSharingAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Payroll_AuthorizeProfitSharing");

            group.MapPost("/brw-autorizar-ptu/cancel", async (
                CancelProfitSharingAuthorizationRequestDto request,
                IValidator<CancelProfitSharingAuthorizationRequestDto> validator,
                IPayrollService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.CancelProfitSharingAuthorizationAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { cancelledCount = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Payroll_CancelProfitSharingAuthorization");
        }
    }
}
