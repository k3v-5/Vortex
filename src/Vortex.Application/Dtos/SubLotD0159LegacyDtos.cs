using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SaveCashFlowIncomeCategoryLegacyRequest(
    int? Id,
    int CompanyId,
    string Nombre,
    string? User);

public record CashFlowIncomeCategoryLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Estatus,
    DateTime CreatedAtUtc,
    string CreatedBy,
    string Message);

public record CourseEnrollmentAttendeeLegacyDto(
    int EnrollmentId,
    int TrainingCourseId,
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string Curp,
    DateTime? BirthDate,
    string Department,
    string JobPosition,
    string EducationLevel,
    string Gender,
    string State,
    string Municipality,
    decimal? Grade,
    string EnrollmentStatus);

public record CourseEnrollmentScreenLegacyDto(
    int CourseId,
    int CompanyId,
    string CourseName,
    DateTime ScheduledStartDateUtc,
    DateTime ScheduledEndDateUtc,
    string InstructorName,
    string InstructorRfc,
    IReadOnlyList<CourseEnrollmentAttendeeLegacyDto> Attendees);

public record EligibleCourseAttendeeLegacyDto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string Rfc,
    string Curp,
    string JobTitle,
    string Status);

public record BulkEnrollCourseAttendeesLegacyRequest(
    int TrainingCourseId,
    int CompanyId,
    IReadOnlyList<int> EmployeeIds,
    string? User);

public record BulkEnrollCourseAttendeesLegacyResultDto(
    int TrainingCourseId,
    int EnrolledCount,
    int SkippedDuplicatesCount,
    string Message);

public record CourseProgramReportLegacyDto(
    int CourseId,
    string ReportKind,
    string CourseName,
    DateTime ScheduledStartDateUtc,
    DateTime ScheduledEndDateUtc,
    string InstructorName,
    string InstructorRfc,
    int AttendeesCount,
    IReadOnlyList<CourseEnrollmentAttendeeLegacyDto> Rows);

public record BoxInspectionCatalogOptionDto(
    int Id,
    string Code,
    string Name,
    string Category);

public record BoxInspectionCatalogsLegacyDto(
    IReadOnlyList<BoxInspectionCatalogOptionDto> TireBrands,
    IReadOnlyList<BoxInspectionCatalogOptionDto> TireSizes,
    IReadOnlyList<BoxInspectionCatalogOptionDto> DamageTypes);

public record BoxInspectionTirePositionRequest(
    int PositionNumber,
    int? TireBrandId,
    string? TireBrandName,
    int? TireSizeId,
    string? TireSizeCode,
    decimal? TreadDepthMm,
    decimal? PressurePsi,
    string? RimType,
    bool HasDamage,
    string? Observations);

public record BoxInspectionSlotMediaRequest(
    string SectionReference,
    int PositionNumber,
    int? DamageTypeId,
    string? DamageTypeName,
    string? ImageContentOrUrl,
    string? Comments);

public record SaveTrailerBoxInspectionLegacyRequest(
    int? Id,
    int CompanyId,
    string DirectionType,
    string? LegacyStatus,
    int? TractorUnitId,
    string? TractorEconomicNumber,
    int? TrailerUnitId,
    string TrailerNumber,
    string? PlateNumber,
    string? TrailerBrand,
    string? TrailerSerialNumber,
    int? OperatorId,
    string? OperatorName,
    int? BeneficiaryClientId,
    string? BeneficiaryClientName,
    int? TrailerLineOwnerId,
    string? SealCode,
    decimal? MileageKm,
    decimal? FuelLevel,
    decimal? ThermoKingHours,
    decimal? ThermoKingTemperature,
    DateTime? InspectionDateTimeUtc,
    string? GeneralComments,
    IReadOnlyList<BoxInspectionTirePositionRequest>? Tires,
    IReadOnlyList<BoxInspectionSlotMediaRequest>? Slots,
    string? User);

public record BoxInspectionTirePositionDto(
    int Id,
    int PositionNumber,
    int? TireBrandId,
    string TireBrandName,
    int? TireSizeId,
    string TireSizeCode,
    decimal TreadDepthMm,
    decimal PressurePsi,
    string RimType,
    bool HasDamage,
    string Observations);

public record BoxInspectionSlotMediaDto(
    int Id,
    string SectionReference,
    int PositionNumber,
    int? DamageTypeId,
    string DamageTypeName,
    string ImageContentOrUrl,
    string Comments);

public record TrailerBoxInspectionLegacyDto(
    int Id,
    int CompanyId,
    string InterchangeFolio,
    string DirectionType,
    string LegacyStatus,
    int? TractorUnitId,
    string TractorEconomicNumber,
    int? TrailerUnitId,
    string TrailerNumber,
    string PlateNumber,
    string TrailerBrand,
    string TrailerSerialNumber,
    int? OperatorId,
    string OperatorName,
    int? BeneficiaryClientId,
    string BeneficiaryClientName,
    int? TrailerLineOwnerId,
    string SealCode,
    decimal MileageKm,
    decimal FuelLevel,
    decimal ThermoKingHours,
    decimal ThermoKingTemperature,
    DateTime InspectionDateTimeUtc,
    string GeneralComments,
    IReadOnlyList<BoxInspectionTirePositionDto> Tires,
    IReadOnlyList<BoxInspectionSlotMediaDto> Slots,
    string Message);

public record TrailerBoxInspectionSummaryItemDto(
    int Id,
    int CompanyId,
    string InterchangeFolio,
    string DirectionType,
    string LegacyStatus,
    string TrailerNumber,
    string TractorEconomicNumber,
    string OperatorName,
    string BeneficiaryClientName,
    DateTime InspectionDateTimeUtc,
    int TiresCount,
    int SlotsCount);
