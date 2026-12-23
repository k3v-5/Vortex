using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> AddWorkshopKioskTaskOrKitWave18Async(
        WorkshopKioskTaskKitWave18Request request,
        CancellationToken cancellationToken = default);

    Task<Result<string>> ReconcileWorkshopInvoiceOrCxpWave18Async(
        WorkshopInvoiceCxpReconcileWave18Request request,
        CancellationToken cancellationToken = default);

    Task<Result<string>> RegisterWorkshopPurchaseOrderDispatchWave18Async(
        int companyId,
        int purchaseOrderId,
        string actionKind,
        string recipientEmail,
        CancellationToken cancellationToken = default);
}
