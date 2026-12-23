using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFuelVoucherLegacyService
{
    Task<Result<FuelVoucherLookupsResponseDto>> GetLookupsAsync(
        int companyId,
        DateTime? referenceDateUtc,
        string? fuelType,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<FuelVoucherDetailDto>>> ListVouchersAsync(
        int companyId,
        string? mode,
        string? search,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> GetVoucherByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> SaveCompleteOrSimpleAsync(
        SaveFuelVoucherLegacyRequest request,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> SaveV2Async(
        SaveFuelVoucherV2LegacyRequest request,
        CancellationToken ct = default);

    Task<Result<FuelVoucherVerificationLegacyDto>> VerifyV2EditableAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<decimal>> GetActiveDieselCostAsync(
        int companyId,
        bool borderPrice = false,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> CancelAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> RemoveOperatorChargeAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> RetransmitAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> NotifyAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> SaveExternalAsync(
        SaveExternalFuelVoucherLegacyRequest request,
        CancellationToken ct = default);

    Task<Result<FuelVoucherDetailDto>> AuthorizeExternalAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteExternalAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default);
}
