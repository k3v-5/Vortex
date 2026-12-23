using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.IndustrialFormulasWarehouse.Services;

public interface IIndustrialFormulasWarehouseService
{
    Task<IndustrialFormulasWarehouseKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default);

    Task<IReadOnlyList<IndustrialFormulaDto>> GetFormulasAsync(int companyId, string? search = null, string? status = null, CancellationToken ct = default);
    Task<IndustrialFormulaDto?> GetFormulaByIdAsync(int id, CancellationToken ct = default);
    Task<IndustrialFormulaDto> CreateFormulaAsync(int companyId, CreateIndustrialFormulaRequest request, string createdBy, CancellationToken ct = default);
    Task<IndustrialFormulaDto> UpdateFormulaAsync(int id, UpdateIndustrialFormulaRequest request, string updatedBy, CancellationToken ct = default);
    Task<bool> DeleteFormulaAsync(int id, string deletedBy, CancellationToken ct = default);
    Task<IndustrialFormulaDetailDto> AddFormulaDetailAsync(int formulaId, AddFormulaDetailRequest request, string createdBy, CancellationToken ct = default);
    Task<bool> RemoveFormulaDetailAsync(int formulaId, int detailId, CancellationToken ct = default);

    Task<IReadOnlyList<ProductionBatchMixDto>> GetBatchMixesAsync(int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default);
    Task<ProductionBatchMixDto?> GetBatchMixByIdAsync(int id, CancellationToken ct = default);
    Task<ProductionBatchMixDto> CreateBatchMixAsync(int companyId, CreateProductionBatchMixRequest request, string createdBy, CancellationToken ct = default);
    Task<ProductionBatchMixDto> ConfirmBatchMixAsync(int id, ConfirmMixPreparationRequest request, string confirmedBy, CancellationToken ct = default);

    Task<IReadOnlyList<ProductKitMasterDto>> GetKitsAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<ProductKitMasterDto?> GetKitByIdAsync(int id, CancellationToken ct = default);
    Task<ProductKitMasterDto> CreateKitAsync(int companyId, CreateProductKitMasterRequest request, string createdBy, CancellationToken ct = default);
    Task<ProductKitItemDto> AddKitItemAsync(int kitId, AddKitItemRequest request, string createdBy, CancellationToken ct = default);
    Task<bool> RemoveKitItemAsync(int kitId, int itemId, CancellationToken ct = default);

    Task<IReadOnlyList<WarrantyCardCgiDto>> GetCgiCardsAsync(int companyId, string? search = null, string? status = null, CancellationToken ct = default);
    Task<WarrantyCardCgiDto> CreateCgiCardAsync(int companyId, CreateWarrantyCardCgiRequest request, string createdBy, CancellationToken ct = default);
    Task<WarrantyCardCgiDto> UpdateCgiCardStatusAsync(int id, UpdateWarrantyCardCgiStatusRequest request, string updatedBy, CancellationToken ct = default);
    Task<Result<LegacyWarrantyCardCgiResultDto>> GetCgiCardByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<LegacyWarrantyCardCgiResultDto>> SaveLegacyCgiCardAsync(int companyId, SaveLegacyWarrantyCardCgiRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyCgiCardAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<IReadOnlyList<LabelThermalTemplateDto>> GetLabelTemplatesAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<LabelThermalTemplateDto?> GetLabelTemplateByIdAsync(int id, CancellationToken ct = default);
    Task<LabelThermalTemplateDto> CreateLabelTemplateAsync(int companyId, CreateLabelThermalTemplateRequest request, string createdBy, CancellationToken ct = default);
    Task<LabelThermalFieldDto> AddLabelFieldAsync(int templateId, AddLabelThermalFieldRequest request, string createdBy, CancellationToken ct = default);
    Task<bool> RemoveLabelFieldAsync(int templateId, int fieldId, CancellationToken ct = default);

    Task<IReadOnlyList<WarehouseReorderReplenishmentDto>> GetReorderReplenishmentsAsync(int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default);
    Task<WarehouseReorderReplenishmentDto> UpdateReorderParametersAsync(int id, UpdateReorderParametersRequest request, string updatedBy, CancellationToken ct = default);
    Task<GenerateReorderRequisitionsResultDto> GenerateReorderRequisitionsAsync(int companyId, GenerateReorderRequisitionsRequest request, string createdBy, CancellationToken ct = default);

    // Sub-lote D-01.53 (abcFormatoEtiqueta.aspx & abcFormulas.aspx)
    Task<Result<LabelTemplateLegacyDto>> GetLabelTemplateLegacyByIdAsync(int companyId, int templateId, CancellationToken ct = default);
    Task<Result<LabelTemplateLegacyDto>> SaveLabelTemplateLegacyAsync(SaveLabelTemplateLegacyRequest request, CancellationToken ct = default);
    Task<Result<LabelTemplateLegacyDto>> SaveLabelTemplateFieldsBatchLegacyAsync(int templateId, SaveLabelTemplateFieldsBatchLegacyRequest request, CancellationToken ct = default);

    Task<Result<FormulaHeaderLegacyDto>> GetFormulaLegacyByIdAsync(int companyId, int formulaId, CancellationToken ct = default);
    Task<Result<FormulaHeaderLegacyDto>> SaveFormulaHeaderLegacyAsync(SaveFormulaHeaderLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteFormulaHeaderLegacyAsync(int companyId, int formulaId, string? user, CancellationToken ct = default);
    Task<Result<FormulaHeaderLegacyDto>> SaveFormulaDetailLegacyAsync(SaveFormulaDetailLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteFormulaDetailLegacyAsync(int companyId, int formulaId, int detailId, string? user, CancellationToken ct = default);
    Task<Result<UnitConversionLegacyDto>> SaveUnitConversionLegacyAsync(SaveUnitConversionLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<UnitConversionLegacyDto>>> GetUnitConversionsLegacyAsync(int companyId, int? outputUnitId, CancellationToken ct = default);

    Task<Result<ProductKitLegacyDto>> GetProductKitLegacyByIdAsync(int companyId, int kitId, CancellationToken ct = default);
    Task<Result<SaveProductKitHeaderLegacyResultDto>> SaveProductKitHeaderLegacyAsync(int companyId, SaveProductKitHeaderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductKitItemLegacyDto>>> ListProductKitItemsLegacyAsync(int companyId, int kitId, CancellationToken ct = default);
    Task<Result<ProductKitItemLegacyDto>> SaveProductKitItemLegacyAsync(int companyId, SaveProductKitItemLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteProductKitItemLegacyAsync(int companyId, int kitId, int itemId, string user, CancellationToken ct = default);

    Task<Result<BatchMixPrepLegacyDto>> GetBatchMixLegacyByIdAsync(int companyId, int mixId, CancellationToken ct = default);
    Task<Result<BatchMixUnitConversionResultDto>> GetMixUnitConversionFactorLegacyAsync(int companyId, int articleUnitId, int requestedUnitId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<UnitConversionLegacyDto>>> ListPurchaseUnitsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<BatchMixPrepOperationResultDto>> SaveBatchMixPreparationLegacyAsync(int companyId, SaveBatchMixPrepLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteBatchMixLegacyAsync(int companyId, int mixId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteBatchMixDetailLegacyAsync(int companyId, int mixId, int detailId, string user, CancellationToken ct = default);

    // Wave 2 (L1142 brwReporteRevolturas.aspx)
    Task<Result<Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos.RevolturasReportWave02Dto>> QueryRevolturasReportWave02Async(int companyId, string? revolturaSearch = null, string? status = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos.StartRevolturaProcessWave02Response>> StartRevolturaProcessWave02Async(int companyId, int formulaId, string? performedBy = null, CancellationToken ct = default);
}
