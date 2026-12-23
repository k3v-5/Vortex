using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    // =========================================================================
    // L704: brwcasetas.aspx (HighwayTollBoothCatalogRecords)
    // =========================================================================

    public async Task<Result<List<HighwayTollBoothItemLegacyDto>>> GetHighwayTollBoothsAsync(
        int companyId,
        string? tollBoothCode = null,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.HighwayTollBoothCatalogRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(tollBoothCode))
            {
                var term = tollBoothCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.TollBoothCode.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var term = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.Status.ToUpper() == term);
            }

            var list = await query
                .OrderBy(x => x.TollBoothName)
                .Select(x => new HighwayTollBoothItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.TollBoothCode,
                    x.TollBoothName,
                    x.HighwayName,
                    x.ConcessionaireName,
                    x.BaseTollAmount,
                    x.TagType,
                    x.Status,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<HighwayTollBoothItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<HighwayTollBoothItemLegacyDto>>.Failure($"Error al consultar casetas: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<HighwayTollBoothItemLegacyDto>> SaveHighwayTollBoothAsync(
        SaveHighwayTollBoothLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new SaveHighwayTollBoothLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<HighwayTollBoothItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            HighwayTollBoothCatalogRecord entity;
            if (request.Id > 0)
            {
                var existing = await _dbContext.HighwayTollBoothCatalogRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (existing == null)
                    return Result<HighwayTollBoothItemLegacyDto>.Failure("Caseta no encontrada.", "NOT_FOUND");

                existing.TollBoothCode = request.TollBoothCode.Trim().ToUpperInvariant();
                existing.TollBoothName = request.TollBoothName.Trim();
                existing.HighwayName = request.HighwayName.Trim();
                existing.ConcessionaireName = request.ConcessionaireName.Trim();
                existing.BaseTollAmount = request.BaseTollAmount;
                existing.TagType = request.TagType.Trim().ToUpperInvariant();
                existing.Status = request.Status.Trim().ToUpperInvariant();
                existing.Notes = request.Notes?.Trim();
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = request.User.Trim();
                entity = existing;
            }
            else
            {
                entity = new HighwayTollBoothCatalogRecord
                {
                    CompanyId = request.CompanyId,
                    TollBoothCode = request.TollBoothCode.Trim().ToUpperInvariant(),
                    TollBoothName = request.TollBoothName.Trim(),
                    HighwayName = request.HighwayName.Trim(),
                    ConcessionaireName = request.ConcessionaireName.Trim(),
                    BaseTollAmount = request.BaseTollAmount,
                    TagType = request.TagType.Trim().ToUpperInvariant(),
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                    Notes = request.Notes?.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = request.User.Trim()
                };
                _dbContext.HighwayTollBoothCatalogRecords.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new HighwayTollBoothItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.TollBoothCode,
                entity.TollBoothName,
                entity.HighwayName,
                entity.ConcessionaireName,
                entity.BaseTollAmount,
                entity.TagType,
                entity.Status,
                entity.Notes,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<HighwayTollBoothItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<HighwayTollBoothItemLegacyDto>.Failure($"Error al guardar caseta: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L709: brwcasetasiavecobradas.aspx (TollElectronicTagCrossingRecords)
    // =========================================================================

    public async Task<Result<List<TollElectronicTagCrossingItemLegacyDto>>> GetTollElectronicTagCrossingsAsync(
        int companyId,
        string? tagIdentifier = null,
        string? unitCode = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TollElectronicTagCrossingRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(tagIdentifier))
            {
                var term = tagIdentifier.Trim().ToUpperInvariant();
                query = query.Where(x => x.TagIdentifier.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(unitCode))
            {
                var term = unitCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.UnitCode.ToUpper().Contains(term));
            }

            var list = await query
                .OrderByDescending(x => x.CrossingDateUtc)
                .Select(x => new TollElectronicTagCrossingItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.TagIdentifier,
                    x.UnitCode,
                    x.CrossingDateUtc,
                    x.TollPlazaCode,
                    x.TollPlazaName,
                    x.ChargedAmount,
                    x.BalanceAfterCrossing,
                    x.CrossingStatus,
                    x.ExternalTransactionId,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<TollElectronicTagCrossingItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<TollElectronicTagCrossingItemLegacyDto>>.Failure($"Error al consultar cruces de peaje: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<TollElectronicTagCrossingItemLegacyDto>> RegisterTollElectronicTagCrossingAsync(
        RegisterTollElectronicTagCrossingLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RegisterTollElectronicTagCrossingLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<TollElectronicTagCrossingItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var entity = new TollElectronicTagCrossingRecord
            {
                CompanyId = request.CompanyId,
                TagIdentifier = request.TagIdentifier.Trim(),
                UnitCode = request.UnitCode.Trim(),
                CrossingDateUtc = request.CrossingDateUtc,
                TollPlazaCode = request.TollPlazaCode.Trim(),
                TollPlazaName = request.TollPlazaName.Trim(),
                ChargedAmount = request.ChargedAmount,
                BalanceAfterCrossing = request.BalanceAfterCrossing,
                CrossingStatus = "COBRADO",
                ExternalTransactionId = request.ExternalTransactionId?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _dbContext.TollElectronicTagCrossingRecords.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new TollElectronicTagCrossingItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.TagIdentifier,
                entity.UnitCode,
                entity.CrossingDateUtc,
                entity.TollPlazaCode,
                entity.TollPlazaName,
                entity.ChargedAmount,
                entity.BalanceAfterCrossing,
                entity.CrossingStatus,
                entity.ExternalTransactionId,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<TollElectronicTagCrossingItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<TollElectronicTagCrossingItemLegacyDto>.Failure($"Error al registrar cruce de peaje: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
