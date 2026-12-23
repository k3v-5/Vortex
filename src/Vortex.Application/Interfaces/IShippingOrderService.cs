using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IShippingOrderService
{
    Task<Result<PagedResult<ShippingOrderListDto>>> GetPagedOrdersAsync(
        int pageIndex = 1,
        int pageSize = 20,
        string? searchTerm = null,
        string? status = null,
        int? customerId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken ct = default);

    Task<Result<List<ShippingOrderListDto>>> GetPendingAssignmentOrdersAsync(CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> GetOrderByIdAsync(int id, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> GetOrderByFolioAsync(string folio, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> CreateOrderAsync(CreateShippingOrderRequest request, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> UpdateOrderAsync(int id, UpdateShippingOrderRequest request, string username, CancellationToken ct = default);

    Task<Result<bool>> DeleteOrderAsync(int id, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> AssignVehicleAsync(int orderId, AssignVehicleRequest request, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> ReleaseVehicleAssignmentAsync(int orderId, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> CreateCargoItemAsync(int orderId, CreateCargoItemRequest request, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> DeleteCargoItemAsync(int orderId, int cargoItemId, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> UpdateMachinerySpecAsync(int orderId, UpsertMachinerySpecRequest request, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> IngestEdi204TenderAsync(IngestEdi204Request request, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> RespondEdi990Async(int orderId, RespondEdi990Request request, string username, CancellationToken ct = default);

    Task<Result<DocumentAttachmentDto>> UploadDocumentAttachmentAsync(int orderId, UploadDocumentAttachmentRequest request, string username, CancellationToken ct = default);

    Task<Result<bool>> DeleteDocumentAttachmentAsync(int orderId, int attachmentId, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderDto>> LinkUsaCommercialInvoiceAsync(int orderId, string invoiceFolio, DateTime invoiceDate, string username, CancellationToken ct = default);

    Task<Result<ShippingOrderKpiSummaryDto>> GetKpiSummaryAsync(CancellationToken ct = default);
}
