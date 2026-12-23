using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IInternationalDispatchService
{
    Task<Result<InternationalDispatchSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<TransferCustomsCrossingDto>>> GetCrossingsAsync(
        int companyId,
        string? filter = null,
        TransferCrossingStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default);

    Task<Result<TransferCustomsCrossingDto>> GetCrossingByIdAsync(int id, CancellationToken ct = default);

    Task<Result<TransferCustomsCrossingDto>> CreateCrossingAsync(CreateTransferCrossingDto dto, CancellationToken ct = default);

    Task<Result<TransferCustomsCrossingDto>> UpdateCrossingStatusAsync(UpdateTransferCrossingStatusDto dto, CancellationToken ct = default);

    Task<Result<TransferCustomsCrossingCheckpointDto>> CreateCheckpointAsync(AddTransferCheckpointDto dto, CancellationToken ct = default);

    Task<Result<List<TransferCustomsCrossingCheckpointDto>>> GetCheckpointsByCrossingIdAsync(int crossingId, CancellationToken ct = default);

    Task<Result<List<BridgeCrossingTariffDto>>> GetTariffsAsync(
        int companyId,
        string? bridge = null,
        ManeuverServiceType? serviceType = null,
        CancellationToken ct = default);

    Task<Result<BridgeCrossingTariffDto>> GetTariffByIdAsync(int id, CancellationToken ct = default);

    Task<Result<BridgeCrossingTariffDto>> CreateTariffAsync(CreateBridgeCrossingTariffDto dto, CancellationToken ct = default);

    Task<Result<List<CustomsManeuverVoucherDto>>> GetManeuverVouchersAsync(
        int companyId,
        string? filter = null,
        ManeuverVoucherStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default);

    Task<Result<CustomsManeuverVoucherDto>> GetManeuverVoucherByIdAsync(int id, CancellationToken ct = default);

    Task<Result<CustomsManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateCustomsManeuverVoucherDto dto, CancellationToken ct = default);

    Task<Result<CustomsManeuverVoucherDto>> AuthorizeManeuverVoucherAsync(AuthorizeManeuverVoucherDto dto, CancellationToken ct = default);

    Task<Result<CustomsManeuverVoucherDto>> CancelManeuverVoucherAsync(CancelManeuverVoucherDto dto, CancellationToken ct = default);

    Task<Result<List<ManeuverVoucherReconciliationDto>>> GetReconciliationsAsync(
        int companyId,
        string? filter = null,
        VoucherReconciliationStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default);

    Task<Result<ManeuverVoucherReconciliationDto>> CreateReconciliationAsync(CreateManeuverVoucherReconciliationDto dto, CancellationToken ct = default);
}
