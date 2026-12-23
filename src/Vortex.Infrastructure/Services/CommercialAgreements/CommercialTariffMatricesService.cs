using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.CommercialAgreements;

public sealed class CommercialTariffMatricesService
{
    private readonly VortexDbContext _dbContext;
    private readonly ILogger _logger;

    public CommercialTariffMatricesService(VortexDbContext dbContext, ILogger logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<List<DynamicKmTariffMatrixDto>>> GetKmTariffMatrixAsync(int companyId, string? vehicleType = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.DynamicKmTariffMatrices.Where(m => m.CompanyId == companyId && !m.IsDeleted);
            if (!string.IsNullOrWhiteSpace(vehicleType))
                query = query.Where(m => m.VehicleType == vehicleType);

            var items = await query.OrderBy(m => m.MinKmRange).ToListAsync(cancellationToken);
            return Result<List<DynamicKmTariffMatrixDto>>.Success(items.Select(MapKmDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar matriz tarifaria para empresa {CompanyId}", companyId);
            return Result<List<DynamicKmTariffMatrixDto>>.Failure("Error al consultar matriz tarifaria.");
        }
    }

    public async Task<Result<DynamicKmTariffMatrixDto>> UpdateKmTariffAsync(int companyId, UpsertDynamicKmTariffRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var existing = await _dbContext.DynamicKmTariffMatrices
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.VehicleType == request.VehicleType && m.MinKmRange == request.MinKmRange && m.MaxKmRange == request.MaxKmRange && !m.IsDeleted, cancellationToken);

            if (existing != null)
            {
                existing.StandardRatePerKm = request.StandardRatePerKm;
                existing.SpecializedRatePerKm = request.SpecializedRatePerKm;
                existing.DeadheadRatePerKm = request.DeadheadRatePerKm;
                existing.MinimumBaseFreightFee = request.MinimumBaseFreightFee;
                existing.EffectiveFromUtc = request.EffectiveFromUtc;
                existing.EffectiveToUtc = request.EffectiveToUtc;
                existing.UpdatedAtUtc = DateTime.UtcNow;
            }
            else
            {
                existing = new DynamicKmTariffMatrix
                {
                    CompanyId = companyId,
                    VehicleType = request.VehicleType,
                    MinKmRange = request.MinKmRange,
                    MaxKmRange = request.MaxKmRange,
                    StandardRatePerKm = request.StandardRatePerKm,
                    SpecializedRatePerKm = request.SpecializedRatePerKm,
                    DeadheadRatePerKm = request.DeadheadRatePerKm,
                    MinimumBaseFreightFee = request.MinimumBaseFreightFee,
                    IsActive = true,
                    EffectiveFromUtc = request.EffectiveFromUtc,
                    EffectiveToUtc = request.EffectiveToUtc,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };
                _dbContext.DynamicKmTariffMatrices.Add(existing);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<DynamicKmTariffMatrixDto>.Success(MapKmDto(existing));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar tarifa por km para vehículo {VehicleType}", request.VehicleType);
            return Result<DynamicKmTariffMatrixDto>.Failure("Error al guardar tarifa.");
        }
    }

    public async Task<Result<List<ManueverChargeTariffDto>>> GetManueverTariffsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.ManueverChargeTariffs
                .Where(m => m.CompanyId == companyId && !m.IsDeleted)
                .OrderBy(m => m.ManueverName)
                .ToListAsync(cancellationToken);

            return Result<List<ManueverChargeTariffDto>>.Success(items.Select(MapManueverDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar tarifario de maniobras para empresa {CompanyId}", companyId);
            return Result<List<ManueverChargeTariffDto>>.Failure("Error al consultar maniobras.");
        }
    }

    public async Task<Result<ManueverChargeTariffDto>> UpdateManueverTariffAsync(int companyId, UpsertManueverChargeTariffRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var existing = await _dbContext.ManueverChargeTariffs
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.ManueverCode == request.ManueverCode && !m.IsDeleted, cancellationToken);

            if (existing != null)
            {
                existing.ManueverName = request.ManueverName;
                existing.ServiceType = request.ServiceType;
                existing.BaseFee = request.BaseFee;
                existing.ExtraTonFee = request.ExtraTonFee;
                existing.NightShiftSurchargePercent = request.NightShiftSurchargePercent;
                existing.RequiresSupervisor = request.RequiresSupervisor;
                existing.UpdatedAtUtc = DateTime.UtcNow;
            }
            else
            {
                existing = new ManueverChargeTariff
                {
                    CompanyId = companyId,
                    ManueverCode = request.ManueverCode,
                    ManueverName = request.ManueverName,
                    ServiceType = request.ServiceType,
                    BaseFee = request.BaseFee,
                    ExtraTonFee = request.ExtraTonFee,
                    NightShiftSurchargePercent = request.NightShiftSurchargePercent,
                    RequiresSupervisor = request.RequiresSupervisor,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };
                _dbContext.ManueverChargeTariffs.Add(existing);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<ManueverChargeTariffDto>.Success(MapManueverDto(existing));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar cuota de maniobra {ManueverCode}", request.ManueverCode);
            return Result<ManueverChargeTariffDto>.Failure("Error al guardar maniobra.");
        }
    }

    private static DynamicKmTariffMatrixDto MapKmDto(DynamicKmTariffMatrix m) => new(
        m.Id, m.VehicleType, m.MinKmRange, m.MaxKmRange, m.StandardRatePerKm, m.SpecializedRatePerKm,
        m.DeadheadRatePerKm, m.MinimumBaseFreightFee, m.IsActive, m.EffectiveFromUtc, m.EffectiveToUtc);

    private static ManueverChargeTariffDto MapManueverDto(ManueverChargeTariff m) => new(
        m.Id, m.ManueverCode, m.ManueverName, m.ServiceType, m.BaseFee, m.ExtraTonFee,
        m.NightShiftSurchargePercent, m.RequiresSupervisor, m.IsActive);
}
