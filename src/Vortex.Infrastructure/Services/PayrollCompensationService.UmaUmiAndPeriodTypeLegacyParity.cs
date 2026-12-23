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
    // ─── abcNominaUMA.aspx (L376) ───

    public async Task<Result<IReadOnlyList<PayrollUmaLegacyDto>>> ListUmaLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollUmaLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollUmaLegacyRecords
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted)
            .OrderByDescending(x => x.FechaInicio)
            .Select(x => new PayrollUmaLegacyDto(x.Id, x.FechaInicio, x.Valor, x.CompanyId, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollUmaLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollUmaLegacyDto>> GetUmaByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollUmaLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollUmaLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => (x.CompanyId == companyId || x.CompanyId == 0) && x.Id == id && !x.IsDeleted, ct);

        return entity == null
            ? Result<PayrollUmaLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollUmaLegacyDto>.Success(new PayrollUmaLegacyDto(entity.Id, entity.FechaInicio, entity.Valor, entity.CompanyId, null));
    }

    public async Task<Result<PayrollUmaLegacyDto>> SaveUmaLegacyAsync(
        SavePayrollUmaLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollUmaLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.FechaInicio == default || request.Valor <= 0m)
            return Result<PayrollUmaLegacyDto>.Failure(
                "No se pudo guardado el registro, por favor contacte a soporte.", "INVALID_UMA_DATA");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollUmaLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollUmaLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollUmaLegacyDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollUmaLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            await _context.PayrollUmaLegacyRecords.AddAsync(entity, ct);
        }

        entity.FechaInicio = request.FechaInicio.Date;
        entity.Valor = request.Valor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollUmaLegacyDto>.Success(new PayrollUmaLegacyDto(
            entity.Id, entity.FechaInicio, entity.Valor, entity.CompanyId, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteUmaLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollUmaLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    // ─── abcNominaUMIInfonavit.aspx (L377) ───

    public async Task<Result<IReadOnlyList<PayrollUmiInfonavitLegacyDto>>> ListUmiInfonavitLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollUmiInfonavitLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollUmiInfonavitLegacyRecords
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted)
            .OrderByDescending(x => x.FechaInicio)
            .Select(x => new PayrollUmiInfonavitLegacyDto(x.Id, x.FechaInicio, x.Valor, x.CompanyId, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollUmiInfonavitLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollUmiInfonavitLegacyDto>> GetUmiInfonavitByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollUmiInfonavitLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollUmiInfonavitLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => (x.CompanyId == companyId || x.CompanyId == 0) && x.Id == id && !x.IsDeleted, ct);

        return entity == null
            ? Result<PayrollUmiInfonavitLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollUmiInfonavitLegacyDto>.Success(new PayrollUmiInfonavitLegacyDto(entity.Id, entity.FechaInicio, entity.Valor, entity.CompanyId, null));
    }

    public async Task<Result<PayrollUmiInfonavitLegacyDto>> SaveUmiInfonavitLegacyAsync(
        SavePayrollUmiInfonavitLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollUmiInfonavitLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.FechaInicio == default || request.Valor <= 0m)
            return Result<PayrollUmiInfonavitLegacyDto>.Failure(
                "No se pudo guardado el registro, por favor contacte a soporte.", "INVALID_UMI_DATA");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollUmiInfonavitLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollUmiInfonavitLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollUmiInfonavitLegacyDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollUmiInfonavitLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            await _context.PayrollUmiInfonavitLegacyRecords.AddAsync(entity, ct);
        }

        entity.FechaInicio = request.FechaInicio.Date;
        entity.Valor = request.Valor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollUmiInfonavitLegacyDto>.Success(new PayrollUmiInfonavitLegacyDto(
            entity.Id, entity.FechaInicio, entity.Valor, entity.CompanyId, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteUmiInfonavitLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollUmiInfonavitLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    // ─── abcNominaTipoPeriodo.aspx (L375) ───

    public async Task<Result<IReadOnlyList<PayrollPeriodTypeCatalogLegacyDto>>> ListPeriodTypeCatalogsLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollPeriodTypeCatalogLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollPeriodTypeCatalogLegacyRecords
            .AsNoTracking()
            .Where(x => (x.CompanyId == companyId || x.CompanyId == 0) && !x.IsDeleted)
            .OrderBy(x => x.Nombre)
            .Select(x => new PayrollPeriodTypeCatalogLegacyDto(
                x.Id, x.Nombre, x.FechaEjercicio, x.Diasperiodo, x.Diaspago, x.PeriodoDeTrabajo,
                x.Proporciondelos7Dias, x.DiaDePago, x.IdNominaPeriodicidadDePago, x.CompanyId, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollPeriodTypeCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollPeriodTypeCatalogLegacyDto>> GetPeriodTypeCatalogByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollPeriodTypeCatalogLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollPeriodTypeCatalogLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => (x.CompanyId == companyId || x.CompanyId == 0) && x.Id == id && !x.IsDeleted, ct);

        return entity == null
            ? Result<PayrollPeriodTypeCatalogLegacyDto>.Failure("Registro no encontrado.", "NOT_FOUND")
            : Result<PayrollPeriodTypeCatalogLegacyDto>.Success(new PayrollPeriodTypeCatalogLegacyDto(
                entity.Id, entity.Nombre, entity.FechaEjercicio, entity.Diasperiodo, entity.Diaspago, entity.PeriodoDeTrabajo,
                entity.Proporciondelos7Dias, entity.DiaDePago, entity.IdNominaPeriodicidadDePago, entity.CompanyId, null));
    }

    public async Task<Result<PayrollPeriodTypeCatalogLegacyDto>> SavePeriodTypeCatalogLegacyAsync(
        SavePayrollPeriodTypeCatalogLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollPeriodTypeCatalogLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Nombre) || request.Diasperiodo <= 0 || request.Diaspago <= 0)
            return Result<PayrollPeriodTypeCatalogLegacyDto>.Failure(
                "No se pudo guardado el registro, por favor contacte a soporte.", "INVALID_PERIOD_TYPE_DATA");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollPeriodTypeCatalogLegacyRecord? entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollPeriodTypeCatalogLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (entity == null)
                return Result<PayrollPeriodTypeCatalogLegacyDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.", "NOT_FOUND");
        }
        else
        {
            entity = new PayrollPeriodTypeCatalogLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            await _context.PayrollPeriodTypeCatalogLegacyRecords.AddAsync(entity, ct);
        }

        entity.Nombre = request.Nombre.Trim();
        entity.FechaEjercicio = request.FechaEjercicio == default ? DateTime.UtcNow.Date : request.FechaEjercicio.Date;
        entity.Diasperiodo = request.Diasperiodo;
        entity.Diaspago = request.Diaspago;
        entity.PeriodoDeTrabajo = request.PeriodoDeTrabajo;
        entity.Proporciondelos7Dias = request.Proporciondelos7Dias;
        entity.DiaDePago = request.DiaDePago;
        entity.IdNominaPeriodicidadDePago = request.IdNominaPeriodicidadDePago;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollPeriodTypeCatalogLegacyDto>.Success(new PayrollPeriodTypeCatalogLegacyDto(
            entity.Id, entity.Nombre, entity.FechaEjercicio, entity.Diasperiodo, entity.Diaspago, entity.PeriodoDeTrabajo,
            entity.Proporciondelos7Dias, entity.DiaDePago, entity.IdNominaPeriodicidadDePago, entity.CompanyId, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeletePeriodTypeCatalogLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollPeriodTypeCatalogLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }
}
