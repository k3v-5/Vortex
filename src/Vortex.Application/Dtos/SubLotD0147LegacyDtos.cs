using System;

namespace Vortex.Application.Dtos;

// ==========================================
// 1 & 2. abcEntradaAlmacen.aspx & abcEntradasAlmacenSinOrdenesdeCompra.aspx Legacy DTOs
// ==========================================
public record SaveWarehouseReceiptAdjustmentLegacyRequest(
    int CompanyId,
    long? Id,
    long WarehouseStoreId,
    string? PurchaseOrderFolio,
    string? InvoiceSeries,
    string? InvoiceFolio,
    DateTime? InvoiceDate,
    decimal InvoiceSubtotal,
    decimal InvoiceTaxAmount,
    decimal InvoiceTotal,
    bool WithoutInvoice,
    bool WithoutPurchaseOrder,
    string SupplierName,
    int? SupplierId,
    string ReceivedByEmployee,
    string? Remarks,
    string? User = "SYSTEM"
);

public record WarehouseReceiptAdjustmentLegacyDto(
    long Id,
    int CompanyId,
    long WarehouseStoreId,
    string ReceiptFolio,
    string? PurchaseOrderFolio,
    string? InvoiceSeries,
    string? InvoiceFolio,
    DateTime? InvoiceDate,
    decimal InvoiceSubtotal,
    decimal InvoiceTaxAmount,
    decimal InvoiceTotal,
    bool WithoutInvoice,
    bool WithoutPurchaseOrder,
    string SupplierName,
    int? SupplierId,
    string ReceivedByEmployee,
    string Status,
    string? Remarks,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 3. abcEntradasSalidasPatios.aspx Legacy DTOs
// ==========================================
public record SaveYardVehicleMovementLegacyRequest(
    int CompanyId,
    int? Id,
    int ParkingTerminalId,
    string Vin,
    string TruckEconomicNumber,
    string DriverName,
    string LicensePlates,
    string OperationType,
    string BlockName,
    string StallName,
    string RowName,
    string WarehouseLocation,
    DateTime? VesselDepartureDate,
    string? User = "SYSTEM"
);

public record YardVehicleMovementLegacyDto(
    int Id,
    int CompanyId,
    int ParkingTerminalId,
    string Vin,
    string TruckEconomicNumber,
    string DriverName,
    string LicensePlates,
    string OperationType,
    string BlockName,
    string StallName,
    string RowName,
    string WarehouseLocation,
    DateTime? VesselDepartureDate,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 4. abcEquipoComputo.aspx Legacy DTOs
// ==========================================
public record SaveComputerAssetLegacyRequest(
    int CompanyId,
    int? Id,
    string SerialNumber,
    string Brand,
    string Model,
    string Processor,
    int RamGb,
    decimal CommercialValue,
    string Vendor,
    DateTime? PurchaseDate,
    string Hostname,
    string OperatingSystem,
    DateTime? WarrantyExpirationDate,
    int ComputerTypeId,
    string? User = "SYSTEM"
);

public record ComputerAssetLegacyDto(
    int Id,
    int CompanyId,
    string SerialNumber,
    string Brand,
    string Model,
    string Processor,
    int RamGb,
    decimal CommercialValue,
    string Vendor,
    DateTime? PurchaseDate,
    string Hostname,
    string OperatingSystem,
    DateTime? WarrantyExpirationDate,
    int ComputerTypeId,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 5. abcEquipoComputoAccesorios.aspx Legacy DTOs
// ==========================================
public record SaveComputerAccessoryLegacyRequest(
    int CompanyId,
    int? Id,
    string AccessoryType,
    string Brand,
    string Model,
    string SerialNumber,
    decimal CommercialValue,
    string Vendor,
    DateTime? PurchaseDate,
    string? Description,
    string? User = "SYSTEM"
);

public record ComputerAccessoryLegacyDto(
    int Id,
    int CompanyId,
    string AccessoryType,
    string Brand,
    string Model,
    string SerialNumber,
    decimal CommercialValue,
    string Vendor,
    DateTime? PurchaseDate,
    string? Description,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
