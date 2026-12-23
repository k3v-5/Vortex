using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    // ─── abcSalarioMinimo.aspx (L463) ───

    public async Task<Result<IReadOnlyList<MinimumWageScheduleLegacyDto>>> ListSimpleMinimumWagesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MinimumWageScheduleLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var list = await _context.MinimumWageScheduleLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.EffectiveDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new MinimumWageScheduleLegacyDto(x.Id, x.CompanyId, x.EffectiveDate, x.DailyAmount, x.Notes))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MinimumWageScheduleLegacyDto>>.Success(list);
    }

    public async Task<Result<MinimumWageScheduleLegacyDto>> GetSimpleMinimumWageByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MinimumWageScheduleLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await _context.MinimumWageScheduleLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        return item == null
            ? Result<MinimumWageScheduleLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<MinimumWageScheduleLegacyDto>.Success(
                new MinimumWageScheduleLegacyDto(item.Id, item.CompanyId, item.EffectiveDate, item.DailyAmount, item.Notes));
    }

    public async Task<Result<MinimumWageSaveLegacyResultDto>> SaveSimpleMinimumWageLegacyAsync(
        int companyId,
        SaveMinimumWageScheduleLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MinimumWageSaveLegacyResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.Fecha == default)
            return Result<MinimumWageSaveLegacyResultDto>.Failure("La fecha del salario mínimo es obligatoria.", "INVALID_DATE");

        if (request.Importe <= 0m)
            return Result<MinimumWageSaveLegacyResultDto>.Failure("El importe del salario mínimo debe ser mayor a cero.", "INVALID_AMOUNT");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        MinimumWageScheduleLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.MinimumWageScheduleLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<MinimumWageSaveLegacyResultDto>.Failure("Registro no encontrado.", "NOT_FOUND");
        }
        else
        {
            entity = new MinimumWageScheduleLegacyRecord
            {
                CompanyId = companyId,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.MinimumWageScheduleLegacyRecords.Add(entity);
        }

        entity.EffectiveDate = request.Fecha.Date;
        entity.DailyAmount = request.Importe;
        entity.Notes = request.Notes?.Trim() ?? string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var dto = new MinimumWageScheduleLegacyDto(entity.Id, entity.CompanyId, entity.EffectiveDate, entity.DailyAmount, entity.Notes);
        return Result<MinimumWageSaveLegacyResultDto>.Success(
            new MinimumWageSaveLegacyResultDto(entity.Id, "Salario Mínimo Guardado Correctamente", dto));
    }

    public async Task<Result<string>> DeleteSimpleMinimumWageLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.MinimumWageScheduleLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Registro no encontrado.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Salario Mínimo Eliminado Correctamente");
    }
}
