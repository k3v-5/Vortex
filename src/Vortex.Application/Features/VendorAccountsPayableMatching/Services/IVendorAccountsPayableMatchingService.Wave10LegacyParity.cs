using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Services;

public partial interface IVendorAccountsPayableMatchingService
{
    Task<Result<IReadOnlyList<VendorInvoiceRowWave10Dto>>> SearchVendorInvoicesWithGuardsWave10Async(int companyId, SearchVendorInvoicesWave10Request request, CancellationToken ct = default);
    Task<Result<ComputeVendorInvoiceTaxesWave10Response>> ComputeVendorInvoiceTaxesWave10Async(int companyId, ComputeVendorInvoiceTaxesWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> AddInvoicesToCounterReceiptWave10Async(int companyId, AddInvoicesToCounterReceiptWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> UpdateCounterReceiptReviewDateWave10Async(int companyId, UpdateCounterReceiptReviewDateWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> ApplyInvoicesToFactoringWave10Async(int companyId, ApplyInvoicesToFactoringWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<CustomerVendorNettingWave10Dto>>> GetClientVendorNettingsWave10Async(int companyId, CancellationToken ct = default);
    Task<Result<int>> ManagePayablesOrPdfAttachmentWave10Async(int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default);
}
