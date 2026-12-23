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
    public async Task<Result<TripCostMatrixLegacyDto?>> GetTop1TripCostMatrixLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        var profile = await _dbContext.TripCostMatrixLegacyProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.EffectiveFromUtc)
            .ThenByDescending(p => p.Id)
            .FirstOrDefaultAsync(ct);

        if (profile == null)
        {
            return Result<TripCostMatrixLegacyDto?>.Success(null);
        }

        return Result<TripCostMatrixLegacyDto?>.Success(MapLegacyProfileToDto(profile, string.Empty));
    }

    public async Task<Result<List<TripCostMatrixLegacyDto>>> ListTripCostMatricesLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        var profiles = await _dbContext.TripCostMatrixLegacyProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.EffectiveFromUtc)
            .ThenByDescending(p => p.Id)
            .ToListAsync(ct);

        var items = profiles.Select(p => MapLegacyProfileToDto(p, string.Empty)).ToList();
        return Result<List<TripCostMatrixLegacyDto>>.Success(items);
    }

    public async Task<Result<TripCostMatrixLegacyDto>> SaveTripCostMatrixLegacyAsync(
        int companyId, SaveTripCostMatrixLegacyRequest request, string user, CancellationToken ct = default)
    {
        if (!TryParseTripCostDate(request.FechaApartirDe, out var effectiveFrom))
        {
            return Result<TripCostMatrixLegacyDto>.Failure(
                "El campo fecha \"a partir de:\" es obligatorio. Se debe de capturar una fecha valida");
        }

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        var matrix = new TripCostMatrix
        {
            CompanyId = companyId,
            VehicleConfiguration = string.IsNullOrWhiteSpace(request.SubTipoUnidadTarifaPago)
                ? "STANDARD"
                : request.SubTipoUnidadTarifaPago.Trim(),
            OperatorCategory = request.IdCategoriaOperadorCostoViaje?.ToString(CultureInfo.InvariantCulture) ?? "GENERAL",
            LoadedRatePerKm = request.KmOperadorC,
            EmptyRatePerKm = request.KmOperadorV,
            LoadedRateFullPerKm = request.KmOperadorCargadoFull,
            EmptyRateFullPerKm = request.KmOperadorRetornoFull,
            Currency = "MXN",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        var profile = new TripCostMatrixLegacyProfile
        {
            CompanyId = companyId,
            TripCostMatrix = matrix,
            OperatorLoadedKm = request.KmOperadorC,
            OperatorEmptyKm = request.KmOperadorV,
            HelperLoadedKm = request.KmAyudanteC,
            HelperEmptyKm = request.KmAyudanteV,
            YardRate = request.Patio,
            LeadOperatorPercentage = request.PorcentajeOperadorTitular,
            HelperOperatorPercentage = request.PorcentajeOperadorAyudante,
            EffectiveFromUtc = effectiveFrom,
            OperatorCostCategoryId = request.IdCategoriaOperadorCostoViaje,
            OperatorLicenseType = request.TipoLicenciaOperador?.Trim() ?? string.Empty,
            SalaryPerKm = request.SueldoPorKm,
            IsLoaded = request.Cargado,
            PaymentTariffUnitSubtype = request.SubTipoUnidadTarifaPago?.Trim() ?? string.Empty,
            OperatorOutboundKm = request.KmOperadorIda,
            OperatorReturnKm = request.KmOperadorRetorno,
            HelperOutboundKm = request.KmAyudanteIda,
            HelperReturnKm = request.KmAyudanteRetorno,
            OperatorLoadedFullKm = request.KmOperadorCargadoFull,
            OperatorReturnFullKm = request.KmOperadorRetornoFull,
            HelperLoadedFullKm = request.KmAyudanteCargadoFull,
            HelperReturnFullKm = request.KmAyudanteRetornoFull,
            SalaryOperationType = request.TipoOperacionParaSueldo?.Trim() ?? string.Empty,
            AssetType = request.TipoActivo?.Trim() ?? string.Empty,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.TripCostMatrices.Add(matrix);
        _dbContext.TripCostMatrixLegacyProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripCostMatrixLegacyDto>.Success(MapLegacyProfileToDto(profile, "Guardado Correctamente"));
    }

    public async Task<Result<string>> DeleteTripCostMatrixLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        var profile = await _dbContext.TripCostMatrixLegacyProfiles
            .Include(p => p.TripCostMatrix)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (profile == null)
        {
            return Result<string>.Failure("No se pudo eliminar el registro, intente de nuevo mas tarde o contacte a soporte.");
        }

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        profile.IsDeleted = true;
        profile.DeletedAtUtc = now;
        profile.DeletedBy = actor;
        profile.Status = "INACTIVO";

        if (profile.TripCostMatrix != null)
        {
            profile.TripCostMatrix.IsDeleted = true;
            profile.TripCostMatrix.DeletedAtUtc = now;
            profile.TripCostMatrix.DeletedBy = actor;
            profile.TripCostMatrix.Status = "INACTIVO";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente.");
    }

    private static TripCostMatrixLegacyDto MapLegacyProfileToDto(TripCostMatrixLegacyProfile profile, string message) =>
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
            profile.OperatorOutboundKm,
            profile.OperatorReturnKm,
            profile.HelperOutboundKm,
            profile.HelperReturnKm,
            profile.OperatorLoadedFullKm,
            profile.OperatorReturnFullKm,
            profile.HelperLoadedFullKm,
            profile.HelperReturnFullKm,
            profile.SalaryOperationType,
            profile.AssetType,
            message);

    private static bool TryParseTripCostDate(string? value, out DateTime parsed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            parsed = default;
            return false;
        }

        string[] formats =
        [
            "dd/MM/yyyy",
            "d/M/yyyy",
            "yyyy-MM-dd",
            "MM/dd/yyyy",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ssZ"
        ];

        if (DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed))
        {
            return true;
        }

        return DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed);
    }
}
