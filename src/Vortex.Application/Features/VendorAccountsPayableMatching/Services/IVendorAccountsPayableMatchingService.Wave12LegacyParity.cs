using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Services;

public partial interface IVendorAccountsPayableMatchingService
{
    Task<Result<string>> UnlinkOrRemoveVendorInvoiceWithReasonWave12Async(int companyId, VendorInvoiceUnlinkReasonWave12Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> LinkPurchaseOrderInvoiceWave12Async(int companyId, LinkPurchaseOrderInvoiceWave12Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> ManagePurchasePaymentComplementWave12Async(int companyId, ManagePurchasePaymentComplementWave12Request request, string user = "system", CancellationToken ct = default);
}
