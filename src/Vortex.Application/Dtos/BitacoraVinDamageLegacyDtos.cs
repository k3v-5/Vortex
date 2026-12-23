using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AddBitacoraVinDamagesRequest(
    int CompanyId,
    int BitacoraId,
    string Vin,
    string DamageCodes,
    int? DispatchOrderId = null,
    int? VehicleVinMasterId = null,
    string? InsurancePolicy = null,
    string? Declaration = null,
    decimal DeductibleAmount = 0m,
    string? DamageOrigin = null,
    int? DriverEmployeeId = null,
    bool DriverDeclared = false,
    bool IsFloorRepair = false,
    decimal RepairCost = 0m,
    bool IsDriverCharge = false,
    bool IsAgreementCharge = false,
    decimal ChargeAmount = 0m,
    string? User = null
);

public record BitacoraVinDamageItemDto(
    int Id,
    int CompanyId,
    int BitacoraId,
    int? DispatchOrderId,
    string Vin,
    string DamageCode,
    string PartCode,
    string DamageTypeCode,
    string SeverityCode,
    string SideCode,
    string InsurancePolicy,
    string Declaration,
    decimal DeductibleAmount,
    string DamageOrigin,
    int? DriverEmployeeId,
    bool DriverDeclared,
    bool IsFloorRepair,
    decimal RepairCost,
    bool IsDriverCharge,
    bool IsAgreementCharge,
    decimal ChargeAmount,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record BitacoraVinDamageSummaryDto(
    int SuccessfulCount,
    int ErrorCount,
    string Message,
    List<BitacoraVinDamageItemDto> AddedDamages
);

public record BitacoraVinDamageAttachmentDto(
    int Id,
    int CompanyId,
    string Vin,
    string FileName,
    string FileExtension,
    string FileUrl,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
