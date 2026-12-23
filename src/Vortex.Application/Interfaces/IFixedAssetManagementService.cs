using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFixedAssetManagementService
{

    Task<Result<IReadOnlyList<FixedAssetTypeDto>>> GetFixedAssetTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<FixedAssetTypeDto>> CreateFixedAssetTypeAsync(int companyId, CreateFixedAssetTypeRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FixedAssetInvoiceConceptDto>>> GetFixedAssetInvoiceConceptsAsync(int companyId, CancellationToken ct = default);
    Task<Result<FixedAssetInvoiceConceptDto>> CreateFixedAssetInvoiceConceptAsync(int companyId, CreateFixedAssetInvoiceConceptRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FixedAssetDisposalInvoiceDto>>> GetDisposalInvoicesAsync(int companyId, CancellationToken ct = default);
    Task<Result<FixedAssetDisposalInvoiceDto>> GetDisposalInvoiceByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<FixedAssetDisposalInvoiceDto>> CreateDisposalInvoiceAsync(int companyId, CreateFixedAssetDisposalInvoiceRequest request, string user, CancellationToken ct = default);
    Task<Result<FixedAssetDisposalInvoiceDto>> StampDisposalInvoiceAsync(int companyId, int invoiceId, string user, CancellationToken ct = default);
    Task<Result<bool>> CancelDisposalInvoiceAsync(int companyId, CancelFixedAssetDisposalInvoiceRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FixedAssetAcquisitionInvoiceDto>>> GetAcquisitionInvoicesAsync(int companyId, CancellationToken ct = default);
    Task<Result<FixedAssetAcquisitionInvoiceDto>> CreateAcquisitionInvoiceAsync(int companyId, RegisterFixedAssetAcquisitionInvoiceRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>> GetDepreciationLedgerAsync(int companyId, int? year, int? month, int? assetId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>> GenerateMonthlyDepreciationAsync(int companyId, GenerateMonthlyDepreciationRequest request, string user, CancellationToken ct = default);
    Task<Result<bool>> CancelDepreciationPolicyAsync(int companyId, CancelMonthlyDepreciationPolicyRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<MobileAssetTelemetryPositionDto>>> GetTelemetryPositionsAsync(int companyId, CancellationToken ct = default);
    Task<Result<MobileAssetTelemetryPositionDto>> UpdateTelemetryPositionAsync(int companyId, UpdateAssetTelemetryRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<AssetIdleUnitMonitoringDto>>> GetIdleUnitMonitoringListAsync(int companyId, CancellationToken ct = default);
    Task<Result<bool>> AuthorizeIdleUnitDispatchAsync(int companyId, AuthorizeIdleUnitDispatchDto request, string user, CancellationToken ct = default);

    Task<Result<FixedAssetKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.199: L1079 brwReporteDepreciacionUnidad.aspx
    Task<Result<IReadOnlyList<UnitDepreciationReportItemLegacyDto>>> QueryUnitDepreciationReportLegacyAsync(int companyId, int? fiscalYear = null, int? fiscalPeriodMonth = null, string? policyStatus = null, int? accountingPolicyId = null, string? assetIdentifier = null, CancellationToken ct = default);
    Task<Result<UnitDepreciationPolicyActionResultLegacyDto>> GenerateUnitDepreciationPolicyLegacyAsync(GenerateUnitDepreciationPolicyLegacyRequest request, CancellationToken ct = default);
    Task<Result<UnitDepreciationPolicyActionResultLegacyDto>> CancelUnitDepreciationPolicyLegacyAsync(int companyId, int ledgerRecordId, string? performedBy = null, CancellationToken ct = default);
}
