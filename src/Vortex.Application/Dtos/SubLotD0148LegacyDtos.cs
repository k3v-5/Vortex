using System;

namespace Vortex.Application.Dtos;

// ==========================================
// 1. abcEquipoComputoAsignacion.aspx Legacy DTOs
// ==========================================
public record SaveComputerAssignmentLegacyRequest(
    int CompanyId,
    int? Id,
    int WorkerId,
    string WorkerName,
    int ComputerAssetId,
    DateTime AssignmentDate,
    DateTime? ReturnDate,
    string? Observations,
    bool IsAssignedToThirdParty,
    string? ThirdPartyName,
    string? Status = "ACTIVA",
    string? User = "SYSTEM"
);

public record ComputerAssignmentLegacyDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerName,
    int ComputerAssetId,
    DateTime AssignmentDate,
    DateTime? ReturnDate,
    string Observations,
    bool IsAssignedToThirdParty,
    string? ThirdPartyName,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 2. abcEscuelitaConceptos.aspx Legacy DTOs
// ==========================================
public record SaveTraineeSchoolPayrollConceptLegacyRequest(
    int CompanyId,
    int? Id,
    string ConceptName,
    bool IsPerception,
    bool IsExpense,
    bool IsAdvance,
    bool IsDeduction,
    bool IsPromissoryNoteRelated,
    bool RequiresVoucher,
    bool BreakdownTax,
    bool Diot,
    bool IvaExempt,
    bool IvaZero,
    bool Iva11,
    bool Iva16,
    decimal IsrPercentage,
    decimal RetIvaPercentage,
    bool Ieps,
    bool Bitacora,
    bool Viaje,
    bool Liquidacion,
    bool GastoExt,
    string? ClaveReporteCfdi,
    bool IsTaxable,
    bool IsIncome,
    int? RelatedAccountId,
    string? AccountNumber,
    string? AccountName,
    string? Code,
    int? AnnualDeductionId,
    int? GroupDeductionId,
    string? User = "SYSTEM"
);

public record TraineeSchoolPayrollConceptLegacyDto(
    int Id,
    int CompanyId,
    string ConceptName,
    bool IsPerception,
    bool IsExpense,
    bool IsAdvance,
    bool IsDeduction,
    bool IsPromissoryNoteRelated,
    bool RequiresVoucher,
    bool BreakdownTax,
    bool Diot,
    bool IvaExempt,
    bool IvaZero,
    bool Iva11,
    bool Iva16,
    decimal IsrPercentage,
    decimal RetIvaPercentage,
    bool Ieps,
    bool Bitacora,
    bool Viaje,
    bool Liquidacion,
    bool GastoExt,
    string? ClaveReporteCfdi,
    bool IsTaxable,
    bool IsIncome,
    int? RelatedAccountId,
    string? AccountNumber,
    string? AccountName,
    string? Code,
    int? AnnualDeductionId,
    int? GroupDeductionId,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 3. abcEstacionesCargasDiesel.aspx Legacy DTOs
// ==========================================
public record SaveDieselDispensingStationLegacyRequest(
    int CompanyId,
    int? Id,
    string StationName,
    int? SupplierId,
    string? SupplierName,
    int? WarehouseStoreId,
    string? WarehouseStoreName,
    string? User = "SYSTEM"
);

public record DieselDispensingStationLegacyDto(
    int Id,
    int CompanyId,
    string StationName,
    int? SupplierId,
    string? SupplierName,
    int? WarehouseStoreId,
    string? WarehouseStoreName,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 4. abcEstadoDeResultadosMayor.aspx Legacy DTOs
// ==========================================
public record SaveIncomeStatementMajorCategoryLegacyRequest(
    int CompanyId,
    int? Id,
    string CategoryName,
    string CategoryType,
    string? User = "SYSTEM"
);

public record IncomeStatementMajorCategoryLegacyDto(
    int Id,
    int CompanyId,
    string CategoryName,
    string CategoryType,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 5. abcEstadoResultados.aspx Legacy DTOs
// ==========================================
public record SaveIncomeStatementLayoutConfigurationLegacyRequest(
    int CompanyId,
    int? Id,
    string ConfigurationName,
    string? ReportLegend,
    bool CompareAgainstBudget,
    string? User = "SYSTEM"
);

public record IncomeStatementLayoutConfigurationLegacyDto(
    int Id,
    int CompanyId,
    string ConfigurationName,
    string? ReportLegend,
    bool CompareAgainstBudget,
    DateTime CreatedAtUtc,
    string CreatedBy
);
