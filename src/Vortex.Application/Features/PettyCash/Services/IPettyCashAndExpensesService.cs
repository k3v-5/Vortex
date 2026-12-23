using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.PettyCash.Dtos;

namespace Vortex.Application.Features.PettyCash.Services;

public interface IPettyCashAndExpensesService
{

    Task<Result<PettyCashFundDto>> CreateOrUpdateFundAsync(int? id, CreateOrUpdatePettyCashFundPayload payload, CancellationToken cancellationToken = default);
    Task<List<PettyCashFundDto>> GetFundsAsync(CancellationToken cancellationToken = default);
    Task<Result<PettyCashFundDetailDto>> GetFundDetailAsync(int fundId, CancellationToken cancellationToken = default);

    Task<Result<PettyCashMovementDto>> CreateMovementAsync(CreatePettyCashMovementPayload payload, CancellationToken cancellationToken = default);
    Task<List<PettyCashMovementDto>> GetMovementsAsync(int? fundId = null, CancellationToken cancellationToken = default);
    Task<Result<PettyCashVoucherDetailDto>> CreateVoucherDetailAsync(AddVoucherDetailPayload payload, CancellationToken cancellationToken = default);
    Task<List<PettyCashVoucherDetailDto>> GetVoucherDetailsAsync(int movementId, CancellationToken cancellationToken = default);

    Task<Result<ExtraordinaryTripExpenseDto>> CreateExtraordinaryExpenseAsync(RegisterExtraordinaryExpensePayload payload, CancellationToken cancellationToken = default);
    Task<List<ExtraordinaryTripExpenseDto>> GetExtraordinaryExpensesAsync(string? status = null, CancellationToken cancellationToken = default);

    Task<Result<bool>> AuthorizeTransactionAsync(AuthorizeMovementOrExpensePayload payload, CancellationToken cancellationToken = default);
    Task<Result<bool>> ProcessInterFundTransferAsync(InterFundTransferPayload payload, CancellationToken cancellationToken = default);

    Task<PettyCashSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
