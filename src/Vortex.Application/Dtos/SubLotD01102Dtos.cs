using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ExternalCardSystemDto(
    int Id,
    int CompanyId,
    string ExternalSystemCode,
    string SystemName,
    bool HasCards,
    bool IsActive);

public record SaveExternalCardSystemLegacyRequest(
    int Id,
    int CompanyId,
    string ExternalSystemCode,
    string SystemName,
    bool HasCards,
    string? User = null);

public record ExternalCardProductDto(
    int Id,
    int CompanyId,
    int ExternalSystemId,
    string ProductCode,
    string ProductName,
    string DefaultCardType,
    bool IsActive);

public record SaveExternalCardProductLegacyRequest(
    int Id,
    int CompanyId,
    int ExternalSystemId,
    string ProductCode,
    string ProductName,
    string? DefaultCardType,
    string? User = null);

public record ExternalSystemCardLegacyDto(
    int Id,
    int CompanyId,
    string CardNumber,
    DateTime RegistrationDateUtc,
    int ExternalSystemId,
    string ExternalSystemName,
    int? ProductId,
    string? ProductName,
    string CardType,
    string Status,
    int? AssignedEmployeeId,
    string? AssignedEmployeeName,
    DateTime CreatedAtUtc);

public record SaveExternalCardLegacyRequest(
    int Id,
    int CompanyId,
    string CardNumber,
    DateTime RegistrationDateUtc,
    int ExternalSystemId,
    int? ProductId,
    string? CardType,
    string? Status,
    string? User = null);

public record AssignExternalCardWorkerLegacyRequest(
    int CompanyId,
    int ExternalCardId,
    int EmployeeId,
    DateTime? AssignmentStartUtc = null,
    string? User = null);

public record DeleteExternalCardLegacyRequest(
    int CompanyId,
    int Id,
    string? Reason = null,
    string? User = null);

public record LowesCorporateCardLegacyDto(
    int Id,
    int CompanyId,
    string CardNumber,
    DateTime RegistrationDateUtc,
    string Status,
    string? DeactivationReason,
    int? AssignedEmployeeId,
    string? AssignedEmployeeName,
    DateTime CreatedAtUtc);

public record SaveLowesCardLegacyRequest(
    int Id,
    int CompanyId,
    string CardNumber,
    DateTime RegistrationDateUtc,
    string? Status,
    string? User = null);

public record AssignLowesCardWorkerLegacyRequest(
    int CompanyId,
    int LowesCardId,
    int EmployeeId,
    DateTime? AssignmentStartUtc = null,
    string? User = null);

public record DeleteLowesCardLegacyRequest(
    int CompanyId,
    int Id,
    string? Motive = null,
    string? User = null);

public record AbcTeamLookupOptionDto(
    int Id,
    string Code,
    string Name);

public record AbcTeamConfigOptionsLegacyDto(
    int CompanyId,
    bool IsProjectVisible,
    IReadOnlyList<AbcTeamLookupOptionDto> Projects);

public record AbcTeamLegacyDto(
    int Id,
    int CompanyId,
    string TeamCode,
    string Name,
    int TractorUnitId,
    string TractorEconomicNumber,
    string TractorSerialNumber,
    string TractorPlate,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int? SecondaryOperatorId,
    string? SecondaryOperatorName,
    int? Trailer1Id,
    string? Trailer1EconomicNumber,
    string? Trailer1SerialNumber,
    string? Trailer1Plate,
    int? Trailer2Id,
    string? Trailer2EconomicNumber,
    string? Trailer2SerialNumber,
    string? Trailer2Plate,
    int? DollyId,
    string? DollyEconomicNumber,
    string? DollySerialNumber,
    string? DollyPlate,
    int? ProjectId,
    string? ProjectName,
    bool IsActive,
    bool IsMultipleTripsAllowed,
    string SubStatus,
    bool IsProjectVisible,
    DateTime CreatedAtUtc);

public record SaveAbcTeamLegacyRequest(
    int Id,
    int CompanyId,
    string? TeamCode,
    string? Name,
    int TractorUnitId,
    int PrimaryOperatorId,
    int? SecondaryOperatorId,
    int? Trailer1Id,
    int? Trailer2Id,
    int? DollyId,
    int? ProjectId,
    bool IsActive,
    bool IsMultipleTripsAllowed,
    string? SubStatus,
    string? User = null);

public record SaveMobileTelephonyAccessoryLegacyRequest(
    int Id,
    int CompanyId,
    string AccessoryType,
    string Brand,
    string SerialNumber,
    string ConditionState,
    string Description,
    decimal CommercialValue,
    string Supplier,
    DateTime PurchaseDateUtc,
    string? Status,
    int? CurrentAssignmentId,
    string? Notes,
    string? User = null);

public record SaveMobileTelephonyAssignmentLegacyRequest(
    int Id,
    int CompanyId,
    int? EmployeeId,
    int? SimChipId,
    int? DeviceId,
    bool AssignedToThirdParty,
    string? ThirdPartySpecification,
    int? UtilityVehicleId,
    DateTime? AssignmentDateUtc,
    string? Status,
    string? Notes,
    string? User = null);

public record MobileTelephonyAssignmentAccessoryDto(
    int Id,
    int CompanyId,
    int AssignmentId,
    int AccessoryId,
    string AccessoryType,
    string Brand,
    string SerialNumber,
    decimal CommercialValue,
    string Status,
    DateTime CreatedAtUtc);

public record AddAssignmentAccessoryLegacyRequest(
    int CompanyId,
    int AssignmentId,
    int AccessoryId,
    string? User = null);

public record MobileTelephonyAssignmentDocumentDto(
    int Id,
    int CompanyId,
    int AssignmentId,
    string FileType,
    string FileName,
    int ByteLength,
    string Status,
    DateTime CreatedAtUtc);

public record UploadAssignmentDocumentLegacyRequest(
    int CompanyId,
    int AssignmentId,
    string FileType,
    string FileName,
    string Base64Content,
    string? User = null);

public record MobileTelephonyAssignmentDocumentDownloadDto(
    int Id,
    string FileType,
    string FileName,
    byte[] Content);

public record MobileTelephonyCarrierDto(
    int Id,
    int CompanyId,
    string CarrierCode,
    string CarrierName,
    bool IsActive);

public record SaveMobileTelephonyCarrierLegacyRequest(
    int Id,
    int CompanyId,
    string CarrierCode,
    string CarrierName,
    string? User = null);

public record SaveMobileTelephonySimChipLegacyRequest(
    int Id,
    int CompanyId,
    int? DataPlanId,
    string SimCardIccid,
    string PhoneNumber,
    string? NetworkShortNumber,
    string CarrierCompany,
    int BillingCutoffDay,
    string? CorporateAccountNumber,
    string? ParentAccountNumber,
    DateTime PurchaseDateUtc,
    DateTime? ContractAddendumDateUtc,
    int? CorporateAccountId,
    int? ParentAccountId,
    string? Status,
    string? ApnConfiguration,
    bool RoamingEnabled,
    string? Notes,
    string? User = null);
