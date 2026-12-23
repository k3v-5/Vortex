using System;

namespace Vortex.Domain.Entities;

// L722 - brwCitasTallerCalendario.aspx / abcCitasMtto.aspx (dbo.e_CitasTaller)
public class WorkshopCalendarAppointmentRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int WorkshopId { get; set; }
    public string WorkshopName { get; set; } = string.Empty;
    public DateTime ScheduledDateUtc { get; set; }
    public decimal OdometerKm { get; set; }
    public string Observations { get; set; } = string.Empty;
    public string ConfirmationStatus { get; set; } = "PENDIENTE";
    public string Status { get; set; } = "EN ESPERA";
    public bool IsConfirmed { get; set; }
    public int? WorkOrderId { get; set; }
    public bool IsClosed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

// L725 / L726 - Registro SAT CFDI de Complemento de Pago (usp_Billing_UpdateInvoiceCheckStatusCFDIComplementoPago_Update)
public class PaymentComplementSatCheckLogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PaymentComplementId { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string StatusCode { get; set; } = string.Empty;
    public string SatState { get; set; } = string.Empty;
    public string CancelableState { get; set; } = string.Empty;
    public string CancellationStatus { get; set; } = string.Empty;
    public string EfosValidation { get; set; } = string.Empty;
    public string SatMessage { get; set; } = string.Empty;
    public string RegistrationStatus { get; set; } = "ACTIVO";
    public DateTime? SentForCancellationAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public DateTime LastCheckedAtUtc { get; set; } = DateTime.UtcNow;
    public bool RequiresSatStatusRefresh { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

// L727 - brwcompletarchecklist.aspx (dbo.ChecklistProgreso)
public class DynamicChecklistProgressRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ChecklistTemplateId { get; set; }
    public string FormDataJson { get; set; } = "[]";
    public string Status { get; set; } = "EN PROCESO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
