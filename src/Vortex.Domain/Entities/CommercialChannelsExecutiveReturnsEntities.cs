using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CommercialSalesChannel : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ChannelCode { get; set; } = string.Empty;
    public string ChannelName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DefaultCommissionRatePercent { get; set; }
    public bool RequiresManagerApproval { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialReturnReason : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReturnTypeCode { get; set; } = string.Empty;
    public string ReturnTypeName { get; set; } = string.Empty;
    public string Category { get; set; } = "OPERATIVA"; 
    public bool GeneratesCreditNote { get; set; }
    public bool RequiresClaimInspection { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccountExecutiveRelationship : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ExecutiveCode { get; set; } = string.Empty;
    public string ExecutiveName { get; set; } = string.Empty;
    public string ExecutiveEmail { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientBusinessName { get; set; } = string.Empty;
    public decimal CommissionSplitPercent { get; set; } = 100.00m;
    public DateTime AssignmentDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "VIGENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExternalCommissionAgentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AgentCode { get; set; } = string.Empty;
    public string AgentFullName { get; set; } = string.Empty;
    public string TaxIdRfc { get; set; } = string.Empty;
    public string BankClabe { get; set; } = string.Empty;
    public decimal TotalSalesAttributedMxn { get; set; }
    public decimal CommissionAccruedMxn { get; set; }
    public decimal CommissionPaidMxn { get; set; }
    public decimal BalanceOutstandingMxn { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalRemittanceAudit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RemittanceFolio { get; set; } = string.Empty;
    public string OriginTerminalName { get; set; } = string.Empty;
    public string DestinationTerminalName { get; set; } = string.Empty;
    public decimal TotalAmountMxn { get; set; }
    public string CourierTrackingReference { get; set; } = string.Empty;
    public string AuthorizedByUserId { get; set; } = string.Empty;
    public DateTime DispatchedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReceivedAtUtc { get; set; }
    public string Status { get; set; } = "EN_TRANSITO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetFuelElectronicCard : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CardNumberMasked { get; set; } = string.Empty;
    public string CardProviderName { get; set; } = "EFECTIVALE"; 
    public string AssignedTractorPlates { get; set; } = string.Empty;
    public string AssignedEconomicNumber { get; set; } = string.Empty;
    public decimal MonthlySpendingLimitMxn { get; set; }
    public decimal CurrentMonthSpentMxn { get; set; }
    public decimal AvailableBalanceMxn { get; set; }
    public DateTime ExpirationDateUtc { get; set; }
    public string Status { get; set; } = "ACTIVA"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WeeklyKilometerLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public int CalendarWeekNumber { get; set; }
    public int CalendarYear { get; set; }
    public decimal StartOdometerKm { get; set; }
    public decimal EndOdometerKm { get; set; }
    public decimal TotalTraveledKm { get; set; }
    public decimal LitersConsumedDiesel { get; set; }
    public decimal FuelEfficiencyKmPerLiter { get; set; }
    public string RouteCorridor { get; set; } = string.Empty;
    public string Status { get; set; } = "AUDITADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperatorDailySalesSummary : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OperatorId { get; set; }
    public string OperatorFullName { get; set; } = string.Empty;
    public DateTime OperationalDateUtc { get; set; }
    public int CompletedTripsCount { get; set; }
    public decimal FreightBilledAmountMxn { get; set; }
    public decimal AccessorialsAmountMxn { get; set; }
    public decimal TotalDailyRevenueMxn { get; set; }
    public decimal DriverEarnedCommissionMxn { get; set; }
    public string Status { get; set; } = "CERRADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BusinessUnitPerformanceSummary : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BusinessUnitCode { get; set; } = string.Empty;
    public string BusinessUnitName { get; set; } = string.Empty;
    public int FiscalMonth { get; set; }
    public int FiscalYear { get; set; }
    public decimal GrossRevenuesMxn { get; set; }
    public decimal OperatingCostsMxn { get; set; }
    public decimal OperatingMarginMxn { get; set; }
    public decimal ProfitMarginPercent { get; set; }
    public int ActiveFleetCount { get; set; }
    public string Status { get; set; } = "CONCILIADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TraineeOperatorPayrollPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PeriodCode { get; set; } = string.Empty;
    public string TrainingProgramType { get; set; } = "ESCUELITA_OPERADORES"; 
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public int EnrolledTraineesCount { get; set; }
    public decimal TotalDisbursedPayrollMxn { get; set; }
    public decimal AverageGraduationGrade { get; set; }
    public string Status { get; set; } = "PAGADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
