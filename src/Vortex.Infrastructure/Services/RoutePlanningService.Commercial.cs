using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService
{
    public async Task<Result<List<ClientCommercialRouteDto>>> GetClientCommercialRoutesAsync(int? customerId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.ClientCommercialRoutes.AsNoTracking();
            if (customerId.HasValue && customerId.Value > 0)
            {
                query = query.Where(c => c.CustomerId == customerId.Value);
            }

            var routes = await query.OrderBy(c => c.CustomerName).ToListAsync(ct);
            var masterRouteIds = routes.Select(r => r.MasterRouteId).Distinct().ToList();
            var masterRoutes = await _context.MasterRoutes
                .AsNoTracking()
                .Where(m => masterRouteIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, ct);

            var dtos = routes.Select(r => new ClientCommercialRouteDto(
                r.Id,
                r.CompanyId,
                r.MasterRouteId,
                masterRoutes.TryGetValue(r.MasterRouteId, out var m) ? m.RouteCode : string.Empty,
                masterRoutes.TryGetValue(r.MasterRouteId, out var m2) ? m2.RouteName : string.Empty,
                r.CustomerId,
                r.CustomerName,
                r.AgreementFolio,
                r.BillingType,
                r.RatePerKm,
                r.RatePerTrip,
                r.RatePerPassenger,
                r.AdditionalChargeAmount,
                r.EffectiveStartDateUtc,
                r.EffectiveEndDateUtc,
                r.IsActive,
                r.Comments
            )).ToList();

            return Result<List<ClientCommercialRouteDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar rutas comerciales de clientes.");
            return Result<List<ClientCommercialRouteDto>>.Failure("Error al consultar convenios de cliente: " + ex.Message);
        }
    }

    public async Task<Result<ClientCommercialRouteDto>> CreateClientCommercialRouteAsync(CreateClientCommercialRouteCommand command, CancellationToken ct = default)
    {
        try
        {
            var masterRoute = await _context.MasterRoutes
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == command.MasterRouteId, ct);

            if (masterRoute == null)
            {
                return Result<ClientCommercialRouteDto>.Failure($"No se encontró la ruta maestra con ID {command.MasterRouteId}.");
            }

            var entity = new ClientCommercialRoute
            {
                CompanyId = CurrentCompanyId,
                MasterRouteId = command.MasterRouteId,
                CustomerId = command.CustomerId,
                CustomerName = command.CustomerName.Trim(),
                AgreementFolio = command.AgreementFolio?.Trim() ?? $"CONV-{DateTime.UtcNow:yyyyMMdd}-{command.CustomerId}",
                BillingType = command.BillingType,
                RatePerKm = command.RatePerKm,
                RatePerTrip = command.RatePerTrip,
                RatePerPassenger = command.RatePerPassenger,
                AdditionalChargeAmount = command.AdditionalChargeAmount,
                EffectiveStartDateUtc = command.EffectiveStartDateUtc,
                EffectiveEndDateUtc = command.EffectiveEndDateUtc,
                IsActive = true,
                Comments = command.Comments ?? string.Empty,
                CreatedBy = "System",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.ClientCommercialRoutes.Add(entity);
            await _context.SaveChangesAsync(ct);

            var dto = new ClientCommercialRouteDto(
                entity.Id,
                entity.CompanyId,
                entity.MasterRouteId,
                masterRoute.RouteCode,
                masterRoute.RouteName,
                entity.CustomerId,
                entity.CustomerName,
                entity.AgreementFolio,
                entity.BillingType,
                entity.RatePerKm,
                entity.RatePerTrip,
                entity.RatePerPassenger,
                entity.AdditionalChargeAmount,
                entity.EffectiveStartDateUtc,
                entity.EffectiveEndDateUtc,
                entity.IsActive,
                entity.Comments
            );

            return Result<ClientCommercialRouteDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar ruta comercial de cliente.");
            return Result<ClientCommercialRouteDto>.Failure("Error al registrar ruta comercial: " + ex.Message);
        }
    }

    public async Task<Result<ClientCommercialRouteDto>> UpdateClientCommercialRouteAsync(UpdateClientCommercialRouteCommand command, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.ClientCommercialRoutes
                .FirstOrDefaultAsync(c => c.Id == command.Id, ct);

            if (entity == null)
            {
                return Result<ClientCommercialRouteDto>.Failure($"No se encontró la ruta comercial con ID {command.Id}.");
            }

            entity.BillingType = command.BillingType;
            entity.RatePerKm = command.RatePerKm;
            entity.RatePerTrip = command.RatePerTrip;
            entity.RatePerPassenger = command.RatePerPassenger;
            entity.AdditionalChargeAmount = command.AdditionalChargeAmount;
            entity.EffectiveStartDateUtc = command.EffectiveStartDateUtc;
            entity.EffectiveEndDateUtc = command.EffectiveEndDateUtc;
            entity.IsActive = command.IsActive;
            entity.Comments = command.Comments ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "System";

            await _context.SaveChangesAsync(ct);

            var masterRoute = await _context.MasterRoutes
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == entity.MasterRouteId, ct);

            var dto = new ClientCommercialRouteDto(
                entity.Id,
                entity.CompanyId,
                entity.MasterRouteId,
                masterRoute?.RouteCode ?? string.Empty,
                masterRoute?.RouteName ?? string.Empty,
                entity.CustomerId,
                entity.CustomerName,
                entity.AgreementFolio,
                entity.BillingType,
                entity.RatePerKm,
                entity.RatePerTrip,
                entity.RatePerPassenger,
                entity.AdditionalChargeAmount,
                entity.EffectiveStartDateUtc,
                entity.EffectiveEndDateUtc,
                entity.IsActive,
                entity.Comments
            );

            return Result<ClientCommercialRouteDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar ruta comercial {Id}.", command.Id);
            return Result<ClientCommercialRouteDto>.Failure("Error al actualizar convenio: " + ex.Message);
        }
    }
}
