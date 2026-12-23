using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService : IYardManagementService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<YardAndGateManagementService> _logger;

    public YardAndGateManagementService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<YardAndGateManagementService>? logger = null)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<YardAndGateManagementService>.Instance;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;

    public async Task<PagedResult<YardLocationDto>> GetYardsAsync(int companyId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.YardLocations.Where(y => y.CompanyId == companyId);
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(y => y.Code)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(y => MapToDto(y))
            .ToListAsync(ct);

        return PagedResult<YardLocationDto>.Create(items, total, pageNumber, pageSize);
    }

    public async Task<Result<YardLocationDto>> GetYardByIdAsync(int id, CancellationToken ct = default)
    {
        var yard = await _context.YardLocations.FindAsync(new object[] { id }, ct);
        if (yard == null)
            return Result<YardLocationDto>.Failure($"Patio con ID {id} no encontrado.");

        return Result<YardLocationDto>.Success(MapToDto(yard));
    }

    public async Task<Result<YardLocationDto>> CreateYardAsync(CreateYardLocationRequest request, CancellationToken ct = default)
    {
        var yard = new YardLocation
        {
            CompanyId = request.CompanyId,
            Code = request.Code,
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            State = request.State,
            YardType = request.YardType,
            TotalCapacitySlots = request.TotalCapacitySlots,
            OccupiedSlots = 0,
            AvailableSlots = request.TotalCapacitySlots,
            ContactName = request.ContactName,
            Phone = request.Phone,
            IsActive = true
        };

        _context.YardLocations.Add(yard);
        await _context.SaveChangesAsync(ct);

        return Result<YardLocationDto>.Success(MapToDto(yard));
    }

    public async Task<PagedResult<YardGateEventDto>> GetGateEventsAsync(int companyId, int? yardId, string? eventType, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.YardGateEvents.Include(g => g.YardLocation).Where(g => g.CompanyId == companyId);
        if (yardId.HasValue && yardId.Value > 0)
            query = query.Where(g => g.YardLocationId == yardId.Value);
        if (!string.IsNullOrWhiteSpace(eventType))
            query = query.Where(g => g.EventType == eventType);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(g => g.EventDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(g => MapToGateEventDto(g))
            .ToListAsync(ct);

        return PagedResult<YardGateEventDto>.Create(items, total, pageNumber, pageSize);
    }

    public async Task<Result<YardGateEventDto>> CreateGateEventAsync(RegisterGateEventRequest request, CancellationToken ct = default)
    {
        var yard = await _context.YardLocations.FindAsync(new object[] { request.YardLocationId }, ct);
        if (yard == null)
            return Result<YardGateEventDto>.Failure($"Patio con ID {request.YardLocationId} no encontrado.");

        var prefix = request.EventType == "GATE_IN" ? "GT-IN" : "GT-OUT";
        var countToday = await _context.YardGateEvents.CountAsync(g => g.YardLocationId == request.YardLocationId, ct);
        var folio = $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{(countToday + 1):D3}";

        var gateEvent = new YardGateEvent
        {
            CompanyId = request.CompanyId,
            YardLocationId = request.YardLocationId,
            YardLocation = yard,
            EventType = request.EventType,
            Folio = folio,
            EventDateUtc = DateTime.UtcNow,
            TractorCode = request.TractorCode,
            TractorPlate = request.TractorPlate,
            Trailer1Code = request.Trailer1Code,
            Trailer2Code = request.Trailer2Code,
            DollyCode = request.DollyCode,
            DriverName = request.DriverName,
            DriverLicense = request.DriverLicense,
            CarrierCompany = request.CarrierCompany,
            Odometer = request.Odometer,
            FuelLevel = request.FuelLevel,
            CargoStatus = request.CargoStatus,
            SealNumber1 = request.SealNumber1,
            SealNumber2 = request.SealNumber2,
            Purpose = request.Purpose,
            InspectionStatus = "PENDIENTE",
            Remarks = request.Remarks,
            GuardUserName = request.GuardUserName
        };

        if (request.EventType == "GATE_IN")
        {
            yard.OccupiedSlots++;
            yard.AvailableSlots = Math.Max(0, yard.TotalCapacitySlots - yard.OccupiedSlots);
        }
        else if (request.EventType == "GATE_OUT")
        {
            yard.OccupiedSlots = Math.Max(0, yard.OccupiedSlots - 1);
            yard.AvailableSlots = Math.Min(yard.TotalCapacitySlots, yard.TotalCapacitySlots - yard.OccupiedSlots);
        }

        _context.YardGateEvents.Add(gateEvent);
        await _context.SaveChangesAsync(ct);

        return Result<YardGateEventDto>.Success(MapToGateEventDto(gateEvent));
    }

    public async Task<Result<GateOutValidationResult>> ValidateGateOutAsync(int gateEventId, CancellationToken ct = default)
    {
        var gateEvent = await _context.YardGateEvents.FindAsync(new object[] { gateEventId }, ct);
        if (gateEvent == null)
            return Result<GateOutValidationResult>.Failure($"Evento de caseta con ID {gateEventId} no encontrado.");

        PhysicalInspectionRecord? physical = null;
        if (gateEvent.PhysicalInspectionId.HasValue)
            physical = await _context.PhysicalInspectionRecords.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == gateEvent.PhysicalInspectionId.Value, ct);

        CtpatInspectionRecord? ctpat = null;
        if (gateEvent.CtpatInspectionId.HasValue)
            ctpat = await _context.CtpatInspectionRecords.Include(c => c.Points).FirstOrDefaultAsync(c => c.Id == gateEvent.CtpatInspectionId.Value, ct);

        var policy = _policyProvider.GetPolicy<IYardAndGatePolicy>(gateEvent.CompanyId);
        var result = policy.ValidateGateOut(gateEvent, physical, ctpat);

        return Result<GateOutValidationResult>.Success(result);
    }

    public async Task<Result<YardDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var yards = await _context.YardLocations.Where(y => y.CompanyId == companyId).ToListAsync(ct);
        var today = DateTime.UtcNow.Date;

        var gateIns = await _context.YardGateEvents.CountAsync(g => g.CompanyId == companyId && g.EventType == "GATE_IN" && g.EventDateUtc >= today, ct);
        var gateOuts = await _context.YardGateEvents.CountAsync(g => g.CompanyId == companyId && g.EventType == "GATE_OUT" && g.EventDateUtc >= today, ct);

        var nomPassed = await _context.PhysicalInspectionRecords.CountAsync(p => p.CompanyId == companyId && p.PassedNom068, ct);
        var nomRejected = await _context.PhysicalInspectionRecords.CountAsync(p => p.CompanyId == companyId && !p.PassedNom068, ct);

        var ctpatApproved = await _context.CtpatInspectionRecords.CountAsync(c => c.CompanyId == companyId && c.Status == "APROBADA_C_TPAT", ct);
        var ctpatAlerts = await _context.CtpatInspectionRecords.CountAsync(c => c.CompanyId == companyId && c.SecurityAlertDispatched, ct);

        var pendingMovements = await _context.YardMovements.CountAsync(m => m.CompanyId == companyId && m.Status != "COMPLETADO" && m.Status != "CANCELADO", ct);

        var summary = new YardDashboardSummaryDto(
            TotalYards: yards.Count,
            TotalCapacitySlots: yards.Sum(y => y.TotalCapacitySlots),
            TotalOccupiedSlots: yards.Sum(y => y.OccupiedSlots),
            AvailableSlots: yards.Sum(y => y.AvailableSlots),
            TodayGateIns: gateIns,
            TodayGateOuts: gateOuts,
            Nom068InspectionsPassed: nomPassed,
            Nom068InspectionsRejected: nomRejected,
            CtpatInspectionsApproved: ctpatApproved,
            CtpatSecurityAlerts: ctpatAlerts,
            PendingYardMovements: pendingMovements
        );

        return Result<YardDashboardSummaryDto>.Success(summary);
    }

    private static YardLocationDto MapToDto(YardLocation y) => new(
        y.Id, y.CompanyId, y.Code, y.Name, y.Address, y.City, y.State, y.YardType,
        y.TotalCapacitySlots, y.OccupiedSlots, y.AvailableSlots, y.ContactName, y.Phone, y.IsActive);

    private static YardGateEventDto MapToGateEventDto(YardGateEvent g) => new(
        g.Id, g.CompanyId, g.YardLocationId, g.YardLocation?.Name ?? string.Empty, g.EventType, g.Folio,
        g.EventDateUtc, g.TractorCode, g.TractorPlate ?? string.Empty, g.Trailer1Code, g.Trailer2Code, g.DollyCode,
        g.DriverName, g.DriverLicense ?? string.Empty, g.CarrierCompany ?? string.Empty, g.Odometer ?? 0m,
        g.FuelLevel ?? string.Empty, g.CargoStatus, g.SealNumber1, g.SealNumber2, g.Purpose ?? string.Empty,
        g.InspectionStatus, g.PhysicalInspectionId, g.CtpatInspectionId, g.Remarks, g.GuardUserName);
}
