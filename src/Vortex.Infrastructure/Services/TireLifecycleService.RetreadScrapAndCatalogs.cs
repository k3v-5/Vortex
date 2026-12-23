using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService
{
    public async Task<Result<TireProcessRetreadOrder>> CreateRetreadOrderAsync(CreateRetreadOrderRequest request, CancellationToken ct = default)
    {
        var validation = await _retreadOrderValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TireProcessRetreadOrder>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var tire = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.TireId && t.CompanyId == companyId, ct);
        if (tire == null)
            return Result<TireProcessRetreadOrder>.Failure("Neumático no encontrado.");

        var policy = _policyProvider.GetPolicy<ITireLifecyclePolicy>(companyId);
        if (tire.RetreadCount >= policy.GetMaxRetreadCyclesAllowed(companyId))
        {
            return Result<TireProcessRetreadOrder>.Failure($"El neumático ha alcanzado el límite máximo de {policy.GetMaxRetreadCyclesAllowed(companyId)} ciclo(s) de renovado permitidos.");
        }

        if (string.Equals(request.CascoQualityRating, "RECHAZADO", StringComparison.OrdinalIgnoreCase))
        {
            return Result<TireProcessRetreadOrder>.Failure("El casco ha sido calificado como rechazado por fatiga estructural; debe enviarse a desecho.");
        }

        var folio = $"RET-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        var order = new TireProcessRetreadOrder
        {
            Folio = folio,
            TireId = tire.Id,
            TireEconomicNumber = tire.EconomicNumber,
            CascoQualityRating = request.CascoQualityRating?.Trim().ToUpper() ?? "EXCELENTE",
            RetreadProviderId = request.RetreadProviderId,
            RetreadProviderName = request.RetreadProviderName?.Trim() ?? string.Empty,
            RetreadTreadPattern = request.RetreadTreadPattern?.Trim() ?? "BANDA MULTISERVICIO",
            SentDateUtc = DateTime.UtcNow,
            EstimatedCost = request.EstimatedCost,
            ActualCost = 0.0m,
            Status = "ENVIADA",
            AppliedDepthMm = 16.0m,
            WarrantyMonths = request.WarrantyMonths > 0 ? request.WarrantyMonths : 12,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };

        tire.Status = "EN_RENOVADO";
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "TIRE_MANAGER";

        _dbContext.TireProcessRetreadOrders.Add(order);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireProcessRetreadOrder>.Success(order);
    }

    public async Task<Result<TireProcessRetreadOrder>> ReceiveRetreadOrderAsync(ReceiveRetreadOrderRequest request, CancellationToken ct = default)
    {
        var validation = await _receiveRetreadValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TireProcessRetreadOrder>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var order = await _dbContext.TireProcessRetreadOrders.FirstOrDefaultAsync(o => o.Id == request.OrderId && o.CompanyId == companyId, ct);
        if (order == null)
            return Result<TireProcessRetreadOrder>.Failure("Orden de renovado no encontrada.");

        if (order.Status == "RECIBIDA")
            return Result<TireProcessRetreadOrder>.Failure("La orden de renovado ya fue recibida previamente.");

        var tire = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == order.TireId && t.CompanyId == companyId, ct);
        if (tire == null)
            return Result<TireProcessRetreadOrder>.Failure("Neumático no encontrado.");

        order.ActualCost = request.ActualCost;
        order.AppliedDepthMm = request.AppliedDepthMm;
        order.ReturnDateUtc = DateTime.UtcNow;
        order.Status = "RECIBIDA";
        if (!string.IsNullOrWhiteSpace(request.Notes))
            order.Notes = $"{order.Notes} | Recepción: {request.Notes.Trim()}";
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = "TIRE_MANAGER";

        tire.RetreadCount += 1;
        tire.TireType = $"RENOVADO_R{tire.RetreadCount}";
        tire.CurrentTreadDepthMm = request.AppliedDepthMm;
        tire.Status = "ALMACEN";
        tire.TotalCost += request.ActualCost;
        if (tire.AccumulatedKilometers > 0)
            tire.CostPerKilometer = Math.Round(tire.TotalCost / tire.AccumulatedKilometers, 4);
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "TIRE_MANAGER";

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireProcessRetreadOrder>.Success(order);
    }

    public async Task<Result<IReadOnlyList<TireProcessRetreadOrder>>> GetRetreadOrdersAsync(string? status = null, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.TireProcessRetreadOrders.Where(o => o.CompanyId == companyId);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status.Trim().ToUpper());

        var list = await query.OrderByDescending(o => o.Id).ToListAsync(ct);
        return Result<IReadOnlyList<TireProcessRetreadOrder>>.Success(list);
    }

    public async Task<Result<TireScrapDisposal>> ScrapTireAsync(ScrapTireRequest request, CancellationToken ct = default)
    {
        var validation = await _scrapTireValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TireScrapDisposal>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var tire = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.TireId && t.CompanyId == companyId, ct);
        if (tire == null)
            return Result<TireScrapDisposal>.Failure("Neumático no encontrado.");

        if (tire.Status == "DESECHO")
            return Result<TireScrapDisposal>.Failure("El neumático ya se encuentra registrado como desecho.");

        var folio = $"SCRAP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        var disposal = new TireScrapDisposal
        {
            Folio = folio,
            TireId = tire.Id,
            TireEconomicNumber = tire.EconomicNumber,
            FinalKilometers = request.FinalKilometers > 0 ? request.FinalKilometers : tire.AccumulatedKilometers,
            FinalDepthMm = request.FinalDepthMm > 0 ? request.FinalDepthMm : tire.CurrentTreadDepthMm,
            DisposalReason = request.DisposalReason.Trim().ToUpper(),
            DamageTypeId = request.DamageTypeId,
            DamageDescription = request.DamageDescription?.Trim() ?? string.Empty,
            AuthorizedBy = request.AuthorizedBy.Trim(),
            DisposalDateUtc = DateTime.UtcNow,
            ScrapValueRecovered = request.ScrapValueRecovered,
            EnvironmentalCertificateFolio = request.EnvironmentalCertificateFolio?.Trim() ?? string.Empty,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };

        tire.Status = "DESECHO";
        tire.CurrentUnitId = null;
        tire.CurrentUnitEconomicNumber = string.Empty;
        tire.CurrentPosition = string.Empty;
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "TIRE_MANAGER";

        _dbContext.TireScrapDisposals.Add(disposal);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireScrapDisposal>.Success(disposal);
    }

    public async Task<Result<IReadOnlyList<TireScrapDisposal>>> GetScrappedTiresAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireScrapDisposals
            .Where(s => s.CompanyId == companyId)
            .OrderByDescending(s => s.DisposalDateUtc)
            .ToListAsync(ct);
        return Result<IReadOnlyList<TireScrapDisposal>>.Success(list);
    }

    public async Task<Result<TireBrand>> CreateBrandAsync(CreateTireBrandRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var exists = await _dbContext.TireBrands.AnyAsync(b => b.CompanyId == companyId && b.BrandCode == request.BrandCode, ct);
        if (exists)
            return Result<TireBrand>.Failure($"La marca con código '{request.BrandCode}' ya existe.");

        var brand = new TireBrand
        {
            BrandCode = request.BrandCode.Trim().ToUpper(),
            Name = request.Name.Trim().ToUpper(),
            CountryOfOrigin = request.CountryOfOrigin?.Trim() ?? string.Empty,
            IsActive = true,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };
        _dbContext.TireBrands.Add(brand);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireBrand>.Success(brand);
    }

    public async Task<Result<IReadOnlyList<TireBrand>>> GetBrandsAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireBrands.Where(b => b.CompanyId == companyId && b.IsActive).OrderBy(b => b.Name).ToListAsync(ct);
        return Result<IReadOnlyList<TireBrand>>.Success(list);
    }

    public async Task<Result<TireSize>> CreateSizeAsync(CreateTireSizeRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var exists = await _dbContext.TireSizes.AnyAsync(s => s.CompanyId == companyId && s.SizeCode == request.SizeCode, ct);
        if (exists)
            return Result<TireSize>.Failure($"La medida con código '{request.SizeCode}' ya existe.");

        var size = new TireSize
        {
            SizeCode = request.SizeCode.Trim(),
            RimDiameterInches = request.RimDiameterInches,
            WidthMm = request.WidthMm,
            IsActive = true,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };
        _dbContext.TireSizes.Add(size);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireSize>.Success(size);
    }

    public async Task<Result<IReadOnlyList<TireSize>>> GetSizesAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireSizes.Where(s => s.CompanyId == companyId && s.IsActive).OrderBy(s => s.SizeCode).ToListAsync(ct);
        return Result<IReadOnlyList<TireSize>>.Success(list);
    }

    public async Task<Result<TireModel>> CreateModelAsync(CreateTireModelRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var exists = await _dbContext.TireModels.AnyAsync(m => m.CompanyId == companyId && m.ModelCode == request.ModelCode, ct);
        if (exists)
            return Result<TireModel>.Failure($"El modelo con código '{request.ModelCode}' ya existe.");

        var model = new TireModel
        {
            ModelCode = request.ModelCode.Trim().ToUpper(),
            Name = request.Name.Trim().ToUpper(),
            BrandId = request.BrandId,
            RecommendedApplication = request.RecommendedApplication?.Trim().ToUpper() ?? "TRACCION",
            StandardTreadDepthMm = request.StandardTreadDepthMm > 0 ? request.StandardTreadDepthMm : 18.0m,
            StandardLifeKilometers = request.StandardLifeKilometers > 0 ? request.StandardLifeKilometers : 150000.0m,
            IsActive = true,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };
        _dbContext.TireModels.Add(model);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireModel>.Success(model);
    }

    public async Task<Result<IReadOnlyList<TireModel>>> GetModelsAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireModels.Where(m => m.CompanyId == companyId && m.IsActive).OrderBy(m => m.Name).ToListAsync(ct);
        return Result<IReadOnlyList<TireModel>>.Success(list);
    }

    public async Task<Result<TirePositionScheme>> CreatePositionSchemeAsync(CreateTirePositionSchemeRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var exists = await _dbContext.TirePositionSchemes.AnyAsync(p => p.CompanyId == companyId && p.PositionCode == request.PositionCode, ct);
        if (exists)
            return Result<TirePositionScheme>.Failure($"La posición '{request.PositionCode}' ya existe.");

        var scheme = new TirePositionScheme
        {
            PositionCode = request.PositionCode.Trim().ToUpper(),
            AxleNumber = request.AxleNumber,
            Side = request.Side?.Trim().ToUpper() ?? "IZQUIERDO",
            Location = request.Location?.Trim().ToUpper() ?? "EXTERIOR",
            Description = request.Description?.Trim() ?? string.Empty,
            IsActive = true,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };
        _dbContext.TirePositionSchemes.Add(scheme);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TirePositionScheme>.Success(scheme);
    }

    public async Task<Result<IReadOnlyList<TirePositionScheme>>> GetPositionSchemesAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TirePositionSchemes.Where(p => p.CompanyId == companyId && p.IsActive).OrderBy(p => p.AxleNumber).ThenBy(p => p.PositionCode).ToListAsync(ct);
        return Result<IReadOnlyList<TirePositionScheme>>.Success(list);
    }

    public async Task<Result<TireDamageType>> CreateDamageTypeAsync(CreateTireDamageTypeRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var exists = await _dbContext.TireDamageTypes.AnyAsync(d => d.CompanyId == companyId && d.DamageCode == request.DamageCode, ct);
        if (exists)
            return Result<TireDamageType>.Failure($"El tipo de daño con código '{request.DamageCode}' ya existe.");

        var damage = new TireDamageType
        {
            DamageCode = request.DamageCode.Trim().ToUpper(),
            Name = request.Name.Trim().ToUpper(),
            Severity = request.Severity?.Trim().ToUpper() ?? "MODERADO",
            RequiresImmediateUnmount = request.RequiresImmediateUnmount,
            IsActive = true,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };
        _dbContext.TireDamageTypes.Add(damage);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireDamageType>.Success(damage);
    }

    public async Task<Result<IReadOnlyList<TireDamageType>>> GetDamageTypesAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireDamageTypes.Where(d => d.CompanyId == companyId && d.IsActive).OrderBy(d => d.Name).ToListAsync(ct);
        return Result<IReadOnlyList<TireDamageType>>.Success(list);
    }
}
