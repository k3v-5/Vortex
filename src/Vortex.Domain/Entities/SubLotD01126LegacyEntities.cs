using System;

namespace Vortex.Domain.Entities;

public class Nom012WeightsAndDimensionsAuditRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public long UnitId { get; set; }
    public long? Trailer1Id { get; set; }
    public long? Trailer2Id { get; set; }
    public long? DollyId { get; set; }
    public string ConfigurationType { get; set; } = string.Empty;
    public decimal GrossWeightKg { get; set; }
    public decimal AllowedWeightKg { get; set; }
    public decimal WeightOverloadKg { get; set; }
    public decimal TotalLengthMeters { get; set; }
    public decimal AllowedLengthMeters { get; set; }
    public decimal LengthExcessMeters { get; set; }
    public DateTime AuditDate { get; set; }
    public string AuditLocation { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public string Status { get; set; } = "CUMPLE";
    public decimal FineAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SupplierFiscalRiskAuditRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long VendorId { get; set; }
    public string Rfc { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string SatBlacklistStatus { get; set; } = "LIMPIO";
    public DateTime? PublicationDate { get; set; }
    public DateTime? DofPublicationDate { get; set; }
    public string RiskLevel { get; set; } = "BAJO";
    public decimal TotalInvoicedAmount { get; set; }
    public int TotalInvoicesCount { get; set; }
    public DateTime AuditDate { get; set; } = DateTime.UtcNow;
    public string AuditorNotes { get; set; } = string.Empty;
    public bool RequiresLegalReview { get; set; }
    public string Status { get; set; } = "AUDITADO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PneumaticSystemAuditRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long UnitId { get; set; }
    public long? TrailerId { get; set; }
    public DateTime AuditDate { get; set; }
    public long AuditorTechnicianId { get; set; }
    public decimal SystemPressurePsi { get; set; }
    public decimal GovernorCutOutPressurePsi { get; set; }
    public decimal GovernorCutInPressurePsi { get; set; }
    public decimal PressureLeakRatePsiPerMin { get; set; }
    public string AirCompressorStatus { get; set; } = "OPTIMO";
    public string DesiccantDryerStatus { get; set; } = "OPTIMO";
    public string TireInflationSystemStatus { get; set; } = "OPTIMO";
    public int DefectsFoundCount { get; set; }
    public bool PassedAudit { get; set; } = true;
    public string SemaphoreStatus { get; set; } = "VERDE";
    public long? CorrectiveWorkOrderId { get; set; }
    public string Observations { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardFuelSelfConsumptionRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long WarehouseId { get; set; }
    public string FuelType { get; set; } = "DIESEL";
    public DateTime MovementDate { get; set; }
    public string MovementType { get; set; } = "SALIDA";
    public decimal VolumeLiters { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal StockBalanceLiters { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public long? OperatorId { get; set; }
    public decimal TankCapacityLiters { get; set; }
    public decimal FillPercentage { get; set; }
    public string PolicyFolio { get; set; } = string.Empty;
    public string AuditNotes { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorCashAdvanceAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long RequestId { get; set; }
    public long VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime RequestDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE";
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizedDate { get; set; }
    public string RejectionReason { get; set; } = string.Empty;
    public long? PurchaseOrderId { get; set; }
    public bool IsDeposited { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashExpenseAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long PettyCashMovementId { get; set; }
    public string Concept { get; set; } = string.Empty;
    public decimal NetAmount { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizedDate { get; set; }
    public string CreatedByUsername { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
