// —————————————————————————————————————————————————————————————————————————————
// <copyright file="TreasuryEndpoints.D01131TreasuryLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Treasury.Services;

namespace Vortex.Api.Endpoints.Treasury
{
    public static partial class TreasuryEndpoints
    {
        public static void MapD01131TreasuryLegacyParity(RouteGroupBuilder group)
        {
            // L669: brwAutorizarViaticos.aspx
            group.MapPost("/autorizar-viaticos-operadores/search", async (
                OperatorPerDiemFilterRequestDto request,
                ITreasuryService service,
                CancellationToken ct) =>
            {
                var result = await service.GetOperatorPerDiemsAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_GetOperatorPerDiems");

            group.MapPost("/autorizar-viaticos-operadores/authorize", async (
                AuthorizeOperatorPerDiemBatchRequestDto request,
                IValidator<AuthorizeOperatorPerDiemBatchRequestDto> validator,
                ITreasuryService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.AuthorizeOperatorPerDiemBatchAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_AuthorizeOperatorPerDiemBatch");

            group.MapPost("/autorizar-viaticos-operadores/cancel", async (
                CancelOperatorPerDiemBatchRequestDto request,
                IValidator<CancelOperatorPerDiemBatchRequestDto> validator,
                ITreasuryService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.CancelOperatorPerDiemBatchAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { cancelledCount = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_CancelOperatorPerDiemBatch");

            group.MapPost("/autorizar-viaticos-operadores/revert", async (
                RevertOperatorPerDiemToRegisteredRequestDto request,
                IValidator<RevertOperatorPerDiemToRegisteredRequestDto> validator,
                ITreasuryService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.RevertOperatorPerDiemToRegisteredAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_RevertOperatorPerDiemToRegistered");

            // L670: brwAutorizaValeDiesel.aspx
            group.MapPost("/autorizar-vales-diesel/info", async (
                DieselFuelVoucherInfoRequestDto request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.GetDieselFuelVoucherInfoAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_GetDieselFuelVoucherInfo");

            group.MapPost("/autorizar-vales-diesel/authorize", async (
                AuthorizeDieselFuelVoucherRequestDto request,
                IValidator<AuthorizeDieselFuelVoucherRequestDto> validator,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.AuthorizeDieselFuelVoucherAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_AuthorizeDieselFuelVoucher");

            group.MapPost("/autorizar-vales-diesel/reject", async (
                RejectDieselFuelVoucherRequestDto request,
                IValidator<RejectDieselFuelVoucherRequestDto> validator,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var validation = await validator.ValidateAsync(request, ct);
                if (!validation.IsValid)
                {
                    return Results.BadRequest(new { errors = validation.Errors });
                }

                var result = await service.RejectDieselFuelVoucherAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_RejectDieselFuelVoucher");

            // L671: brwAuxiliarContable.aspx
            group.MapPost("/brw-auxiliar-contable/search", async (
                GeneralLedgerAuxiliaryFilterRequestDto request,
                ITreasuryService service,
                CancellationToken ct) =>
            {
                var result = await service.GetGeneralLedgerAuxiliaryAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_GetGeneralLedgerAuxiliary");

            group.MapGet("/brw-auxiliar-contable/totals/{reportToken}", async (
                string reportToken,
                ITreasuryService service,
                CancellationToken ct) =>
            {
                var result = await service.GetGeneralLedgerAuxiliaryTotalsAsync(reportToken, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Treasury_GetGeneralLedgerAuxiliaryTotals");
        }
    }
}
