using System;

namespace Vortex.Application.Features.PayrollCompensation.DTOs;

public record SaveLegacyDeductionRequest(
    int? Id,
    int CompanyId,
    string Code,
    string Concept,
    bool IsFixed,
    bool IsGlobal,
    bool IsPercentage,
    decimal AmountOrRate,
    string? User = null
);

public record LegacyDeductionDto(
    int Id,
    int CompanyId,
    string Code,
    string Concept,
    bool IsFixed,
    bool IsGlobal,
    bool IsPercentage,
    decimal AmountOrRate,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveDeductionGroupRequest(
    int? Id,
    int CompanyId,
    string GroupName,
    int SortOrder,
    string? User = null
);

public record DeductionGroupDto(
    int Id,
    int CompanyId,
    string GroupName,
    int SortOrder,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveGroupPercentageRequest(
    int? Id,
    int CompanyId,
    int DeductionGroupId,
    decimal Percentage,
    decimal CapAmount = 0m,
    int SortOrder = 0,
    string? User = null
);

public record GroupPercentageDto(
    int Id,
    int CompanyId,
    int DeductionGroupId,
    string GroupName,
    decimal Percentage,
    decimal CapAmount,
    int SortOrder,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveOperatorGroupPercentageRequest(
    int? Id,
    int CompanyId,
    int OperatorEmployeeId,
    int DeductionGroupId,
    decimal Percentage,
    decimal CapAmount = 0m,
    int SortOrder = 0,
    string? User = null
);

public record OperatorGroupPercentageDto(
    int Id,
    int CompanyId,
    int OperatorEmployeeId,
    string OperatorName,
    int DeductionGroupId,
    string GroupName,
    decimal Percentage,
    decimal CapAmount,
    int SortOrder,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
