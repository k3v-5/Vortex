using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed class SatCfdiUseLegacyService : ISatCfdiUseLegacyService
{
    private readonly VortexDbContext _db;
    private readonly ILogger<SatCfdiUseLegacyService> _logger;
    private readonly IValidator<SaveSatCfdiUseLegacyRequest> _validator;

    public SatCfdiUseLegacyService(
        VortexDbContext db,
        ILogger<SatCfdiUseLegacyService> logger,
        IValidator<SaveSatCfdiUseLegacyRequest> validator)
    {
        _db = db;
        _logger = logger;
        _validator = validator;
    }

    public async Task<Result<IReadOnlyList<SatCfdiUseLegacyDto>>> ListAsync(
        int companyId,
        string? search,
        string? status,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SatCfdiUseLegacyDto>>.Failure("Empresa requerida.", "VALIDATION");

        var query = _db.SatCfdiUseCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x => x.SatCode.ToUpper().Contains(term) || x.SatDescription.ToUpper().Contains(term));
        }

        var rows = await query
            .OrderBy(x => x.SatCode)
            .ToListAsync(ct);

        var items = rows.Select(MapToDto).ToList();
        return Result<IReadOnlyList<SatCfdiUseLegacyDto>>.Success(items);
    }

    public async Task<Result<SatCfdiUseLegacyDto>> GetByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SatCfdiUseLegacyDto>.Failure("Empresa requerida.", "VALIDATION");

        var entity = await _db.SatCfdiUseCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<SatCfdiUseLegacyDto>.Failure("Uso de CFDI no encontrado.", "NOT_FOUND");

        return Result<SatCfdiUseLegacyDto>.Success(MapToDto(entity));
    }

    public async Task<Result<SatCfdiUseLegacyDto>> SaveAsync(SaveSatCfdiUseLegacyRequest request, CancellationToken ct = default)
    {
        var vr = await _validator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<SatCfdiUseLegacyDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var code = request.SatCode.Trim().ToUpperInvariant();
        var desc = request.SatDescription.Trim();
        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();

        var existingCode = await _db.SatCfdiUseCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.SatCode == code && x.Id != request.Id, ct);

        if (existingCode != null && !existingCode.IsDeleted)
            return Result<SatCfdiUseLegacyDto>.Failure($"El código SAT '{code}' ya existe para la empresa.", "CONFLICT");

        SatCfdiUseCatalogRecord entity;
        if (request.Id > 0)
        {
            var found = await _db.SatCfdiUseCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);

            if (found == null)
                return Result<SatCfdiUseLegacyDto>.Failure("Uso de CFDI no encontrado.", "NOT_FOUND");

            entity = found;
            entity.SatCode = code;
            entity.SatDescription = desc;
            entity.AppliesNaturalPerson = request.AppliesNaturalPerson;
            entity.AppliesLegalEntity = request.AppliesLegalEntity;
            entity.EffectiveStartDateUtc = request.EffectiveStartDateUtc;
            entity.EffectiveEndDateUtc = request.EffectiveEndDateUtc;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else if (existingCode != null && existingCode.IsDeleted)
        {
            entity = existingCode;
            entity.IsDeleted = false;
            entity.DeletedAtUtc = null;
            entity.DeletedBy = null;
            entity.Status = "ACTIVO";
            entity.SatDescription = desc;
            entity.AppliesNaturalPerson = request.AppliesNaturalPerson;
            entity.AppliesLegalEntity = request.AppliesLegalEntity;
            entity.EffectiveStartDateUtc = request.EffectiveStartDateUtc;
            entity.EffectiveEndDateUtc = request.EffectiveEndDateUtc;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new SatCfdiUseCatalogRecord
            {
                CompanyId = request.CompanyId,
                SatCode = code,
                SatDescription = desc,
                AppliesNaturalPerson = request.AppliesNaturalPerson,
                AppliesLegalEntity = request.AppliesLegalEntity,
                EffectiveStartDateUtc = request.EffectiveStartDateUtc,
                EffectiveEndDateUtc = request.EffectiveEndDateUtc,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.SatCfdiUseCatalogRecords.Add(entity);
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Saved SAT CFDI Use {SatCode} for company {CompanyId}", entity.SatCode, entity.CompanyId);
        return Result<SatCfdiUseLegacyDto>.Success(MapToDto(entity));
    }

    public async Task<Result<bool>> DeleteAsync(int companyId, int id, string actorUser, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<bool>.Failure("Empresa requerida.", "VALIDATION");

        var entity = await _db.SatCfdiUseCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<bool>.Failure("Uso de CFDI no encontrado.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();

        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static SatCfdiUseLegacyDto MapToDto(SatCfdiUseCatalogRecord x) => new(
        x.Id,
        x.CompanyId,
        x.SatCode,
        x.SatDescription,
        x.AppliesNaturalPerson,
        x.AppliesLegalEntity,
        x.EffectiveStartDateUtc,
        x.EffectiveEndDateUtc,
        x.Status);
}
