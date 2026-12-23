using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record DriverDailyAvailabilityRecordDto(
    int Id,
    int CompanyId,
    DateTime AvailabilityDateUtc,
    int DriverId,
    string DriverName,
    string DriverEmployeeNumber,
    int? AssignedTractorId,
    string? TractorEconomicNumber,
    int? AssignedTrailerId,
    string? TrailerEconomicNumber,
    int? OperationalCellId,
    string? OperationalCellName,
    string AvailabilityStatus,
    decimal DrivingHoursAccumulated,
    decimal RestHoursAccumulated,
    bool IsOnCallGuard,
    bool IsTeamDrivingEligible,
    string Notes,
    string DigitalSignatureSha256,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record RegisterDriverDailyAvailabilityRequest(
    int CompanyId,
    DateTime AvailabilityDateUtc,
    int DriverId,
    string DriverName,
    string DriverEmployeeNumber,
    int? AssignedTractorId,
    string? TractorEconomicNumber,
    int? AssignedTrailerId,
    string? TrailerEconomicNumber,
    int? OperationalCellId,
    string? OperationalCellName,
    string AvailabilityStatus,
    decimal DrivingHoursAccumulated,
    decimal RestHoursAccumulated,
    bool IsOnCallGuard,
    bool IsTeamDrivingEligible,
    string Notes,
    string CreatedBy
);

public class RegisterDriverDailyAvailabilityValidator : AbstractValidator<RegisterDriverDailyAvailabilityRequest>
{
    public RegisterDriverDailyAvailabilityValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es requerido.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El identificador del operador es requerido.");
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150).WithMessage("El nombre del operador es requerido.");
        RuleFor(x => x.DriverEmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de nómina es requerido.");
        RuleFor(x => x.AvailabilityStatus).NotEmpty().MaximumLength(50).WithMessage("El estatus de disponibilidad es requerido.");
        RuleFor(x => x.DrivingHoursAccumulated).GreaterThanOrEqualTo(0).WithMessage("Las horas de conducción no pueden ser negativas.");
        RuleFor(x => x.RestHoursAccumulated).GreaterThanOrEqualTo(0).WithMessage("Las horas de descanso no pueden ser negativas.");
    }
}

public record DriverRestCycleNom087Dto(
    int Id,
    int CompanyId,
    int DriverId,
    string DriverName,
    DateTime ShiftDateUtc,
    decimal DrivingHoursAccumulated,
    decimal RestHoursAccumulated,
    DateTime? LastBreakStartUtc,
    int LastBreakDurationMinutes,
    decimal ContinuousDrivingHoursWithoutBreak,
    bool IsNom087Compliant,
    string ViolationCode,
    string ViolationNotes,
    string DigitalAuditSealSha256,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record EvaluateDriverRestCycleRequest(
    int CompanyId,
    int DriverId,
    string DriverName,
    DateTime ShiftDateUtc,
    decimal DrivingHoursAccumulated,
    decimal RestHoursAccumulated,
    DateTime? LastBreakStartUtc,
    int LastBreakDurationMinutes,
    decimal ContinuousDrivingHoursWithoutBreak,
    string AuditorUser
);

public class EvaluateDriverRestCycleValidator : AbstractValidator<EvaluateDriverRestCycleRequest>
{
    public EvaluateDriverRestCycleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es requerido.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El identificador de operador es requerido.");
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150).WithMessage("El nombre de operador es requerido.");
        RuleFor(x => x.DrivingHoursAccumulated).GreaterThanOrEqualTo(0).WithMessage("Horas de conducción acumuladas inválidas.");
        RuleFor(x => x.RestHoursAccumulated).GreaterThanOrEqualTo(0).WithMessage("Horas de descanso acumuladas inválidas.");
        RuleFor(x => x.ContinuousDrivingHoursWithoutBreak).GreaterThanOrEqualTo(0).WithMessage("Horas continuas sin pausa inválidas.");
    }
}

