using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TaxWithholdingBracketRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string BracketType { get; set; } = "ISR"; 
    public string Periodicity { get; set; } = "Monthly"; 
    public decimal LowerLimit { get; set; }
    public decimal UpperLimit { get; set; }
    public decimal FixedFee { get; set; }
    public decimal OverLimitPercentage { get; set; }
    public decimal EmploymentSubsidyAmount { get; set; }
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SocialSecurityContributionRateRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string InsuranceBranchCode { get; set; } = string.Empty; 
    public string InsuranceBranchName { get; set; } = string.Empty;
    public decimal EmployerRatePercentage { get; set; }
    public decimal EmployeeRatePercentage { get; set; }
    public decimal TotalRatePercentage => EmployerRatePercentage + EmployeeRatePercentage;
    public decimal ExemptUmasThreshold { get; set; } 
    public bool AppliesRiskClass { get; set; } = false;
    public string RiskClassLevel { get; set; } = "V"; 
    public decimal RiskPremiumRate { get; set; } 
    public DateTime EffectiveDateUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanacarSbcAgreementTariff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string OperatorCategoryCode { get; set; } = string.Empty; 
    public string OperatorCategoryName { get; set; } = string.Empty;
    public decimal BaseAgreedSbcDaily { get; set; }
    public decimal PerKmCompensationRate { get; set; }
    public decimal LocalTripFactorBonus { get; set; }
    public decimal UmasCapMultiplier { get; set; } = 25m; 
    public bool IsActive { get; set; } = true;
    public string AgreementOfficialFolio { get; set; } = "CANACAR-IMSS-VIGENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class StatutoryReferenceValue : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string ReferenceTypeCode { get; set; } = string.Empty; 
    public string ReferenceName { get; set; } = string.Empty;
    public decimal DailyAmount { get; set; }
    public decimal MonthlyAmount { get; set; }
    public decimal AnnualAmount { get; set; }
    public DateTime EffectiveDateUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public string PublishedGazetteOfficialSource { get; set; } = "DOF";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeniorityIntegrationFactorRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int SeniorityYears { get; set; }
    public int VacationDays { get; set; }
    public decimal VacationPremiumPercentage { get; set; } = 25.00m;
    public int YearEndBonusDays { get; set; } = 15;
    public decimal IntegrationFactor { get; set; }
    public int FiscalYear { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BimonthlyVariableSbcRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int BimesterNumber { get; set; } 
    public string BimesterName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string SocialSecurityNumberNss { get; set; } = string.Empty;
    public decimal FixedDailyWage { get; set; }
    public decimal TotalVariablePerceptionsInBimester { get; set; }
    public int DaysWorkedInBimester { get; set; }
    public decimal DailyVariableSbc { get; set; }
    public decimal IntegrationFactorApplied { get; set; }
    public decimal PreviousIntegratedSbc { get; set; }
    public decimal NewIntegratedSbc { get; set; }
    public DateTime EffectiveDateFromUtc { get; set; }
    public string Status { get; set; } = "Calculated";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SuaAffiliationMovementRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string MovementBatchFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string SocialSecurityNumberNss { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string MovementTypeCode { get; set; } = "08";
    public string MovementTypeDescription { get; set; } = "Modificación de Salario";
    public DateTime MovementDateUtc { get; set; }
    public decimal IntegratedDailySalarySbc { get; set; }
    public string SeparationReasonCode { get; set; } = string.Empty;
    public string ExportStatus { get; set; } = "Pending";
    public DateTime? ExportedAtUtc { get; set; }
    public string? ExportedByUser { get; set; }
    public string IdseAcknowledgementFolio { get; set; } = string.Empty;
    public string FormattedSuaLayoutLine { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollFiscalAuditLog : Entity<int>
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string EntityAffected { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string PerformedByUser { get; set; } = "SYSTEM";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string MetadataJson { get; set; } = "{}";
}
