using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollIncidentsService
{
    public async Task<Result<bool>> ValidateIndividualDateAmountAsync(
        ValidateIndividualBonusAmountRequest request,
        CancellationToken ct = default)
    {
        if (request.FechaInicio == null || request.FechaFin == null || request.ImporteTotal <= 0m)
            return Result<bool>.Success(true);

        if (request.FechaFin.Value.Date < request.FechaInicio.Value.Date)
        {
            return Result<bool>.Failure(
                "El número de semanas por el importe no corresponde con el importe total registrado, favor de verificarlo",
                "INVALID_DATE_RANGE");
        }

        int rawDays = (request.FechaFin.Value.Date - request.FechaInicio.Value.Date).Days;
        int weeks = (rawDays >= 7 && rawDays % 7 == 0)
            ? rawDays / 7
            : Math.Max(1, (int)Math.Ceiling((rawDays + 1) / 7.0m));

        decimal expectedTotal = decimal.Round(weeks * request.Importe, 2, MidpointRounding.AwayFromZero);
        if (expectedTotal != decimal.Round(request.ImporteTotal, 2, MidpointRounding.AwayFromZero))
        {
            return Result<bool>.Failure(
                "El número de semanas por el importe no corresponde con el importe total registrado, favor de verificarlo",
                "AMOUNT_WEEKS_MISMATCH");
        }

        return await Task.FromResult(Result<bool>.Success(true));
    }

    public async Task<Result<IndividualBonusDeductionLegacyDto>> GetIndividualBonusDeductionByIdLegacyAsync(
        int companyId,
        int id,
        int tipo,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IndividualBonusDeductionLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollIndividualBonusDeductionLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && (tipo <= 0 || x.Tipo == tipo), ct);

        if (entity == null)
            return Result<IndividualBonusDeductionLegacyDto>.Failure("Registro de bono o descuento individual no encontrado.", "NOT_FOUND");

        return Result<IndividualBonusDeductionLegacyDto>.Success(MapIndividualLegacyDto(entity, "OK"));
    }

    public async Task<Result<IndividualBonusDeductionLegacyDto>> SaveIndividualBonusDeductionLegacyAsync(
        SaveIndividualBonusDeductionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IndividualBonusDeductionLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.ByPeriod && request.IdPeriodo <= 0)
        {
            return Result<IndividualBonusDeductionLegacyDto>.Failure(
                "Debe seleccionar un periodo para poder continuar.",
                "MISSING_PERIOD");
        }

        if (!request.ByPeriod && (request.FechaInicio == null || request.FechaFin == null))
        {
            return Result<IndividualBonusDeductionLegacyDto>.Failure(
                "Debe seleccionar fecha inicio y fecha fin para poder continuar.",
                "MISSING_DATE_RANGE");
        }

        if (!request.ByPeriod)
        {
            var amountCheck = await ValidateIndividualDateAmountAsync(
                new ValidateIndividualBonusAmountRequest(request.FechaInicio, request.FechaFin, request.Importe, request.ImporteTotal),
                ct);
            if (!amountCheck.IsSuccess)
                return Result<IndividualBonusDeductionLegacyDto>.Failure(amountCheck.Error, amountCheck.ErrorCode);
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollIndividualBonusDeductionLegacyRecord entity;

        if (request.Id > 0)
        {
            var existing = await _context.PayrollIndividualBonusDeductionLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
            {
                return Result<IndividualBonusDeductionLegacyDto>.Failure(
                    "No se pudo guardar el registro, por favor contacte a soporte.",
                    "NOT_FOUND");
            }

            existing.IdTrabajador = request.IdTrabajador;
            existing.IdPeriodo = request.ByPeriod ? request.IdPeriodo : 0;
            existing.IdNominaDeduccionEmpresa = request.IdNominaDeduccionEmpresa;
            existing.ConceptoNomina = request.ConceptoNomina?.Trim();
            existing.Observaciones = request.Observaciones?.Trim();
            existing.Importe = request.Importe;
            existing.ImporteTotal = request.ImporteTotal;
            existing.Tipo = request.Tipo;
            existing.TipoOriginal = request.TipoOriginal ?? request.Tipo;
            existing.FechaInicio = request.ByPeriod ? null : request.FechaInicio;
            existing.FechaFin = request.ByPeriod ? null : request.FechaFin;
            existing.IdCuentaContable = request.IdCuentaContable;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PayrollIndividualBonusDeductionLegacyRecord
            {
                CompanyId = request.CompanyId,
                IdTrabajador = request.IdTrabajador,
                IdPeriodo = request.ByPeriod ? request.IdPeriodo : 0,
                IdNominaDeduccionEmpresa = request.IdNominaDeduccionEmpresa,
                ConceptoNomina = request.ConceptoNomina?.Trim(),
                Observaciones = request.Observaciones?.Trim(),
                Importe = request.Importe,
                ImporteTotal = request.ImporteTotal,
                Tipo = request.Tipo,
                TipoOriginal = request.TipoOriginal ?? request.Tipo,
                TipoAgregado = "MANUAL",
                FechaInicio = request.ByPeriod ? null : request.FechaInicio,
                FechaFin = request.ByPeriod ? null : request.FechaFin,
                IdCuentaContable = request.IdCuentaContable,
                Estatus = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollIndividualBonusDeductionLegacyRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<IndividualBonusDeductionLegacyDto>.Success(MapIndividualLegacyDto(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> SuspendOrReactivateIndividualBonusDeductionLegacyAsync(
        int companyId,
        int id,
        int employeeId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollIndividualBonusDeductionLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && (employeeId <= 0 || x.IdTrabajador == employeeId), ct);

        if (entity == null)
        {
            return Result<string>.Failure(
                "No se pudo Suspender/Reactivar el Concepto, por favor contacte a soporte",
                "NOT_FOUND");
        }

        entity.Estatus = entity.Estatus == "SUSPENDIDO" ? "ACTIVO" : "SUSPENDIDO";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se Suspendió/Reactivo correctamente");
    }

    public async Task<Result<IndividualBonusDeductionLegacyDto>> UpdateIndividualBonusAccountLegacyAsync(
        UpdateIndividualBonusAccountRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IndividualBonusDeductionLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollIndividualBonusDeductionLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted && (request.Tipo <= 0 || x.Tipo == request.Tipo), ct);

        if (entity == null)
        {
            return Result<IndividualBonusDeductionLegacyDto>.Failure(
                "No se pudo guardar el registro, por favor contacte a soporte.",
                "NOT_FOUND");
        }

        entity.IdCuentaContable = request.IdCuentaContable;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<IndividualBonusDeductionLegacyDto>.Success(MapIndividualLegacyDto(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteIndividualBonusDeductionLegacyAsync(
        int companyId,
        int id,
        int tipo,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollIndividualBonusDeductionLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && (tipo <= 0 || x.Tipo == tipo), ct);

        if (entity == null)
        {
            return Result<string>.Failure(
                "No se pudo eliminar el Concepto, por favor contacte a soporte",
                "NOT_FOUND");
        }

        entity.IsDeleted = true;
        entity.Estatus = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se eliminó correctamente");
    }

    private static IndividualBonusDeductionLegacyDto MapIndividualLegacyDto(PayrollIndividualBonusDeductionLegacyRecord e, string message)
        => new(
            e.Id, e.CompanyId, e.IdTrabajador, e.IdPeriodo, e.IdNominaDeduccionEmpresa,
            e.ConceptoNomina, e.Tipo, e.TipoOriginal, e.TipoAgregado,
            e.FechaInicio, e.FechaFin, e.Importe, e.ImporteTotal,
            e.IdCuentaContable, e.Observaciones, e.Estatus,
            CanDelete: e.Estatus != "APLICADO",
            CanSuspend: e.Estatus is "ACTIVO" or "SUSPENDIDO",
            Message: message);
}
