using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class VehicleCargoInsurancePolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string PolicyFolio { get; set; } = string.Empty;
    public string InsuranceCarrierName { get; set; } = string.Empty; 
    public string PolicyType { get; set; } = string.Empty; 
    public int? UnitId { get; set; }
    public string? UnitEconomicNumber { get; set; }
    public int? TrailerId { get; set; }
    public string? TrailerEconomicNumber { get; set; }
    public DateTime PolicyStartUtc { get; set; }
    public DateTime PolicyExpirationUtc { get; set; }
    public decimal InsuredSumAmount { get; set; }
    public decimal DeductiveMaterialDamagePercent { get; set; } 
    public decimal DeductiveTotalTheftPercent { get; set; } 
    public decimal DeductiveCargoPercent { get; set; } 
    public decimal AnnualPremiumAmount { get; set; }
    public string Currency { get; set; } = "MXN"; 
    public string PolicyStatus { get; set; } = "VIGENTE"; 
    public string? ContactPhoneEmergency { get; set; }
    public string? AgentBrokerName { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<AccidentSiniestroRecord> Siniestros { get; set; } = new List<AccidentSiniestroRecord>();
}

public class AccidentSiniestroRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string SiniestroFolio { get; set; } = string.Empty;
    public string InsuranceReportNumber { get; set; } = string.Empty; 
    public int? InsurancePolicyId { get; set; }
    public int? AssignmentOrderId { get; set; }
    public string? AssignmentOrderFolio { get; set; }
    public int? UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string? TrailerEconomicNumber { get; set; }
    public int? OperatorEmployeeId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public DateTime IncidentDateUtc { get; set; }
    public string HighwayLocationDescription { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string SiniestroType { get; set; } = string.Empty; 
    public string SiniestroSeverity { get; set; } = "LEVE"; 
    public bool HasInjuries { get; set; }
    public int InjuredPersonsCount { get; set; }
    public bool HasFatalities { get; set; }
    public int FatalitiesCount { get; set; }
    public bool IsCompanyAtFault { get; set; }
    public bool RequiresCraneTowTruck { get; set; }
    public string TowYardLocation { get; set; } = string.Empty;
    public string SiniestroStatus { get; set; } = "REPORTADO"; 
    public string DriverDeclarationStatement { get; set; } = string.Empty;
    public string LegalRepresentativeAssigned { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual VehicleCargoInsurancePolicy? InsurancePolicy { get; set; }
    public virtual SiniestroAdjusterAssessment? AdjusterAssessment { get; set; }
    public virtual ICollection<CargoDamageClaimRecord> CargoClaims { get; set; } = new List<CargoDamageClaimRecord>();
    public virtual ICollection<InsuranceIndemnificationRecovery> Indemnifications { get; set; } = new List<InsuranceIndemnificationRecovery>();
}

public class CargoDamageClaimRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ClaimFolio { get; set; } = string.Empty;
    public int? AccidentSiniestroRecordId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerBusinessName { get; set; } = string.Empty;
    public string GoodsDescription { get; set; } = string.Empty;
    public string? SerialOrVinNumber { get; set; } 
    public string DamageOrigin { get; set; } = string.Empty; 
    public string DamageExternalPart { get; set; } = string.Empty; 
    public string DamageType { get; set; } = string.Empty; 
    public string DamageSeverity { get; set; } = string.Empty; 
    public decimal ClaimedDamageAmount { get; set; }
    public decimal AssessedDamageAmount { get; set; }
    public decimal DeductibleApplicableAmount { get; set; }
    public decimal InsuranceCoveredAmount { get; set; }
    public decimal OperatorLiabilityAmount { get; set; }
    public decimal CompanyAbsorbedAmount { get; set; }
    public string ResolutionType { get; set; } = "EN_REVISION"; 
    public string ClaimStatus { get; set; } = "ABIERTO"; 
    public bool IsQualityInspectionApproved { get; set; }
    public string? QualityInspectorUser { get; set; }
    public DateTime? QualityInspectedAtUtc { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual AccidentSiniestroRecord? AccidentSiniestro { get; set; }
}

public class SiniestroAdjusterAssessment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AccidentSiniestroRecordId { get; set; }
    public string AdjusterFullName { get; set; } = string.Empty;
    public string InsuranceCompanyName { get; set; } = string.Empty;
    public string AdjusterLicenseNumber { get; set; } = string.Empty;
    public string AdjusterContactPhone { get; set; } = string.Empty;
    public DateTime AssessmentDateUtc { get; set; }
    public string ResponsibilityVerdict { get; set; } = string.Empty; 
    public string TractorDamageVerdict { get; set; } = string.Empty; 
    public string TrailerDamageVerdict { get; set; } = string.Empty;
    public string CargoDamageVerdict { get; set; } = string.Empty;
    public decimal EstimatedTractorRepairCost { get; set; }
    public decimal EstimatedTrailerRepairCost { get; set; }
    public decimal EstimatedCargoLossCost { get; set; }
    public decimal EstimatedThirdPartyDamageCost { get; set; }
    public decimal TotalEstimatedLossAmount { get; set; }
    public decimal DeductiblePayableAmount { get; set; }
    public string AssignedWorkshopName { get; set; } = string.Empty;
    public string SettlementAgreementNumber { get; set; } = string.Empty;
    public string AssessmentNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual AccidentSiniestroRecord? AccidentSiniestro { get; set; }
}

public class InsuranceIndemnificationRecovery : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RecoveryFolio { get; set; } = string.Empty;
    public int AccidentSiniestroRecordId { get; set; }
    public int? CargoDamageClaimRecordId { get; set; }
    public string InsuranceCarrierName { get; set; } = string.Empty;
    public string PaymentConcept { get; set; } = string.Empty; 
    public decimal IndemnifiedGrossAmount { get; set; }
    public decimal DeductibleSubtractedAmount { get; set; }
    public decimal NetSettlementPaidAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public DateTime SettlementDateUtc { get; set; }
    public string PaymentMethod { get; set; } = "TRANSFERENCIA_SPEI"; 
    public string BankReferenceTrackingNumber { get; set; } = string.Empty;
    public int? BankAccountId { get; set; }
    public string RecoveryStatus { get; set; } = "RECUPERADO"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual AccidentSiniestroRecord? AccidentSiniestro { get; set; }
    public virtual CargoDamageClaimRecord? CargoDamageClaim { get; set; }
}
