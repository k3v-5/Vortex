using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    public async Task<Result<BeneficiaryRouteRateDto>> CreateRouteRateAsync(
        CreateBeneficiaryRouteRateRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.BeneficiaryId <= 0)
            return Result<BeneficiaryRouteRateDto>.Failure("Para guardar la tarifa, debe guardar el beneficiario primero");

        if (string.IsNullOrWhiteSpace(request.OriginLocalityName))
            return Result<BeneficiaryRouteRateDto>.Failure("Para guardar la tarifa, es necesario capturar la localidad de Origen");

        if (string.IsNullOrWhiteSpace(request.DestinationLocalityName))
            return Result<BeneficiaryRouteRateDto>.Failure("Para guardar la tarifa, es necesario capturar la localidad de Destino");

        if (request.RateAmount < 1m)
            return Result<BeneficiaryRouteRateDto>.Failure("Para guardar la tarifa, es necesario capturar el importe");

        if (request.ExchangeRate < 1m)
            return Result<BeneficiaryRouteRateDto>.Failure("Para guardar la tarifa, es necesario capturar el tipo de cambio");

        var beneficiary = await _dbContext.BeneficiaryMasters
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && (request.CompanyId == 0 || b.CompanyId == request.CompanyId), cancellationToken);

        if (beneficiary == null)
            return Result<BeneficiaryRouteRateDto>.Failure($"No se encontró el beneficiario con ID {request.BeneficiaryId}.");

        var routeRate = new BeneficiaryRouteRate
        {
            BeneficiaryId = request.BeneficiaryId,
            OriginLocalityId = request.OriginLocalityId,
            OriginLocalityName = request.OriginLocalityName.Trim(),
            DestinationLocalityId = request.DestinationLocalityId,
            DestinationLocalityName = request.DestinationLocalityName.Trim(),
            RateAmount = request.RateAmount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
            IsActive = true,
            CompanyId = request.CompanyId
        };

        _dbContext.BeneficiaryRouteRates.Add(routeRate);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BeneficiaryRouteRateDto>.Success(MapToRouteRateDto(routeRate));
    }

    public async Task<Result<List<BeneficiaryRouteRateDto>>> GetRouteRatesAsync(
        int beneficiaryId,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var rates = await _dbContext.BeneficiaryRouteRates
            .Where(r => r.BeneficiaryId == beneficiaryId && (companyId == 0 || r.CompanyId == companyId) && !r.IsDeleted)
            .OrderBy(r => r.OriginLocalityName)
            .ThenBy(r => r.DestinationLocalityName)
            .ToListAsync(cancellationToken);

        var dtos = rates.Select(MapToRouteRateDto).ToList();
        return Result<List<BeneficiaryRouteRateDto>>.Success(dtos);
    }

    public async Task<Result<bool>> DeleteRouteRateAsync(
        int id,
        int beneficiaryId,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var rate = await _dbContext.BeneficiaryRouteRates
            .FirstOrDefaultAsync(r => r.Id == id && r.BeneficiaryId == beneficiaryId && (companyId == 0 || r.CompanyId == companyId), cancellationToken);

        if (rate == null)
            return Result<bool>.Failure($"No se encontró el tramo/tarifa con ID {id}.");

        rate.IsDeleted = true;
        rate.IsActive = false;
        rate.DeletedAtUtc = DateTime.UtcNow;
        rate.DeletedBy = "USER";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
