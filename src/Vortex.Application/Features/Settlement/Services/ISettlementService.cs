using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Settlement.Services;

public interface ISettlementService
{

    Task<Result<IReadOnlyList<TripSettlementSummaryDto>>> GetSettlementsAsync(
        int? companyId = null,
        string? status = null,
        CancellationToken cancellationToken = default);

    Task<Result<TripSettlementDetailDto>> GetSettlementByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<TripSettlementDetailDto>> CreateSettlementAsync(
        CreateTripSettlementRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<TripSettlementDetailDto>> CreateExpenseAsync(
        int settlementId,
        AddSettlementExpenseRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<TripSettlementDetailDto>> CreateAdvanceAsync(
        int settlementId,
        AddSettlementAdvanceRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<TripSettlementDetailDto>> AuthorizeSettlementAsync(
        int settlementId,
        AuthorizeSettlementRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<TripSettlementDetailDto>> PaySettlementAsync(
        int settlementId,
        string bankDepositReference,
        CancellationToken cancellationToken = default);

    Task<Result<FuelAuditDto>> AuditSettlementFuelAsync(
        int settlementId,
        decimal fuelPricePerLiter = 24.50m,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FuelLoadSummaryDto>>> GetFuelLoadsAsync(
        int? companyId = null,
        int? unitId = null,
        CancellationToken cancellationToken = default);

    Task<Result<FuelLoadDetailDto>> GetFuelLoadByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<FuelLoadDetailDto>> CreateFuelLoadAsync(
        CreateFuelLoadRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FuelTripAuditItemDto>>> GetFuelTripAuditsAsync(
        Vortex.Application.Dtos.FuelTripAuditFilterDto filter,
        CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.FuelTripAuditItemDto>> RegisterFuelTripAuditAsync(
        Vortex.Application.Dtos.RegisterFuelTripAuditRequest request,
        string username,
        CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.FuelAuditSummaryDto>> GetFuelAuditSummaryAsync(
        int companyId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default);
}
