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

public partial class TreasuryService
{
    // =========================================================================
    // L710: brwcatalogocuentassat.aspx (SatAccountCatalogRecords)
    // =========================================================================

    public async Task<Result<List<SatAccountCatalogItemLegacyDto>>> GetSatAccountCatalogAsync(
        int companyId,
        string? filter = null,
        string? status = "ACTIVA",
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<SatAccountCatalogItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _context.SatAccountCatalogRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                var statusNorm = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.Status.ToUpper() == statusNorm);
            }

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var term = filter.Trim().ToUpperInvariant();
                query = query.Where(x =>
                    x.Id.ToString().Contains(term) ||
                    x.GroupingCode.ToUpper().Contains(term) ||
                    x.AccountName.ToUpper().Contains(term) ||
                    x.AccountType.ToUpper().Contains(term));
            }

            var entities = await query
                .OrderBy(x => x.GroupingCode)
                .ToListAsync(ct);

            var list = entities.Select(MapSatAccountDto).ToList();
            return Result<List<SatAccountCatalogItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<SatAccountCatalogItemLegacyDto>>.Failure(
                $"Error al consultar catálogo de cuentas SAT: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<SatAccountCatalogItemLegacyDto>> SaveSatAccountCatalogAsync(
        SaveSatAccountCatalogLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SaveSatAccountCatalogLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<SatAccountCatalogItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var code = request.GroupingCode.Trim().ToUpperInvariant();
            bool duplicate = await _context.SatAccountCatalogRecords
                .AsNoTracking()
                .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id != request.Id && x.GroupingCode.ToUpper() == code, ct);

            if (duplicate)
                return Result<SatAccountCatalogItemLegacyDto>.Failure($"El código agrupador SAT '{code}' ya existe.", "DUPLICATE_CODE");

            var now = DateTime.UtcNow;
            var actor = request.User.Trim();
            SatAccountCatalogRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _context.SatAccountCatalogRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<SatAccountCatalogItemLegacyDto>.Failure("Cuenta SAT no encontrada.", "NOT_FOUND");
            }
            else
            {
                entity = new SatAccountCatalogRecord
                {
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _context.SatAccountCatalogRecords.Add(entity);
            }

            entity.AccountType = (request.AccountType ?? string.Empty).Trim().ToUpperInvariant();
            entity.AccountSubType = (request.AccountSubType ?? string.Empty).Trim().ToUpperInvariant();
            entity.GroupingCode = code;
            entity.AccountName = request.AccountName.Trim();
            entity.AccountLevel = request.AccountLevel;
            entity.ParentAccountId = request.ParentAccountId;
            entity.RubroId = request.RubroId;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVA" : request.Status.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;

            await _context.SaveChangesAsync(ct);
            return Result<SatAccountCatalogItemLegacyDto>.Success(MapSatAccountDto(entity));
        }
        catch (Exception ex)
        {
            return Result<SatAccountCatalogItemLegacyDto>.Failure(
                $"Error al guardar cuenta agrupadora SAT: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static SatAccountCatalogItemLegacyDto MapSatAccountDto(SatAccountCatalogRecord x) => new(
        x.Id, x.CompanyId, x.AccountType, x.AccountSubType, x.GroupingCode, x.AccountName,
        x.AccountLevel, x.ParentAccountId, x.RubroId, x.Status, x.CreatedAtUtc, x.CreatedBy);
}
