using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsService
{
    public async Task<IEnumerable<YardGateAccessDto>> GetGateAccessesAsync(int? yardLocationId = null, int? companyId = null, string? accessType = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.YardGateAccesses.AsNoTracking().Where(g => g.CompanyId == targetCompanyId);

        if (yardLocationId.HasValue && yardLocationId.Value > 0)
        {
            query = query.Where(g => g.YardLocationId == yardLocationId.Value);
        }

        if (!string.IsNullOrWhiteSpace(accessType))
        {
            query = query.Where(g => g.AccessType == accessType);
        }

        var list = await query.OrderByDescending(g => g.AccessDateUtc).ToListAsync(cancellationToken);
        return list.Select(MapGateAccessToDto);
    }

    public async Task<YardGateAccessDto?> GetGateAccessByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var gate = await _context.YardGateAccesses.AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == targetCompanyId, cancellationToken);
        return gate == null ? null : MapGateAccessToDto(gate);
    }

    public async Task<YardGateAccessDto> CreateGateAccessAsync(CreateYardGateAccessDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createGateAccessValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        if (policy.Requires17PointCtpatInspection() && !dto.Inspection17PointsPassed)
        {
            throw new InvalidOperationException($"Protocolo Seguridad ({policy.GetYardSecurityProtocolName()}): Se prohíbe el acceso a patio si no se aprueba al 100% la inspección de 17 puntos de seguridad.");
        }

        var count = await _context.YardGateAccesses.CountAsync(g => g.CompanyId == targetCompanyId, cancellationToken);
        var folio = $"ACC-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        var entity = new YardGateAccess
        {
            CompanyId = targetCompanyId,
            YardLocationId = dto.YardLocationId,
            AccessFolio = folio,
            AccessType = dto.AccessType,
            UnitEconomicNumber = dto.UnitEconomicNumber.Trim().ToUpperInvariant(),
            Trailer1EconomicNumber = dto.Trailer1EconomicNumber?.Trim().ToUpperInvariant(),
            Trailer2EconomicNumber = dto.Trailer2EconomicNumber?.Trim().ToUpperInvariant(),
            DollyEconomicNumber = dto.DollyEconomicNumber?.Trim().ToUpperInvariant(),
            DriverFullName = dto.DriverFullName.Trim(),
            DriverLicenseNumber = dto.DriverLicenseNumber?.Trim().ToUpperInvariant(),
            OdometerKm = dto.OdometerKm,
            FuelLevelPercentage = dto.FuelLevelPercentage,
            SecuritySealNumber = dto.SecuritySealNumber?.Trim().ToUpperInvariant(),
            Inspection17PointsPassed = dto.Inspection17PointsPassed,
            InspectionObservations = dto.InspectionObservations,
            VisitReason = dto.VisitReason,
            AccessDateUtc = DateTime.UtcNow,
            GateGuardUser = "CASETA_OFICIAL",
            Status = dto.AccessType == "ENTRADA" ? "EN_PATIO" : "COMPLETADO",
            Notes = dto.Notes
        };

        _context.YardGateAccesses.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapGateAccessToDto(entity);
    }

    public async Task<IEnumerable<YardMovementOrderDto>> GetMovementOrdersAsync(int? yardLocationId = null, int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.YardMovementOrders.AsNoTracking().Where(m => m.CompanyId == targetCompanyId);

        if (yardLocationId.HasValue && yardLocationId.Value > 0)
        {
            query = query.Where(m => m.YardLocationId == yardLocationId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(m => m.Status == status);
        }

        var list = await query.OrderByDescending(m => m.ScheduledAtUtc).ToListAsync(cancellationToken);
        return list.Select(MapMovementOrderToDto);
    }

    public async Task<YardMovementOrderDto?> GetMovementOrderByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var order = await _context.YardMovementOrders.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == targetCompanyId, cancellationToken);
        return order == null ? null : MapMovementOrderToDto(order);
    }

    public async Task<YardMovementOrderDto> CreateMovementOrderAsync(CreateYardMovementOrderDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createMovementValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var count = await _context.YardMovementOrders.CountAsync(m => m.CompanyId == targetCompanyId, cancellationToken);
        var folio = $"MAN-{DateTime.UtcNow.Year}-{(count + 1):D4}";
        var cost = policy.GetDefaultManeuverCost(dto.MovementReason);

        var entity = new YardMovementOrder
        {
            CompanyId = targetCompanyId,
            YardLocationId = dto.YardLocationId,
            MovementFolio = folio,
            UnitOrTrailerIdentifier = dto.UnitOrTrailerIdentifier.Trim().ToUpperInvariant(),
            ContainerOrBooking = dto.ContainerOrBooking?.Trim().ToUpperInvariant(),
            OriginSlotId = dto.OriginSlotId,
            OriginSlotCode = dto.OriginSlotCode.Trim().ToUpperInvariant(),
            DestinationSlotId = dto.DestinationSlotId,
            DestinationSlotCode = dto.DestinationSlotCode.Trim().ToUpperInvariant(),
            MovementReason = dto.MovementReason,
            YardMuleEconomicNumber = dto.YardMuleEconomicNumber?.Trim().ToUpperInvariant(),
            YardOperatorFullName = dto.YardOperatorFullName.Trim(),
            Status = "PENDIENTE",
            ScheduledAtUtc = DateTime.UtcNow,
            CostAmount = cost,
            Notes = dto.Notes
        };

        _context.YardMovementOrders.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapMovementOrderToDto(entity);
    }

    public async Task<YardMovementOrderDto> StartMovementOrderAsync(int id, StartMovementOrderDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _startMovementValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);

        var entity = await _context.YardMovementOrders
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == targetCompanyId, cancellationToken)
            ?? throw new KeyNotFoundException($"La orden de maniobra con ID {id} no existe.");

        if (entity.Status != "PENDIENTE")
        {
            throw new InvalidOperationException($"La orden de maniobra se encuentra en estatus {entity.Status}; sólo puede iniciarse si está PENDIENTE.");
        }

        entity.Status = "EN_PROCESO";
        entity.StartedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(dto.YardMuleEconomicNumber))
            entity.YardMuleEconomicNumber = dto.YardMuleEconomicNumber.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(dto.YardOperatorFullName))
            entity.YardOperatorFullName = dto.YardOperatorFullName.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Notes))
            entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapMovementOrderToDto(entity);
    }

    public async Task<YardMovementOrderDto> CompleteMovementOrderAsync(int id, CompleteMovementOrderDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _completeMovementValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);

        var entity = await _context.YardMovementOrders
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == targetCompanyId, cancellationToken)
            ?? throw new KeyNotFoundException($"La orden de maniobra con ID {id} no existe.");

        if (entity.Status != "EN_PROCESO" && entity.Status != "PENDIENTE")
        {
            throw new InvalidOperationException($"No se puede completar una maniobra en estatus {entity.Status}.");
        }

        entity.Status = "COMPLETADO";
        entity.CompletedAtUtc = DateTime.UtcNow;
        entity.CycleDurationMinutes = dto.CycleDurationMinutes > 0
            ? dto.CycleDurationMinutes
            : (int)Math.Max(5, (DateTime.UtcNow - (entity.StartedAtUtc ?? entity.ScheduledAtUtc)).TotalMinutes);

        if (!string.IsNullOrWhiteSpace(dto.Notes))
            entity.Notes = dto.Notes;

        if (entity.DestinationSlotId.HasValue && entity.DestinationSlotId.Value > 0)
        {
            var destSlot = await _context.YardBaySlots
                .FirstOrDefaultAsync(s => s.Id == entity.DestinationSlotId.Value && s.CompanyId == targetCompanyId, cancellationToken);
            if (destSlot != null)
            {
                destSlot.OccupancyStatus = "OCUPADO";
                destSlot.CurrentTrailerEconomicNumber = entity.UnitOrTrailerIdentifier;
                destSlot.CurrentVinOrContainer = entity.ContainerOrBooking;
                destSlot.OccupiedSinceUtc = DateTime.UtcNow;
            }
        }

        if (entity.OriginSlotId.HasValue && entity.OriginSlotId.Value > 0)
        {
            var origSlot = await _context.YardBaySlots
                .FirstOrDefaultAsync(s => s.Id == entity.OriginSlotId.Value && s.CompanyId == targetCompanyId, cancellationToken);
            if (origSlot != null && origSlot.CurrentTrailerEconomicNumber == entity.UnitOrTrailerIdentifier)
            {
                origSlot.OccupancyStatus = "DISPONIBLE";
                origSlot.CurrentTrailerEconomicNumber = null;
                origSlot.CurrentVinOrContainer = null;
                origSlot.OccupiedSinceUtc = null;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return MapMovementOrderToDto(entity);
    }

    public async Task<YardMovementOrderDto> CancelMovementOrderAsync(int id, string? reason = null, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);

        var entity = await _context.YardMovementOrders
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == targetCompanyId, cancellationToken)
            ?? throw new KeyNotFoundException($"La orden de maniobra con ID {id} no existe.");

        entity.Status = "CANCELADO";
        if (!string.IsNullOrWhiteSpace(reason))
        {
            entity.Notes = string.IsNullOrWhiteSpace(entity.Notes) ? $"Cancelado: {reason}" : $"{entity.Notes} | Cancelado: {reason}";
        }

        await _context.SaveChangesAsync(cancellationToken);
        return MapMovementOrderToDto(entity);
    }

    public async Task<IEnumerable<YardManeuverRateDto>> GetManeuverRatesAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.YardManeuverRates.AsNoTracking().Where(r => r.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var list = await query.OrderBy(r => r.RateCode).ToListAsync(cancellationToken);
        return list.Select(MapRateToDto);
    }

    public async Task<YardManeuverRateDto> CreateManeuverRateAsync(CreateYardManeuverRateDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createRateValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);

        var vat = Math.Round(dto.BaseAmount * (dto.TaxVatPercentage / 100.0m), 2);
        var total = dto.BaseAmount + vat;

        var entity = new YardManeuverRate
        {
            CompanyId = targetCompanyId,
            RateCode = dto.RateCode.Trim().ToUpperInvariant(),
            ServiceDescription = dto.ServiceDescription.Trim(),
            BaseAmount = dto.BaseAmount,
            TaxVatPercentage = dto.TaxVatPercentage,
            TaxVatAmount = vat,
            TotalAmount = total,
            Currency = dto.Currency.Trim().ToUpperInvariant(),
            IsCustomerBillable = dto.IsCustomerBillable,
            Status = "ACTIVO",
            Notes = dto.Notes
        };

        _context.YardManeuverRates.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapRateToDto(entity);
    }

    private static YardGateAccessDto MapGateAccessToDto(YardGateAccess g) =>
        new(
            g.Id,
            g.CompanyId,
            g.YardLocationId,
            g.AccessFolio,
            g.AccessType,
            g.UnitEconomicNumber,
            g.Trailer1EconomicNumber,
            g.Trailer2EconomicNumber,
            g.DollyEconomicNumber,
            g.DriverFullName,
            g.DriverLicenseNumber,
            g.OdometerKm,
            g.FuelLevelPercentage,
            g.SecuritySealNumber,
            g.Inspection17PointsPassed,
            g.InspectionObservations,
            g.VisitReason,
            g.AccessDateUtc,
            g.GateGuardUser,
            g.Status,
            g.Notes,
            g.CreatedAtUtc
        );

    private static YardMovementOrderDto MapMovementOrderToDto(YardMovementOrder m) =>
        new(
            m.Id,
            m.CompanyId,
            m.YardLocationId,
            m.MovementFolio,
            m.UnitOrTrailerIdentifier,
            m.ContainerOrBooking,
            m.OriginSlotId,
            m.OriginSlotCode,
            m.DestinationSlotId,
            m.DestinationSlotCode,
            m.MovementReason,
            m.YardMuleEconomicNumber,
            m.YardOperatorFullName,
            m.Status,
            m.ScheduledAtUtc,
            m.StartedAtUtc,
            m.CompletedAtUtc,
            m.CycleDurationMinutes,
            m.CostAmount,
            m.Notes,
            m.CreatedAtUtc
        );

    private static YardManeuverRateDto MapRateToDto(YardManeuverRate r) =>
        new(
            r.Id,
            r.CompanyId,
            r.RateCode,
            r.ServiceDescription,
            r.BaseAmount,
            r.TaxVatPercentage,
            r.TaxVatAmount,
            r.TotalAmount,
            r.Currency,
            r.IsCustomerBillable,
            r.Status,
            r.Notes,
            r.CreatedAtUtc
        );
}
