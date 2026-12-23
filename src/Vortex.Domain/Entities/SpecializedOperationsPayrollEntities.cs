using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class OperatorSchoolPayrollPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string PeriodFolio { get; set; } = string.Empty;
    public string PeriodName { get; set; } = string.Empty;
    public int PeriodNumber { get; set; }
    public int FiscalYear { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "OPEN"; 
    public decimal TotalDisbursedPerceptions { get; set; }
    public decimal TotalDisbursedDeductions { get; set; }
    public decimal TotalNetDisbursed { get; set; }
    public int TotalCadetsEnrolled { get; set; }
    public string? AuthorizationToken { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<OperatorSchoolPayrollReceipt> Receipts { get; set; } = new List<OperatorSchoolPayrollReceipt>();
}

public class OperatorSchoolPayrollTariff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string TariffCode { get; set; } = string.Empty;
    public string ProgramLevel { get; set; } = "CADET_BASIC"; 
    public decimal DailyStipendAmount { get; set; }
    public decimal GuaranteedMinimumDailyWage { get; set; }
    public decimal DailyImssWithholding { get; set; }
    public decimal DailyUnionFeeWithholding { get; set; }
    public decimal DailyIsrBaseSalary { get; set; }
    public decimal IsrWithholdingPercentage { get; set; }
    public decimal MealAllowanceDaily { get; set; }
    public bool RequiresSimulatorApproval { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperatorSchoolPayrollReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int PeriodId { get; set; }
    public OperatorSchoolPayrollPeriod? Period { get; set; }
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string OperatorEmployeeNumber { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public decimal DaysAttended { get; set; }
    public decimal DaysAbsentUnjustified { get; set; }
    public decimal DaysSuspended { get; set; }
    public decimal DaysMedicalLeave { get; set; }
    public decimal DailyRate { get; set; }
    public decimal GrossPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPayment { get; set; }
    public decimal SimulatorEvaluationScore { get; set; } 
    public bool MeetsAttendanceIncentive { get; set; }
    public decimal AttendanceBonus { get; set; }
    public string Status { get; set; } = "GENERATED"; 
    public string? BankDepositReference { get; set; }
    public string? BankClabe { get; set; }
    public string? AuthorizationToken { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoLashingPayrollPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string PeriodFolio { get; set; } = string.Empty;
    public string PeriodName { get; set; } = string.Empty;
    public int PeriodNumber { get; set; }
    public int FiscalYear { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "OPEN"; 
    public decimal TotalDisbursedPerceptions { get; set; }
    public decimal TotalDisbursedDeductions { get; set; }
    public decimal TotalNetDisbursed { get; set; }
    public int TotalWorkersCount { get; set; }
    public string? AuthorizationToken { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<CargoLashingPayrollReceipt> Receipts { get; set; } = new List<CargoLashingPayrollReceipt>();
}

public class CargoLashingTariffRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string TariffCode { get; set; } = string.Empty;
    public string PlatformType { get; set; } = "FLATBED_STANDARD"; 
    public decimal DayShiftRate { get; set; }
    public decimal NightShiftRate { get; set; }
    public decimal DinnerAllowanceRate { get; set; }
    public decimal HolidayShiftRate { get; set; }
    public decimal OutOfTownDayRate { get; set; }
    public decimal OutOfTownNightRate { get; set; }
    public decimal OutOfTownHolidayRate { get; set; }
    public decimal HazmatRiskSurchargeRate { get; set; }
    public decimal MinimumDailyGuaranteedWage { get; set; }
    public decimal MinimumWeeklyGuaranteedWage { get; set; }
    public decimal UnionFeePercentage { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoLashingPayrollReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int PeriodId { get; set; }
    public CargoLashingPayrollPeriod? Period { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public int DayShiftsCompleted { get; set; }
    public int NightShiftsCompleted { get; set; }
    public int HolidayShiftsCompleted { get; set; }
    public int HazmatLashingsCompleted { get; set; }
    public decimal GrossPerceptions { get; set; }
    public decimal GuaranteedMinimumAdjustment { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPayment { get; set; }
    public string Status { get; set; } = "GENERATED"; 
    public string? BankDepositReference { get; set; }
    public string? BankClabe { get; set; }
    public string? AuthorizationToken { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SpecializedProductivityBonusRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BonusCode { get; set; } = string.Empty;
    public string BonusName { get; set; } = string.Empty;
    public string PositionCategory { get; set; } = "OPERATOR_FIFTH_WHEEL"; 
    public string CalculationMetric { get; set; } = "DIESEL_EFFICIENCY"; 
    public decimal TargetThreshold { get; set; }
    public decimal BaseBonusAmount { get; set; }
    public decimal OverachievementBonusAmount { get; set; }
    public bool IsTaxable { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateBenefitPackageRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string PackageCode { get; set; } = string.Empty;
    public string PackageName { get; set; } = string.Empty;
    public string ApplicableCategory { get; set; } = "OPERATOR_ROAD";
    public decimal GroceryVoucherMonthlyAmount { get; set; }
    public decimal SavingsFundEmployerMatchPercentage { get; set; }
    public decimal LifeInsuranceCoverageAmount { get; set; }
    public decimal TransportationStipendDailyAmount { get; set; }
    public decimal MajorMedicalInsuranceCoverage { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetGroupDeductionRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string DeductionCode { get; set; } = string.Empty;
    public string DeductionName { get; set; } = string.Empty;
    public string TargetGroup { get; set; } = "ALL_OPERATORS"; 
    public string DeductionType { get; set; } = "FIXED_AMOUNT"; 
    public decimal AmountOrPercentage { get; set; }
    public string Frequency { get; set; } = "WEEKLY"; 
    public string SatDeductionKey { get; set; } = "004"; 
    public string AccountingAccountCode { get; set; } = "2105-001-000";
    public bool RequiresSoxTokenToModify { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExtraordinaryPayrollReceiptRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public string ReceiptType { get; set; } = "EXTRAORDINARY"; 
    public int? LinkedTripLiquidationId { get; set; }
    public int? LinkedLogbookId { get; set; }
    public DateTime IssueDate { get; set; }
    public decimal TotalPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetAmount { get; set; }
    public string ReasonDescription { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING_AUTHORIZATION"; 
    public string? CfdiUuid { get; set; }
    public string? AuthorizationToken { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SpecializedOperationsPayrollAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? SecurityTokenUsed { get; set; }
    public string PerformedBy { get; set; } = "SYSTEM";
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnionDeathBenefitSupportRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string SupportType { get; set; } = "DEFUNCION";
    public string BeneficiaryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal AmountPerOperator { get; set; }
    public int ActiveContributingOperatorsCount { get; set; }
    public decimal InstallmentDays { get; set; }
    public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
    public bool IsDeductionSuspended { get; set; }
    public string? SuspendedBy { get; set; }
    public DateTime? SuspendedAtUtc { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
