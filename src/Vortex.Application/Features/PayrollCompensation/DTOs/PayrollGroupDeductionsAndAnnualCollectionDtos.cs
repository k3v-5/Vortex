using System;

namespace Vortex.Application.Features.PayrollCompensation.DTOs;

public record SaveDeductionByGroupRequest(
    int? Id,
    int CompanyId,
    int DeductionGroupId,
    int DeductionConceptId,
    int SortOrder,
    decimal CapAmount,
    string DeductionType,
    decimal Percentage,
    string? User = null
);

public record DeductionByGroupDto(
    int Id,
    int CompanyId,
    int DeductionGroupId,
    string GroupName,
    int DeductionConceptId,
    string ConceptName,
    int SortOrder,
    decimal CapAmount,
    string DeductionType,
    decimal Percentage,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveOperatorDeductionByGroupRequest(
    int? Id,
    int CompanyId,
    int OperatorEmployeeId,
    int DeductionGroupId,
    int DeductionConceptId,
    int SortOrder,
    decimal CapAmount,
    string DeductionType,
    decimal Percentage,
    string? User = null
);

public record OperatorDeductionByGroupDto(
    int Id,
    int CompanyId,
    int OperatorEmployeeId,
    string OperatorName,
    int DeductionGroupId,
    string GroupName,
    int DeductionConceptId,
    string ConceptName,
    int SortOrder,
    decimal CapAmount,
    string DeductionType,
    decimal Percentage,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveAnnualCollectionGlobalRequest(
    int? Id,
    int CompanyId,
    int DeductionConceptId,
    int WorkerSubTypeId,
    string WorkerSubTypeDescription,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalAmount,
    string? User = null
);

public record AnnualCollectionGlobalDto(
    int Id,
    int CompanyId,
    int DeductionConceptId,
    string ConceptName,
    int WorkerSubTypeId,
    string WorkerSubTypeDescription,
    DateTime StartDate,
    DateTime EndDate,
    int Days,
    decimal TotalAmount,
    decimal DailyDiscount,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveAnnualCollectionOperatorRequest(
    int? Id,
    int CompanyId,
    int OperatorEmployeeId,
    int DeductionConceptId,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalAmount,
    string? User = null
);

public record AnnualCollectionOperatorDto(
    int Id,
    int CompanyId,
    int OperatorEmployeeId,
    string OperatorName,
    int DeductionConceptId,
    string ConceptName,
    DateTime StartDate,
    DateTime EndDate,
    int Days,
    decimal TotalAmount,
    decimal DailyDiscount,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
