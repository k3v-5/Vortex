using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Treasury.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    // Wave 3 (L1163 brwReporteTraspasosEntreCuentas & L1181 brwSaldoDeFacturas)
    Task<Result<AccountTransfersReportWave03Dto>> QueryAccountTransfersReportWave03Async(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? referenceSearch = null, string? status = null, CancellationToken ct = default);
    Task<Result<CancelAccountTransferWave03Response>> CancelAccountTransferWave03Async(int companyId, int movementId, string? performedBy = null, CancellationToken ct = default);
    Task<Result<InvoiceLitigationBalancesReportWave03Dto>> QueryInvoiceLitigationBalancesWave03Async(int companyId, string? customerSearch = null, string? folio = null, bool? onlyPending = null, CancellationToken ct = default);
}
