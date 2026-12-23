using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TerminalYardControlService : ITerminalYardControlService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<TerminalYardControlService> _logger;

    public TerminalYardControlService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<TerminalYardControlService> logger)
    {
        _context = context;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<List<TerminalYardFacilityDto>>> GetFacilitiesAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var facilities = await _context.TerminalYardFacilities
                .AsNoTracking()
                .Where(f => f.CompanyId == companyId)
                .Include(f => f.ParkingSpots)
                .OrderBy(f => f.Code)
                .ToListAsync(ct);

            var dtos = facilities.Select(f =>
            {
                var occupied = f.ParkingSpots.Count(s => s.OccupancyStatus == TerminalSpotOccupancyStatus.Occupied);
                var rate = f.TotalSpotsCapacity > 0 ? Math.Round((decimal)occupied / f.TotalSpotsCapacity * 100m, 2) : 0m;

                return new TerminalYardFacilityDto(
                    f.Id,
                    f.CompanyId,
                    f.Code,
                    f.Name,
                    f.LocationAddress,
                    f.Latitude,
                    f.Longitude,
                    f.TotalSpotsCapacity,
                    occupied,
                    rate,
                    f.IsGroupingYard,
                    f.ShowInDriverApp,
                    f.IsActive,
                    f.OperatingHours,
                    f.ManagerContact,
                    f.CreatedAtUtc
                );
            }).ToList();

            return Result<List<TerminalYardFacilityDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar instalaciones de patio para la empresa {CompanyId}", companyId);
            return Result<List<TerminalYardFacilityDto>>.Failure($"Error al obtener patios: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardFacilityDto>> GetFacilityByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var facility = await _context.TerminalYardFacilities
                .AsNoTracking()
                .Include(f => f.ParkingSpots)
                .FirstOrDefaultAsync(f => f.Id == id && f.CompanyId == companyId, ct);

            if (facility == null)
                return Result<TerminalYardFacilityDto>.Failure("Instalación de patio no encontrada.");

            var occupied = facility.ParkingSpots.Count(s => s.OccupancyStatus == TerminalSpotOccupancyStatus.Occupied);
            var rate = facility.TotalSpotsCapacity > 0 ? Math.Round((decimal)occupied / facility.TotalSpotsCapacity * 100m, 2) : 0m;

            var dto = new TerminalYardFacilityDto(
                facility.Id,
                facility.CompanyId,
                facility.Code,
                facility.Name,
                facility.LocationAddress,
                facility.Latitude,
                facility.Longitude,
                facility.TotalSpotsCapacity,
                occupied,
                rate,
                facility.IsGroupingYard,
                facility.ShowInDriverApp,
                facility.IsActive,
                facility.OperatingHours,
                facility.ManagerContact,
                facility.CreatedAtUtc
            );

            return Result<TerminalYardFacilityDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar patio con ID {Id}", id);
            return Result<TerminalYardFacilityDto>.Failure($"Error al consultar patio: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardFacilityDto>> CreateFacilityAsync(CreateTerminalYardFacilityRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var exists = await _context.TerminalYardFacilities
                .AnyAsync(f => f.CompanyId == companyId && f.Code == request.Code, ct);

            if (exists)
                return Result<TerminalYardFacilityDto>.Failure($"Ya existe un patio con el código '{request.Code}' en esta empresa.");

            var facility = new TerminalYardFacility
            {
                CompanyId = companyId,
                Code = request.Code.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                LocationAddress = request.LocationAddress.Trim(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                TotalSpotsCapacity = request.TotalSpotsCapacity,
                IsGroupingYard = request.IsGroupingYard,
                ShowInDriverApp = request.ShowInDriverApp,
                IsActive = true,
                OperatingHours = string.IsNullOrWhiteSpace(request.OperatingHours) ? "24/7" : request.OperatingHours.Trim(),
                ManagerContact = request.ManagerContact?.Trim() ?? string.Empty,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.TerminalYardFacilities.Add(facility);
            await _context.SaveChangesAsync(ct);

            var initialSpotsCount = Math.Min(Math.Max(facility.TotalSpotsCapacity, 0), 20);
            for (var i = 1; i <= initialSpotsCount; i++)
            {
                var spot = new TerminalYardParkingSpot
                {
                    CompanyId = companyId,
                    YardFacilityId = facility.Id,
                    SpotNumber = i,
                    SpotName = $"Cajón {i:D2}",
                    BlockZone = i <= 10 ? "BLOQUE-A" : "BLOQUE-B",
                    SpotType = TerminalSpotType.TrailerOnly,
                    OccupancyStatus = TerminalSpotOccupancyStatus.Available,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _context.TerminalYardParkingSpots.Add(spot);
            }
            if (initialSpotsCount > 0)
            {
                await _context.SaveChangesAsync(ct);
            }

            return await GetFacilityByIdAsync(facility.Id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear instalación de patio {Code}", request.Code);
            return Result<TerminalYardFacilityDto>.Failure($"Error al crear patio: {ex.Message}");
        }
    }

    public async Task<Result<TerminalYardSummaryKpisDto>> GetSummaryKpisAsync(int companyId, int? facilityId, CancellationToken ct = default)
    {
        try
        {
            var facilitiesQuery = _context.TerminalYardFacilities.Where(f => f.CompanyId == companyId);
            var spotsQuery = _context.TerminalYardParkingSpots.Where(s => s.CompanyId == companyId);
            var movementsQuery = _context.TerminalYardSpottingMovements.Where(m => m.CompanyId == companyId);
            var gateQuery = _context.TerminalYardGateEvents.Where(g => g.CompanyId == companyId);
            var expensesQuery = _context.TerminalYardOperationExpenses.Where(e => e.CompanyId == companyId);

            if (facilityId.HasValue && facilityId.Value > 0)
            {
                facilitiesQuery = facilitiesQuery.Where(f => f.Id == facilityId.Value);
                spotsQuery = spotsQuery.Where(s => s.YardFacilityId == facilityId.Value);
                movementsQuery = movementsQuery.Where(m => m.YardFacilityId == facilityId.Value);
                gateQuery = gateQuery.Where(g => g.YardFacilityId == facilityId.Value);
            }

            var totalFacilities = await facilitiesQuery.CountAsync(ct);
            var totalSpots = await spotsQuery.CountAsync(ct);
            var occupiedSpots = await spotsQuery.CountAsync(s => s.OccupancyStatus == TerminalSpotOccupancyStatus.Occupied, ct);
            var occupancyRate = totalSpots > 0 ? Math.Round((decimal)occupiedSpots / totalSpots * 100m, 2) : 0m;

            var todayUtc = DateTime.UtcNow.Date;
            var gateToday = await gateQuery.CountAsync(g => g.AccessTimestampUtc >= todayUtc, ct);

            var pendingMovements = await movementsQuery.CountAsync(m => m.Status == TerminalMovementStatus.Requested || m.Status == TerminalMovementStatus.InProgress, ct);
            var completedMovements = await movementsQuery.CountAsync(m => m.Status == TerminalMovementStatus.Completed, ct);

            var totalFees = await movementsQuery.Where(m => m.Status == TerminalMovementStatus.Completed).SumAsync(m => m.SpottingFeeAmount, ct);
            var totalExpenses = await expensesQuery.SumAsync(e => e.Amount, ct);

            var kpis = new TerminalYardSummaryKpisDto(
                totalFacilities,
                totalSpots,
                occupiedSpots,
                occupancyRate,
                gateToday,
                pendingMovements,
                completedMovements,
                totalFees,
                totalExpenses
            );

            return Result<TerminalYardSummaryKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs ejecutivos de patio para la empresa {CompanyId}", companyId);
            return Result<TerminalYardSummaryKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    public async Task<Result<List<TerminalYardLookupItem>>> GetYardLookupItemsAsync(string category, int companyId, CancellationToken ct = default)
    {
        try
        {
            var cat = category?.Trim().ToLowerInvariant() ?? "";
            var items = new List<TerminalYardLookupItem>();

            switch (cat)
            {
                case "facilities":
                case "patios":
                    items = await _context.TerminalYardFacilities
                        .AsNoTracking()
                        .Where(f => f.CompanyId == companyId && f.IsActive)
                        .Select(f => new TerminalYardLookupItem(f.Id, f.Code, f.Name, f.IsActive ? "Activo" : "Inactivo", f.LocationAddress))
                        .ToListAsync(ct);
                    break;

                case "spots":
                case "cajones":
                    items = await _context.TerminalYardParkingSpots
                        .AsNoTracking()
                        .Where(s => s.CompanyId == companyId)
                        .Select(s => new TerminalYardLookupItem(s.Id, s.SpotNumber.ToString(), s.SpotName, s.OccupancyStatus.ToString(), $"Zona {s.BlockZone} - {s.SpotType}"))
                        .ToListAsync(ct);
                    break;

                case "operators":
                case "hostlers":
                    items = new List<TerminalYardLookupItem>
                    {
                        new(101, "HST-01", "Roberto Morales (Hostler Turno Día)", "Activo", "Licencia Federal B"),
                        new(102, "HST-02", "Juan Carlos Vega (Hostler Turno Noche)", "Activo", "Licencia Federal B"),
                        new(103, "HST-03", "Ernesto Domínguez (Maniobrista Patio Central)", "Activo", "Licencia Estatal")
                    };
                    break;

                case "expensetypes":
                case "gastos":
                    items = new List<TerminalYardLookupItem>
                    {
                        new(1, "SPOTTING", "Maniobra de Reubicación / Spotting", "Vigente", "Tarifa Estándar"),
                        new(2, "WASHBAY", "Lavado y Sanitización de Remolque", "Vigente", "Higiene / Inocuidad"),
                        new(3, "SECURITY_SEAL", "Reposición de Sello de Seguridad ISO 17712", "Vigente", "Seguridad Patrimonial"),
                        new(4, "DEMURRAGE", "Estadía Excedente en Bahía", "Vigente", "Tiempo Muerto"),
                        new(5, "CROSSDOCK", "Servicio de Maniobra Cross-Dock", "Vigente", "Carga / Descarga")
                    };
                    break;

                case "movement-types":
                case "maniobras":
                    items = new List<TerminalYardLookupItem>
                    {
                        new(1, "Relocation", "Reubicación Interna", "Vigente", "Movimiento entre cajones"),
                        new(2, "CrossDockStaging", "Posicionamiento en Rampa Cross-Dock", "Vigente", "Carga / Descarga"),
                        new(3, "WashBayTransfer", "Traslado a Bahía de Lavado", "Vigente", "Sanitización"),
                        new(4, "ShopMaintenanceTransfer", "Traslado a Taller Mecánico", "Vigente", "Mantenimiento"),
                        new(5, "OutboundStaging", "Posicionamiento en Bahía de Salida", "Vigente", "Despacho")
                    };
                    break;

                case "spot-types":
                case "tipos-cajon":
                    items = new List<TerminalYardLookupItem>
                    {
                        new(1, "GeneralParking", "Estacionamiento General", "Vigente", "Todo tipo de equipo"),
                        new(2, "TractorOnly", "Cajón Exclusivo Tractocamión", "Vigente", "Solo tractos"),
                        new(3, "TrailerOnly", "Cajón Exclusivo Remolque / Semirremolque", "Vigente", "Cajas de 53ft y 48ft"),
                        new(4, "ContainerChassis", "Portacontenedor / Chasis", "Vigente", "Contenedores intermodales"),
                        new(5, "Bobtail", "Tractocamión Desenganchado / Bobtail", "Vigente", "Pernocta"),
                        new(6, "StagingDock", "Bahía / Rampa de Carga", "Vigente", "Andenes"),
                        new(7, "MaintenanceBay", "Bahía de Inspección y Mantenimiento", "Vigente", "Taller / Caseta"),
                        new(8, "WashBay", "Bahía de Lavado y Sanitización", "Vigente", "Lavado")
                    };
                    break;

                case "checklist-sections":
                case "secciones-checklist":
                    items = new List<TerminalYardLookupItem>
                    {
                        new(1, "CABINA", "Inspección de Cabina e Interiores", "Vigente", "Seguridad e Higiene"),
                        new(2, "MECANICO", "Inspección Físico-Mecánica (SCT)", "Vigente", "Frenos, Luces y Suspensión"),
                        new(3, "SELLOS", "Sellos Fiscales y de Seguridad Seguridad", "Vigente", "ISO 17712"),
                        new(4, "DOCUMENTACION", "Carta Porte Digital y Despacho", "Vigente", "CFDI 4.0 / SAT")
                    };
                    break;

                default:
                    items = await _context.TerminalYardFacilities
                        .AsNoTracking()
                        .Where(f => f.CompanyId == companyId)
                        .Select(f => new TerminalYardLookupItem(f.Id, f.Code, f.Name, "Activo", f.LocationAddress))
                        .ToListAsync(ct);
                    break;
            }

            return Result<List<TerminalYardLookupItem>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener lookups de patio para la categoría {Category}", category);
            return Result<List<TerminalYardLookupItem>>.Failure($"Error al obtener catálogo: {ex.Message}");
        }
    }
}
