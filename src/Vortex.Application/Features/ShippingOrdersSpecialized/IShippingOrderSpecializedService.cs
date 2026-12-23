using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ShippingOrdersSpecialized.Dtos;

namespace Vortex.Application.Features.ShippingOrdersSpecialized;

public interface IShippingOrderSpecializedService
{
    Task<List<ShippingOrderPricingItemDto>> GetOrderPricingItemsAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<List<ShippingOrderPricingHistoryDto>> GetPricingHistoryAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<ShippingOrderPricingItemDto> UpdateOrderPricingAsync(int companyId, UpdateOrderPricingRequest request, CancellationToken ct = default);

    Task<List<ShippingOrderSpecializedProductDto>> GetOrderProductsAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<ShippingOrderSpecializedProductDto> AddSpecializedProductAsync(int companyId, AddSpecializedProductRequest request, CancellationToken ct = default);

    Task<CofeprisSanitarySectorDetailDto> RegisterCofeprisDetailAsync(int companyId, RegisterCofeprisDetailRequest request, CancellationToken ct = default);
    Task<InternationalBondedCargoDetailDto> RegisterInternationalCargoAsync(int companyId, RegisterInternationalCargoRequest request, CancellationToken ct = default);
    Task<SpecializedTankerCargoDetailDto> RegisterTankerDetailAsync(int companyId, RegisterTankerDetailRequest request, CancellationToken ct = default);

    Task<List<OrderPickupStopDto>> GetOrderPickupStopsAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<OrderPickupStopDto> AddPickupStopAsync(int companyId, AddPickupStopRequest request, CancellationToken ct = default);

    Task<List<PendingInvoicingOrderSummaryDto>> GetOrdersPendingInvoicingAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<ShippingOrderPricingKpiSummaryDto> GetPricingKpiSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ShippingOrderValidationLegacyResultDto>> ValidateShippingOrderCreationLegacyAsync(int companyId, Vortex.Application.Dtos.ValidateShippingOrderCreationLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ShippingOrderValidationLegacyResultDto>> GetShippingOrderValidationStatusLegacyAsync(int companyId, int customerId, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.FreightOrderLeasingLegacyDto>> SaveFreightOrderLeasingLegacyAsync(int companyId, Vortex.Application.Dtos.SaveFreightOrderLeasingLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.FreightOrderLeasingLegacyDto>> GetFreightOrderLeasingByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.DeleteLeasingOrderLegacyResultDto>> DeleteFreightOrderLeasingLegacyAsync(int companyId, Vortex.Application.Dtos.DeleteLeasingOrderLegacyRequest request, string user, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.FreightOrderExternalMetadataLegacyDto>> SaveFreightOrderExternalMetadataLegacyAsync(int companyId, Vortex.Application.Dtos.SaveFreightOrderExternalMetadataLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.FreightOrderExternalMetadataLegacyDto>> GetFreightOrderExternalMetadataByOrderIdLegacyAsync(int companyId, int orderId, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.FreightOrderInstructionLetterLegacyDto>> SaveFreightOrderInstructionLetterLegacyAsync(int companyId, Vortex.Application.Dtos.SaveFreightOrderInstructionLetterLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.FreightOrderInstructionLetterLegacyDto>> GetFreightOrderInstructionLetterByOrderIdLegacyAsync(int companyId, int orderId, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.SalesAmountVisibilityLegacyResultDto>> GetSalesAmountVisibilityLegacyAsync(int companyId, Vortex.Application.Dtos.SalesAmountVisibilityLegacyRequest request, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ModifiedShippingOrderDetailLegacyDto>> GetModifiedOrderByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<(string Message, Vortex.Application.Dtos.ModifiedShippingOrderDetailLegacyDto Data)>> SaveModifiedOrderLegacyAsync(Vortex.Application.Dtos.SaveModifiedShippingOrderLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<bool>> VerifyModifiedOrderLockedInAssignmentsLegacyAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> ClearConventionFromModifiedOrderLegacyAsync(int companyId, int shippingOrderId, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.ModifiedOrderCargoProductLegacyDto>>> ListModifiedOrderCargoProductsLegacyAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ModifiedOrderCargoProductLegacyDto>> AddModifiedOrderCargoProductLegacyAsync(int companyId, Vortex.Application.Dtos.AddModifiedOrderCargoProductLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteModifiedOrderCargoProductLegacyAsync(int companyId, int shippingOrderId, int cargoItemId, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.ModifiedOrderRequiredEquipmentLegacyDto>>> ListModifiedOrderRequiredEquipmentLegacyAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ModifiedOrderRequiredEquipmentLegacyDto>> SaveModifiedOrderRequiredEquipmentLegacyAsync(int companyId, Vortex.Application.Dtos.SaveModifiedOrderRequiredEquipmentLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteModifiedOrderRequiredEquipmentLegacyAsync(int companyId, int shippingOrderId, int equipmentId, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.ModifiedOrderAttachmentLegacyDto>>> ListModifiedOrderAttachmentsLegacyAsync(int companyId, int shippingOrderId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ModifiedOrderAttachmentLegacyDto>> AddModifiedOrderAttachmentLegacyAsync(int companyId, Vortex.Application.Dtos.AddModifiedOrderAttachmentLegacyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteModifiedOrderAttachmentLegacyAsync(int companyId, int shippingOrderId, int attachmentId, string user, CancellationToken ct = default);
}
