using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityAndComplianceService
{
    public async Task<Result<QualityDeliveryDateEstimateDto>> EstimateDeliveryDateAsync(
        EstimateDeliveryDateRequest request,
        CancellationToken ct = default)
    {
        var validation = await _deliveryDateValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<QualityDeliveryDateEstimateDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _tenantPolicyProvider.GetPolicy<IIsoQualityAndCompliancePolicy>(request.CompanyId);
        bool isSlaCompliant = policy.ValidateDeliverySlaCompliance(request.ContractualScheduledDate, request.EstimatedDeliveryDateUtc);

        string riskLevel = "BAJO";
        if (!isSlaCompliant)
        {
            var delayHours = (request.EstimatedDeliveryDateUtc - request.ContractualScheduledDate).TotalHours;
            riskLevel = delayHours > 4 ? "CRITICO" : "ALTO";
        }
        else if ((request.ContractualScheduledDate - request.EstimatedDeliveryDateUtc).TotalHours < 1)
        {
            riskLevel = "MEDIO";
        }

        var estimate = new QualityDeliveryDateEstimate
        {
            CompanyId = request.CompanyId,
            OrderId = request.OrderId,
            OrderFolio = request.OrderFolio,
            ClientName = request.ClientName,
            ContractualScheduledDate = request.ContractualScheduledDate,
            EstimatedDeliveryDateUtc = request.EstimatedDeliveryDateUtc,
            CalculationMethod = string.IsNullOrWhiteSpace(request.CalculationMethod) ? "GPS_AI_TRANSIT_ESTIMATE" : request.CalculationMethod,
            ConfidencePercentage = request.ConfidencePercentage,
            IsSlaCompliant = isSlaCompliant,
            RiskLevel = riskLevel,
            QualityAssuranceNotes = request.QualityAssuranceNotes,
            Status = "ACTIVO"
        };

        _context.QualityDeliveryDateEstimates.Add(estimate);
        await _context.SaveChangesAsync(ct);

        return Result<QualityDeliveryDateEstimateDto>.Success(new QualityDeliveryDateEstimateDto(
            estimate.Id,
            estimate.CompanyId,
            estimate.OrderId,
            estimate.OrderFolio,
            estimate.ClientName,
            estimate.ContractualScheduledDate,
            estimate.EstimatedDeliveryDateUtc,
            estimate.CalculationMethod,
            estimate.ConfidencePercentage,
            estimate.IsSlaCompliant,
            estimate.RiskLevel,
            estimate.QualityAssuranceNotes,
            estimate.Status
        ));
    }

    public async Task<Result<PagedResult<QualityDeliveryDateEstimateDto>>> GetDeliveryEstimatesPagedAsync(
        int companyId,
        int? orderId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.QualityDeliveryDateEstimates
            .AsNoTracking()
            .Where(e => companyId == 0 || e.CompanyId == companyId);

        if (orderId.HasValue && orderId.Value > 0)
            query = query.Where(e => e.OrderId == orderId.Value);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(e => e.EstimatedDeliveryDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new QualityDeliveryDateEstimateDto(
                e.Id,
                e.CompanyId,
                e.OrderId,
                e.OrderFolio,
                e.ClientName,
                e.ContractualScheduledDate,
                e.EstimatedDeliveryDateUtc,
                e.CalculationMethod,
                e.ConfidencePercentage,
                e.IsSlaCompliant,
                e.RiskLevel,
                e.QualityAssuranceNotes,
                e.Status
            ))
            .ToListAsync(ct);

        return Result<PagedResult<QualityDeliveryDateEstimateDto>>.Success(
            new PagedResult<QualityDeliveryDateEstimateDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<OrderDeliveryLocationQualityDto>> CreateDeliveryLocationQualityAsync(
        CreateDeliveryLocationQualityRequest request,
        CancellationToken ct = default)
    {
        var validation = await _deliveryLocationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<OrderDeliveryLocationQualityDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var loc = new OrderDeliveryLocationQuality
        {
            CompanyId = request.CompanyId,
            LocationCode = request.LocationCode,
            LocationName = request.LocationName,
            FullAddress = request.FullAddress,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            GeofenceRadiusMeters = request.GeofenceRadiusMeters > 0 ? request.GeofenceRadiusMeters : 250,
            StandardUnloadingTimeMinutesSla = request.StandardUnloadingTimeMinutesSla > 0 ? request.StandardUnloadingTimeMinutesSla : 120,
            RequiresSafetyPpeGear = request.RequiresSafetyPpeGear,
            SpecialEntryProtocols = string.IsNullOrWhiteSpace(request.SpecialEntryProtocols) ? "Calzado dieléctrico y chaleco antirreflejante" : request.SpecialEntryProtocols,
            Status = "ACTIVO"
        };

        _context.OrderDeliveryLocationQualities.Add(loc);
        await _context.SaveChangesAsync(ct);

        return Result<OrderDeliveryLocationQualityDto>.Success(new OrderDeliveryLocationQualityDto(
            loc.Id,
            loc.CompanyId,
            loc.LocationCode,
            loc.LocationName,
            loc.FullAddress,
            loc.Latitude,
            loc.Longitude,
            loc.GeofenceRadiusMeters,
            loc.StandardUnloadingTimeMinutesSla,
            loc.RequiresSafetyPpeGear,
            loc.SpecialEntryProtocols,
            loc.Status
        ));
    }

    public async Task<Result<PagedResult<OrderDeliveryLocationQualityDto>>> GetDeliveryLocationsQualityPagedAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.OrderDeliveryLocationQualities
            .AsNoTracking()
            .Where(l => companyId == 0 || l.CompanyId == companyId);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderBy(l => l.LocationCode)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new OrderDeliveryLocationQualityDto(
                l.Id,
                l.CompanyId,
                l.LocationCode,
                l.LocationName,
                l.FullAddress,
                l.Latitude,
                l.Longitude,
                l.GeofenceRadiusMeters,
                l.StandardUnloadingTimeMinutesSla,
                l.RequiresSafetyPpeGear,
                l.SpecialEntryProtocols,
                l.Status
            ))
            .ToListAsync(ct);

        return Result<PagedResult<OrderDeliveryLocationQualityDto>>.Success(
            new PagedResult<OrderDeliveryLocationQualityDto>(items, totalItems, pageNumber, pageSize));
    }
}
