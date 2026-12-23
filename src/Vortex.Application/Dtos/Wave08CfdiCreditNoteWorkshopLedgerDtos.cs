using System;

namespace Vortex.Application.Dtos;

public record CancelCreditNoteWave08Request(
    int CompanyId,
    int CreditNoteId,
    string CancellationReasonCode,
    string ReasonNotes,
    bool ForceSkipAppliedCheck = false,
    string PerformedBy = "SYSTEM");

public record CancelCreditNoteWave08Response(
    int CreditNoteId,
    string Folio,
    string Status,
    string Message);

public record CancelCfdiWave08Request(
    long CompanyId,
    long CfdiDocumentId,
    string CancellationReasonCode,
    string? SubstitutionUuid,
    bool HasActiveRelatedDocuments = false,
    string PerformedBy = "SYSTEM");

public record CancelCfdiWave08Response(
    long CfdiDocumentId,
    string SerieFolio,
    string EstadoTimbrado,
    string Message);

public record CaptureWorkOrderTaskDatesWave08Request(
    int CompanyId,
    int WorkOrderId,
    int WorkOrderTaskId,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    decimal ActualHours = 0m,
    string PerformedBy = "SYSTEM");

public record CaptureWorkOrderTaskDatesWave08Response(
    int WorkOrderTaskId,
    string TaskStatus,
    decimal ActualHours,
    string Message);

public record CloseWorkOrderWave08Request(
    int CompanyId,
    int WorkOrderId,
    string ClosingComments = "",
    string PerformedBy = "SYSTEM");

public record WorkshopAppointmentSlotWave08Dto(
    int Id,
    string AppointmentFolio,
    int UnitId,
    string EconomicNumber,
    int WorkshopFacilityId,
    DateTime ScheduledDateTimeUtc,
    string BayAssigned,
    string Status);

public record UpsertWorkshopAppointmentWave08Request(
    int CompanyId,
    int? AppointmentId,
    int UnitId,
    int WorkshopFacilityId,
    DateTime ScheduledDateTimeUtc,
    string BayAssigned,
    string ReasonForVisit,
    bool CancelAppointment = false,
    string PerformedBy = "SYSTEM");

public record CostCenterItemWave08Dto(
    int Id,
    string Code,
    string Name,
    string CostType,
    bool IsActive);

public record CostCenterAssignmentWave08Request(
    int CompanyId,
    int JournalEntryItemId,
    string CostCenterCode,
    string PerformedBy = "SYSTEM");

public record FiscalYearCloseWave08Request(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string TargetStatus,
    string PerformedBy = "SYSTEM");

public record FiscalYearCloseWave08Response(
    int FiscalPeriodId,
    int FiscalYear,
    int FiscalMonth,
    string PeriodStatus,
    string Message);
