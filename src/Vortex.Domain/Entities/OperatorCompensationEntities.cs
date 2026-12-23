using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("OperatorWageCategories", Schema = "OperatorCompensation")]
public class OperatorWageCategory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? GeneralLedgerAccountId { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<OperatorWageMatrixRule> MatrixRules { get; set; } = new List<OperatorWageMatrixRule>();
}

[Table("OperatorWageScales", Schema = "OperatorCompensation")]
public class OperatorWageScale : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ScaleType { get; set; } = "KILOMETER"; 
    public DateTime EffectiveDate { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<OperatorWageMatrixRule> MatrixRules { get; set; } = new List<OperatorWageMatrixRule>();
}

[Table("OperatorWageMatrixRules", Schema = "OperatorCompensation")]
public class OperatorWageMatrixRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int WageScaleId { get; set; }
    public int? WageCategoryId { get; set; }
    public string RuleName { get; set; } = string.Empty;
    public decimal MinKilometers { get; set; }
    public decimal MaxKilometers { get; set; }

    public decimal LoadedRatePerKmPrimaryOperator { get; set; }
    public decimal EmptyRatePerKmPrimaryOperator { get; set; }
    public decimal LoadedRatePerKmSecondaryOperator { get; set; }
    public decimal EmptyRatePerKmSecondaryOperator { get; set; }

    public decimal HazMatLoadedSurchargePerKm { get; set; }
    public decimal FullDoubleTrailerSurchargePerKm { get; set; }
    public decimal BorderTransferFixedBonus { get; set; }

    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public OperatorWageScale? WageScale { get; set; }
    public OperatorWageCategory? WageCategory { get; set; }
}

[Table("OperatorAgreementCompensationRules", Schema = "OperatorCompensation")]
public class OperatorAgreementCompensationRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AgreementId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public int OrderClassificationId { get; set; }
    public string PrimaryPaymentMethod { get; set; } = "PERCENTAGE"; 
    public decimal PrimaryPaymentValue { get; set; }
    public decimal PrimaryReferenceAmount { get; set; }

    public string SecondaryPaymentMethod { get; set; } = "PERCENTAGE";
    public decimal SecondaryPaymentValue { get; set; }
    public decimal SecondaryReferenceAmount { get; set; }

    public bool RequiresProofOfDeliveryPod { get; set; } = true;
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("OperatorBaseSalaryConfigurations", Schema = "OperatorCompensation")]
public class OperatorBaseSalaryConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string WorkerType { get; set; } = "OPERATOR_LONG_HAUL";
    public string TripType { get; set; } = "LONG_HAUL"; 
    public decimal GuaranteedWeeklySalary { get; set; }
    public decimal MinimumDailyWage { get; set; }
    public decimal PunctualityBonusWeekly { get; set; }
    public decimal SafetyFuelPerformanceBonusPerKm { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("OperatorSuaAffiliationMovements", Schema = "OperatorCompensation")]
public class OperatorSuaAffiliationMovement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string SocialSecurityNumber { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string MovementType { get; set; } = "WAGE_MODIFICATION"; 
    public decimal PreviousContributionWageSbc { get; set; }
    public decimal NewContributionWageSbc { get; set; }
    public DateTime MovementDate { get; set; }

    public bool IsExportedToSua { get; set; }
    public DateTime? SuaExportDateUtc { get; set; }
    public string? SuaBatchIdentifier { get; set; }
    public bool IsAcknowledgedByImssIdse { get; set; }
    public string? ImssAcknowledgmentFolio { get; set; }
    public string Status { get; set; } = "REGISTERED"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("OperatorDebtBalances", Schema = "OperatorCompensation")]
public class OperatorDebtBalance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string DebtType { get; set; } = "DIESEL_DEFICIT"; 
    public string FolioReference { get; set; } = string.Empty;
    public decimal OriginalAmount { get; set; }
    public decimal BalanceRemaining { get; set; }
    public decimal MaxDeductionPerSettlement { get; set; }
    public bool IsRestructured { get; set; }
    public string Status { get; set; } = "ACTIVE"; 
    public string? SettlementHoldReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("OperatorTaxRetentionTiers", Schema = "OperatorCompensation")]
public class OperatorTaxRetentionTier : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } = 2026;
    public string Periodicity { get; set; } = "WEEKLY";
    public decimal LowerLimit { get; set; }
    public decimal UpperLimit { get; set; }
    public decimal FixedQuota { get; set; }
    public decimal ExcedanceRatePercentage { get; set; }
    public decimal EmploymentSubsidyAmount { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
