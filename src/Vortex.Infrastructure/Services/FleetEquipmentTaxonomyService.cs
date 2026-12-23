using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Application.Features.FleetEquipmentTaxonomy.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FleetEquipmentTaxonomyService : IFleetEquipmentTaxonomyService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<FleetEquipmentTaxonomyService> _logger;

    public FleetEquipmentTaxonomyService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<FleetEquipmentTaxonomyService> logger)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
    }

    public async Task<FleetEquipmentTaxonomyKpiDto> GetKpisAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var totalManufacturers = await _dbContext.EquipmentManufacturers
            .CountAsync(m => m.CompanyId == companyId && m.IsActive, ct);

        var totalBrands = await _dbContext.EquipmentBrands
            .CountAsync(b => b.CompanyId == companyId && b.IsActive, ct);

        var totalModels = await _dbContext.VehicleModels
            .CountAsync(m => m.CompanyId == companyId && m.IsActive, ct);

        var totalFamilies = await _dbContext.ProductFamilies
            .CountAsync(f => f.CompanyId == companyId && f.IsActive, ct);

        var totalSeries = await _dbContext.EquipmentSeries
            .CountAsync(s => s.CompanyId == companyId && s.IsActive, ct);

        var totalSerialNumbers = await _dbContext.EquipmentSerialNumbers
            .CountAsync(sn => sn.CompanyId == companyId && sn.IsActive, ct);

        var totalCargoTypes = await _dbContext.CargoTypeCategories
            .CountAsync(c => c.CompanyId == companyId && c.IsActive, ct);

        var totalConfigs = await _dbContext.VehicleConfigurationTypes
            .CountAsync(vc => vc.CompanyId == companyId && vc.IsActive, ct);

        return new FleetEquipmentTaxonomyKpiDto(
            totalManufacturers,
            totalBrands,
            totalModels,
            totalFamilies,
            totalSeries,
            totalSerialNumbers,
            totalCargoTypes,
            totalConfigs
        );
    }

    public async Task<IReadOnlyList<EquipmentManufacturerDto>> GetManufacturersAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);
        var list = await _dbContext.EquipmentManufacturers
            .Where(m => m.CompanyId == companyId)
            .OrderBy(m => m.Name)
            .ToListAsync(ct);

        return list.Select(m => new EquipmentManufacturerDto(
            m.Id,
            m.CompanyId,
            m.Code,
            m.Name,
            m.CountryOfOrigin,
            m.Category,
            m.TaxId,
            m.ContactEmail,
            m.SupportPhone,
            m.WebsiteUrl,
            m.IsActive,
            m.RequiresCertifiedTechnicians,
            m.HasDirectWarrantyChannel,
            m.Notes
        )).ToList();
    }

    public async Task<EquipmentManufacturerDto?> GetManufacturerByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var m = await _dbContext.EquipmentManufacturers
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (m == null) return null;

        return new EquipmentManufacturerDto(
            m.Id,
            m.CompanyId,
            m.Code,
            m.Name,
            m.CountryOfOrigin,
            m.Category,
            m.TaxId,
            m.ContactEmail,
            m.SupportPhone,
            m.WebsiteUrl,
            m.IsActive,
            m.RequiresCertifiedTechnicians,
            m.HasDirectWarrantyChannel,
            m.Notes
        );
    }

    public async Task<EquipmentManufacturerDto> CreateManufacturerAsync(CreateManufacturerRequest request, CancellationToken ct = default)
    {
        var entity = new EquipmentManufacturer
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            CountryOfOrigin = request.CountryOfOrigin.Trim().ToUpperInvariant(),
            Category = request.Category.Trim().ToUpperInvariant(),
            TaxId = request.TaxId.Trim().ToUpperInvariant(),
            ContactEmail = request.ContactEmail?.Trim(),
            SupportPhone = request.SupportPhone?.Trim(),
            WebsiteUrl = request.WebsiteUrl?.Trim(),
            IsActive = true,
            RequiresCertifiedTechnicians = request.RequiresCertifiedTechnicians,
            HasDirectWarrantyChannel = request.HasDirectWarrantyChannel,
            Notes = request.Notes?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentManufacturers.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return (await GetManufacturerByIdAsync(entity.Id, entity.CompanyId, ct))!;
    }

    public async Task<IReadOnlyList<EquipmentBrandDto>> GetBrandsAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = from b in _dbContext.EquipmentBrands
                    join m in _dbContext.EquipmentManufacturers on b.ManufacturerId equals m.Id into gj
                    from m in gj.DefaultIfEmpty()
                    where b.CompanyId == companyId
                    orderby b.Name
                    select new EquipmentBrandDto(
                        b.Id,
                        b.CompanyId,
                        b.ManufacturerId,
                        m != null ? m.Name : "N/D",
                        b.Code,
                        b.Name,
                        b.Segment,
                        b.Description,
                        b.IsOemApproved,
                        b.IsActive
                    );

        return await query.ToListAsync(ct);
    }

    public async Task<EquipmentBrandDto?> GetBrandByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var query = from b in _dbContext.EquipmentBrands
                    join m in _dbContext.EquipmentManufacturers on b.ManufacturerId equals m.Id into gj
                    from m in gj.DefaultIfEmpty()
                    where b.Id == id && b.CompanyId == companyId
                    select new EquipmentBrandDto(
                        b.Id,
                        b.CompanyId,
                        b.ManufacturerId,
                        m != null ? m.Name : "N/D",
                        b.Code,
                        b.Name,
                        b.Segment,
                        b.Description,
                        b.IsOemApproved,
                        b.IsActive
                    );

        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task<EquipmentBrandDto> CreateBrandAsync(CreateBrandRequest request, CancellationToken ct = default)
    {
        var entity = new EquipmentBrand
        {
            CompanyId = request.CompanyId,
            ManufacturerId = request.ManufacturerId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Segment = request.Segment.Trim().ToUpperInvariant(),
            Description = request.Description?.Trim(),
            IsOemApproved = request.IsOemApproved,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentBrands.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return (await GetBrandByIdAsync(entity.Id, entity.CompanyId, ct))!;
    }
}
