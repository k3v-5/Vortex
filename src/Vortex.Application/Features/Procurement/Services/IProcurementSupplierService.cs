using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.Procurement.DTOs;

namespace Vortex.Application.Features.Procurement.Services;

public interface IProcurementSupplierService
{
    Task<Result<ProcurementSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<SupplierPriceListDto>>> GetPriceListsAsync(int companyId, int? supplierId = null, CancellationToken ct = default);
    Task<Result<SupplierPriceListDto>> CreateOrUpdatePriceListAsync(CreateOrUpdateSupplierPriceListRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SupplierPriceListItemDto>>> GetPriceListItemsAsync(int companyId, int priceListId, CancellationToken ct = default);
    Task<Result<SupplierPriceListItemDto>> UpdatePriceListItemAsync(CreateOrUpdatePriceListItemRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<OperationalSupplyItemDto>>> GetSupplyItemsAsync(int companyId, string? category = null, CancellationToken ct = default);
    Task<Result<OperationalSupplyItemDto>> CreateOrUpdateSupplyItemAsync(CreateOrUpdateSupplyItemRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SupplyRequisitionDto>>> GetRequisitionsAsync(int companyId, string? status = null, string? priority = null, CancellationToken ct = default);
    Task<Result<SupplyRequisitionDto>> CreateRequisitionAsync(CreateSupplyRequisitionRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<SupplyRequisitionDto>> AuthorizeRequisitionAsync(AuthorizeRequisitionRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SupplyRequisitionItemDto>>> GetRequisitionItemsAsync(int companyId, int requisitionId, CancellationToken ct = default);
    Task<Result<SupplyRequisitionItemDto>> DispenseRequisitionItemAsync(DispenseRequisitionItemRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<DirectWarehouseReceiptDto>>> GetDirectWarehouseReceiptsAsync(int companyId, DateTime? fromDate = null, CancellationToken ct = default);
    Task<Result<DirectWarehouseReceiptDto>> CreateDirectWarehouseReceiptAsync(CreateDirectWarehouseReceiptRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<SupplierInvoiceMatchRecordDto>>> GetSupplierInvoiceMatchesAsync(int companyId, string? paymentStatus = null, CancellationToken ct = default);
    Task<Result<SupplierInvoiceMatchRecordDto>> MatchSupplierInvoiceAsync(MatchSupplierInvoiceRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<SupplierInvoiceMatchRecordDto>> UpdateInvoicePaymentStatusAsync(UpdateInvoicePaymentStatusRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<BulkImportSupplierPriceListResultDto>> BulkImportSupplierPriceListAsync(BulkImportSupplierPriceListRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<List<ProductSupplierQuotationLegacyDto>>> GetProductQuotationsLegacyAsync(int companyId, int? itemId = null, int? id = null, CancellationToken ct = default);
    Task<Result<ProductSupplierQuotationLegacyDto>> SaveProductQuotationLegacyAsync(int companyId, SaveProductSupplierQuotationLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteProductQuotationLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AutomaticReportCatalogItemDto>>> ListOperatingBasesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.MaterialRequisitionWarehouseProductDto>>> SearchMaterialRequisitionProductsLegacyAsync(int companyId, long? warehouseId, string? filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplyRequisitionLegacyDetailDto>> GetMaterialRequisitionLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplyRequisitionLegacyDetailDto>> SaveMaterialRequisitionHeaderLegacyAsync(int companyId, Vortex.Application.Dtos.SaveMaterialRequisitionHeaderRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplyRequisitionItemLegacyDto>> SaveMaterialRequisitionItemLegacyAsync(int companyId, Vortex.Application.Dtos.SaveMaterialRequisitionItemRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> CancelMaterialRequisitionItemLegacyAsync(int companyId, int itemId, string user, CancellationToken ct = default);
    Task<Result<string>> CancelMaterialRequisitionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<string>> FinishMaterialRequisitionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplyRequisitionAttachmentLegacyDto>> AddMaterialRequisitionAttachmentLegacyAsync(int companyId, Vortex.Application.Dtos.UploadMaterialRequisitionAttachmentRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteMaterialRequisitionAttachmentLegacyAsync(int companyId, int attachmentId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FulfillmentWarehouseOptionDto>>> ListFulfillmentWarehousesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RequisitionFulfillmentDetailDto>> GetRequisitionFulfillmentDetailLegacyAsync(int companyId, int requisitionId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RequisitionFulfillmentItemDto>> AuthorizeRequisitionItemFulfillmentLegacyAsync(int companyId, Vortex.Application.Dtos.AuthorizeRequisitionItemFulfillmentRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> CancelRequisitionItemFulfillmentLegacyAsync(int companyId, int requisitionItemId, string? comments, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DispatchRequisitionItemResultDto>> DispatchRequisitionItemLegacyAsync(int companyId, Vortex.Application.Dtos.DispatchRequisitionItemRequest request, string user, CancellationToken ct = default);
}
