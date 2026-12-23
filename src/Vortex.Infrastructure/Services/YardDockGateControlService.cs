using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardDockGateControl.Dtos;
using Vortex.Application.Features.YardDockGateControl.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardDockGateControlService : IYardDockGateControlService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateYardLocationPayload> _locationValidator;
    private readonly IValidator<ConfigureDockBayPayload> _bayValidator;
    private readonly IValidator<RegisterGateAccessPayload> _gateValidator;
    private readonly IValidator<RegisterSecuritySealInspectionPayload> _sealValidator;
    private readonly IValidator<CreateYardManeuverPayload> _maneuverValidator;
    private readonly IValidator<RecordDockDemurragePayload> _demurrageValidator;
    private readonly IValidator<RegisterEquipmentToolInspectionPayload> _toolValidator;

    public YardDockGateControlService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateYardLocationPayload> locationValidator,
        IValidator<ConfigureDockBayPayload> bayValidator,
        IValidator<RegisterGateAccessPayload> gateValidator,
        IValidator<RegisterSecuritySealInspectionPayload> sealValidator,
        IValidator<CreateYardManeuverPayload> maneuverValidator,
        IValidator<RecordDockDemurragePayload> demurrageValidator,
        IValidator<RegisterEquipmentToolInspectionPayload> toolValidator)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _locationValidator = locationValidator;
        _bayValidator = bayValidator;
        _gateValidator = gateValidator;
        _sealValidator = sealValidator;
        _maneuverValidator = maneuverValidator;
        _demurrageValidator = demurrageValidator;
        _toolValidator = toolValidator;
    }

    private int GetCurrentCompanyId() => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<YardLocationDto>> CreateYardLocationAsync(CreateYardLocationPayload payload, CancellationToken ct = default)
    {
        var validation = await _locationValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<YardLocationDto>.Failure(validation.Errors.First().ErrorMessage);
        }

        var companyId = GetCurrentCompanyId();
        var exists = await _dbContext.YardDockFacilities
            .AnyAsync(y => y.CompanyId == companyId && y.Code == payload.Code, ct);

        if (exists)
        {
            return Result<YardLocationDto>.Failure($"Ya existe un patio con el código '{payload.Code}'.");
        }

        var entity = new YardDockFacility
        {
            CompanyId = companyId,
            Code = payload.Code.Trim().ToUpperInvariant(),
            Name = payload.Name.Trim(),
            Address = payload.Address.Trim(),
            City = payload.City.Trim(),
            State = payload.State.Trim(),
            PostalCode = payload.PostalCode.Trim(),
            Latitude = payload.Latitude,
            Longitude = payload.Longitude,
            TotalCapacity = payload.TotalCapacity,
            OccupiedSlots = 0,
            AvailableSlots = payload.TotalCapacity,
            ActiveDocksCount = 0,
            ContactName = payload.ContactName.Trim(),
            Phone = payload.Phone.Trim(),
            IsActive = true
        };

        _dbContext.YardDockFacilities.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<YardLocationDto>.Success(new YardLocationDto(
            entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.City, entity.State,
            entity.Latitude, entity.Longitude, entity.TotalCapacity, entity.OccupiedSlots,
            entity.AvailableSlots, entity.ActiveDocksCount, entity.ContactName, entity.Phone, entity.IsActive
        ));
    }

    public async Task<Result<List<YardLocationDto>>> GetYardLocationsAsync(CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var list = await _dbContext.YardDockFacilities
            .Where(y => y.CompanyId == companyId)
            .OrderBy(y => y.Name)
            .Select(y => new YardLocationDto(
                y.Id, y.CompanyId, y.Code, y.Name, y.City, y.State,
                y.Latitude, y.Longitude, y.TotalCapacity, y.OccupiedSlots,
                y.AvailableSlots, y.ActiveDocksCount, y.ContactName, y.Phone, y.IsActive
            ))
            .ToListAsync(ct);

        return Result<List<YardLocationDto>>.Success(list);
    }

    public async Task<Result<DockBayDto>> ConfigureDockBayAsync(ConfigureDockBayPayload payload, CancellationToken ct = default)
    {
        var validation = await _bayValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<DockBayDto>.Failure(validation.Errors.First().ErrorMessage);
        }

        var companyId = GetCurrentCompanyId();
        var yard = await _dbContext.YardDockFacilities
            .FirstOrDefaultAsync(y => y.Id == payload.YardLocationId && y.CompanyId == companyId, ct);

        if (yard == null)
        {
            return Result<DockBayDto>.Failure("El patio especificado no existe o no pertenece a la empresa.");
        }

        var exists = await _dbContext.YardDockBays
            .AnyAsync(b => b.CompanyId == companyId && b.YardDockFacilityId == payload.YardLocationId && b.BayNumber == payload.BayNumber, ct);

        if (exists)
        {
            return Result<DockBayDto>.Failure($"Ya existe un andén/rampa con el número '{payload.BayNumber}' en este patio.");
        }

        var entity = new YardDockBay
        {
            CompanyId = companyId,
            YardDockFacilityId = payload.YardLocationId,
            BayNumber = payload.BayNumber.Trim(),
            Section = payload.Section?.Trim() ?? string.Empty,
            DockType = payload.DockType,
            Status = DockBayStatus.DISPONIBLE,
            Notes = payload.Notes
        };

        _dbContext.YardDockBays.Add(entity);
        yard.ActiveDocksCount += 1;
        await _dbContext.SaveChangesAsync(ct);

        return Result<DockBayDto>.Success(new DockBayDto(
            entity.Id, entity.CompanyId, entity.YardDockFacilityId, yard.Name, entity.BayNumber,
            entity.Section, entity.DockType.ToString(), entity.Status.ToString(),
            entity.CurrentUnitNumber, entity.CurrentTrailerNumber, entity.CurrentAssignmentOrderId,
            entity.OccupiedSinceUtc, entity.Notes
        ));
    }

    public async Task<Result<List<DockBayDto>>> GetDockBaysAsync(int yardLocationId, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var list = await _dbContext.YardDockBays
            .Include(b => b.YardDockFacility)
            .Where(b => b.CompanyId == companyId && b.YardDockFacilityId == yardLocationId)
            .OrderBy(b => b.BayNumber)
            .Select(b => new DockBayDto(
                b.Id, b.CompanyId, b.YardDockFacilityId, b.YardDockFacility != null ? b.YardDockFacility.Name : string.Empty,
                b.BayNumber, b.Section, b.DockType.ToString(), b.Status.ToString(),
                b.CurrentUnitNumber, b.CurrentTrailerNumber, b.CurrentAssignmentOrderId,
                b.OccupiedSinceUtc, b.Notes
            ))
            .ToListAsync(ct);

        return Result<List<DockBayDto>>.Success(list);
    }

    public async Task<Result<YardControlSummaryDto>> GetYardControlSummaryAsync(int? yardLocationId = null, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();

        var totalUnitsInYard = await _dbContext.YardDockFacilities
            .Where(y => y.CompanyId == companyId && (!yardLocationId.HasValue || y.Id == yardLocationId.Value))
            .SumAsync(y => y.OccupiedSlots, ct);

        var bayQuery = _dbContext.YardDockBays
            .Where(b => b.CompanyId == companyId);
        if (yardLocationId.HasValue && yardLocationId.Value > 0)
        {
            bayQuery = bayQuery.Where(b => b.YardDockFacilityId == yardLocationId.Value);
        }

        var totalActiveDocks = await bayQuery.CountAsync(ct);
        var activeDocksOccupied = await bayQuery
            .CountAsync(b => b.Status == DockBayStatus.EN_MANIOBRA || b.Status == DockBayStatus.ASIGNADO, ct);

        var demurrageAlertsCount = await _dbContext.DockDemurrageRecords
            .CountAsync(d => d.CompanyId == companyId && d.ExcessDemurrageMinutes > 0, ct);

        var pendingSealAuditsCount = await _dbContext.SecuritySealInspections
            .CountAsync(s => s.CompanyId == companyId && !s.IsAuditedByMesaControl, ct);

        var todayGateMovementsCount = await _dbContext.GateAccessLogs
            .CountAsync(g => g.CompanyId == companyId && g.AccessTimestampUtc.Date == DateTime.UtcNow.Date, ct);

        var stayMinutesList = await _dbContext.DockDemurrageRecords
            .Where(d => d.CompanyId == companyId)
            .Select(d => (decimal)d.TotalMinutesAtDock)
            .ToListAsync(ct);

        var averageDockStayMinutes = stayMinutesList.Count > 0 ? stayMinutesList.Average() : 0m;

        return Result<YardControlSummaryDto>.Success(new YardControlSummaryDto(
            totalUnitsInYard,
            activeDocksOccupied,
            totalActiveDocks,
            demurrageAlertsCount,
            pendingSealAuditsCount,
            todayGateMovementsCount,
            Math.Round(averageDockStayMinutes, 1)
        ));
    }
}
