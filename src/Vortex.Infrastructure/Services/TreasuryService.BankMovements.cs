using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Treasury;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    private TreasuryBankMovementsService BankMovementsOps =>
        _bankMovementsService ??= new TreasuryBankMovementsService(_context, _policyProvider, _tenantContext, _logger, _createMovementValidator, _reconcileMovementValidator);

    private TreasuryBankMovementsService? _bankMovementsService;

    public Task<Result<IReadOnlyList<BankMovementSummaryDto>>> GetBankMovementsAsync(
        int? companyId = null, int? accountId = null, string? status = null, CancellationToken cancellationToken = default) =>
        BankMovementsOps.GetBankMovementsAsync(companyId, accountId, status, cancellationToken);

    public Task<Result<BankMovementDetailDto>> GetBankMovementByIdAsync(int id, CancellationToken cancellationToken = default) =>
        BankMovementsOps.GetBankMovementByIdAsync(id, cancellationToken);

    public Task<Result<BankMovementDetailDto>> CreateBankMovementAsync(
        CreateBankMovementRequest request, CancellationToken cancellationToken = default) =>
        BankMovementsOps.CreateBankMovementAsync(request, cancellationToken);

    public Task<Result<BankMovementDetailDto>> ReconcileMovementAsync(
        int movementId, ReconcileBankMovementRequest request, CancellationToken cancellationToken = default) =>
        BankMovementsOps.ReconcileMovementAsync(movementId, request, cancellationToken);
}
