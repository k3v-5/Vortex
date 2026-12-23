using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L860-L861: brwHorasExtraAutoriza.aspx & brwhorasextrasautoriza.aspx
// =================================================================================================

public record OvertimeAuthorizationLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    int WorkerId,
    string PayrollNumber,
    string WorkerName,
    string Department,
    string OvertimeType,
    DateTime RequestDateUtc,
    string StartTime,
    string EndTime,
    decimal Hours,
    decimal HourlyRateMxn,
    decimal TotalAmountMxn,
    string Reason,
    string ApprovalStatus,
    bool SupervisorApproved,
    DateTime? SupervisorApprovedAtUtc,
    string? SupervisorApprovedBy,
    bool HrApproved,
    DateTime? HrApprovedAtUtc,
    string? HrApprovedBy,
    bool CanSupervisorApprove,
    bool CanSupervisorRevoke,
    bool CanHrApprove,
    bool CanHrRevoke);

public record UpsertOvertimeAuthorizationLegacyRequest(
    int Id,
    int CompanyId,
    string Folio,
    int WorkerId,
    string PayrollNumber,
    string WorkerName,
    string Department,
    string OvertimeType,
    DateTime RequestDateUtc,
    string StartTime,
    string EndTime,
    decimal Hours,
    decimal HourlyRateMxn,
    string Reason,
    string User = "SYSTEM");

public record ProcessOvertimeAuthorizationLegacyRequest(
    int CompanyId,
    int RequestId,
    string ApprovalStage,
    bool Approve,
    string User = "SYSTEM");

// =================================================================================================
// L862: brwindemnizacionesrecuperadasseguro.aspx
// =================================================================================================

public record InsuranceIndemnityRecoveryLegacyDto(
    int Id,
    int CompanyId,
    int AccidentSiniestroRecordId,
    string InsuranceCarrierName,
    string PaymentConcept,
    decimal IndemnifiedGrossAmount,
    decimal DeductibleSubtractedAmount,
    decimal NetRecoveredAmount,
    string BankReferenceTrackingNumber,
    DateTime PaymentDateUtc);

public record InsuranceIndemnityRecoverySummaryLegacyDto(
    int TotalCount,
    decimal TotalGrossAmount,
    decimal TotalDeductibleAmount,
    decimal TotalNetRecoveredAmount,
    List<InsuranceIndemnityRecoveryLegacyDto> Items);

public record UpsertInsuranceIndemnityRecoveryLegacyRequest(
    int Id,
    int CompanyId,
    int AccidentSiniestroRecordId,
    string InsuranceCarrierName,
    string PaymentConcept,
    decimal IndemnifiedGrossAmount,
    decimal DeductibleSubtractedAmount,
    string BankReferenceTrackingNumber,
    DateTime PaymentDateUtc,
    string User = "SYSTEM");

// =================================================================================================
// L863: brwInformeViaticos.aspx
// =================================================================================================

public record TravelExpenseInformativeLineLegacyDto(
    int Id,
    int HeaderRecordId,
    string Concept,
    decimal VouchedAmount,
    decimal CapAmount,
    bool ExceedsCap,
    decimal OverCapAmount);

public record TravelExpenseInformativeReportLegacyDto(
    int Id,
    int CompanyId,
    string RequestFolio,
    string WorkerName,
    string Reason,
    string CommentNotes,
    decimal RequestedAmount,
    DateTime DepartureDateUtc,
    DateTime ReturnDateUtc,
    string Status,
    decimal TotalVouchedAmount,
    decimal TotalCapAmount,
    decimal RemainingBalance,
    List<TravelExpenseInformativeLineLegacyDto> Lines);

public record SaveTravelExpenseInformativeLineInput(
    string Concept,
    decimal VouchedAmount,
    decimal CapAmount);

public record UpsertTravelExpenseInformativeReportLegacyRequest(
    int Id,
    int CompanyId,
    string RequestFolio,
    string WorkerName,
    string Reason,
    string CommentNotes,
    decimal RequestedAmount,
    DateTime DepartureDateUtc,
    DateTime ReturnDateUtc,
    string Status,
    List<SaveTravelExpenseInformativeLineInput> Lines,
    string User = "SYSTEM");

// =================================================================================================
// L864: brwinspeccionesctpat.aspx
// =================================================================================================

public record CtpatSecurityInspectionLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime InspectionDateUtc,
    string TractorCode,
    string TrailerOrContainerCode,
    string ContainerType,
    string SealNumberIso17712,
    bool SecuritySealIntact,
    bool VvttMethodVerified,
    bool HiddenCompartmentsDetected,
    int PointsCompliant,
    string DriverName,
    string InspectorName,
    string Status,
    bool SecurityAlertDispatched);

public record UpsertCtpatSecurityInspectionLegacyRequest(
    int Id,
    int CompanyId,
    string Folio,
    DateTime InspectionDateUtc,
    string TractorCode,
    string TrailerOrContainerCode,
    string ContainerType,
    string SealNumberIso17712,
    bool SecuritySealIntact,
    bool VvttMethodVerified,
    bool HiddenCompartmentsDetected,
    int PointsCompliant,
    string DriverName,
    string InspectorName,
    string User = "SYSTEM");

// =================================================================================================
// L865: brwinspeccionesfisicomecanicas.aspx
// =================================================================================================

public record Nom068PhysicalMechanicalInspectionLegacyDto(
    int Id,
    int CompanyId,
    string InspectionFolio,
    string EconomicNumber,
    string OperatorName,
    string InspectorName,
    DateTime InspectionDateUtc,
    string InspectionType,
    string OverallResult,
    bool IsOutOfService,
    int? MaintenanceOrderId,
    string FindingsNotes);

public record Nom068PhysicalMechanicalSummaryLegacyDto(
    int TotalCount,
    int ApprovedCount,
    int OutOfServiceCount,
    int WithMaintenanceOrderCount,
    List<Nom068PhysicalMechanicalInspectionLegacyDto> Items);

public record UpsertNom068PhysicalMechanicalInspectionLegacyRequest(
    int Id,
    int CompanyId,
    string InspectionFolio,
    string EconomicNumber,
    string OperatorName,
    string InspectorName,
    DateTime InspectionDateUtc,
    string InspectionType,
    string OverallResult,
    bool IsOutOfService,
    int? MaintenanceOrderId,
    string FindingsNotes,
    string User = "SYSTEM");
