using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class DirectDepositReimbursementService
{
    public Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> SavePettyCashDepositReferenceLegacyAsync(
        SaveTreasuryDepositReferencesLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.SaveReferencesCoreAsync(
            _dbContext, companyId, "CAJA_CHICA", request, user, ct);

    public Task<Result<TreasuryLayoutDepositItemDto>> GeneratePettyCashPolicyWithoutReferenceLegacyAsync(
        GenerateTreasuryPolicyWithoutReferenceRequest request,
        int companyId,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.GeneratePolicyWithoutReferenceCoreAsync(
            _dbContext, companyId, "CAJA_CHICA", request, user, ct);

    public Task<Result<TreasuryLayoutDepositItemDto>> CancelPettyCashDepositReferenceLegacyAsync(
        CancelTreasuryDepositReferenceRequest request,
        int companyId,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.CancelReferenceCoreAsync(
            _dbContext, companyId, "CAJA_CHICA", request, user, ct);

    public Task<Result<string>> CancelPettyCashLayoutDepositLegacyAsync(
        CancelTreasuryLayoutDepositRequest request,
        int companyId,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.CancelDepositCoreAsync(
            _dbContext, companyId, "CAJA_CHICA", request, user, ct);

    public Task<Result<int>> UndoPettyCashLayoutByTokenLegacyAsync(
        UndoTreasuryLayoutByTokenRequest request,
        int companyId,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.UndoLayoutByTokenCoreAsync(
            _dbContext, companyId, "CAJA_CHICA", request, user, ct);
}
