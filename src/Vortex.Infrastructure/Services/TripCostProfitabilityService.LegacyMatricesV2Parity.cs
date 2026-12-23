using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripProfitabilityService
{
    public async Task<Result<TripCostMatrixV2LegacyDto?>> GetTop1TripCostMatrixV2LegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        var profile = await _dbContext.TripCostMatrixLegacyProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.EffectiveFromUtc)
            .ThenByDescending(p => p.Id)
            .FirstOrDefaultAsync(ct);

        return Result<TripCostMatrixV2LegacyDto?>.Success(
            profile == null ? null : MapLegacyProfileToV2Dto(profile, string.Empty));
    }

    public async Task<Result<List<TripCostMatrixV2LegacyDto>>> ListTripCostMatricesV2LegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        var profiles = await _dbContext.TripCostMatrixLegacyProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.EffectiveFromUtc)
            .ThenByDescending(p => p.Id)
            .ToListAsync(ct);

        return Result<List<TripCostMatrixV2LegacyDto>>.Success(
            profiles.Select(p => MapLegacyProfileToV2Dto(p, string.Empty)).ToList());
    }

    public async Task<Result<TripCostMatrixV2LegacyDto>> GetTripCostMatrixV2ByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        var profile = await _dbContext.TripCostMatrixLegacyProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (profile == null)
        {
            return Result<TripCostMatrixV2LegacyDto>.Failure(
                "El registro no puede ser modificado, intente más tarde o llame a soporte por favor");
        }

        return Result<TripCostMatrixV2LegacyDto>.Success(MapLegacyProfileToV2Dto(profile, string.Empty));
    }

    public async Task<Result<TripCostMatrixV2LegacyDto>> SaveTripCostMatrixV2LegacyAsync(
        int companyId, SaveTripCostMatrixV2LegacyRequest request, string user, CancellationToken ct = default)
    {
        if (!TryParseTripCostDate(request.FechaApartirDe, out var effectiveFrom))
        {
            return Result<TripCostMatrixV2LegacyDto>.Failure(
                "El campo fecha \"a partir de:\" es obligatorio. Se debe de capturar una fecha valida");
        }

        if (string.IsNullOrWhiteSpace(request.Moneda))
        {
            return Result<TripCostMatrixV2LegacyDto>.Failure("Favor de seleccionar la moneda.");
        }

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");
        var currency = request.Moneda.Trim().ToUpperInvariant();
        var vehicleConfig = string.IsNullOrWhiteSpace(request.SubTipoUnidadTarifaPago)
            ? "STANDARD"
            : request.SubTipoUnidadTarifaPago.Trim();
        var operatorCat = request.IdCategoriaOperadorCostoViaje?.ToString(CultureInfo.InvariantCulture) ?? "GENERAL";

        TripCostMatrixLegacyProfile? profile = null;
        if (request.Id > 0)
        {
            profile = await _dbContext.TripCostMatrixLegacyProfiles
                .Include(p => p.TripCostMatrix)
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == request.Id && !p.IsDeleted, ct);

            if (profile == null)
            {
                return Result<TripCostMatrixV2LegacyDto>.Failure("No se pudo guardar, por favor contacte a soporte");
            }
        }
        else
        {
            var matrix = new TripCostMatrix
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };

            profile = new TripCostMatrixLegacyProfile
            {
                CompanyId = companyId,
                TripCostMatrix = matrix,
                OperatorOutboundKm = 0m,
                HelperOutboundKm = 0m,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };

            _dbContext.TripCostMatrices.Add(matrix);
            _dbContext.TripCostMatrixLegacyProfiles.Add(profile);
        }

        ApplyV2Values(profile, request, effectiveFrom, currency, vehicleConfig, operatorCat, actor);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripCostMatrixV2LegacyDto>.Success(
            MapLegacyProfileToV2Dto(profile, "Tarifas Guardadas Correctamente"));
    }

    public async Task<Result<string>> DeleteTripCostMatrixV2LegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
        => await DeleteTripCostMatrixLegacyAsync(companyId, id, user, ct);

    private static void ApplyV2Values(
        TripCostMatrixLegacyProfile profile,
        SaveTripCostMatrixV2LegacyRequest request,
        DateTime effectiveFrom,
        string currency,
        string vehicleConfig,
        string operatorCat,
        string actor)
    {
        if (profile.TripCostMatrix != null)
        {
            profile.TripCostMatrix.VehicleConfiguration = vehicleConfig;
            profile.TripCostMatrix.OperatorCategory = operatorCat;
            profile.TripCostMatrix.LoadedRatePerKm = request.KmOperadorC;
            profile.TripCostMatrix.EmptyRatePerKm = request.KmOperadorV;
            profile.TripCostMatrix.LoadedRateFullPerKm = request.KmOperadorCargadoFull;
            profile.TripCostMatrix.EmptyRateFullPerKm = request.KmOperadorRetornoFull;
            profile.TripCostMatrix.Currency = currency;
            profile.TripCostMatrix.UpdatedAtUtc = DateTime.UtcNow;
            profile.TripCostMatrix.UpdatedBy = actor;
        }

        profile.OperatorLoadedKm = request.KmOperadorC;
        profile.OperatorEmptyKm = request.KmOperadorV;
        profile.HelperLoadedKm = request.KmAyudanteC;
        profile.HelperEmptyKm = request.KmAyudanteV;
        profile.YardRate = request.Patio;
        profile.LeadOperatorPercentage = request.PorcentajeOperadorTitular;
        profile.HelperOperatorPercentage = request.PorcentajeOperadorAyudante;
        profile.EffectiveFromUtc = effectiveFrom;
        profile.OperatorCostCategoryId = request.IdCategoriaOperadorCostoViaje;
        profile.OperatorLicenseType = request.TipoLicenciaOperador?.Trim() ?? string.Empty;
        profile.SalaryPerKm = request.SueldoPorKm;
        profile.IsLoaded = request.Cargado;
        profile.PaymentTariffUnitSubtype = request.SubTipoUnidadTarifaPago?.Trim() ?? string.Empty;
        profile.OperatorReturnKm = request.KmOperadorRetorno;
        profile.HelperReturnKm = request.KmAyudanteRetorno;
        profile.OperatorLoadedFullKm = request.KmOperadorCargadoFull;
        profile.OperatorReturnFullKm = request.KmOperadorRetornoFull;
        profile.HelperLoadedFullKm = request.KmAyudanteCargadoFull;
        profile.HelperReturnFullKm = request.KmAyudanteRetornoFull;
        profile.SalaryOperationType = request.TipoOperacionParaSueldo?.Trim() ?? string.Empty;
        profile.AssetType = request.TipoActivo?.Trim() ?? string.Empty;
        profile.Currency = currency;
        profile.MinKm = request.KmMinimos;
        profile.MaxKm = request.KmMaximos;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = actor;
    }

    private static TripCostMatrixV2LegacyDto MapLegacyProfileToV2Dto(
        TripCostMatrixLegacyProfile profile, string message) =>
        new(
            profile.Id,
            profile.CompanyId,
            profile.OperatorLoadedKm,
            profile.OperatorEmptyKm,
            profile.HelperLoadedKm,
            profile.HelperEmptyKm,
            profile.YardRate,
            profile.LeadOperatorPercentage,
            profile.HelperOperatorPercentage,
            profile.EffectiveFromUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            profile.OperatorCostCategoryId,
            profile.OperatorLicenseType,
            profile.SalaryPerKm,
            profile.IsLoaded,
            profile.PaymentTariffUnitSubtype,
            profile.OperatorReturnKm,
            profile.HelperReturnKm,
            profile.OperatorLoadedFullKm,
            profile.OperatorReturnFullKm,
            profile.HelperLoadedFullKm,
            profile.HelperReturnFullKm,
            profile.SalaryOperationType,
            profile.AssetType,
            profile.MinKm,
            profile.MaxKm,
            string.IsNullOrWhiteSpace(profile.Currency) ? "MXN" : profile.Currency,
            message);
}
