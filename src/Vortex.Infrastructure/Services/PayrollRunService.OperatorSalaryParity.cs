using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollRunService
{
    private static readonly string[] LegacyDateFormats = { "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy" };

    public async Task<Result<IReadOnlyList<OperatorSalaryClassificationTierDto>>> GetOperatorSalaryClassificationTiersAsync(
        int companyId,
        int? tabulatorId = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.OperatorSalaryClassificationTiers
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (tabulatorId.HasValue && tabulatorId.Value > 0)
            query = query.Where(t => t.TabulatorId == tabulatorId.Value);

        var list = await query
            .OrderBy(t => t.TabulatorName)
            .ThenBy(t => t.CategoryName)
            .ThenBy(t => t.StartKm)
            .Select(t => MapTierToDto(t, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<OperatorSalaryClassificationTierDto>>.Success(list);
    }

    public async Task<Result<OperatorSalaryClassificationTierDto>> CreateOperatorSalaryClassificationTierAsync(
        int companyId,
        CreateOperatorSalaryClassificationTierRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.TabulatorName))
            return Result<OperatorSalaryClassificationTierDto>.Failure("El nombre del tabulador es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.CategoryName))
            return Result<OperatorSalaryClassificationTierDto>.Failure("El nombre de la categoría es obligatorio.");

        if (request.EndKm < request.StartKm)
            return Result<OperatorSalaryClassificationTierDto>.Failure("El kilometraje final debe ser mayor o igual al inicial.");

        DateTime effectiveDate;
        if (request.EffectiveFromDate.HasValue)
        {
            effectiveDate = request.EffectiveFromDate.Value.Date;
        }
        else if (!DateTime.TryParseExact(
            request.EffectiveFromDateText?.Trim(),
            LegacyDateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out effectiveDate))
        {
            return Result<OperatorSalaryClassificationTierDto>.Failure("Fecha a partir de inválida.");
        }

        var tabName = request.TabulatorName.Trim();
        var catName = request.CategoryName.Trim();
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var overlapExists = await _dbContext.OperatorSalaryClassificationTiers
            .AnyAsync(t => t.CompanyId == companyId
                && !t.IsDeleted
                && t.TabulatorId == request.TabulatorId
                && t.CategoryName == catName
                && t.EffectiveFromDate == effectiveDate
                && t.StartKm <= request.EndKm
                && t.EndKm >= request.StartKm, ct);

        if (overlapExists)
            return Result<OperatorSalaryClassificationTierDto>.Failure(
                "Ya existe un rango de kilometraje traslapado para la categoría y tabulador.");

        var entity = new OperatorSalaryClassificationTier
        {
            CompanyId = companyId,
            TabulatorId = request.TabulatorId,
            TabulatorName = tabName,
            CategoryName = catName,
            EffectiveFromDate = effectiveDate,
            StartKm = request.StartKm,
            EndKm = request.EndKm,
            OperatorLoadedKmRate = request.OperatorLoadedKmRate,
            OperatorEmptyKmRate = request.OperatorEmptyKmRate,
            HelperLoadedKmRate = request.HelperLoadedKmRate,
            HelperEmptyKmRate = request.HelperEmptyKmRate,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = performer
        };

        _dbContext.OperatorSalaryClassificationTiers.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<OperatorSalaryClassificationTierDto>.Success(
            MapTierToDto(entity, "Registro Guardado Exitosamente"));
    }

    public async Task<Result<string>> DeleteOperatorSalaryClassificationTierAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default)
    {
        var existing = await _dbContext.OperatorSalaryClassificationTiers
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Error, favor de contactar a soporte");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado Exitosamente");
    }

    private static OperatorSalaryClassificationTierDto MapTierToDto(OperatorSalaryClassificationTier t, string message) =>
        new(
            t.Id,
            t.CompanyId,
            t.TabulatorId,
            t.TabulatorName,
            t.CategoryName,
            t.EffectiveFromDate,
            t.StartKm,
            t.EndKm,
            t.OperatorLoadedKmRate,
            t.OperatorEmptyKmRate,
            t.HelperLoadedKmRate,
            t.HelperEmptyKmRate,
            t.IsActive,
            message);
}
