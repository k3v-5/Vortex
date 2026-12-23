using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwDetalleAsignacion.aspx (L800) - Encabezado de asignación de viaje (unidad, dolly, remolques, operador, anticipos y totales).
/// </summary>
public class TripAssignmentDetailHeaderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TripNumber { get; set; } = string.Empty;
    public string UnitCode { get; set; } = string.Empty;
    public string? DollyCode { get; set; }
    public string? BusinessUnit { get; set; }
    public string? Trailer1Code { get; set; }
    public string? Trailer2Code { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public decimal DriverAdvanceAmount { get; set; }
    public string? AssistantName { get; set; }
    public decimal AssistantAdvanceAmount { get; set; }
    public decimal LoadedKms { get; set; }
    public decimal EmptyKms { get; set; }
    public decimal TotalKms { get; set; }
    public decimal DieselCost { get; set; }
    public decimal TotalTollsCost { get; set; }
    public DateTime? EstimatedDepartureUtc { get; set; }
    public DateTime? EstimatedArrivalUtc { get; set; }
    public bool IsMatchedEmpate { get; set; }
    public string? SpecialConsiderations { get; set; }
    public string? Comments { get; set; }
    public string Status { get; set; } = "ASIGNADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleAsignacion.aspx (L800) - Tramos de ruta asignados (CARGADO / VACIO, KMs y ruta crítica).
/// </summary>
public class TripAssignmentDetailSegmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripAssignmentDetailHeaderId { get; set; }
    public int SegmentId { get; set; }
    public int SegmentOrder { get; set; }
    public string SegmentName { get; set; } = string.Empty;
    public string MovementType { get; set; } = "CARGADO";
    public decimal Kms { get; set; }
    public bool IsCriticalRoute { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleAsignacion.aspx (L800) - Casetas de asignación y exclusión por casetas incluidas en tramo.
/// </summary>
public class TripAssignmentDetailTollBoothRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripAssignmentDetailHeaderId { get; set; }
    public int TollBoothId { get; set; }
    public string TollBoothName { get; set; } = string.Empty;
    public decimal TollCost { get; set; }
    public int? DeductedFromSegmentId { get; set; }
    public bool IsActiveInSummary { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleAsignacion.aspx (L800) - Catálogo de tamaños de contenedor (stp_Select_TamanoContenedor).
/// </summary>
public class ContainerSizeCatalogRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SizeCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleDeAuxiliar.aspx (L801) - Detalle de auxiliar contable por cuenta, póliza, origen y drilldowns.
/// </summary>
public class AuxiliaryAccountingLedgerEntryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string PolicyType { get; set; } = string.Empty;
    public string PolicyStatus { get; set; } = "VIGENTE";
    public string OriginSystem { get; set; } = string.Empty;
    public string? BeneficiaryName { get; set; }
    public string? Reference { get; set; }
    public string? Concept { get; set; }
    public DateTime EntryDateUtc { get; set; } = DateTime.UtcNow;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public int? SettlementId { get; set; }
    public int? AdvanceDepositId { get; set; }
    public int? JournalVoucherDetailId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleDeCorridaCajaAhorro.aspx (L802) - Encabezado de corrida de préstamo de caja de ahorro.
/// </summary>
public class SavingsFundAmortizationHeaderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string PayrollPeriodType { get; set; } = "SEMANAL";
    public decimal MaxAllowedAmount { get; set; }
    public decimal RequestedAmount { get; set; }
    public decimal InterestRatePercent { get; set; }
    public int InstallmentsCount { get; set; }
    public decimal CapitalPerInstallment { get; set; }
    public decimal TotalInterestAmount { get; set; }
    public decimal TotalPayableAmount { get; set; }
    public decimal InstallmentAmount { get; set; }
    public DateTime FirstDiscountDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleDeCorridaCajaAhorro.aspx (L802) - Parcialidad de amortización de caja de ahorro.
/// </summary>
public class SavingsFundAmortizationInstallmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SavingsFundAmortizationHeaderId { get; set; }
    public int InstallmentNumber { get; set; }
    public DateTime DueDateUtc { get; set; }
    public decimal CapitalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TotalInstallmentAmount { get; set; }
    public decimal RemainingBalance { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetallepolizas.aspx (L803) - Detalle de póliza por sistema origen (FACT. PROV y layouts DEP.*).
/// </summary>
public class VoucherOriginDrilldownRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string OriginSystem { get; set; } = "FACT. PROV";
    public int ReferenceId { get; set; }
    public int? DepositId { get; set; }
    public string FolioOrSeries { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public string BeneficiaryNumber { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public DateTime DocumentDateUtc { get; set; } = DateTime.UtcNow;
    public string DocumentStatus { get; set; } = string.Empty;
    public string? ValidityStatus { get; set; }
    public DateTime? ScheduledPayDateUtc { get; set; }
    public DateTime? PaidDateUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public bool IsCritical { get; set; }
    public int? PdfDocumentId { get; set; }
    public int? XmlDocumentId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleReposicion.aspx (L805) - Detalle de reposición de caja chica y comprobantes ligados.
/// </summary>
public class PettyCashReplenishmentMovementRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ReplenishmentFolio { get; set; } = string.Empty;
    public string PettyCashName { get; set; } = string.Empty;
    public int MovementFolio { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public decimal RequestedAmount { get; set; }
    public decimal NetAmount { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public string MovementStatus { get; set; } = "ACTIVO";
    public string VoucherType { get; set; } = string.Empty;
    public string VoucherFolio { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? Observations { get; set; }
    public int? PdfDocumentId { get; set; }
    public int? XmlDocumentId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
