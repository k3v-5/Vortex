using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.VendorAccountsPayable.Interfaces;

public interface IVendorAccountsPayableService
{
    Task<Result<IReadOnlyList<VendorInvoiceSummaryDto>>> GetVendorInvoicesAsync(
        int companyId,
        int? vendorId = null,
        CancellationToken cancellationToken = default);

    Task<Result<VendorInvoiceDetailDto>> GetVendorInvoiceByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<VendorInvoiceDetailDto>> CreateVendorInvoiceAsync(
        CreateVendorInvoiceCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<VendorInvoiceSummaryDto>> ValidateSatStatusAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<AuthorizeVendorPaymentResult>> AuthorizeVendorPaymentAsync(
        int id,
        AuthorizeVendorPaymentCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CustomerVendorNeteoSummaryDto>>> GetNeteosAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    Task<Result<ApplyNeteoResult>> ApplyNeteoAsync(
        ApplyNeteoCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<VendorAdvancePaymentDto>>> GetAdvancesAsync(
        int companyId,
        int? vendorId = null,
        CancellationToken cancellationToken = default);

    Task<Result<VendorAdvancePaymentDto>> CreateAdvanceAsync(
        CreateVendorAdvanceCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<VendorAdvancePaymentDto>> AuthorizeAdvanceAsync(
        int id,
        AuthorizeVendorAdvanceCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<AccountsPayableStatsDto>> GetStatsAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    Task<Result<CustomerVendorNeteoLegacyResultDto>> GetNeteoLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<CustomerVendorNeteoLegacyResultDto>> SaveNeteoLegacyAsync(
        SaveCustomerVendorNeteoLegacyRequest request,
        CancellationToken ct = default);

    Task<Result<string>> DeleteNeteoLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default);
}
