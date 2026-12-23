using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record UpdateCourseScheduledDateWave11Request(
    int CompanyId,
    int TrainingCourseId,
    DateTime ScheduledStartDateUtc,
    DateTime ScheduledEndDateUtc,
    string PerformedBy = "SYSTEM");

public record UpdatePurchaseDateWave11Request(
    int CompanyId,
    int EntityId,
    DateTime TargetDateUtc,
    string DateKind = "ORDEN_COMPRA",
    string PerformedBy = "SYSTEM");

public record SeveranceSettlementItemWave11Dto(
    int Id,
    string SettlementFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Status);

public record SeveranceConceptItemWave11Dto(
    int Id,
    int SeveranceSettlementId,
    string ConceptCode,
    string Description,
    decimal GrossAmount,
    decimal TaxableAmount);

public record MedicalHistorySummaryWave11Dto(
    int Id,
    int EmployeeId,
    string EmployeeName,
    DateTime ElaborationDateUtc,
    string Notes);

public record AddMedicalPrescriptionWave11Request(
    int CompanyId,
    int ClinicalHistoryId,
    string MedicationName,
    string DosageAndFrequency,
    int TreatmentDurationDays = 3,
    bool ContraindicatedForDriving = false,
    string PerformedBy = "SYSTEM");

public record AppImeiUserItemWave11Dto(
    int AssignmentId,
    string AssignmentFolio,
    int? EmployeeId,
    string EmployeeFullName,
    string DeviceModelAndImei);

public record RemoveAppImeiAssignmentsWave11Request(
    int CompanyId,
    IReadOnlyList<int> AssignmentIds,
    string PerformedBy = "SYSTEM");

public record UpdateWorkerContactWave11Request(
    int CompanyId,
    int EmployeeId,
    string Phone,
    string Email,
    string PerformedBy = "SYSTEM");

public record ManageOrderChargeWave11Request(
    int CompanyId,
    int FreightOrderId,
    int? ChargeId,
    string ConceptCode,
    string ConceptDescription,
    decimal Subtotal,
    decimal VatPercentage = 16m,
    decimal VatRetentionPercentage = 4m,
    bool IsThirdPartyCharge = false,
    bool IsDelete = false,
    string PerformedBy = "SYSTEM");

public record OrderChargeItemWave11Dto(
    int Id,
    int FreightOrderId,
    string ConceptCode,
    string ConceptDescription,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal TotalAmount);
