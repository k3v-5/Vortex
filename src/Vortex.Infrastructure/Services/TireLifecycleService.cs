using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Features.TireLifecycle.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService : ITireLifecycleService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<TireLifecycleService> _logger;
    private readonly IValidator<CreateTireMasterRequest> _createTireValidator;
    private readonly IValidator<MountTireRequest> _mountTireValidator;
    private readonly IValidator<UnmountTireRequest> _unmountTireValidator;
    private readonly IValidator<RecordTireLifecycleInspectionRequest> _inspectionValidator;
    private readonly IValidator<CreateRetreadOrderRequest> _retreadOrderValidator;
    private readonly IValidator<ReceiveRetreadOrderRequest> _receiveRetreadValidator;
    private readonly IValidator<ScrapTireRequest> _scrapTireValidator;

    public TireLifecycleService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<TireLifecycleService> logger,
        IValidator<CreateTireMasterRequest> createTireValidator,
        IValidator<MountTireRequest> mountTireValidator,
        IValidator<UnmountTireRequest> unmountTireValidator,
        IValidator<RecordTireLifecycleInspectionRequest> inspectionValidator,
        IValidator<CreateRetreadOrderRequest> retreadOrderValidator,
        IValidator<ReceiveRetreadOrderRequest> receiveRetreadValidator,
        IValidator<ScrapTireRequest> scrapTireValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _createTireValidator = createTireValidator;
        _mountTireValidator = mountTireValidator;
        _unmountTireValidator = unmountTireValidator;
        _inspectionValidator = inspectionValidator;
        _retreadOrderValidator = retreadOrderValidator;
        _receiveRetreadValidator = receiveRetreadValidator;
        _scrapTireValidator = scrapTireValidator;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<TireMaster>> CreateTireAsync(CreateTireMasterRequest request, CancellationToken ct = default)
    {
        var validation = await _createTireValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TireMaster>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var exists = await _dbContext.TireMasters
            .AnyAsync(t => t.CompanyId == companyId && t.EconomicNumber == request.EconomicNumber, ct);
        if (exists)
            return Result<TireMaster>.Failure($"Ya existe un neumático registrado con el económico '{request.EconomicNumber}'.");

        var folio = $"TIR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        var tire = new TireMaster
        {
            Folio = folio,
            EconomicNumber = request.EconomicNumber.Trim(),
            SerialNumber = request.SerialNumber.Trim(),
            DotCode = request.DotCode?.Trim() ?? string.Empty,
            BrandId = request.BrandId,
            BrandName = request.BrandName?.Trim() ?? string.Empty,
            ModelId = request.ModelId,
            ModelName = request.ModelName?.Trim() ?? string.Empty,
            SizeId = request.SizeId,
            SizeName = request.SizeName?.Trim() ?? string.Empty,
            TireType = string.IsNullOrWhiteSpace(request.TireType) ? "ORIGINAL" : request.TireType.Trim().ToUpper(),
            TreadPatternType = string.IsNullOrWhiteSpace(request.TreadPatternType) ? "TRACCION" : request.TreadPatternType.Trim().ToUpper(),
            Status = "ALMACEN",
            CurrentTreadDepthMm = request.OriginalTreadDepthMm,
            OriginalTreadDepthMm = request.OriginalTreadDepthMm,
            CurrentPressurePsi = request.CurrentPressurePsi,
            AccumulatedKilometers = 0.0m,
            TotalCost = request.TotalCost,
            CostPerKilometer = 0.0m,
            RetreadCount = 0,
            WarehouseId = request.WarehouseId > 0 ? request.WarehouseId : 1,
            WarehouseName = request.WarehouseName?.Trim() ?? "ALMACEN CENTRAL",
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };

        _dbContext.TireMasters.Add(tire);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireMaster>.Success(tire);
    }

    public async Task<Result<TireMaster>> UpdateTireAsync(UpdateTireMasterRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var tire = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.Id && t.CompanyId == companyId, ct);
        if (tire == null)
            return Result<TireMaster>.Failure("Neumático no encontrado.");

        tire.BrandId = request.BrandId;
        tire.BrandName = request.BrandName?.Trim() ?? tire.BrandName;
        tire.ModelId = request.ModelId;
        tire.ModelName = request.ModelName?.Trim() ?? tire.ModelName;
        tire.SizeId = request.SizeId;
        tire.SizeName = request.SizeName?.Trim() ?? tire.SizeName;
        tire.TireType = request.TireType?.Trim().ToUpper() ?? tire.TireType;
        tire.TreadPatternType = request.TreadPatternType?.Trim().ToUpper() ?? tire.TreadPatternType;
        if (request.WarehouseId > 0)
        {
            tire.WarehouseId = request.WarehouseId;
            tire.WarehouseName = request.WarehouseName?.Trim() ?? tire.WarehouseName;
        }

        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "TIRE_MANAGER";
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireMaster>.Success(tire);
    }

    public async Task<Result<TireMaster>> GetTireByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var tire = await _dbContext.TireMasters
            .Include(t => t.MountHistory)
            .Include(t => t.Inspections)
            .Include(t => t.RetreadOrders)
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId, ct);

        return tire != null ? Result<TireMaster>.Success(tire) : Result<TireMaster>.Failure("Neumático no encontrado.");
    }

    public async Task<Result<IReadOnlyList<TireMaster>>> GetAllTiresAsync(string? status = null, int? warehouseId = null, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.TireMasters.Where(t => t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status == status.Trim().ToUpper());
        if (warehouseId.HasValue && warehouseId.Value > 0)
            query = query.Where(t => t.WarehouseId == warehouseId.Value);

        var list = await query.OrderByDescending(t => t.Id).ToListAsync(ct);
        return Result<IReadOnlyList<TireMaster>>.Success(list);
    }

    public async Task<Result<DualPairingCheckResult>> CheckDualPairingAsync(DualPairingCheckRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var tire1 = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.Tire1Id && t.CompanyId == companyId, ct);
        var tire2 = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.Tire2Id && t.CompanyId == companyId, ct);

        if (tire1 == null || tire2 == null)
            return Result<DualPairingCheckResult>.Failure("Uno o ambos neumáticos no fueron encontrados.");

        var policy = _policyProvider.GetPolicy<ITireLifecyclePolicy>(companyId);
        var isValid = policy.ValidateDualPairing(tire1.CurrentTreadDepthMm, tire2.CurrentTreadDepthMm, companyId, out var variance);
        var maxVariance = policy.GetMaxDualMateDepthVarianceMm(companyId);

        var result = new DualPairingCheckResult(
            IsValid: isValid,
            Tire1DepthMm: tire1.CurrentTreadDepthMm,
            Tire2DepthMm: tire2.CurrentTreadDepthMm,
            VarianceMm: variance,
            MaxAllowedVarianceMm: maxVariance,
            Message: isValid
                ? $"Pareo dual válido. La diferencia de {variance:F1} mm cumple con el umbral reglamentario ({maxVariance:F1} mm)."
                : $"Pareo dual rechazado. La diferencia de {variance:F1} mm supera el límite permitido ({maxVariance:F1} mm), lo que causaría desgaste prematuro o falla de casco."
        );

        return Result<DualPairingCheckResult>.Success(result);
    }

    public async Task<Result<TireLifecycleMetricsDto>> GetMetricsAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var tires = await _dbContext.TireMasters.Where(t => t.CompanyId == companyId).ToListAsync(ct);
        var policy = _policyProvider.GetPolicy<ITireLifecyclePolicy>(companyId);

        var total = tires.Count;
        var mounted = tires.Count(t => t.Status == "MONTADA");
        var warehouse = tires.Count(t => t.Status == "ALMACEN");
        var retread = tires.Count(t => t.Status == "EN_RENOVADO");
        var scrapped = tires.Count(t => t.Status == "DESECHO");

        var critLimit = policy.GetCriticalMinimumTreadDepthMm(companyId);
        var warnLimit = policy.GetWarningTreadDepthMm(companyId);

        var critical = tires.Count(t => t.Status != "DESECHO" && t.CurrentTreadDepthMm <= critLimit);
        var warning = tires.Count(t => t.Status != "DESECHO" && t.CurrentTreadDepthMm > critLimit && t.CurrentTreadDepthMm <= warnLimit);
        var optimal = tires.Count(t => t.Status != "DESECHO" && t.CurrentTreadDepthMm > warnLimit);

        var avgDepth = tires.Any(t => t.Status != "DESECHO")
            ? Math.Round(tires.Where(t => t.Status != "DESECHO").Average(t => t.CurrentTreadDepthMm), 2)
            : 0.0m;

        var avgKm = tires.Any(t => t.AccumulatedKilometers > 0)
            ? Math.Round(tires.Where(t => t.AccumulatedKilometers > 0).Average(t => t.AccumulatedKilometers), 1)
            : 0.0m;

        var metrics = new TireLifecycleMetricsDto(
            TotalTires: total,
            MountedTires: mounted,
            InWarehouseTires: warehouse,
            InRetreadTires: retread,
            CriticalTires: critical,
            WarningTires: warning,
            OptimalTires: optimal,
            ScrappedTires: scrapped,
            AverageDepthMm: avgDepth,
            AverageLifeKilometers: avgKm
        );

        return Result<TireLifecycleMetricsDto>.Success(metrics);
    }
}
