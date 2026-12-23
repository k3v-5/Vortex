using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class LoadPlanningAndLogisticsService
{
    public async Task<Result<PagedResult<LogisticsLoadPlanDto>>> GetLoadPlansAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.LogisticsLoadPlans
                .Where(p => p.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(p => p.Status == status);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(p => p.CreatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new LogisticsLoadPlanDto(
                    p.Id,
                    p.CompanyId,
                    p.PlanFolio,
                    p.Description,
                    p.OriginTerminal,
                    p.DestinationTerminal,
                    p.ScheduledDepartureDateUtc,
                    p.ActualDepartureDateUtc,
                    p.AssignedTractorNumber,
                    p.AssignedCarHaulerMadrinaNumber,
                    p.AssignedOperatorName,
                    p.MaxVehicleCapacity,
                    p.LoadedVehicleCount,
                    p.TotalWeightKg,
                    p.Status,
                    p.SupervisorValidationSignature,
                    p.CreatedAtUtc,
                    p.CreatedBy
                ))
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<LogisticsLoadPlanDto>(items, totalCount, pageNumber, pageSize);
            return Result<PagedResult<LogisticsLoadPlanDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener planes de carga para empresa {CompanyId}", companyId);
            return Result<PagedResult<LogisticsLoadPlanDto>>.Failure("Ocurrió un error al consultar los planes de carga.");
        }
    }

    public async Task<Result<LogisticsLoadPlanDto>> GetLoadPlanByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var p = await _dbContext.LogisticsLoadPlans
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);

            if (p == null)
            {
                return Result<LogisticsLoadPlanDto>.Failure($"No se encontró el plan de carga #{id}.");
            }

            var dto = new LogisticsLoadPlanDto(
                p.Id,
                p.CompanyId,
                p.PlanFolio,
                p.Description,
                p.OriginTerminal,
                p.DestinationTerminal,
                p.ScheduledDepartureDateUtc,
                p.ActualDepartureDateUtc,
                p.AssignedTractorNumber,
                p.AssignedCarHaulerMadrinaNumber,
                p.AssignedOperatorName,
                p.MaxVehicleCapacity,
                p.LoadedVehicleCount,
                p.TotalWeightKg,
                p.Status,
                p.SupervisorValidationSignature,
                p.CreatedAtUtc,
                p.CreatedBy
            );

            return Result<LogisticsLoadPlanDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar plan de carga #{Id}", id);
            return Result<LogisticsLoadPlanDto>.Failure("Ocurrió un error al consultar el plan de carga.");
        }
    }

    public async Task<Result<LogisticsLoadPlanDto>> CreateLoadPlanAsync(CreateLogisticsLoadPlanRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ILoadPlanningAndLogisticsPolicy>(request.CompanyId);
            var maxCapAllowed = policy.GetMaxVehicleCapacityPerCarHauler(request.CompanyId);

            var finalCapacity = request.MaxVehicleCapacity > maxCapAllowed ? maxCapAllowed : request.MaxVehicleCapacity;

            var entity = new LogisticsLoadPlan
            {
                CompanyId = request.CompanyId,
                PlanFolio = request.PlanFolio.Trim(),
                Description = request.Description ?? string.Empty,
                OriginTerminal = request.OriginTerminal.Trim(),
                DestinationTerminal = request.DestinationTerminal.Trim(),
                ScheduledDepartureDateUtc = request.ScheduledDepartureDateUtc,
                AssignedTractorNumber = request.AssignedTractorNumber ?? string.Empty,
                AssignedCarHaulerMadrinaNumber = request.AssignedCarHaulerMadrinaNumber ?? string.Empty,
                AssignedOperatorName = request.AssignedOperatorName ?? string.Empty,
                MaxVehicleCapacity = finalCapacity,
                LoadedVehicleCount = 0,
                TotalWeightKg = request.TotalWeightKg,
                Status = "Borrador",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.LogisticsLoadPlans.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new LogisticsLoadPlanDto(
                entity.Id,
                entity.CompanyId,
                entity.PlanFolio,
                entity.Description,
                entity.OriginTerminal,
                entity.DestinationTerminal,
                entity.ScheduledDepartureDateUtc,
                entity.ActualDepartureDateUtc,
                entity.AssignedTractorNumber,
                entity.AssignedCarHaulerMadrinaNumber,
                entity.AssignedOperatorName,
                entity.MaxVehicleCapacity,
                entity.LoadedVehicleCount,
                entity.TotalWeightKg,
                entity.Status,
                entity.SupervisorValidationSignature,
                entity.CreatedAtUtc,
                entity.CreatedBy
            );

            return Result<LogisticsLoadPlanDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear plan de carga {PlanFolio}", request.PlanFolio);
            return Result<LogisticsLoadPlanDto>.Failure("Ocurrió un error al registrar el plan de carga.");
        }
    }

    public async Task<Result<PagedResult<TransportOrderRequestDto>>> GetTransportOrdersAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.TransportOrderRequests
                .Where(o => o.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(o => o.CreatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new TransportOrderRequestDto(
                    o.Id,
                    o.CompanyId,
                    o.OrderFolio,
                    o.ClientId,
                    o.ClientName,
                    o.PickupAddress,
                    o.DeliveryAddress,
                    o.RequestedDeliveryDateUtc,
                    o.RequestedVehicleCount,
                    o.AssignedVehicleCount,
                    o.AgreedFreightRate,
                    o.CurrencyCode,
                    o.AssociatedLoadPlanId,
                    o.Status,
                    o.SpecialInstructions,
                    o.CreatedAtUtc,
                    o.CreatedBy
                ))
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<TransportOrderRequestDto>(items, totalCount, pageNumber, pageSize);
            return Result<PagedResult<TransportOrderRequestDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener pedidos de transporte para empresa {CompanyId}", companyId);
            return Result<PagedResult<TransportOrderRequestDto>>.Failure("Ocurrió un error al consultar las órdenes de transporte.");
        }
    }

    public async Task<Result<TransportOrderRequestDto>> CreateTransportOrderAsync(CreateTransportOrderRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var order = new TransportOrderRequest
            {
                CompanyId = request.CompanyId,
                OrderFolio = request.OrderFolio.Trim(),
                ClientId = request.ClientId,
                ClientName = request.ClientName.Trim(),
                PickupAddress = request.PickupAddress ?? string.Empty,
                DeliveryAddress = request.DeliveryAddress ?? string.Empty,
                RequestedDeliveryDateUtc = request.RequestedDeliveryDateUtc,
                RequestedVehicleCount = request.RequestedVehicleCount,
                AssignedVehicleCount = 0,
                AgreedFreightRate = request.AgreedFreightRate,
                CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode,
                SpecialInstructions = request.SpecialInstructions ?? string.Empty,
                Status = "Registrado",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.TransportOrderRequests.Add(order);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TransportOrderRequestDto(
                order.Id,
                order.CompanyId,
                order.OrderFolio,
                order.ClientId,
                order.ClientName,
                order.PickupAddress,
                order.DeliveryAddress,
                order.RequestedDeliveryDateUtc,
                order.RequestedVehicleCount,
                order.AssignedVehicleCount,
                order.AgreedFreightRate,
                order.CurrencyCode,
                order.AssociatedLoadPlanId,
                order.Status,
                order.SpecialInstructions,
                order.CreatedAtUtc,
                order.CreatedBy
            );

            return Result<TransportOrderRequestDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar pedido de transporte {OrderFolio}", request.OrderFolio);
            return Result<TransportOrderRequestDto>.Failure("Ocurrió un error al registrar el pedido de transporte.");
        }
    }

    public async Task<Result<TransportOrderRequestDto>> AssignOrderToLoadPlanAsync(int orderId, int loadPlanId, int companyId, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var order = await _dbContext.TransportOrderRequests
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == companyId, cancellationToken);
            if (order == null)
            {
                return Result<TransportOrderRequestDto>.Failure($"No se encontró la orden de transporte #{orderId}.");
            }

            var plan = await _dbContext.LogisticsLoadPlans
                .FirstOrDefaultAsync(p => p.Id == loadPlanId && p.CompanyId == companyId, cancellationToken);
            if (plan == null)
            {
                return Result<TransportOrderRequestDto>.Failure($"No se encontró el plan de carga #{loadPlanId}.");
            }

            if (plan.LoadedVehicleCount + order.RequestedVehicleCount > plan.MaxVehicleCapacity)
            {
                return Result<TransportOrderRequestDto>.Failure($"Capacidad excedida: El plan #{plan.PlanFolio} tiene capacidad para {plan.MaxVehicleCapacity} vehículos y actualmente cuenta con {plan.LoadedVehicleCount}.");
            }

            order.AssociatedLoadPlanId = plan.Id;
            order.AssignedVehicleCount = order.RequestedVehicleCount;
            order.Status = "Asignado";
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = userName;

            plan.LoadedVehicleCount += order.RequestedVehicleCount;
            plan.Status = "EnCarga";
            plan.UpdatedAtUtc = DateTime.UtcNow;
            plan.UpdatedBy = userName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TransportOrderRequestDto(
                order.Id,
                order.CompanyId,
                order.OrderFolio,
                order.ClientId,
                order.ClientName,
                order.PickupAddress,
                order.DeliveryAddress,
                order.RequestedDeliveryDateUtc,
                order.RequestedVehicleCount,
                order.AssignedVehicleCount,
                order.AgreedFreightRate,
                order.CurrencyCode,
                order.AssociatedLoadPlanId,
                order.Status,
                order.SpecialInstructions,
                order.CreatedAtUtc,
                order.CreatedBy
            );

            return Result<TransportOrderRequestDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al asignar pedido #{OrderId} al plan #{LoadPlanId}", orderId, loadPlanId);
            return Result<TransportOrderRequestDto>.Failure("Ocurrió un error al asociar el pedido al plan de carga.");
        }
    }
}
