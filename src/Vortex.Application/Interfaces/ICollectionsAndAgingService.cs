using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ICollectionsAndAgingService
{
    Task<Result<AccountsReceivableInvoiceDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default);
    Task<Result<AccountsReceivableInvoiceDto>> GetInvoiceByFolioAsync(string invoiceFolio, CancellationToken ct = default);
    Task<Result<List<AccountsReceivableInvoiceDto>>> GetInvoicesAsync(int? customerId = null, bool? isOverdue = null, CancellationToken ct = default);
    Task<Result<int>> RecalculateInvoicesAgingAsync(CancellationToken ct = default);
    Task<Result<AgingReportSummaryDto>> GetAgingReportSummaryAsync(DateTime? asOfDate = null, CancellationToken ct = default);

    Task<Result<AccountsReceivableInvoiceDto>> CreateInvoiceAsync(CreateAccountsReceivableInvoiceRequest request, CancellationToken ct = default);

    Task<Result<CashFlowCollectionForecastDto>> CreateForecastAsync(CreateCollectionForecastRequest request, CancellationToken ct = default);
    Task<Result<CashFlowCollectionForecastDto>> GetForecastByIdAsync(int forecastId, CancellationToken ct = default);
    Task<Result<List<CashFlowCollectionForecastDto>>> GetForecastsAsync(bool? isClosed = null, CancellationToken ct = default);
    Task<Result<CashFlowForecastDetailDto>> ReconcileForecastCollectionAsync(ReconcileForecastCollectionRequest request, CancellationToken ct = default);
    Task<Result<CashFlowCollectionForecastDto>> CloseForecastAsync(CloseCollectionForecastRequest request, CancellationToken ct = default);

    Task<Result<RetailInvoiceAddendaDto>> GetAddendaByInvoiceIdAsync(int invoiceId, CancellationToken ct = default);
    Task<Result<RetailInvoiceAddendaDto>> AttachRetailAddendaAsync(AttachRetailAddendaRequest request, CancellationToken ct = default);
    Task<Result<RetailInvoiceAddendaDto>> ValidateAndInjectAddendaAsync(int addendaId, CancellationToken ct = default);

    Task<Result<BillingFrequencyRuleDto>> UpdateBillingFrequencyRuleAsync(SaveBillingFrequencyRuleRequest request, CancellationToken ct = default);
    Task<Result<List<BillingFrequencyRuleDto>>> GetBillingFrequencyRulesAsync(CancellationToken ct = default);

    Task<Result<CollectionsDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default);

    // Sub-lot D-01.187: L1005 brwPronosticoCobranza.aspx & L1007 brwPronosticosDeCobranza.aspx
    Task<Result<DynamicCollectionForecastResultLegacyDto>> QueryDynamicCollectionForecastLegacyAsync(int companyId, DateTime? cutoffDateUtc = null, int intervalDays = 7, int? customerId = null, bool showDetail = false, CancellationToken ct = default);
    Task<Result<ScheduledCollectionProjectionResultLegacyDto>> QueryScheduledCollectionsProjectionLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? timeInterval = "MES", string? includeCustomers = null, string? excludeCustomers = null, CancellationToken ct = default);
}
