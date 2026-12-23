using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Procurement.DTOs;

public record BulkImportPriceListItemInputDto(
    int SupplyItemId,
    string SupplyItemCode,
    string SupplyItemName,
    string? ManufacturerPartNumber,
    decimal BaseListPrice,
    decimal DiscountPercent
);

public record BulkImportSupplierPriceListRequest(
    string? ListCode,
    int SupplierId,
    string SupplierName,
    string SupplierRfc,
    DateTime? StartDate,
    DateTime EndDate,
    string Currency,
    decimal DefaultDiscountPercent,
    string? Observations,
    List<BulkImportPriceListItemInputDto> Items,
    string? UploadedBy
);

public record BulkImportSupplierPriceListResultDto(
    int PriceListId,
    string ListCode,
    int ItemsImportedCount,
    string Message
);
