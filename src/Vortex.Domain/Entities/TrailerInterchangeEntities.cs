using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class TrailerLineOwner
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LineCode { get; set; } = string.Empty;
    public string LineName { get; set; } = string.Empty;
    public string ScacCode { get; set; } = string.Empty; 
    public string Country { get; set; } = "US"; 
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public int FreeDaysAllowed { get; set; } = 5;
    public decimal DefaultDailyPerDiemUsd { get; set; } = 50.00m;
    public bool IsActive { get; set; } = true;

    public ICollection<TrailerInterchangeRecord> Interchanges { get; set; } = new List<TrailerInterchangeRecord>();
    public ICollection<ForeignTrailerYardMovement> Movements { get; set; } = new List<ForeignTrailerYardMovement>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TrailerInterchangeRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InterchangeFolio { get; set; } = string.Empty; 
    public string InterchangeType { get; set; } = "ENTRADA_PATIO"; 
    public DateTime InterchangeDateUtc { get; set; } = DateTime.UtcNow;

    public string TrailerNumber { get; set; } = string.Empty;
    public int TrailerLineOwnerId { get; set; }
    public TrailerLineOwner? TrailerLineOwner { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string PlateState { get; set; } = "TX";
    public string TrailerType { get; set; } = "CAJA_SECA_53"; 

    public int? TractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public int? DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string TransferCarrierName { get; set; } = string.Empty; 

    public string YardLocationCode { get; set; } = "PATIO-NUEVO-LAREDO";
    public string InspectionBay { get; set; } = "BAHIA-EIR-01";
    public string SealNumber1 { get; set; } = string.Empty;
    public string? SealNumber2 { get; set; }
    public string SealStatus { get; set; } = "INTACTO"; 

    public bool HasPreExistingDamage { get; set; }
    public int TotalDamagesCount { get; set; }
    public decimal TotalEstimatedRepairCostUsd { get; set; }

    public string DriverSignatureToken { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public string InspectorSignatureToken { get; set; } = string.Empty;
    public string EirDigitalSignatureSha256 { get; set; } = string.Empty;

    public string Status { get; set; } = "ACTIVO"; 
    public string? Notes { get; set; }

    public ICollection<TrailerDamageRecord> Damages { get; set; } = new List<TrailerDamageRecord>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TrailerDamageRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TrailerInterchangeRecordId { get; set; }
    public TrailerInterchangeRecord? TrailerInterchangeRecord { get; set; }

    public int? DamageClassificationId { get; set; }
    public TrailerDamageClassification? DamageClassification { get; set; }

    public string DamageSeverity { get; set; } = "LEVE"; 
    public string DamageLocation { get; set; } = "LATERAL_DERECHO"; 
    public string SpecificComponent { get; set; } = string.Empty; 
    public string ResponsibleParty { get; set; } = "LINEA_PROPIETARIA"; 
    public decimal EstimatedRepairCostUsd { get; set; }
    public bool RequiresImmediateRepair { get; set; }
    public bool HasPhotographicEvidence { get; set; }
    public string? PhotographicEvidenceUrl { get; set; }
    public string? InspectorComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TrailerDamageClassification
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ClassificationCode { get; set; } = string.Empty;
    public string ClassificationName { get; set; } = string.Empty;
    public string DefaultSeverity { get; set; } = "MODERADO";
    public decimal EstimatedStandardCostUsd { get; set; } = 150.00m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ForeignTrailerYardMovement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty; 
    public string TrailerNumber { get; set; } = string.Empty;
    public int TrailerLineOwnerId { get; set; }
    public TrailerLineOwner? TrailerLineOwner { get; set; }

    public string MovementType { get; set; } = "INGRESO_PATIO"; 
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;

    public string SourceYardLocation { get; set; } = string.Empty;
    public string DestinationYardLocation { get; set; } = string.Empty;
    public string? SourceBayNumber { get; set; }
    public string? DestinationBayNumber { get; set; }

    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string DriverFullName { get; set; } = string.Empty;

    public int? RelatedOrderId { get; set; }
    public string? RelatedOrderFolio { get; set; }

    public DateTime EntryDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExitDateUtc { get; set; }
    public int DaysInYard { get; set; }
    public int FreeDaysGranted { get; set; } = 5;
    public int DemurrageDays { get; set; }
    public decimal PerDiemRateUsd { get; set; } = 50.00m;
    public decimal TotalDemurrageAmountUsd { get; set; }
    public string DemurrageStatus { get; set; } = "DENTRO_DE_TIEMPO_LIBRE"; 

    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InterchangeAuthorizedTractor
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string VinNumber { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public string? DotNumber { get; set; }
    public string? McNumber { get; set; }
    public bool HasCtpatCertification { get; set; } = true;
    public bool HasFastApprovedPermit { get; set; } = true;
    public int AxleCount { get; set; } = 3;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TrailerInterchangeAuditLog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InterchangeFolio { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; 
    public string PerformedBy { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string ChecksumSha256 { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
