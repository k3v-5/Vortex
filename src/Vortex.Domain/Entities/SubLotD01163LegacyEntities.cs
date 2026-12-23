using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.163 Entities (PARITY_MATRIX L860-L865)
// =================================================================================================

/// <summary>L860/L861: Autorización de horas extras en doble etapa Jefe/RH (brwHorasExtraAutoriza.aspx).</summary>
public class OvertimeAuthorizationLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int WorkerId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public string WorkerName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string OvertimeType { get; set; } = "DOBLE";
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public string StartTime { get; set; } = "18:00";
    public string EndTime { get; set; } = "21:00";
    public decimal Hours { get; set; }
    public decimal HourlyRateMxn { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool SupervisorApproved { get; set; }
    public DateTime? SupervisorApprovedAtUtc { get; set; }
    public string? SupervisorApprovedBy { get; set; }
    public bool HrApproved { get; set; }
    public DateTime? HrApprovedAtUtc { get; set; }
    public string? HrApprovedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L862: Indemnizaciones y recuperaciones cobradas de aseguradoras (brwindemnizacionesrecuperadasseguro.aspx).</summary>
public class InsuranceIndemnityRecoveryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AccidentSiniestroRecordId { get; set; }
    public string InsuranceCarrierName { get; set; } = string.Empty;
    public string PaymentConcept { get; set; } = string.Empty;
    public decimal IndemnifiedGrossAmount { get; set; }
    public decimal DeductibleSubtractedAmount { get; set; }
    public decimal NetRecoveredAmount { get; set; }
    public string BankReferenceTrackingNumber { get; set; } = string.Empty;
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L863: Encabezado del informe informativo de viáticos (brwInformeViaticos.aspx - stp_Viaticos_Informativo).</summary>
public class TravelExpenseInformativeHeaderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RequestFolio { get; set; } = string.Empty;
    public string WorkerName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string CommentNotes { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public DateTime DepartureDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ReturnDateUtc { get; set; } = DateTime.UtcNow.AddDays(1);
    public string Status { get; set; } = "EN_REVISION";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L863: Detalle de conceptos comprobados vs tope en informe de viáticos (brwInformeViaticos.aspx).</summary>
public class TravelExpenseInformativeLineRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int HeaderRecordId { get; set; }
    public string Concept { get; set; } = string.Empty;
    public decimal VouchedAmount { get; set; }
    public decimal CapAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L864: Inspecciones de seguridad antiterrorista de 17 puntos (brwinspeccionesctpat.aspx).</summary>
public class CtpatSecurityInspectionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string TractorCode { get; set; } = string.Empty;
    public string TrailerOrContainerCode { get; set; } = string.Empty;
    public string ContainerType { get; set; } = "CAJA_53";
    public string SealNumberIso17712 { get; set; } = string.Empty;
    public bool SecuritySealIntact { get; set; } = true;
    public bool VvttMethodVerified { get; set; } = true;
    public bool HiddenCompartmentsDetected { get; set; }
    public int PointsCompliant { get; set; } = 17;
    public string DriverName { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public string Status { get; set; } = "APROBADA_SEGURIDAD";
    public bool SecurityAlertDispatched { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L865: Inspecciones físico-mecánicas de unidades (brwinspeccionesfisicomecanicas.aspx).</summary>
public class Nom068PhysicalMechanicalInspectionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string InspectionType { get; set; } = "PREVIA_VIAJE";
    public string OverallResult { get; set; } = "APROBADO";
    public bool IsOutOfService { get; set; }
    public int? MaintenanceOrderId { get; set; }
    public string FindingsNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
