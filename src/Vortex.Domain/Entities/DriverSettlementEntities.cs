using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class DriverTripSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty; 
    public int OperatorEmployeeId { get; set; } 
    public string OperatorName { get; set; } = string.Empty;
    public string OperatorRfc { get; set; } = string.Empty;
    public string SettlementType { get; set; } = "COMISION_FLETE"; 
    public int FiscalPeriodYear { get; set; } = 2026;
    public int FiscalPeriodWeekOrMonth { get; set; } = 1;
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime PeriodStartDateUtc { get; set; }
    public DateTime PeriodEndDateUtc { get; set; }

    public decimal InitialOdometerKm { get; set; }
    public decimal FinalOdometerKm { get; set; }
    public decimal TotalLoadedDistanceKm { get; set; }
    public decimal TotalEmptyDistanceKm { get; set; }
    public decimal TotalDistanceKm { get; set; }

    public decimal TotalFreightInvoicedAmount { get; set; } 
    public decimal BaseSalaryAmount { get; set; } 
    public decimal TotalPerceptionsAmount { get; set; } 
    public decimal TotalDeductionsAmount { get; set; } 
    public decimal NetPayableAmount { get; set; } 
    public string Currency { get; set; } = "MXN"; 

    public decimal TotalDieselLitersReal { get; set; }
    public decimal TotalDieselLitersExpected { get; set; }
    public decimal AverageFuelEconomyKmPerLiter { get; set; }
    public decimal FuelBonusOrPenaltyAmount { get; set; } 

    public string PaymentMethod { get; set; } = "SPEI"; 
    public string BankAccountOrClabe { get; set; } = string.Empty;
    public string BankReference { get; set; } = string.Empty;
    public DateTime? DisbursedAtUtc { get; set; }

    public string Status { get; set; } = "BORRADOR"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverSettlementPerception : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverTripSettlementId { get; set; }
    public string PerceptionType { get; set; } = "COMISION_FLETE"; 
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1.0m; 
    public decimal UnitRate { get; set; } 
    public decimal TotalAmount { get; set; }
    public string SatPerceptionCode { get; set; } = "001"; 
    public bool IsFiscalExempt { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverSettlementDeduction : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverTripSettlementId { get; set; }
    public string DeductionType { get; set; } = "AMORTIZACION_ANTICIPO"; 
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string SatDeductionCode { get; set; } = "004"; 
    public bool IsFiscalDeduction { get; set; } = true;
    public int? SourceEntityId { get; set; } 
    public string? SourceReferenceFolio { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverRouteLegPayment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverTripSettlementId { get; set; }
    public int AssignmentOrderId { get; set; } 
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public bool IsLoadedLeg { get; set; } = true; 
    public decimal FreightBilledAmount { get; set; } 
    public decimal RatePerKmOrPercent { get; set; } 
    public decimal SubtotalLegEarnings { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverSettlementFiscalStamp : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DriverTripSettlementId { get; set; }
    public string Uuid { get; set; } = string.Empty; 
    public string PacCertificateNumber { get; set; } = string.Empty;
    public DateTime StampedAtUtc { get; set; }
    public string PacProviderName { get; set; } = "EMULADOR_PAC_SAT";
    public string OriginalChainSat { get; set; } = string.Empty;
    public string DigitalSealSat { get; set; } = string.Empty;
    public string DigitalSealEmisor { get; set; } = string.Empty;
    public string StampingStatus { get; set; } = "TIMBRADO_VALIDO"; 
    public string? CancellationAckUuid { get; set; }
    public DateTime? CancelledAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
