using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardTireManagementService : IYardTireManagementService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public YardTireManagementService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _policyProvider = policyProvider;
    }

    public async Task<Result<YardTireDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var tires = await _context.YardTireInventories
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .ToListAsync(cancellationToken);

        var totalInYard = tires.Count(t => t.Status == "EN_PATIO_STOCK");
        var totalMounted = tires.Count(t => t.Status == "MONTADA");
        var inRetread = tires.Count(t => t.Status == "EN_PROCESO_RENOVADO");

        var policy = _policyProvider.GetPolicy<IYardTireManagementPolicy>(companyId);

        var pendingDismount = await _context.YardTireMillimeterInspections
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && (i.RequiresImmediateDismount || i.WearStatusLamp == "ROJO_DESMONTAJE"))
            .Select(i => i.TireInventoryId)
            .Distinct()
            .CountAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthlyScrapped = await _context.YardTireScrapDisposals
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.DisposalDateUtc >= startOfMonth)
            .CountAsync(cancellationToken);

        var mountings = await _context.YardTireMountings
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .ToListAsync(cancellationToken);

        var torqueRange = policy.GetWheelNutTorqueRangeFootPounds();
        var compliantTorqueCount = mountings.Count(m => m.CalibratedTorqueFootPounds >= torqueRange.MinTorqueFootPounds && m.CalibratedTorqueFootPounds <= torqueRange.MaxTorqueFootPounds);
        var torqueCompliancePct = mountings.Count > 0 ? Math.Round((decimal)compliantTorqueCount / mountings.Count * 100m, 1) : 100m;

        var avgTread = tires.Count > 0 ? Math.Round(tires.Average(t => t.TreadDepthMm), 2) : 0m;

        return Result<YardTireDashboardSummaryDto>.Success(new YardTireDashboardSummaryDto(
            TotalTiresInYard: totalInYard,
            TotalActiveMountedTires: totalMounted,
            TiresPendingDismountWarningCount: pendingDismount,
            TiresInRetreadProcessCount: inRetread,
            MonthlyScrappedCount: monthlyScrapped,
            TorqueCompliancePercentage: torqueCompliancePct,
            AverageFleetTreadDepthMm: avgTread
        ));
    }

    public async Task<Result<List<YardTireResponseDto>>> GetTiresAsync(int companyId, string? status = null, string? yardLocation = null, CancellationToken cancellationToken = default)
    {
        var query = _context.YardTireInventories.Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(yardLocation))
            query = query.Where(t => t.YardLocationCode == yardLocation);

        var items = await query.OrderByDescending(t => t.CreatedAtUtc)
            .Select(t => new YardTireResponseDto(
                t.Id,
                t.CompanyId,
                t.TireCode,
                t.DotSerialNumber,
                t.Brand,
                t.Model,
                t.SizeSpecification,
                t.TireCondition,
                t.YardLocationCode,
                t.CurrentRackPosition,
                t.TreadDepthMm,
                t.PressurePsi,
                t.PurchaseCost,
                t.AccumulatedCost,
                t.Status,
                t.CurrentUnitEconomicNumber,
                t.CurrentAxlePositionCode,
                t.RetreadCycleCount,
                t.AccumulatedKm,
                t.AttachedTpmsSensorCode,
                t.Notes,
                t.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return Result<List<YardTireResponseDto>>.Success(items);
    }

    public async Task<Result<YardTireResponseDto>> GetTireByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var t = await _context.YardTireInventories.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (t == null)
            return Result<YardTireResponseDto>.Failure($"No se encontró el neumático con ID {id}.");

        return Result<YardTireResponseDto>.Success(new YardTireResponseDto(
            t.Id,
            t.CompanyId,
            t.TireCode,
            t.DotSerialNumber,
            t.Brand,
            t.Model,
            t.SizeSpecification,
            t.TireCondition,
            t.YardLocationCode,
            t.CurrentRackPosition,
            t.TreadDepthMm,
            t.PressurePsi,
            t.PurchaseCost,
            t.AccumulatedCost,
            t.Status,
            t.CurrentUnitEconomicNumber,
            t.CurrentAxlePositionCode,
            t.RetreadCycleCount,
            t.AccumulatedKm,
            t.AttachedTpmsSensorCode,
            t.Notes,
            t.CreatedAtUtc
        ));
    }

    public async Task<Result<YardTireResponseDto>> CreateTireAsync(CreateYardTireDto dto, CancellationToken cancellationToken = default)
    {
        var exists = await _context.YardTireInventories
            .AnyAsync(t => t.CompanyId == dto.CompanyId && t.TireCode == dto.TireCode && !t.IsDeleted, cancellationToken);
        if (exists)
            return Result<YardTireResponseDto>.Failure($"Ya existe un neumático con el código {dto.TireCode} en la empresa.");

        var entity = new YardTireInventory
        {
            CompanyId = dto.CompanyId,
            TireCode = dto.TireCode,
            DotSerialNumber = dto.DotSerialNumber,
            Brand = dto.Brand,
            Model = dto.Model,
            SizeSpecification = dto.SizeSpecification,
            TireCondition = dto.TireCondition,
            YardLocationCode = dto.YardLocationCode,
            CurrentRackPosition = dto.CurrentRackPosition,
            TreadDepthMm = dto.TreadDepthMm,
            PressurePsi = dto.PressurePsi,
            PurchaseCost = dto.PurchaseCost,
            AccumulatedCost = dto.PurchaseCost,
            Status = "EN_PATIO_STOCK",
            AttachedTpmsSensorCode = dto.AttachedTpmsSensorCode,
            Notes = dto.Notes
        };

        _context.YardTireInventories.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetTireByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<Result<YardTireResponseDto>> UpdateTireAsync(UpdateYardTireDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.Id == dto.Id && !t.IsDeleted, cancellationToken);
        if (entity == null)
            return Result<YardTireResponseDto>.Failure($"No se encontró el neumático con ID {dto.Id}.");

        entity.Brand = dto.Brand;
        entity.Model = dto.Model;
        entity.SizeSpecification = dto.SizeSpecification;
        entity.TireCondition = dto.TireCondition;
        entity.YardLocationCode = dto.YardLocationCode;
        entity.CurrentRackPosition = dto.CurrentRackPosition;
        entity.TreadDepthMm = dto.TreadDepthMm;
        entity.PressurePsi = dto.PressurePsi;
        entity.AttachedTpmsSensorCode = dto.AttachedTpmsSensorCode;
        entity.Notes = dto.Notes;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetTireByIdAsync(entity.Id, cancellationToken);
    }
}
