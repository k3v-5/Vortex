using System;

namespace Vortex.Application.Dtos;

// 1. abcEstados.aspx
public record LegacyStateSaveRequest(
    int? Id,
    int CompanyId,
    int CountryId,
    string Name,
    string StateCode,
    string User
);

public record LegacyStateDto(
    int Id,
    int CompanyId,
    int CountryId,
    string Name,
    string StateCode,
    bool IsActive,
    string Message
);

// 2. abcEstatusColores.aspx
public record LegacyStatusColorSaveRequest(
    int? Id,
    int CompanyId,
    string Name,
    bool Verde,
    bool Amarillo,
    bool Rojo,
    string User
);

public record LegacyStatusColorDto(
    int Id,
    int CompanyId,
    string Name,
    bool Verde,
    bool Amarillo,
    bool Rojo,
    int StatusCode,
    string Message
);

// 3. abcEstatusUnidades.aspx
public record LegacyUnitStatusSaveRequest(
    int? Id,
    int CompanyId,
    string Description,
    string User
);

public record LegacyUnitStatusDto(
    int Id,
    int CompanyId,
    string StatusCode,
    string Description,
    bool IsActive,
    string Message
);

// 4. abcExistenciaAlmacen.aspx
public record LegacyWarehouseStockAdjustmentRequest(
    long? Id,
    int CompanyId,
    long WarehouseStoreId,
    long ProductId,
    string ProductCode,
    string ProductName,
    decimal StockQuantity,
    int UnitOfMeasureId,
    decimal UnitPrice,
    decimal MinimumStock,
    decimal MaximumStock,
    bool RequiresReorder,
    string Motivo,
    int? AuthorizedByEmployeeId,
    DateTime AdjustmentDateUtc,
    string CurrencyCode,
    decimal ExchangeRate,
    string User
);

public record LegacyWarehouseStockAdjustmentDto(
    long Id,
    int CompanyId,
    long WarehouseStoreId,
    long ProductId,
    decimal StockQuantity,
    decimal UnitPrice,
    decimal TotalValue,
    string Status,
    string Message
);

public record LegacyProductExchangeRateDto(
    int ProductId,
    int HasPurchaseOrder,
    decimal ExchangeRate
);

// 5. abcexpedientedocumentalproveedores.aspx
public record LegacyVendorComplianceDocumentSaveRequest(
    int? Id,
    int CompanyId,
    int VendorId,
    string DocumentType,
    string DocumentName,
    string StoragePath,
    DateTime? ExpirationDateUtc,
    string Comments,
    string User
);

public record LegacyVendorComplianceDocumentDto(
    int Id,
    int CompanyId,
    int VendorId,
    string DocumentType,
    string DocumentName,
    string VerificationStatus,
    DateTime? ExpirationDateUtc,
    string Comments,
    string Message
);
