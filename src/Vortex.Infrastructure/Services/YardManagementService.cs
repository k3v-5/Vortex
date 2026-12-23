using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.YardManagement;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService : IYardManagementService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<YardManagementService> _logger;

    public YardManagementService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<YardManagementService> logger)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;

    #region Patios e Instalaciones (YardFacility)

    public async Task<Result<List<YardFacilityDto>>> GetAllYardsAsync(CancellationToken ct = default)
    {
        try
        {
            var yards = await _context.YardFacilities
                .AsNoTracking()
                .OrderBy(y => y.YardName)
                .ToListAsync(ct);

            var dtos = yards.Select(MapToYardDto).ToList();
            return Result<List<YardFacilityDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar catálogo de patios de maniobra.");
            return Result<List<YardFacilityDto>>.Failure("Error al consultar patios: " + ex.Message);
        }
    }

    public async Task<Result<YardFacilityDto>> GetYardByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var yard = await _context.YardFacilities
                .AsNoTracking()
                .FirstOrDefaultAsync(y => y.Id == id, ct);

            if (yard == null)
            {
                return Result<YardFacilityDto>.Failure($"No se encontró el patio con ID {id}.");
            }

            return Result<YardFacilityDto>.Success(MapToYardDto(yard));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar patio {Id}.", id);
            return Result<YardFacilityDto>.Failure("Error al consultar patio: " + ex.Message);
        }
    }

    public async Task<Result<YardFacilityDto>> CreateYardAsync(CreateYardFacilityCommand command, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(command.YardCode) || string.IsNullOrWhiteSpace(command.YardName))
            {
                return Result<YardFacilityDto>.Failure("El código y nombre del patio son obligatorios.");
            }

            var codeExists = await _context.YardFacilities
                .AnyAsync(y => y.YardCode == command.YardCode, ct);

            if (codeExists)
            {
                return Result<YardFacilityDto>.Failure($"Ya existe un patio registrado con el código '{command.YardCode}'.");
            }

            var entity = new YardFacility
            {
                CompanyId = CurrentCompanyId,
                YardCode = command.YardCode.Trim(),
                YardName = command.YardName.Trim(),
                BaseLocationId = command.BaseLocationId,
                BaseLocationName = command.BaseLocationName.Trim(),
                Latitude = command.Latitude,
                Longitude = command.Longitude,
                TotalSlotCapacity = command.TotalSlotCapacity,
                TotalDockBays = command.TotalDockBays,
                IsCrossDockFacility = command.IsCrossDockFacility,
                IsActive = true,
                Address = command.Address ?? string.Empty,
                SecurityContactPhone = command.SecurityContactPhone ?? string.Empty,
                Comments = command.Comments ?? string.Empty,
                CreatedBy = "System",
                CreatedAtUtc = DateTime.UtcNow
            };

            entity.YardSignatureSha256 = ComputeYardSignature(entity);

            _context.YardFacilities.Add(entity);
            await _context.SaveChangesAsync(ct);

            var initialSlots = new List<YardParkingSlot>();
            for (int i = 1; i <= Math.Min(entity.TotalSlotCapacity, 20); i++)
            {
                initialSlots.Add(new YardParkingSlot
                {
                    CompanyId = CurrentCompanyId,
                    YardFacilityId = entity.Id,
                    BlockZone = i <= entity.TotalDockBays ? "DOCKS" : "PATIO-A",
                    SlotNumber = i,
                    SlotName = i <= entity.TotalDockBays ? $"DOCK-{i:D2}" : $"CJ-{i:D2}",
                    IsDockBay = i <= entity.TotalDockBays,
                    Status = YardParkingSlotStatus.Available,
                    CreatedBy = "System",
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
            _context.YardParkingSlots.AddRange(initialSlots);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Patio {Code} creado exitosamente con {Count} cajones iniciales.", entity.YardCode, initialSlots.Count);
            return Result<YardFacilityDto>.Success(MapToYardDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear patio de maniobras.");
            return Result<YardFacilityDto>.Failure("Error al crear patio: " + ex.Message);
        }
    }

    public async Task<Result<YardFacilityDto>> UpdateYardAsync(UpdateYardFacilityCommand command, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.YardFacilities
                .FirstOrDefaultAsync(y => y.Id == command.Id, ct);

            if (entity == null)
            {
                return Result<YardFacilityDto>.Failure($"No se encontró el patio con ID {command.Id}.");
            }

            entity.YardName = command.YardName.Trim();
            entity.BaseLocationId = command.BaseLocationId;
            entity.BaseLocationName = command.BaseLocationName.Trim();
            entity.Latitude = command.Latitude;
            entity.Longitude = command.Longitude;
            entity.TotalSlotCapacity = command.TotalSlotCapacity;
            entity.TotalDockBays = command.TotalDockBays;
            entity.IsCrossDockFacility = command.IsCrossDockFacility;
            entity.IsActive = command.IsActive;
            entity.Address = command.Address ?? string.Empty;
            entity.SecurityContactPhone = command.SecurityContactPhone ?? string.Empty;
            entity.Comments = command.Comments ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "System";

            entity.YardSignatureSha256 = ComputeYardSignature(entity);

            await _context.SaveChangesAsync(ct);
            return Result<YardFacilityDto>.Success(MapToYardDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar patio {Id}.", command.Id);
            return Result<YardFacilityDto>.Failure("Error al actualizar patio: " + ex.Message);
        }
    }

    #endregion

    #region KPIs Ejecutivos

    public async Task<Result<YardManagementKpisDto>> GetKpisAsync(CancellationToken ct = default)
    {
        try
        {
            var totalYards = await _context.YardFacilities.CountAsync(ct);
            var totalSlots = await _context.YardParkingSlots.CountAsync(ct);
            var occupiedSlots = await _context.YardParkingSlots.CountAsync(s => s.Status == YardParkingSlotStatus.Occupied, ct);
            var occupancyPct = totalSlots > 0 ? Math.Round(((decimal)occupiedSlots / totalSlots) * 100m, 1) : 0m;

            var pendingShunts = await _context.YardShuntMovements.CountAsync(m => m.Status == YardMovementStatus.Requested || m.Status == YardMovementStatus.Assigned, ct);

            var startOfDay = DateTime.UtcNow.Date;
            var completedToday = await _context.YardShuntMovements.CountAsync(m => m.Status == YardMovementStatus.Completed && m.CompletedTimeUtc >= startOfDay, ct);

            var policy = _policyProvider.GetPolicy<IYardManagementPolicy>(CurrentCompanyId);
            var criticalDwellCutoff = DateTime.UtcNow.AddHours(-policy.CriticalYardDwellTimeAlertHours);
            var criticalDwells = await _context.YardParkingSlots.CountAsync(s => s.Status == YardParkingSlotStatus.Occupied && s.OccupiedSinceUtc <= criticalDwellCutoff, ct);

            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var checkInsMonth = await _context.YardVehicleCheckIns
                .Where(c => c.EventDateTimeUtc >= startOfMonth)
                .CountAsync(ct);

            var kpis = new YardManagementKpisDto(
                totalYards,
                occupiedSlots,
                totalSlots,
                occupiedSlots,
                occupancyPct,
                pendingShunts,
                completedToday,
                criticalDwells,
                checkInsMonth * 350.00m
            );

            return Result<YardManagementKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de patios.");
            return Result<YardManagementKpisDto>.Failure("Error al calcular KPIs: " + ex.Message);
        }
    }

    #endregion

    #region Mapeos y Criptografía SHA-256

    private static YardFacilityDto MapToYardDto(YardFacility y) => new(
        y.Id,
        y.CompanyId,
        y.YardCode,
        y.YardName,
        y.BaseLocationId,
        y.BaseLocationName,
        y.Latitude,
        y.Longitude,
        y.TotalSlotCapacity,
        y.TotalDockBays,
        y.IsCrossDockFacility,
        y.IsActive,
        y.Address,
        y.SecurityContactPhone,
        y.Comments,
        y.YardSignatureSha256
    );

    private static string ComputeYardSignature(YardFacility y)
    {
        var raw = $"{y.CompanyId}|{y.YardCode}|{y.YardName}|{y.TotalSlotCapacity}|{y.TotalDockBays}|{y.CreatedAtUtc:s}";
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
    }

    #endregion
}
