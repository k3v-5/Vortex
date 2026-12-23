using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetEquipmentTaxonomy.Services;

public interface IFleetEquipmentTaxonomyService
{
    Task<FleetEquipmentTaxonomyKpiDto> GetKpisAsync(int companyId, CancellationToken ct = default);

    Task<IReadOnlyList<EquipmentManufacturerDto>> GetManufacturersAsync(int companyId, CancellationToken ct = default);
    Task<EquipmentManufacturerDto?> GetManufacturerByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<EquipmentManufacturerDto> CreateManufacturerAsync(CreateManufacturerRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<EquipmentBrandDto>> GetBrandsAsync(int companyId, CancellationToken ct = default);
    Task<EquipmentBrandDto?> GetBrandByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<EquipmentBrandDto> CreateBrandAsync(CreateBrandRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<VehicleModelDto>> GetVehicleModelsAsync(int companyId, CancellationToken ct = default);
    Task<VehicleModelDto?> GetVehicleModelByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<VehicleModelDto> CreateVehicleModelAsync(CreateVehicleModelRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<ProductFamilyDto>> GetProductFamiliesAsync(int companyId, CancellationToken ct = default);
    Task<ProductFamilyDto?> GetProductFamilyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<ProductFamilyDto> CreateProductFamilyAsync(CreateProductFamilyRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<EquipmentSeriesDto>> GetEquipmentSeriesAsync(int companyId, CancellationToken ct = default);
    Task<EquipmentSeriesDto?> GetEquipmentSeriesByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<EquipmentSeriesDto> CreateEquipmentSeriesAsync(CreateEquipmentSeriesRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<EquipmentSerialNumberDto>> GetSerialNumbersAsync(int companyId, int? seriesId = null, CancellationToken ct = default);
    Task<EquipmentSerialNumberDto> RegisterSerialNumberAsync(RegisterSerialNumberRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<CargoTypeCategoryDto>> GetCargoTypesAsync(int companyId, CancellationToken ct = default);
    Task<CargoTypeCategoryDto> CreateCargoTypeAsync(CreateCargoTypeRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<VehicleConfigurationTypeDto>> GetVehicleConfigurationsAsync(int companyId, CancellationToken ct = default);
    Task<VehicleConfigurationTypeDto> CreateVehicleConfigurationAsync(CreateVehicleConfigRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<ModelYearFuelTargetDto>> GetModelYearFuelTargetsAsync(int companyId, int? vehicleModelId = null, CancellationToken ct = default);
    Task<ModelYearFuelTargetDto> CreateModelYearFuelTargetAsync(CreateModelYearFuelTargetRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<FuelPerformanceCategoryDto>> GetFuelPerformanceCategoriesAsync(int companyId, CancellationToken ct = default);
    Task<FuelPerformanceCategoryDto?> GetFuelPerformanceCategoryByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<FuelPerformanceCategoryDto>> SaveFuelPerformanceCategoryAsync(SaveFuelPerformanceCategoryRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteFuelPerformanceCategoryAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ManufacturerLegacyOperationDto>>> GetManufacturersLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<ManufacturerLegacyOperationDto>> SaveManufacturerLegacyAsync(SaveManufacturerLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteManufacturerLegacyAsync(int companyId, int id, string? user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ProductFamilyLegacyDto>>> GetProductFamiliesLegacyAsync(int companyId, int? id = null, CancellationToken ct = default);
    Task<Result<ProductFamilyLegacyDto>> SaveProductFamilyLegacyAsync(SaveProductFamilyLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteProductFamilyLegacyAsync(int companyId, int id, string? user, CancellationToken ct = default);

    Task<Result<VehicleBrandLegacyDto>> GetVehicleBrandLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<VehicleBrandLegacyDto>>> ListVehicleBrandsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<VehicleBrandLegacyDto>> SaveVehicleBrandLegacyAsync(int companyId, SaveVehicleBrandLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteVehicleBrandLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<ProductBrandLegacyDto>> GetProductBrandLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductBrandLegacyDto>>> ListProductBrandsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<ProductBrandLegacyDto>> SaveProductBrandLegacyAsync(int companyId, SaveProductBrandLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteProductBrandLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.VehicleModelLegacyResponse>> GetVehicleModelLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.VehicleModelLegacyResponse>>> ListVehicleModelsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleModelLegacyOperationResult>> SaveVehicleModelLegacyAsync(int companyId, Vortex.Application.Dtos.SaveVehicleModelLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteVehicleModelLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.HeavyVehicleModelLegacyResponse>> GetHeavyVehicleModelLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.HeavyVehicleModelLegacyResponse>>> ListHeavyVehicleModelsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleModelLegacyOperationResult>> SaveHeavyVehicleModelLegacyAsync(int companyId, Vortex.Application.Dtos.SaveHeavyVehicleModelLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteHeavyVehicleModelLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.VehicleModelOccupationTariffResponse>>> ListOccupationTariffsLegacyAsync(int companyId, int modelId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleModelLegacyOperationResult>> SaveOccupationTariffLegacyAsync(int companyId, Vortex.Application.Dtos.SaveOccupationTariffLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteOccupationTariffLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ModelYearFuelYieldTariffDto>>> ListModelYearFuelYieldTariffsLegacyAsync(int companyId, int? modelYear = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModelYearFuelYieldTariffDto>> GetModelYearFuelYieldTariffByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModelYearFuelYieldTariffDto>> SaveModelYearFuelYieldTariffLegacyAsync(int companyId, Vortex.Application.Dtos.SaveModelYearFuelYieldTariffLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteModelYearFuelYieldTariffLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitAssetTypeCatalogDto>>> ListUnitAssetTypesLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<UnitAssetTypeCatalogDto>> GetUnitAssetTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<UnitAssetTypeCatalogDto>> SaveUnitAssetTypeLegacyAsync(int companyId, SaveUnitAssetTypeCatalogRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteUnitAssetTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CargoTypeLegacyDto>>> ListCargoTypesLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<CargoTypeLegacyDto>> GetCargoTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CargoTypeLegacyDto>> SaveCargoTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveCargoTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteCargoTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.VehicleTypeCatalogLegacyDto>>> ListVehicleTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleTypeCatalogLegacyDto>> GetVehicleTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleTypeCatalogLegacyDto>> SaveVehicleTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveVehicleTypeCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteVehicleTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task EnsureSeedDataAsync(int companyId, CancellationToken ct = default);
}
