using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TrailerInterchangeSummaryDto(
    int TotalTrailersInYard,
    int InterchangesTodayCount,
    int PendingDamagesCount,
    int TrailersInDemurrageCount,
    decimal TotalAccumulatedDemurrageUsd,
    int ActiveTrailerLinesCount
);

public record TrailerLineOwnerDto(
    int Id,
    int CompanyId,
    string LineCode,
    string LineName,
    string ScacCode,
    string Country,
    string? ContactEmail,
    string? ContactPhone,
    int FreeDaysAllowed,
    decimal DefaultDailyPerDiemUsd,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateTrailerLineOwnerDto(
    int CompanyId,
    string LineCode,
    string LineName,
    string ScacCode,
    string Country,
    string? ContactEmail,
    string? ContactPhone,
    int FreeDaysAllowed,
    decimal DefaultDailyPerDiemUsd
);

public record TrailerDamageRecordDto(
    int Id,
    int CompanyId,
    int TrailerInterchangeRecordId,
    int? DamageClassificationId,
    string? ClassificationName,
    string DamageSeverity,
    string DamageLocation,
    string SpecificComponent,
    string ResponsibleParty,
    decimal EstimatedRepairCostUsd,
    bool RequiresImmediateRepair,
    bool HasPhotographicEvidence,
    string? PhotographicEvidenceUrl,
    string? InspectorComments,
    DateTime CreatedAtUtc
);

public record AddTrailerDamageDto(
    int CompanyId,
    int TrailerInterchangeRecordId,
    int? DamageClassificationId,
    string DamageSeverity,
    string DamageLocation,
    string SpecificComponent,
    string ResponsibleParty,
    decimal EstimatedRepairCostUsd,
    bool RequiresImmediateRepair,
    bool HasPhotographicEvidence,
    string? PhotographicEvidenceUrl,
    string? InspectorComments
);

public record TrailerInterchangeRecordDto(
    int Id,
    int CompanyId,
    string InterchangeFolio,
    string InterchangeType,
    DateTime InterchangeDateUtc,
    string TrailerNumber,
    int TrailerLineOwnerId,
    string LineName,
    string ScacCode,
    string PlateNumber,
    string PlateState,
    string TrailerType,
    int? TractorId,
    string TractorEconomicNumber,
    int? DriverId,
    string DriverFullName,
    string TransferCarrierName,
    string YardLocationCode,
    string InspectionBay,
    string SealNumber1,
    string? SealNumber2,
    string SealStatus,
    bool HasPreExistingDamage,
    int TotalDamagesCount,
    decimal TotalEstimatedRepairCostUsd,
    string DriverSignatureToken,
    string InspectorName,
    string InspectorSignatureToken,
    string EirDigitalSignatureSha256,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc,
    List<TrailerDamageRecordDto> Damages
);

public record CreateTrailerInterchangeDto(
    int CompanyId,
    string InterchangeType,
    string TrailerNumber,
    int TrailerLineOwnerId,
    string PlateNumber,
    string PlateState,
    string TrailerType,
    int? TractorId,
    string TractorEconomicNumber,
    int? DriverId,
    string DriverFullName,
    string TransferCarrierName,
    string YardLocationCode,
    string InspectionBay,
    string SealNumber1,
    string? SealNumber2,
    string SealStatus,
    string InspectorName,
    string DriverSignatureToken,
    string InspectorSignatureToken,
    string? Notes,
    List<AddTrailerDamageDto>? InitialDamages
);

public record CloseTrailerInterchangeDto(
    int CompanyId,
    int InterchangeId,
    string ClosedBy,
    string? FinalNotes
);

public record TrailerDamageClassificationDto(
    int Id,
    int CompanyId,
    string ClassificationCode,
    string ClassificationName,
    string DefaultSeverity,
    decimal EstimatedStandardCostUsd,
    bool IsActive
);

public record CreateTrailerDamageClassificationDto(
    int CompanyId,
    string ClassificationCode,
    string ClassificationName,
    string DefaultSeverity,
    decimal EstimatedStandardCostUsd
);

public record ForeignTrailerYardMovementDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    string TrailerNumber,
    int TrailerLineOwnerId,
    string LineName,
    string MovementType,
    DateTime MovementDateUtc,
    string SourceYardLocation,
    string DestinationYardLocation,
    string? SourceBayNumber,
    string? DestinationBayNumber,
    string TractorEconomicNumber,
    string DriverFullName,
    int? RelatedOrderId,
    string? RelatedOrderFolio,
    DateTime EntryDateUtc,
    DateTime? ExitDateUtc,
    int DaysInYard,
    int FreeDaysGranted,
    int DemurrageDays,
    decimal PerDiemRateUsd,
    decimal TotalDemurrageAmountUsd,
    string DemurrageStatus,
    string? Observations
);

public record RegisterYardMovementDto(
    int CompanyId,
    string TrailerNumber,
    int TrailerLineOwnerId,
    string MovementType,
    string SourceYardLocation,
    string DestinationYardLocation,
    string? SourceBayNumber,
    string? DestinationBayNumber,
    string TractorEconomicNumber,
    string DriverFullName,
    int? RelatedOrderId,
    string? RelatedOrderFolio,
    string? Observations
);

public record CalculateTrailerDemurrageDto(
    int MovementId,
    int CompanyId,
    DateTime CalculationAsOfDateUtc
);

public record TrailerDemurrageResultDto(
    int MovementId,
    string MovementFolio,
    string TrailerNumber,
    string LineName,
    int DaysInYard,
    int FreeDaysGranted,
    int BillableDemurrageDays,
    decimal DailyPerDiemRateUsd,
    decimal TotalDemurrageUsd,
    string Status,
    string CalculationTokenSha256
);

public record InterchangeAuthorizedTractorDto(
    int Id,
    int CompanyId,
    string UnitEconomicNumber,
    string VinNumber,
    string PlateNumber,
    string? DotNumber,
    string? McNumber,
    bool HasCtpatCertification,
    bool HasFastApprovedPermit,
    int AxleCount,
    bool IsActive,
    string? Notes
);

public record RegisterAuthorizedTractorDto(
    int CompanyId,
    string UnitEconomicNumber,
    string VinNumber,
    string PlateNumber,
    string? DotNumber,
    string? McNumber,
    bool HasCtpatCertification,
    bool HasFastApprovedPermit,
    int AxleCount,
    string? Notes
);

public record TrailerAvailabilityDto(
    string TrailerNumber,
    string LineCode,
    string LineName,
    string CurrentBay,
    string YardStatus, 
    int DaysInYard,
    bool IsInDemurrage,
    DateTime LastMovementDateUtc
);
