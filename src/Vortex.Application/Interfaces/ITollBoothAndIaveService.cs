using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ITollBoothAndIaveService
{
    Task<Result<TollBoothDashboardMetricsDto>> GetDashboardMetricsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TollBoothMasterDto>>> GetTollBoothsAsync(int companyId, string? searchTerm, string? concessionaire, CancellationToken cancellationToken = default);
    Task<Result<TollBoothMasterDto>> GetTollBoothByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<TollBoothMasterDto>> CreateTollBoothAsync(CreateTollBoothMasterDto dto, int companyId, string username, CancellationToken cancellationToken = default);
    Task<Result<TollBoothMasterDto>> UpdateTollBoothAsync(int id, UpdateTollBoothMasterDto dto, int companyId, string username, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<IaveTagTransactionDto>>> GetTagTransactionsAsync(int companyId, string? status, string? tagNumber, string? unitNumber, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken = default);
    Task<Result<int>> ImportTagTransactionsBatchAsync(IEnumerable<ImportIaveTagTransactionDto> transactions, int companyId, string username, CancellationToken cancellationToken = default);
    Task<Result<IaveTagTransactionDto>> AuthorizeTransactionAsync(int id, AuthorizeTollTransactionDto dto, int companyId, string username, CancellationToken cancellationToken = default);

    Task<Result<TollConcessionCfdiReconciliationDto>> ReconcileWithCfdiAsync(ReconcileTollWithCfdiDto dto, int companyId, string username, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TollConcessionCfdiReconciliationDto>>> GetCfdiReconciliationsAsync(int companyId, string? status, CancellationToken cancellationToken = default);

    Task<Result<TollClearanceDisputeDto>> CreateDisputeAsync(RegisterTollDisputeDto dto, int companyId, string username, CancellationToken cancellationToken = default);
    Task<Result<TollClearanceDisputeDto>> ResolveDisputeAsync(int id, ResolveTollDisputeDto dto, int companyId, string username, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TollClearanceDisputeDto>>> GetDisputesAsync(int companyId, string? status, CancellationToken cancellationToken = default);

    Task<Result<TollTripLiquidationAssignmentDto>> AssignToTripLiquidationAsync(AssignTollToTripLiquidationDto dto, int companyId, string username, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TollTripLiquidationAssignmentDto>>> GetTripLiquidationAssignmentsAsync(int tripAssignmentId, int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TollBoothAuditLogDto>>> GetAuditLogsAsync(int companyId, int? entityId, string? entityType, CancellationToken cancellationToken = default);
}
