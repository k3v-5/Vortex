using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum DriverPayrollSettlementStatus
{
    Draft = 1,
    Calculated = 2,
    UnderReview = 3,
    Authorized = 4,
    DisbursedSpei = 5,
    StampedCfdi = 6,
    Cancelled = 7
}

public enum DriverSettlementBonusType
{
    DieselEconomyBonus = 1,
    OnTimeDeliveryBonus = 2,
    SafetyZeroAccidentBonus = 3,
    HeavyManeuverBonus = 4,
    RetentionBonus = 5
}

public enum DriverSettlementExpenseCategory
{
    ScaleWeighing = 1,
    HighwayTollDifference = 2,
    LocalManeuver = 3,
    MinorMechanicalRepair = 4,
    TireCalibration = 5,
    LodgingHotel = 6
}

public enum DriverSettlementBankCode
{
    Banorte = 1,
    Bbva = 2,
    Santander = 3,
    Citibanamex = 4,
    BancoAzteca = 5
}

public class DriverPayrollSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty; 
    public int PeriodNumber { get; set; } = 42;
    public DateTime PeriodStartDateUtc { get; set; }
    public DateTime PeriodEndDateUtc { get; set; }
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string DriverRfc { get; set; } = string.Empty;
    public string TractorUnitCode { get; set; } = string.Empty;
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;

    public int TripsCount { get; set; }
    public decimal TotalLoadedKm { get; set; }
    public decimal TotalEmptyKm { get; set; }
    public decimal TotalDistanceKm { get; set; }
    public decimal InitialOdometer { get; set; }
    public decimal FinalOdometer { get; set; }

    public decimal ActualDieselLiters { get; set; }
    public decimal ExpectedDieselLiters { get; set; }
    public decimal DieselYieldKmPerLiter { get; set; }
    public decimal TargetYieldKmPerLiter { get; set; }

    public decimal FreightTotalBilled { get; set; } 
    public decimal TripBaseSalary { get; set; } 
    public decimal MileageCommissions { get; set; } 
    public decimal PerformanceBonuses { get; set; } 
    public decimal ExtraordinaryReimbursements { get; set; } 
    public decimal TotalPerceptions { get; set; }

    public decimal AdvanceAmortizations { get; set; } 
    public decimal DieselExcessDeductions { get; set; } 
    public decimal TollDiscrepancyDeductions { get; set; } 
    public decimal YardAndDamageDeductions { get; set; } 
    public decimal PersonalLoanDeductions { get; set; } 
    public decimal SavingsFundDeductions { get; set; } 
    public decimal TaxWithholdings { get; set; } 
    public decimal TotalDeductions { get; set; }

    public decimal NetPayableAmount { get; set; } 
    public decimal NetFiscalAmount { get; set; } 
    public decimal NetNonFiscalAmount { get; set; } 
    public string Currency { get; set; } = "MXN";

    public DriverPayrollSettlementStatus Status { get; set; } = DriverPayrollSettlementStatus.Draft;
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? SecondAuthorizedByUser { get; set; } 
    public DateTime? SecondAuthorizedAtUtc { get; set; }
    public string? RevokedByUser { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
    public string? CancellationReason { get; set; }
    public string? Notes { get; set; }

    public string? BankLayoutToken { get; set; }
    public string? SpeiTrackingKey { get; set; }
    public DateTime? DisbursedAtUtc { get; set; }

    public string? CfdiFiscalUuid { get; set; }
    public DateTime? CfdiStampedAtUtc { get; set; }
    public bool EmailNotificationSent { get; set; }
    public DateTime? EmailSentAtUtc { get; set; }

    public string? DigitalSecurityHashSha256 { get; set; }

    public ICollection<DriverSettlementBonusDetail> Bonuses { get; set; } = new List<DriverSettlementBonusDetail>();
    public ICollection<DriverSettlementExpenseLine> Expenses { get; set; } = new List<DriverSettlementExpenseLine>();
    public ICollection<DriverSettlementDocumentAudit> DocumentAudits { get; set; } = new List<DriverSettlementDocumentAudit>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverSettlementBonusDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverPayrollSettlementId { get; set; }
    public DriverSettlementBonusType BonusType { get; set; }
    public string BonusDescription { get; set; } = string.Empty;
    public decimal TargetMetricValue { get; set; } 
    public decimal ActualMetricValue { get; set; } 
    public decimal BonusAmount { get; set; }
    public string ApprovedByUser { get; set; } = "SUPERVISOR_OPERACIONES";
    public bool IsFiscalExempt { get; set; } = false;
    public string? Notes { get; set; }

    public DriverPayrollSettlement? Settlement { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverSettlementExpenseLine : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverPayrollSettlementId { get; set; }
    public DriverSettlementExpenseCategory ExpenseCategory { get; set; }
    public string TicketInvoiceNumber { get; set; } = string.Empty;
    public string StationOrVendorName { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }
    public bool IsReimbursable { get; set; } = true; 
    public string? VoucherFolio { get; set; } 
    public string ApprovedByUser { get; set; } = "AUDITOR_GASTOS";
    public string? Justification { get; set; }

    public DriverPayrollSettlement? Settlement { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverSettlementDocumentAudit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverPayrollSettlementId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "POD_FIRMADO_CLIENTE"; 
    public bool IsPhysicallyReceived { get; set; }
    public string? DigitalFileHash { get; set; }
    public string AuditedByUser { get; set; } = "MESA_CONTROL_DOCUMENTAL";
    public DateTime AuditedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsApprovedForSettlement { get; set; }
    public string? Observations { get; set; }

    public DriverPayrollSettlement? Settlement { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverSettlementBankBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty; 
    public DriverSettlementBankCode BankCode { get; set; }
    public string SourceAccount { get; set; } = string.Empty;
    public int SettlementsCount { get; set; }
    public decimal TotalAmountDisbursed { get; set; }
    public string LayoutFileName { get; set; } = string.Empty;
    public string LayoutContentToken { get; set; } = string.Empty;
    public string DispersedByUser { get; set; } = "TESORERIA_PAGOS";
    public DateTime DispersedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "GENERADO"; 
    public string? ErrorSummary { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
