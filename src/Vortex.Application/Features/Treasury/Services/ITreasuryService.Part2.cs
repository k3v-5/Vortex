using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    // Sub-lot D-01.201: L1091–L1093 brwReporteFacturacionSaldo[_v2 / DetalleAbono].aspx
    Task<Result<IReadOnlyList<string>>> GetBillingSeriesOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<BillingBalancesReportResultLegacyDto>> QueryBillingBalancesReportLegacyAsync(
        int companyId,
        int? customerId = null,
        string? customerNameFilter = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int balanceFilterMode = 0,
        string? alias = null,
        string? serie = null,
        bool includeInTransit = false,
        bool? contraReceiptFilter = null,
        bool includeCreditNotes = false,
        bool includeCancelled = false,
        DateTime? paymentStartDateUtc = null,
        DateTime? paymentEndDateUtc = null,
        CancellationToken ct = default);

    // Sub-lot D-01.202: L1094 brwReporteFacturacionSaldoLogistica.aspx
    Task<Result<LogisticsBillingBalancesReportResultLegacyDto>> QueryLogisticsBillingBalancesReportLegacyAsync(
        int companyId,
        int? clientId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int balanceFilterMode = 0,
        string? alias = null,
        CancellationToken ct = default);
}