public record DriverAbsenceIncidentDto(
    int Id,
    int CompanyId,
    string IncidentFolio,
    int DriverId,
    string DriverName,
    string AbsenceTypeCode,
    string AbsenceTypeName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalDaysCount,
    bool IsPreNotified,
    DateTime? NoticeDateUtc,
    int NoticeAdvanceHours,
    int? ApprovedByUserId,
    string? ApprovedByUserName,
    DateTime? ApprovedAtUtc,
    string SupportingDocumentFolio,
    string Reason,
    string ResolutionNotes,
    string DigitalSignatureSha256,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record RegisterDriverAbsenceIncidentRequest(
    int CompanyId,
    int DriverId,
    string DriverName,
    string AbsenceTypeCode,
    string AbsenceTypeName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalDaysCount,
    bool IsPreNotified,
    DateTime? NoticeDateUtc,
    string SupportingDocumentFolio,
    string Reason,
    string CreatedBy
);

public class RegisterDriverAbsenceIncidentValidator : AbstractValidator<RegisterDriverAbsenceIncidentRequest>
{
    public RegisterDriverAbsenceIncidentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es requerido.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El identificador del operador es requerido.");
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150).WithMessage("El nombre del operador es requerido.");
        RuleFor(x => x.AbsenceTypeCode).NotEmpty().MaximumLength(50).WithMessage("El código del tipo de ausencia es requerido.");
        RuleFor(x => x.AbsenceTypeName).NotEmpty().MaximumLength(100).WithMessage("El nombre del tipo de ausencia es requerido.");
        RuleFor(x => x.TotalDaysCount).GreaterThan(0).WithMessage("El total de días debe ser al menos 1.");
        RuleFor(x => x.EndDateUtc).GreaterThanOrEqualTo(x => x.StartDateUtc).WithMessage("La fecha de término debe ser posterior o igual a la fecha de inicio.");
    }
}

public record ApproveDriverAbsenceIncidentRequest(
    int IncidentId,
    int CompanyId,
    int ApprovedByUserId,
    string ApprovedByUserName,
    string ResolutionNotes
);

public class ApproveDriverAbsenceIncidentValidator : AbstractValidator<ApproveDriverAbsenceIncidentRequest>
{
    public ApproveDriverAbsenceIncidentValidator()
    {
        RuleFor(x => x.IncidentId).GreaterThan(0).WithMessage("El identificador de incidencia es requerido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es requerido.");
        RuleFor(x => x.ApprovedByUserName).NotEmpty().MaximumLength(100).WithMessage("El nombre del usuario autorizador es requerido.");
    }
}

public record OperationalWorkCellDto(
    int Id,
    int CompanyId,
    string CellCode,
    string CellName,
    int SupervisorUserId,
    string SupervisorName,
    string PrimaryOperatingZone,
    int TargetDriversCapacity,
    string Notes,
    bool IsActive,
    int AssignedDriversCount,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateOperationalWorkCellRequest(
    int CompanyId,
    string CellCode,
    string CellName,
    int SupervisorUserId,
    string SupervisorName,
    string PrimaryOperatingZone,
    int TargetDriversCapacity,
    string Notes,
    string CreatedBy
);

public class CreateOperationalWorkCellValidator : AbstractValidator<CreateOperationalWorkCellRequest>
{
    public CreateOperationalWorkCellValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es requerido.");
        RuleFor(x => x.CellCode).NotEmpty().MaximumLength(50).WithMessage("El código de célula es requerido.");
        RuleFor(x => x.CellName).NotEmpty().MaximumLength(100).WithMessage("El nombre de la célula es requerido.");
        RuleFor(x => x.SupervisorName).NotEmpty().MaximumLength(100).WithMessage("El nombre del supervisor es requerido.");
        RuleFor(x => x.PrimaryOperatingZone).NotEmpty().MaximumLength(100).WithMessage("La zona operativa es requerida.");
        RuleFor(x => x.TargetDriversCapacity).GreaterThan(0).WithMessage("La capacidad objetivo debe ser mayor a cero.");
    }
}

