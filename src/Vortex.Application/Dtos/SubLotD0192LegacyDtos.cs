using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// 1. abcPresupuestoAnual.aspx & 3. abcPresupuestoMetas.aspx
public record LegacyAnnualBudgetRowInput(
    string AccountCode,
    string? AccountDescription,
    decimal January,
    decimal February,
    decimal March,
    decimal April,
    decimal May,
    decimal June,
    decimal July,
    decimal August,
    decimal September,
    decimal October,
    decimal November,
    decimal December);

public record SaveAnnualBudgetBatchLegacyRequest(
    int CompanyId,
    int FiscalYear,
    string? User,
    IReadOnlyList<LegacyAnnualBudgetRowInput> Rows);

public record LegacyBudgetImportErrorDto(int RowIndex, string Code, string ErrorMessage);

public record SaveAnnualBudgetBatchLegacyResultDto(
    bool Updated,
    string Message,
    int SavedCount,
    IReadOnlyList<LegacyBudgetImportErrorDto> Errors);

public record LegacyBudgetGoalRowInput(
    string ConceptCode,
    string? ConceptName,
    string? UnitOfMeasure,
    string? TargetCategory,
    decimal January,
    decimal February,
    decimal March,
    decimal April,
    decimal May,
    decimal June,
    decimal July,
    decimal August,
    decimal September,
    decimal October,
    decimal November,
    decimal December);

public record SaveBudgetGoalsBatchLegacyRequest(
    int CompanyId,
    int FiscalYear,
    string? User,
    IReadOnlyList<LegacyBudgetGoalRowInput> Rows);

public record SaveBudgetGoalsBatchLegacyResultDto(
    bool Updated,
    string Message,
    int SavedCount,
    IReadOnlyList<LegacyBudgetImportErrorDto> Errors);

// 2. abcPresupuestoContabilidad.aspx
public record IncomeStatementAccountNodeDto(
    int Id,
    int SubtitleNodeId,
    int AccountId,
    string AccountNumber,
    string AccountName,
    int SortOrder,
    int SignMultiplier);

public record IncomeStatementSubtitleNodeDto(
    int Id,
    int TitleNodeId,
    string SubtitleName,
    int SortOrder,
    int SignMultiplier,
    IReadOnlyList<IncomeStatementAccountNodeDto> Accounts);

public record IncomeStatementRelatedTitleDto(
    int Id,
    int TitleNodeId,
    int RelatedTitleNodeId,
    string RelatedTitleName,
    string OperatorSymbol);

public record IncomeStatementTitleNodeDto(
    int Id,
    int ConfigurationId,
    string TitleName,
    int SortOrder,
    int? MajorCategoryId,
    bool IncludeRelatedTitles,
    IReadOnlyList<IncomeStatementSubtitleNodeDto> Subtitles,
    IReadOnlyList<IncomeStatementRelatedTitleDto> RelatedTitles);

public record IncomeStatementTreeConfigurationDto(
    int ConfigurationId,
    int CompanyId,
    string ConfigurationName,
    IReadOnlyList<IncomeStatementTitleNodeDto> Titles);

public record SaveIncomeStatementTitleRequest(
    int CompanyId,
    int ConfigurationId,
    int? Id,
    string TitleName,
    int? MajorCategoryId,
    bool IncludeRelatedTitles,
    string? User);

public record SaveIncomeStatementSubtitleRequest(
    int CompanyId,
    int TitleNodeId,
    int? Id,
    string SubtitleName,
    int SignMultiplier,
    string? User);

public record AddIncomeStatementAccountRequest(
    int CompanyId,
    int SubtitleNodeId,
    int AccountId,
    string AccountNumber,
    string AccountName,
    int SignMultiplier,
    string? User);

public record AddIncomeStatementRelatedTitleRequest(
    int CompanyId,
    int TitleNodeId,
    int RelatedTitleNodeId,
    string OperatorSymbol,
    string? User);

public record MoveIncomeStatementNodeRequest(int CompanyId, string Direction, string? User);

