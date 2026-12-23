using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetEquipmentTaxonomyService
{
    public async Task<IReadOnlyList<VehicleModelDto>> GetVehicleModelsAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = from vm in _dbContext.VehicleModels
                    join b in _dbContext.EquipmentBrands on vm.BrandId equals b.Id into gj
                    from b in gj.DefaultIfEmpty()
                    where vm.CompanyId == companyId
                    orderby vm.CommercialName
                    select new VehicleModelDto(
                        vm.Id,
                        vm.CompanyId,
                        vm.BrandId,
                        b != null ? b.Name : "N/D",
                        vm.ModelCode,
                        vm.CommercialName,
                        vm.VehicleCategory,
                        vm.DefaultEngine,
                        vm.AxleConfiguration,
                        vm.GrossVehicleWeightRatingKg,
                        vm.FuelType,
                        vm.ExpectedLifespanKm,
                        vm.DefaultPreventiveMaintenanceKm,
                        vm.IsActive
                    );

        return await query.ToListAsync(ct);
    }

    public async Task<VehicleModelDto?> GetVehicleModelByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var query = from vm in _dbContext.VehicleModels
                    join b in _dbContext.EquipmentBrands on vm.BrandId equals b.Id into gj
                    from b in gj.DefaultIfEmpty()
                    where vm.Id == id && vm.CompanyId == companyId
                    select new VehicleModelDto(
                        vm.Id,
                        vm.CompanyId,
                        vm.BrandId,
                        b != null ? b.Name : "N/D",
                        vm.ModelCode,
                        vm.CommercialName,
                        vm.VehicleCategory,
                        vm.DefaultEngine,
                        vm.AxleConfiguration,
                        vm.GrossVehicleWeightRatingKg,
                        vm.FuelType,
                        vm.ExpectedLifespanKm,
                        vm.DefaultPreventiveMaintenanceKm,
                        vm.IsActive
                    );

        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task<VehicleModelDto> CreateVehicleModelAsync(CreateVehicleModelRequest request, CancellationToken ct = default)
    {
        var entity = new VehicleModel
        {
            CompanyId = request.CompanyId,
            BrandId = request.BrandId,
            ModelCode = request.ModelCode.Trim().ToUpperInvariant(),
            CommercialName = request.CommercialName.Trim(),
            VehicleCategory = request.VehicleCategory.Trim().ToUpperInvariant(),
            DefaultEngine = request.DefaultEngine.Trim(),
            AxleConfiguration = request.AxleConfiguration.Trim().ToUpperInvariant(),
            GrossVehicleWeightRatingKg = request.GrossVehicleWeightRatingKg,
            FuelType = request.FuelType.Trim().ToUpperInvariant(),
            ExpectedLifespanKm = request.ExpectedLifespanKm,
            DefaultPreventiveMaintenanceKm = request.DefaultPreventiveMaintenanceKm,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.VehicleModels.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return (await GetVehicleModelByIdAsync(entity.Id, entity.CompanyId, ct))!;
    }

    public async Task<IReadOnlyList<ProductFamilyDto>> GetProductFamiliesAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var list = await _dbContext.ProductFamilies
            .Where(f => f.CompanyId == companyId)
            .OrderBy(f => f.Name)
            .ToListAsync(ct);

        return list.Select(f => new ProductFamilyDto(
            f.Id,
            f.CompanyId,
            f.Code,
            f.Name,
            f.ClassificationGroup,
            f.SatExpenseClassification,
            f.AccountingAccountCode,
            f.DefaultCostCenter,
            f.RequiresBatchOrSerialNumber,
            f.IsActive
        )).ToList();
    }

    public async Task<ProductFamilyDto?> GetProductFamilyByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var f = await _dbContext.ProductFamilies
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (f == null) return null;

        return new ProductFamilyDto(
            f.Id,
            f.CompanyId,
            f.Code,
            f.Name,
            f.ClassificationGroup,
            f.SatExpenseClassification,
            f.AccountingAccountCode,
            f.DefaultCostCenter,
            f.RequiresBatchOrSerialNumber,
            f.IsActive
        );
    }

    public async Task<ProductFamilyDto> CreateProductFamilyAsync(CreateProductFamilyRequest request, CancellationToken ct = default)
    {
        var entity = new ProductFamily
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            ClassificationGroup = request.ClassificationGroup.Trim().ToUpperInvariant(),
            SatExpenseClassification = request.SatExpenseClassification.Trim(),
            AccountingAccountCode = request.AccountingAccountCode.Trim(),
            DefaultCostCenter = request.DefaultCostCenter.Trim().ToUpperInvariant(),
            RequiresBatchOrSerialNumber = request.RequiresBatchOrSerialNumber,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.ProductFamilies.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return (await GetProductFamilyByIdAsync(entity.Id, entity.CompanyId, ct))!;
    }
}
