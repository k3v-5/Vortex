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
    // ─── abcNominaPrestaciones.aspx (L350) ───

    public async Task<Result<IReadOnlyList<PayrollBenefitAssignmentLegacyDto>>> ListBenefitsLegacyAsync(
        int companyId,
        string? trabajador = null,
        string? concepto = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollBenefitAssignmentLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollBenefitAssignmentLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(trabajador))
        {
            var term = trabajador.Trim().ToUpperInvariant();
            query = query.Where(x => x.TrabajadorNombre.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(concepto))
        {
            var cTerm = concepto.Trim().ToUpperInvariant();
            query = query.Where(x => x.ConceptoNombre.ToUpper().Contains(cTerm) || x.CodigoNomina.ToUpper().Contains(cTerm));
        }

        var items = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new PayrollBenefitAssignmentLegacyDto(
                x.Id, x.IdNominaCatalogo, x.CodigoNomina, x.ConceptoNombre,
                x.PorcentajeDeSueldo, x.IdTrabajador, x.TrabajadorNombre, x.MontoFijo, x.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollBenefitAssignmentLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollBenefitAssignmentLegacyDto>> AppendBenefitLegacyAsync(
        AppendPayrollBenefitLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollBenefitAssignmentLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdNominaCatalogo <= 0 || string.IsNullOrWhiteSpace(request.CodigoNomina) || request.PorcentajeDeSueldo < 0m)
            return Result<PayrollBenefitAssignmentLegacyDto>.Failure("No se pudo anexar la prestación, favor de contactar a soporte", "INVALID_BENEFIT_DATA");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollBenefitAssignmentLegacyRecord? entity = null;

        if (request.Id > 0)
        {
            entity = await _context.PayrollBenefitAssignmentLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        }

        if (entity == null)
        {
            entity = new PayrollBenefitAssignmentLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollBenefitAssignmentLegacyRecords.AddAsync(entity, ct);
        }

        entity.IdNominaCatalogo = request.IdNominaCatalogo;
        entity.CodigoNomina = request.CodigoNomina.Trim();
        entity.ConceptoNombre = (request.ConceptoNombre ?? string.Empty).Trim();
        entity.PorcentajeDeSueldo = request.PorcentajeDeSueldo;
        entity.IdTrabajador = request.IdTrabajador;
        entity.TrabajadorNombre = (request.TrabajadorNombre ?? string.Empty).Trim();
        entity.MontoFijo = request.MontoFijo;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);

        return Result<PayrollBenefitAssignmentLegacyDto>.Success(new PayrollBenefitAssignmentLegacyDto(
            entity.Id, entity.IdNominaCatalogo, entity.CodigoNomina, entity.ConceptoNombre,
            entity.PorcentajeDeSueldo, entity.IdTrabajador, entity.TrabajadorNombre, entity.MontoFijo, entity.CompanyId));
    }

    public async Task<Result<string>> DeleteBenefitLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollBenefitAssignmentLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar la prestación, favor de contactar a soporte", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se elimino correctamente la prestación");
    }

    // ─── abcNominaProvisiones.aspx (L351) ───

    public async Task<Result<IReadOnlyList<PayrollProvisionLegacyDto>>> ListProvisionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollProvisionLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var list = await _context.PayrollProvisionLegacyDefinitionRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.CodigoNomina)
            .Select(x => ToProvisionDto(x, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollProvisionLegacyDto>>.Success(list);
    }

    public async Task<Result<PayrollProvisionLegacyDto>> GetProvisionByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollProvisionLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollProvisionLegacyDefinitionRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<PayrollProvisionLegacyDto>.Failure("Provisión no encontrada.", "NOT_FOUND");

        return Result<PayrollProvisionLegacyDto>.Success(ToProvisionDto(entity, null));
    }

    public async Task<Result<PayrollProvisionLegacyDto>> SaveProvisionLegacyAsync(
        SavePayrollProvisionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollProvisionLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Concepto))
            return Result<PayrollProvisionLegacyDto>.Failure("No se pudo guardado la provisión, por favor contacte a soporte.", "INVALID_CONCEPT");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollProvisionLegacyDefinitionRecord? entity = null;

        if (request.Id > 0)
        {
            entity = await _context.PayrollProvisionLegacyDefinitionRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        }

        if (entity == null)
        {
            var count = await _context.PayrollProvisionLegacyDefinitionRecords
                .CountAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            entity = new PayrollProvisionLegacyDefinitionRecord
            {
                CompanyId = request.CompanyId,
                CodigoNomina = $"PRV-{(count + 1):D3}",
                Estatus = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollProvisionLegacyDefinitionRecords.AddAsync(entity, ct);
        }

        entity.Concepto = request.Concepto.Trim();
        entity.IdCuentaContable = request.IdCuentaContable;
        entity.Cuenta = (request.Cuenta ?? string.Empty).Trim();
        entity.PeriodicidadPagoSAT = (request.PeriodicidadPagoSAT ?? string.Empty).Trim();
        entity.FormaDePago = string.IsNullOrWhiteSpace(request.FormaDePago) ? "PORCENTAJE" : request.FormaDePago.Trim();
        entity.TipoPorcentaje = string.IsNullOrWhiteSpace(request.TipoPorcentaje) ? "SUELDO" : request.TipoPorcentaje.Trim();
        entity.SueldoPorcentaje = request.SueldoPorcentaje;
        entity.CodigoConceptoNomina = (request.CodigoConceptoNomina ?? string.Empty).Trim();
        entity.MontoFijo = request.MontoFijo;
        entity.CodigoConceptoNominaPercepcion = (request.CodigoConceptoNominaPercepcion ?? string.Empty).Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);

        return Result<PayrollProvisionLegacyDto>.Success(ToProvisionDto(entity, "Se ha guardado la provisión correctamente."));
    }

    public async Task<Result<string>> ActivateProvisionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
        => await UpdateProvisionStatusAsync(companyId, id, "ACTIVO", "Se ha activado la provisión.", "No se pudo activar la provisión, por favor contacte a soporte.", user, ct);

    public async Task<Result<string>> SuspendProvisionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
        => await UpdateProvisionStatusAsync(companyId, id, "DESHABILITADO", "Se ha suspendido la provisión.", "No se pudo suspendido la provisión, por favor contacte a soporte.", user, ct);

    public async Task<Result<string>> RemoveProvisionAccountLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollProvisionLegacyDefinitionRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar la cuenta contable de la provisión, por favor contacte a soporte.", "NOT_FOUND");

        entity.IdCuentaContable = 0;
        entity.Cuenta = string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha eliminado la cuenta contable de la provisión.");
    }

    private async Task<Result<string>> UpdateProvisionStatusAsync(
        int companyId,
        int id,
        string status,
        string successMessage,
        string errorMessage,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollProvisionLegacyDefinitionRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure(errorMessage, "NOT_FOUND");

        entity.Estatus = status;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success(successMessage);
    }

    private static PayrollProvisionLegacyDto ToProvisionDto(PayrollProvisionLegacyDefinitionRecord x, string? message) =>
        new(x.Id, x.Concepto, x.CodigoNomina, x.IdCuentaContable, x.Cuenta, x.PeriodicidadPagoSAT,
            x.FormaDePago, x.TipoPorcentaje, x.SueldoPorcentaje, x.CodigoConceptoNomina,
            x.MontoFijo, x.CodigoConceptoNominaPercepcion, x.Estatus, x.CompanyId, message);
}
