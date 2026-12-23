using System;

namespace Vortex.Application.Features.ItAssets.DTOs;

public record ComputerAssetDto(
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
    string Status,
    string Hostname,
    string OperatingSystem,
    DateTime? WarrantyExpirationDate,
    int ComputerTypeId,
    string ComputerTypeDescription,
    DateTime CreatedAtUtc
);

public record CreateComputerAssetRequest(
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
    int ComputerTypeId
);

public record UpdateComputerAssetRequest(
    string Brand,
    string Model,
    string Processor,
    int RamGb,
    decimal CommercialValue,
    string Vendor,
    string Hostname,
    string OperatingSystem,
    DateTime? WarrantyExpirationDate,
    int ComputerTypeId,
    string Status
);

public record ComputerAccessoryDto(
    int Id,
    int CompanyId,
    string AccessoryType,
    string Brand,
    string Model,
    string SerialNumber,
    string Status,
    decimal CommercialValue,
    DateTime? PurchaseDate,
    DateTime CreatedAtUtc
);

public record CreateComputerAccessoryRequest(
    string AccessoryType,
    string Brand,
    string Model,
    string SerialNumber,
    decimal CommercialValue,
    DateTime? PurchaseDate
);

public record ComputerAssignmentDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerName,
    int ComputerAssetId,
    string AssetSerialNumber,
    string AssetModel,
    DateTime AssignmentDate,
    DateTime? ReturnDate,
    string Observations,
    bool IsAssignedToThirdParty,
    string? ThirdPartyName,
    string Status,
    string? SignedResponsibilityToken,
    DateTime CreatedAtUtc
);

public record AssignComputerAssetRequest(
    int WorkerId,
    string WorkerName,
    int ComputerAssetId,
    string Observations,
    bool IsAssignedToThirdParty,
    string? ThirdPartyName,
    string? SignedResponsibilityToken
);

public record ReturnComputerAssetRequest(
    string ReturnConditionNotes,
    string AssetStatusAfterReturn
);

public record ComputerTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateComputerTypeRequest(
    string Code,
    string Description
);

public record VehicleTechAccessoryDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitCode,
    string AccessoryType,
    string SerialNumber,
    string ImeiOrMacAddress,
    DateTime InstallationDate,
    string Status,
    DateTime CreatedAtUtc
);

public record InstallVehicleTechAccessoryRequest(
    int UnitId,
    string UnitCode,
    string AccessoryType,
    string SerialNumber,
    string ImeiOrMacAddress
);

public record AssetInvoiceRecordDto(
    int Id,
    int CompanyId,
    string InvoiceFolio,
    string SatCfdiUuid,
    string VendorRfc,
    string VendorName,
    decimal TotalAmountMxn,
    int DepreciationYears,
    DateTime AcquisitionDate,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateAssetInvoiceRecordRequest(
    string InvoiceFolio,
    string SatCfdiUuid,
    string VendorRfc,
    string VendorName,
    decimal TotalAmountMxn,
    int DepreciationYears,
    DateTime AcquisitionDate
);

public record DigitalFileVaultItemDto(
    int Id,
    int CompanyId,
    string OriginalFileName,
    string FileExtension,
    string MimeType,
    long FileSizeBytes,
    string Sha256Checksum,
    string DocumentPurpose,
    string StoragePathOrKey,
    string UploadedBy,
    string Status,
    DateTime CreatedAtUtc
);

public record RegisterVaultFileRequest(
    string OriginalFileName,
    string FileExtension,
    string MimeType,
    long FileSizeBytes,
    string Sha256Checksum,
    string DocumentPurpose,
    string StoragePathOrKey
);

public record SystemSecurityTokenDto(
    int Id,
    int CompanyId,
    string TokenKey,
    int WorkerId,
    string Purpose,
    DateTime IssuedAtUtc,
    DateTime ExpiresAtUtc,
    bool IsRevoked,
    bool IsExpired,
    string HmacSignature,
    DateTime CreatedAtUtc
);

public record GenerateSecurityTokenRequest(
    int WorkerId,
    string Purpose,
    int? ExpirationMinutesOverride
);

public record ValidateSecurityTokenRequest(
    string TokenKey,
    string Purpose
);

public record ItAssetsKpisDto(
    int TotalComputerAssets,
    int TotalActiveAssignments,
    int TotalAccessoriesInStock,
    int TotalVehicleTechInstalled,
    decimal TotalAssetsCommercialValueMxn,
    int TotalActiveSecurityTokens
);
