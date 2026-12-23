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
    public async Task<Result<IReadOnlyList<PayrollPeriodicityLegacyDto>>> ListPeriodicitiesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollPeriodicityLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var rows = await _context.PayrollPeriodicityLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Codigo)
            .Select(x => MapPeriodicityDto(x, "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollPeriodicityLegacyDto>>.Success(rows);
    }

    public async Task<Result<PayrollPeriodicityLegacyDto>> GetPeriodicityByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollPeriodicityLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollPeriodicityLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<PayrollPeriodicityLegacyDto>.Failure("Periodicidad de nómina no encontrada.", "NOT_FOUND");

        return Result<PayrollPeriodicityLegacyDto>.Success(MapPeriodicityDto(entity, "OK"));
    }

    public async Task<Result<PayrollPeriodicityLegacyDto>> SavePeriodicityLegacyAsync(
        SavePayrollPeriodicityLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollPeriodicityLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Codigo) || string.IsNullOrWhiteSpace(request.Nombre))
            return Result<PayrollPeriodicityLegacyDto>.Failure("Código y nombre de periodicidad son requeridos.", "VALIDATION_ERROR");

        if (request.InicioVigencia.HasValue && request.FinVigencia.HasValue
            && request.FinVigencia.Value.Date < request.InicioVigencia.Value.Date)
        {
            return Result<PayrollPeriodicityLegacyDto>.Failure("La fecha fin de vigencia no puede ser menor a la fecha de inicio.", "VALIDATION_ERROR");
        }

        var code = request.Codigo.Trim();
        bool duplicate = await _context.PayrollPeriodicityLegacyRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Id != request.Id && x.Codigo.ToUpper() == code.ToUpper(), ct);

        if (duplicate)
            return Result<PayrollPeriodicityLegacyDto>.Failure("Ya existe una periodicidad con el código especificado.", "DUPLICATE_CODE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollPeriodicityLegacyRecord entity;

        if (request.Id > 0)
        {
            var existing = await _context.PayrollPeriodicityLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<PayrollPeriodicityLegacyDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.", "NOT_FOUND");

            existing.Codigo = code;
            existing.Nombre = request.Nombre.Trim();
            existing.InicioVigencia = request.InicioVigencia;
            existing.FinVigencia = request.FinVigencia;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PayrollPeriodicityLegacyRecord
            {
                CompanyId = request.CompanyId,
                Codigo = code,
                Nombre = request.Nombre.Trim(),
                InicioVigencia = request.InicioVigencia,
                FinVigencia = request.FinVigencia,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollPeriodicityLegacyRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PayrollPeriodicityLegacyDto>.Success(MapPeriodicityDto(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeletePeriodicityLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollPeriodicityLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha elimnado el registro.");
    }

    private static PayrollPeriodicityLegacyDto MapPeriodicityDto(PayrollPeriodicityLegacyRecord entity, string message) =>
        new(entity.Id, entity.CompanyId, entity.Codigo, entity.Nombre, entity.InicioVigencia, entity.FinVigencia, message);
}
