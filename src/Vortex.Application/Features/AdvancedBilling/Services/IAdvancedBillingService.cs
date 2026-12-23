using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.AdvancedBilling.DTOs;

namespace Vortex.Application.Features.AdvancedBilling.Services;

public interface IAdvancedBillingService
{
    Task<AdvancedBillingSummaryKpisDto> GetSummaryKpisAsync(CancellationToken cancellationToken = default);

    Task<List<BillingInvoiceMasterDto>> GetInvoicesAsync(
        string? search = null,
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default);

    Task<BillingInvoiceMasterDto?> GetInvoiceByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<BillingInvoiceMasterDto>> CreateInvoiceAsync(
        CreateBillingInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<BillingInvoiceMasterDto>> StampInvoiceAsync(
        int invoiceId,
        CancellationToken cancellationToken = default);

    Task<Result<BillingInvoiceMasterDto>> CreateOrdersToInvoiceAsync(
        AddOrdersToInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<BillingCancellationRecordDto>> CancelInvoiceSatAsync(
        CancelInvoiceSatRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<BillingInvoiceMasterDto>> ReleaseRetainedInvoiceAsync(
        ReleaseRetainedInvoiceRequest request,
        CancellationToken cancellationToken = default);

    Task<List<BillingOrderLinkDto>> GetPendingOrdersToInvoiceAsync(
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<List<BillingConceptGroupDto>> GetConceptGroupsAsync(
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<Result<BillingConceptGroupDto>> GetConceptGroupByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<BillingConceptGroupDto>> CreateConceptGroupAsync(
        CreateConceptGroupRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<BillingConceptGroupDto>> UpdateConceptGroupAsync(
        int id,
        UpdateConceptGroupRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteConceptGroupAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<BillingClientFrequencyConfigDto>> GetClientFrequenciesAsync(
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<Result<BillingClientFrequencyConfigDto>> SetClientFrequencyAsync(
        SetClientFrequencyRequest request,
        CancellationToken cancellationToken = default);

    Task<List<BillingVaultDocumentDto>> GetVaultDocumentsAsync(
        string? docType = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<Result<BillingVaultDocumentDto>> UploadVaultDocumentAsync(
        UploadVaultDocumentRequest request,
        CancellationToken cancellationToken = default);

    Task<List<BillingCancellationRecordDto>> GetCancellationRecordsAsync(
        string? search = null,
        CancellationToken cancellationToken = default);
}
