using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Services;

public partial interface IVendorAccountsPayableMatchingService
{
    Task<Result<VendorTripAssociationRowWave11Dto>> AssociateVendorInvoiceToTripWave11Async(int companyId, AssociateVendorInvoiceTripWave11Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> UnlinkVendorInvoiceTripWave11Async(int companyId, UnlinkVendorInvoiceTripWave11Request request, string user = "system", CancellationToken ct = default);
}
