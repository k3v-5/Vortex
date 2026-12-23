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
    public async Task<Result<PagedResult<CarHaulerMadrinaYardItemDto>>> GetCarHaulersAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? operationalStatus = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CarHaulerMadrinaYardItems
                .Where(m => m.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(operationalStatus))
            {
                query = query.Where(m => m.OperationalStatus == operationalStatus);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(m => m.MadrinaNumber)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new CarHaulerMadrinaYardItemDto(
                    m.Id,
                    m.CompanyId,
                    m.MadrinaNumber,
                    m.LicensePlate,
                    m.SerialOrDollyNumber,
                    m.VehicleCapacity,
                    m.CurrentOccupiedSlots,
                    m.CurrentYardLocation,
                    m.InspectionExpirationDateUtc,
                    m.OperationalStatus,
                    m.HasFrontLicensePlate,
                    m.PhysicalConditionNotes,
                    m.CreatedAtUtc,
                    m.CreatedBy
                ))
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<CarHaulerMadrinaYardItemDto>(items, totalCount, pageNumber, pageSize);
            return Result<PagedResult<CarHaulerMadrinaYardItemDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar inventario de madrinas para empresa {CompanyId}", companyId);
            return Result<PagedResult<CarHaulerMadrinaYardItemDto>>.Failure("Ocurrió un error al consultar las madrinas.");
        }
    }

    public async Task<Result<CarHaulerMadrinaYardItemDto>> CreateCarHaulerAsync(CreateCarHaulerMadrinaYardItemRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var madrina = new CarHaulerMadrinaYardItem
            {
                CompanyId = request.CompanyId,
                MadrinaNumber = request.MadrinaNumber.Trim(),
                LicensePlate = request.LicensePlate?.Trim() ?? string.Empty,
                SerialOrDollyNumber = request.SerialOrDollyNumber?.Trim() ?? string.Empty,
                VehicleCapacity = request.VehicleCapacity,
                CurrentOccupiedSlots = 0,
                CurrentYardLocation = request.CurrentYardLocation.Trim(),
                InspectionExpirationDateUtc = request.InspectionExpirationDateUtc,
                OperationalStatus = "Disponible",
                HasFrontLicensePlate = request.HasFrontLicensePlate,
                PhysicalConditionNotes = request.PhysicalConditionNotes ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.CarHaulerMadrinaYardItems.Add(madrina);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CarHaulerMadrinaYardItemDto(
                madrina.Id,
                madrina.CompanyId,
                madrina.MadrinaNumber,
                madrina.LicensePlate,
                madrina.SerialOrDollyNumber,
                madrina.VehicleCapacity,
                madrina.CurrentOccupiedSlots,
                madrina.CurrentYardLocation,
                madrina.InspectionExpirationDateUtc,
                madrina.OperationalStatus,
                madrina.HasFrontLicensePlate,
                madrina.PhysicalConditionNotes,
                madrina.CreatedAtUtc,
                madrina.CreatedBy
            );

            return Result<CarHaulerMadrinaYardItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de alta madrina {MadrinaNumber}", request.MadrinaNumber);
            return Result<CarHaulerMadrinaYardItemDto>.Failure("Ocurrió un error al registrar la madrina portavehículos.");
        }
    }

    public async Task<Result<PagedResult<VehicleVinTrackingItemDto>>> GetTrackedVinsAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? vinNumber = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.VehicleVinTrackingItems
                .Where(v => v.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(vinNumber))
            {
                query = query.Where(v => v.VinNumber.Contains(vinNumber));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(v => v.CreatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(v => new VehicleVinTrackingItemDto(
                    v.Id,
                    v.CompanyId,
                    v.VinNumber,
                    v.Brand,
                    v.Model,
                    v.ModelYear,
                    v.Color,
                    v.AssociatedTransportOrderId,
                    v.AssociatedLoadPlanId,
                    v.AssignedCarHaulerNumber,
                    v.PositionDeckIndex,
                    v.Status,
                    v.HasTransitDamageReported,
                    v.DamageDescription,
                    v.CreatedAtUtc,
                    v.CreatedBy
                ))
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<VehicleVinTrackingItemDto>(items, totalCount, pageNumber, pageSize);
            return Result<PagedResult<VehicleVinTrackingItemDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar VINs rastreados para empresa {CompanyId}", companyId);
            return Result<PagedResult<VehicleVinTrackingItemDto>>.Failure("Ocurrió un error al consultar el catálogo de VINs.");
        }
    }

    public async Task<Result<VehicleVinTrackingItemDto>> CreateVehicleVinAsync(CreateVehicleVinTrackingItemRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ILoadPlanningAndLogisticsPolicy>(request.CompanyId);

            if (policy.EnforceStrictIsoVinValidation(request.CompanyId) && request.VinNumber.Length != 17)
            {
                return Result<VehicleVinTrackingItemDto>.Failure("El número de serie vehicular (VIN) debe contar estrictamente con 17 caracteres.");
            }

            var vinItem = new VehicleVinTrackingItem
            {
                CompanyId = request.CompanyId,
                VinNumber = request.VinNumber.Trim().ToUpperInvariant(),
                Brand = request.Brand.Trim(),
                Model = request.Model.Trim(),
                ModelYear = request.ModelYear,
                Color = request.Color ?? string.Empty,
                AssociatedTransportOrderId = request.AssociatedTransportOrderId,
                AssociatedLoadPlanId = request.AssociatedLoadPlanId,
                AssignedCarHaulerNumber = request.AssignedCarHaulerNumber ?? string.Empty,
                PositionDeckIndex = request.PositionDeckIndex,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "Recibido" : request.Status,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.VehicleVinTrackingItems.Add(vinItem);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new VehicleVinTrackingItemDto(
                vinItem.Id,
                vinItem.CompanyId,
                vinItem.VinNumber,
                vinItem.Brand,
                vinItem.Model,
                vinItem.ModelYear,
                vinItem.Color,
                vinItem.AssociatedTransportOrderId,
                vinItem.AssociatedLoadPlanId,
                vinItem.AssignedCarHaulerNumber,
                vinItem.PositionDeckIndex,
                vinItem.Status,
                vinItem.HasTransitDamageReported,
                vinItem.DamageDescription,
                vinItem.CreatedAtUtc,
                vinItem.CreatedBy
            );

            return Result<VehicleVinTrackingItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar VIN {VinNumber}", request.VinNumber);
            return Result<VehicleVinTrackingItemDto>.Failure("Ocurrió un error al registrar el vehículo / VIN.");
        }
    }
}
