using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    // Wave 7 (L1467, L1469, L1511, L1512, L1513)
    Task<Result<IReadOnlyList<BankDepositAttachmentRowWave07Dto>>> GetBankDepositsForAttachmentsWave07Async(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> AttachBankDepositComplementWave07Async(int companyId, AttachBankDepositComplementWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> ApplyInvoicesToDepositWave07Async(int companyId, ApplyInvoicesToDepositWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<EdiErrorBatchRowWave07Dto>>> GetEdiErrorBatchesWave07Async(int companyId, bool? onlyUnresolved = null, CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> ReprocessEdiErrorBatchesWave07Async(int companyId, ReprocessEdiErrorsWave07Request request, string user = "system", CancellationToken ct = default);
}