// 4. abcPreventivoFechaKms.aspx
public record PreventiveMonitoringDateKmLegacyDto(
    int Id,
    int CompanyId,
    int? VehicleId,
    int? PlanId,
    string EconomicNumber,
    int LastMaintenanceKms,
    DateTime LastMaintenanceDateUtc);

public record SavePreventiveMonitoringDateKmLegacyRequest(
    int CompanyId,
    int Id,
    int? VehicleId,
    int? PlanId,
    string? EconomicNumber,
    int LastMaintenanceKms,
    DateTime LastMaintenanceDateUtc,
    string? User);

// 5. abcProductos.aspx
public record SaveProductMasterLegacyRequest(
    int CompanyId,
    int Id,
    string? Code,
    string Description,
    int FamilyId,
    int SubFamilyId,
    int BrandId,
    bool RequireBrand,
    int? TireTypeId,
    bool IsTireFamily,
    string? UnitOfMeasure,
    string? CurrencyCode,
    decimal UnitPrice,
    bool IsAuthorized,
    string? AuthorizerName,
    bool ControlBySerialNumber,
    decimal UsefulLifeValue,
    string? ImageFileName,
    string? DocumentFileName,
    string? Specifications,
    IReadOnlyList<string>? SerialNumbers,
    string? User);

public record ProductMasterLegacyResultDto(
    int StatusCode,
    string Message,
    int ProductId,
    string Code,
    string Description,
    bool OffersReactivation);

public record ProductWarehouseAssignmentDto(
    int Id,
    int ProductId,
    int WarehouseId,
    string WarehouseName,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal MaximumStock,
    string LocationBin);

public record AssignProductWarehouseRequest(
    int CompanyId,
    int ProductId,
    int WarehouseId,
    string WarehouseName,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal MaximumStock,
    string? LocationBin,
    string? User);

public record ProductBarcodeLegacyDto(int Id, int ProductId, string Barcode, bool IsPrimary);
public record AddProductBarcodeLegacyRequest(int CompanyId, int ProductId, string Barcode, bool IsPrimary, string? User);

public record ProductTaxAssignmentLegacyDto(int Id, int ProductId, string TaxType, int TaxCatalogId, decimal TaxRate, string TaxName);
public record AddProductTaxAssignmentLegacyRequest(int CompanyId, int ProductId, string TaxType, int TaxCatalogId, decimal TaxRate, string TaxName, string? User);

// 6. abcProductosCarga.aspx
public record SaveCargoProductLegacyRequest(
    int CompanyId,
    int Id,
    int BaseProductId,
    string ProductCode,
    string Description,
    string SatProductKey,
    string? SatProductDescription,
    string SatUnitKey,
    string? SatUnitDescription,
    decimal UnitWeightKg,
    decimal UnitValue,
    string CurrencyCode,
    bool IsHazardousMaterial,
    string? SatHazmatKey,
    string? PackagingKey,
    decimal Density,
    string? FraccionArancelaria,
    string? ForeignTradeUuid,
    string? User);

public record CargoProductTariffFractionDto(int Id, int CargoProductProfileId, string TariffFractionCode, string Description);
public record AddCargoProductTariffFractionRequest(int CompanyId, int CargoProductProfileId, string TariffFractionCode, string Description, string? User);

public record CargoProductPedimentoDto(int Id, int CargoProductProfileId, string PedimentoNumber, DateTime? CustomsDateUtc);
public record AddCargoProductPedimentoRequest(int CompanyId, int CargoProductProfileId, string PedimentoNumber, DateTime? CustomsDateUtc, string? User);

public record CargoProductLegacyDto(
    int Id,
    int CompanyId,
    int BaseProductId,
    string ProductCode,
    string Description,
    string SatProductKey,
    string SatUnitKey,
    decimal UnitWeightKg,
    decimal UnitValue,
    string CurrencyCode,
    bool IsHazardousMaterial,
    string? SatHazmatKey,
    string? PackagingKey,
    decimal Density,
    string? FraccionArancelaria,
    IReadOnlyList<CargoProductTariffFractionDto> TariffFractions,
    IReadOnlyList<CargoProductPedimentoDto> Pedimentos);
