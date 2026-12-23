using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IManeuverVoucherLegacyService
{
    Task<Result<FieldManeuverVendorDefaultDto>> GetDefaultFieldVendorAsync(
        int companyId,
        CancellationToken ct = default);

    Task<Result<FieldManeuverVerificationDto>> VerifyFieldVoucherEditableAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<ManeuverVoucherDto>> SaveFieldVoucherAsync(
        SaveFieldManeuverVoucherLegacyRequest request,
        CancellationToken ct = default);

    Task<Result<bool>> NotifyFieldVoucherAsync(
        int companyId,
        int id,
        string actorUser,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<YardContainerManeuverVoucherDto>>> ListContainerVouchersAsync(
        int companyId,
        string? search,
        CancellationToken ct = default);

    Task<Result<YardContainerManeuverVoucherDto>> GetContainerVoucherByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<YardContainerManeuverVoucherDto>> SaveContainerVoucherAsync(
        SaveYardContainerManeuverVoucherRequest request,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteContainerVoucherAsync(
        DeleteYardContainerManeuverVoucherRequest request,
        CancellationToken ct = default);
}
