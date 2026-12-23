using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Treasury.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    // Wave 2 (L1138 brwReporteRemesa.aspx & L1143 brwReporteSaldoVencidoCobrado.aspx)
    Task<Result<RemittanceReportWave02Dto>> QueryRemittanceReportWave02Async(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? category = null, string? referenceSearch = null, CancellationToken ct = default);
    Task<Result<OverdueCollectedAgingReportWave02Dto>> QueryOverdueCollectedBalanceWave02Async(int companyId, DateTime? cutoffDateUtc = null, int intervalDays = 30, string? customerSearch = null, bool includeDetail = true, CancellationToken ct = default);
}
