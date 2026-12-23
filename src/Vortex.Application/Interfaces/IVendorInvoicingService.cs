using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IVendorInvoicingService
{
    Task<Result<VendorTaxInvoiceDto>> CreateVendorInvoiceAsync(RegisterVendorInvoiceRequest request, CancellationToken cancellationToken = default);
    Task<Result<VendorTaxInvoiceDto>> ValidateSatAndBlacklistAsync(ValidateVendorInvoiceSatRequest request, CancellationToken cancellationToken = default);
    Task<Result<VendorTaxInvoiceDto>> AuthorizeVendorInvoiceAsync(AuthorizeVendorInvoiceRequest request, CancellationToken cancellationToken = default);
    Task<Result<BatchPostResultDto>> ProcessPostToAccountingAsync(BatchPostVendorInvoicesRequest request, CancellationToken cancellationToken = default);
    Task<Result<VendorCarrierComplementDto>> AttachCarrierComplementAsync(AttachVendorCarrierComplementRequest request, CancellationToken cancellationToken = default);
    Task<Result<VendorTaxInvoiceDto>> CreateCancellationAsync(RecordVendorInvoiceCancellationRequest request, CancellationToken cancellationToken = default);
    Task<Result<VendorTaxInvoiceDto>> GetInvoiceByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<VendorTaxInvoiceDto>> GetInvoiceByUuidAsync(string fiscalUuid, CancellationToken cancellationToken = default);
    Task<Result<List<VendorTaxInvoiceDto>>> GetInvoicesAsync(int? vendorId = null, VendorInvoiceApprovalStatus? status = null, VendorExpenseCategory? category = null, CancellationToken cancellationToken = default);
    Task<Result<VendorInvoiceSummaryKpiDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);

    Task<Result<ActiveVendorInvoiceLegacyResultDto>> GetActiveVendorInvoiceLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<ActiveVendorInvoiceLegacyResultDto>> SaveActiveVendorInvoiceLegacyAsync(SaveActiveVendorInvoiceLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<ActiveVendorInvoiceLegacyResultDto>> AddVendorInvoiceLocalTaxLegacyAsync(int invoiceId, AddVendorInvoiceLocalTaxRequest request, CancellationToken cancellationToken = default);
    Task<Result<ActiveVendorInvoiceLegacyResultDto>> StampActiveVendorInvoiceLegacyAsync(int invoiceId, StampActiveVendorInvoiceLegacyRequest request, CancellationToken cancellationToken = default);

    // Sub-lot D-01.185: L997 brwProcesarFacturasProveedor.aspx
    Task<Result<IReadOnlyList<PendingVendorInvoiceProcessItemLegacyDto>>> QueryVendorInvoicesToProcessLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? fiscalUuid = null, string? invoiceFolio = null, string? series = null, string? vendorRfc = null, string? vendorName = null, CancellationToken ct = default);
    Task<Result<ProcessVendorInvoicesBatchResultLegacyDto>> ProcessVendorInvoicesBatchLegacyAsync(ProcessVendorInvoicesBatchLegacyRequest request, CancellationToken ct = default);
}