public record DriverCellAssignmentDto(
    int Id,
    int OperationalWorkCellId,
    string OperationalWorkCellName,
    int DriverId,
    string DriverName,
    string DriverCategory,
    bool IsPostureroGuard,
    int? DesignatedTractorId,
    string? DesignatedTractorEconomicNumber,
    int? DesignatedTrailerId,
    string? DesignatedTrailerEconomicNumber,
    bool IsTeamDrivingEligible,
    int? TeamPartnerDriverId,
    string? TeamPartnerDriverName,
    DateTime AssignmentDateUtc,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record AssignDriverToCellRequest(
    int OperationalWorkCellId,
    int CompanyId,
    int DriverId,
    string DriverName,
    string DriverCategory,
    bool IsPostureroGuard,
    int? DesignatedTractorId,
    string? DesignatedTractorEconomicNumber,
    int? DesignatedTrailerId,
    string? DesignatedTrailerEconomicNumber,
    bool IsTeamDrivingEligible,
    int? TeamPartnerDriverId,
    string? TeamPartnerDriverName,
    string CreatedBy
);

public class AssignDriverToCellValidator : AbstractValidator<AssignDriverToCellRequest>
{
    public AssignDriverToCellValidator()
    {
        RuleFor(x => x.OperationalWorkCellId).GreaterThan(0).WithMessage("El identificador de célula es requerido.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El identificador del operador es requerido.");
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150).WithMessage("El nombre del conductor es requerido.");
        RuleFor(x => x.DriverCategory).NotEmpty().MaximumLength(50).WithMessage("La categoría de conductor es requerida.");
    }
}

public record DriverWeeklyShiftScheduleDto(
    int Id,
    int CompanyId,
    int DriverId,
    string DriverName,
    int WeekNumber,
    int Year,
    string ShiftPatternName,
    bool MondayActive,
    TimeSpan? MondayStartTime,
    TimeSpan? MondayEndTime,
    bool TuesdayActive,
    TimeSpan? TuesdayStartTime,
    TimeSpan? TuesdayEndTime,
    bool WednesdayActive,
    TimeSpan? WednesdayStartTime,
    TimeSpan? WednesdayEndTime,
    bool ThursdayActive,
    TimeSpan? ThursdayStartTime,
    TimeSpan? ThursdayEndTime,
    bool FridayActive,
    TimeSpan? FridayStartTime,
    TimeSpan? FridayEndTime,
    bool SaturdayActive,
    TimeSpan? SaturdayStartTime,
    TimeSpan? SaturdayEndTime,
    bool SundayActive,
    TimeSpan? SundayStartTime,
    TimeSpan? SundayEndTime,
    decimal TotalScheduledHours,
    bool IsApproved,
    string ApprovedByUserName,
    string DigitalSignatureSha256,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateDriverWeeklyShiftScheduleRequest(
    int CompanyId,
    int DriverId,
    string DriverName,
    int WeekNumber,
    int Year,
    string ShiftPatternName,
    bool MondayActive,
    TimeSpan? MondayStartTime,
    TimeSpan? MondayEndTime,
    bool TuesdayActive,
    TimeSpan? TuesdayStartTime,
    TimeSpan? TuesdayEndTime,
    bool WednesdayActive,
    TimeSpan? WednesdayStartTime,
    TimeSpan? WednesdayEndTime,
    bool ThursdayActive,
    TimeSpan? ThursdayStartTime,
    TimeSpan? ThursdayEndTime,
    bool FridayActive,
    TimeSpan? FridayStartTime,
    TimeSpan? FridayEndTime,
    bool SaturdayActive,
    TimeSpan? SaturdayStartTime,
    TimeSpan? SaturdayEndTime,
    bool SundayActive,
    TimeSpan? SundayStartTime,
    TimeSpan? SundayEndTime,
    string CreatedBy
);

public class CreateDriverWeeklyShiftScheduleValidator : AbstractValidator<CreateDriverWeeklyShiftScheduleRequest>
{
    public CreateDriverWeeklyShiftScheduleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es requerido.");
        RuleFor(x => x.DriverId).GreaterThan(0).WithMessage("El identificador de operador es requerido.");
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150).WithMessage("El nombre de operador es requerido.");
        RuleFor(x => x.WeekNumber).InclusiveBetween(1, 53).WithMessage("La semana debe estar entre 1 y 53.");
        RuleFor(x => x.Year).GreaterThanOrEqualTo(2020).WithMessage("El año es requerido y debe ser válido.");
        RuleFor(x => x.ShiftPatternName).NotEmpty().MaximumLength(100).WithMessage("El nombre del esquema es requerido.");
    }
}

public record DriverAvailabilityKpisDto(
    int TotalDriversAvailable,
    int DriversInTransit,
    int DriversInRest,
    int DriversWithAbsence,
    int ActiveWorkCells,
    int Nom087ViolationsCount,
    int OnCallGuardsAvailable,
    int TeamDriversCount,
    decimal ComplianceRatePercentage
);
