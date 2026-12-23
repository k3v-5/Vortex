using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Procurement.Services;

public partial interface IPurchaseOrderService
{
    Task<Result<int>> AttachPurchaseOrderDocumentWave09Async(int companyId, ManagePurchaseOrderAttachmentWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<string>>> GetVendorPaymentAuditSummaryWave09Async(int companyId, CancellationToken ct = default);
}
