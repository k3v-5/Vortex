using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Application.Features.FleetTires.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FleetTireService : IFleetTireService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateOrUpdateTirePayload> _tireValidator;
    private readonly IValidator<AssignTirePayload> _assignValidator;
    private readonly IValidator<DismountTirePayload> _dismountValidator;
    private readonly IValidator<RegisterInspectionPayload> _inspectionValidator;
    private readonly IValidator<CreateRetreadOrderPayload> _retreadValidator;
    private readonly IValidator<RegisterScrapPayload> _scrapValidator;
    private readonly ILogger<FleetTireService> _logger;

    public FleetTireService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateOrUpdateTirePayload> tireValidator,
        IValidator<AssignTirePayload> assignValidator,
        IValidator<DismountTirePayload> dismountValidator,
        IValidator<RegisterInspectionPayload> inspectionValidator,
        IValidator<CreateRetreadOrderPayload> retreadValidator,
        IValidator<RegisterScrapPayload> scrapValidator,
        ILogger<FleetTireService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _tireValidator = tireValidator;
        _assignValidator = assignValidator;
        _dismountValidator = dismountValidator;
        _inspectionValidator = inspectionValidator;
        _retreadValidator = retreadValidator;
        _scrapValidator = scrapValidator;
        _logger = logger;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
    private ITireLifecycleAndRetreadPolicy Policy => _policyProvider.GetPolicy<ITireLifecycleAndRetreadPolicy>(CurrentCompanyId);

    public async Task<IReadOnlyList<FleetTireMasterDto>> GetTiresAsync(string? status, string? search, CancellationToken ct = default)
    {
        var query = _dbContext.FleetTireMasters.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
        {
            if (Enum.TryParse<FleetTireStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(t => t.Status == parsedStatus);
            }
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t =>
                t.TireCode.ToLower().Contains(term) ||
                t.SerialNumber.ToLower().Contains(term) ||
                t.DotCode.ToLower().Contains(term) ||
                t.Brand.ToLower().Contains(term) ||
                t.Model.ToLower().Contains(term) ||
                t.CurrentUnitEconomicNumber.ToLower().Contains(term));
        }

        var list = await query
            .OrderByDescending(t => t.Id)
            .ToListAsync(ct);

        return list.Select(MapToTireMasterDto).ToList();
    }

    public async Task<Result<FleetTireMasterDto>> GetTireByIdAsync(int id, CancellationToken ct = default)
    {
        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { id }, ct);
        if (tire == null)
            return Result<FleetTireMasterDto>.Failure($"No se encontró el neumático con identificador {id}.");

        return Result<FleetTireMasterDto>.Success(MapToTireMasterDto(tire));
    }

    public async Task<Result<FleetTireMasterDto>> CreateOrUpdateTireAsync(int? id, CreateOrUpdateTirePayload payload, CancellationToken ct = default)
    {
        var val = await _tireValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<FleetTireMasterDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        FleetTireMaster? entity;
        if (id.HasValue && id.Value > 0)
        {
            entity = await _dbContext.FleetTireMasters.FindAsync(new object[] { id.Value }, ct);
            if (entity == null)
                return Result<FleetTireMasterDto>.Failure($"No se encontró el neumático con identificador {id.Value}.");

            entity.TireCode = payload.TireCode.Trim().ToUpperInvariant();
            entity.SerialNumber = payload.SerialNumber.Trim().ToUpperInvariant();
            entity.DotCode = payload.DotCode.Trim().ToUpperInvariant();
            entity.Brand = payload.Brand.Trim();
            entity.Model = payload.Model.Trim();
            entity.Size = payload.Size.Trim();
            entity.TireType = payload.TireType.Trim();
            entity.RecommendedAxleType = payload.RecommendedAxleType.Trim();
            entity.InitialTreadDepthMm = payload.InitialTreadDepthMm;
            entity.TargetPressurePsi = payload.TargetPressurePsi;
            entity.PurchaseCost = payload.PurchaseCost;
            entity.WarehouseLocation = payload.WarehouseLocation.Trim();
            entity.Notes = payload.Notes;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "SYSTEM";
        }
        else
        {
            entity = new FleetTireMaster
            {
                CompanyId = CurrentCompanyId,
                TireCode = payload.TireCode.Trim().ToUpperInvariant(),
                SerialNumber = payload.SerialNumber.Trim().ToUpperInvariant(),
                DotCode = payload.DotCode.Trim().ToUpperInvariant(),
                Brand = payload.Brand.Trim(),
                Model = payload.Model.Trim(),
                Size = payload.Size.Trim(),
                TireType = payload.TireType.Trim(),
                RecommendedAxleType = payload.RecommendedAxleType.Trim(),
                InitialTreadDepthMm = payload.InitialTreadDepthMm,
                CurrentTreadDepthMm = payload.InitialTreadDepthMm,
                TargetPressurePsi = payload.TargetPressurePsi,
                CurrentPressurePsi = payload.TargetPressurePsi,
                PurchaseCost = payload.PurchaseCost,
                WarehouseLocation = payload.WarehouseLocation.Trim(),
                Notes = payload.Notes,
                Status = FleetTireStatus.NUEVA,
                RetreadLifeCount = 0,
                AccumulatedKm = 0,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            await _dbContext.FleetTireMasters.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Neumático guardado con éxito. ID={Id}, Código={Code}", entity.Id, entity.TireCode);
        return Result<FleetTireMasterDto>.Success(MapToTireMasterDto(entity));
    }

    public async Task<FleetTireSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var tires = await _dbContext.FleetTireMasters.AsNoTracking().ToListAsync(ct);

        var totalInInventory = tires.Count(t => t.Status == FleetTireStatus.EN_ALMACEN || t.Status == FleetTireStatus.NUEVA || t.Status == FleetTireStatus.RENOVADA);
        var totalMounted = tires.Count(t => t.Status == FleetTireStatus.EN_UNIDAD);
        var totalInRetread = tires.Count(t => t.Status == FleetTireStatus.EN_RENOVADO);
        var totalScrapped = tires.Count(t => t.Status == FleetTireStatus.DESECHO);

        var activeTires = tires.Where(t => t.Status != FleetTireStatus.DESECHO).ToList();
        var avgDepth = activeTires.Any() ? Math.Round(activeTires.Average(t => t.CurrentTreadDepthMm), 2) : 0m;

        var greenCount = activeTires.Count(t => t.CurrentTreadDepthMm >= 8.0m);
        var yellowCount = activeTires.Count(t => t.CurrentTreadDepthMm >= 4.0m && t.CurrentTreadDepthMm < 8.0m);
        var redCount = activeTires.Count(t => t.CurrentTreadDepthMm < 4.0m);

        return new FleetTireSummaryDto(
            totalInInventory,
            totalMounted,
            totalInRetread,
            totalScrapped,
            greenCount,
            yellowCount,
            redCount,
            avgDepth
        );
    }

    private static FleetTireMasterDto MapToTireMasterDto(FleetTireMaster t) => new(
        t.Id,
        t.CompanyId,
        t.TireCode,
        t.SerialNumber,
        t.DotCode,
        t.Brand,
        t.Model,
        t.Size,
        t.TireType,
        t.RecommendedAxleType,
        t.InitialTreadDepthMm,
        t.CurrentTreadDepthMm,
        t.TargetPressurePsi,
        t.CurrentPressurePsi,
        t.PurchaseCost,
        t.AccumulatedKm,
        t.RetreadLifeCount,
        t.Status.ToString(),
        t.CurrentUnitId,
        t.CurrentUnitEconomicNumber,
        t.CurrentWheelPosition,
        t.WarehouseLocation,
        t.Notes,
        t.CreatedAtUtc
    );

    private static FleetTireAssignmentDto MapToAssignmentDto(FleetTireAssignment a) => new(
        a.Id,
        a.CompanyId,
        a.TireId,
        a.TireCode,
        a.UnitId,
        a.UnitEconomicNumber,
        a.UnitType,
        a.WheelPosition,
        a.MountDateUtc,
        a.MountOdometerKm,
        a.MountTreadDepthMm,
        a.DismountDateUtc,
        a.DismountOdometerKm,
        a.DismountTreadDepthMm,
        a.DismountReason,
        a.IsActive,
        a.MountedByWorkerName,
        a.CreatedAtUtc
    );

    private static FleetTireInspectionLogDto MapToInspectionLogDto(FleetTireInspectionLog i) => new(
        i.Id,
        i.CompanyId,
        i.InspectionFolio,
        i.InspectionDateUtc,
        i.TireId,
        i.TireCode,
        i.UnitId,
        i.UnitEconomicNumber,
        i.WheelPosition,
        i.UnitOdometerKm,
        i.OuterTreadDepthMm,
        i.CenterTreadDepthMm,
        i.InnerTreadDepthMm,
        i.AverageTreadDepthMm,
        i.SemaphoreStatus.ToString(),
        i.MeasuredPressurePsi,
        i.HasIrregularWear,
        i.HasSidewallCutOrBulge,
        i.DamageDescription,
        i.InspectorWorkerName,
        i.ActionTaken,
        i.CreatedAtUtc
    );

    private static FleetTireRetreadOrderDto MapToRetreadOrderDto(FleetTireRetreadOrder r) => new(
        r.Id,
        r.CompanyId,
        r.RetreadFolio,
        r.TireId,
        r.TireCode,
        r.SerialNumber,
        r.DotCode,
        r.VendorProviderId,
        r.VendorProviderName,
        r.CasingTrackingToken,
        r.RepairType.ToString(),
        r.TreadPatternModel,
        r.NewTreadDepthMm,
        r.SentDateUtc,
        r.ReceivedDateUtc,
        r.RetreadCostMxn,
        r.WarrantyMonths,
        r.PassedCasingInspection,
        r.Status,
        r.Remarks,
        r.CreatedAtUtc
    );

    private static FleetTireScrapRecordDto MapToScrapRecordDto(FleetTireScrapRecord s) => new(
        s.Id,
        s.CompanyId,
        s.ScrapFolio,
        s.TireId,
        s.TireCode,
        s.SerialNumber,
        s.ScrapDateUtc,
        s.TechnicalScrapReason,
        s.FinalTreadDepthMm,
        s.LifetimeAccumulatedKm,
        s.TotalLifecyclesCompleted,
        s.CertifiedInspectorName,
        s.DisposalMethod,
        s.ScrapSalvageValueMxn,
        s.Notes,
        s.CreatedAtUtc
    );
}
