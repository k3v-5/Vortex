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
    public async Task<Result<IReadOnlyList<PayrollCatalogLegacyDto>>> ListPayrollCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCatalogLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollCatalogDefinitionRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Codigo)
            .Select(x => MapPayrollCatalogDto(x, "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollCatalogLegacyDto>> GetPayrollCatalogByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollCatalogLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await _context.PayrollCatalogDefinitionRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item == null)
            return Result<PayrollCatalogLegacyDto>.Failure("Catálogo de nómina no encontrado.", "NOT_FOUND");

        return Result<PayrollCatalogLegacyDto>.Success(MapPayrollCatalogDto(item, "OK"));
    }

    public async Task<Result<PayrollCatalogLegacyDto>> SavePayrollCatalogLegacyAsync(
        SavePayrollCatalogLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollCatalogLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Codigo) || string.IsNullOrWhiteSpace(request.Nombre))
            return Result<PayrollCatalogLegacyDto>.Failure("Código y nombre del catálogo de nómina son requeridos.", "VALIDATION_ERROR");

        var tipoIsr = string.IsNullOrWhiteSpace(request.TipoIsr) ? "Tablas" : request.TipoIsr.Trim();
        if (request.SoloNomina2 && (request.Timbrar || !string.Equals(tipoIsr, "N/A", StringComparison.OrdinalIgnoreCase)))
        {
            return Result<PayrollCatalogLegacyDto>.Failure(
                "Al seleccionar la Nómina (2), no se debe seleccionar la opción de Timbrar y el cálculo de ISR debe ser N/A",
                "NOMINA2_INVALID_OPTIONS");
        }

        var code = request.Codigo.Trim();
        bool duplicateCode = await _context.PayrollCatalogDefinitionRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Id != request.Id && x.Codigo.ToUpper() == code.ToUpper(), ct);

        if (duplicateCode)
            return Result<PayrollCatalogLegacyDto>.Failure("Ya existe un catálogo de nómina con el código especificado.", "DUPLICATE_CODE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollCatalogDefinitionRecord entity;

        if (request.Id > 0)
        {
            var existing = await _context.PayrollCatalogDefinitionRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<PayrollCatalogLegacyDto>.Failure("No se pudo guardar el Catalogo, favor de contactar a soporte", "NOT_FOUND");

            existing.Codigo = code;
            existing.Nombre = request.Nombre.Trim();
            existing.TieneCategorias = request.TieneCategorias;
            existing.TipoIsr = tipoIsr;
            existing.Porcentaje = request.Porcentaje;
            existing.PeriodoIndependiente = request.PeriodoIndependiente;
            existing.Timbrar = request.Timbrar;
            existing.EsAsimilado = request.EsAsimilado;
            existing.IntegraLiquidaciones = request.IntegraLiquidaciones;
            existing.IntegraBitacoras = request.IntegraBitacoras;
            existing.TipoAjusteComplemento = request.TipoAjusteComplemento?.Trim() ?? string.Empty;
            existing.SoloNomina2 = request.SoloNomina2;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PayrollCatalogDefinitionRecord
            {
                CompanyId = request.CompanyId,
                Codigo = code,
                Nombre = request.Nombre.Trim(),
                TieneCategorias = request.TieneCategorias,
                TipoIsr = tipoIsr,
                Porcentaje = request.Porcentaje,
                PeriodoIndependiente = request.PeriodoIndependiente,
                Timbrar = request.Timbrar,
                EsAsimilado = request.EsAsimilado,
                IntegraLiquidaciones = request.IntegraLiquidaciones,
                IntegraBitacoras = request.IntegraBitacoras,
                TipoAjusteComplemento = request.TipoAjusteComplemento?.Trim() ?? string.Empty,
                SoloNomina2 = request.SoloNomina2,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollCatalogDefinitionRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PayrollCatalogLegacyDto>.Success(MapPayrollCatalogDto(entity, "Se guardó correctamente el Catalogo"));
    }

    public async Task<Result<string>> DeletePayrollCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollCatalogDefinitionRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el Catálogo, favor de contactar a soporte", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se eliminó correctamente el Catalogo");
    }

    public async Task<Result<string>> GetNextGlobalDeductionCodeLegacyAsync(
        int companyId,
        int tipoConcepto = 1,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var tipo = tipoConcepto == 2 ? 2 : 1;
        var existingCodes = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.TipoConcepto == tipo)
            .Select(x => x.CodigoNomina)
            .ToListAsync(ct);

        int maxSeq = 0;
        foreach (var raw in existingCodes)
        {
            var digits = new string((raw ?? string.Empty).Where(char.IsDigit).ToArray());
            if (int.TryParse(digits, out int num) && num > maxSeq)
                maxSeq = num;
        }

        var prefix = tipo == 2 ? "P-" : "D-";
        return Result<string>.Success($"{prefix}{maxSeq + 1:000}");
    }

    public async Task<Result<IReadOnlyList<PayrollGlobalConceptLegacyDto>>> ListGlobalDeductionConceptsLegacyAsync(
        int companyId,
        int tipoConcepto = 0,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollGlobalConceptLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && (tipoConcepto <= 0 || x.TipoConcepto == tipoConcepto))
            .OrderBy(x => x.CodigoNomina)
            .Select(x => MapGlobalConceptDto(x, "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollGlobalConceptLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollGlobalConceptLegacyDto>> GetGlobalDeductionConceptByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollGlobalConceptLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item == null)
            return Result<PayrollGlobalConceptLegacyDto>.Failure("Concepto global no encontrado.", "NOT_FOUND");

        return Result<PayrollGlobalConceptLegacyDto>.Success(MapGlobalConceptDto(item, "OK"));
    }

    public async Task<Result<PayrollGlobalConceptLegacyDto>> SaveGlobalDeductionConceptLegacyAsync(
        SavePayrollGlobalConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollGlobalConceptLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.CodigoNomina) || string.IsNullOrWhiteSpace(request.Concepto))
            return Result<PayrollGlobalConceptLegacyDto>.Failure("El código de nómina y el concepto son requeridos.", "VALIDATION_ERROR");

        var tipo = request.TipoConcepto == 2 ? 2 : 1;
        var code = request.CodigoNomina.Trim();
        var concept = request.Concepto.Trim();

        bool dupCode = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Id != request.Id
                && x.TipoConcepto == tipo && x.CodigoNomina.ToUpper() == code.ToUpper(), ct);

        if (dupCode)
            return Result<PayrollGlobalConceptLegacyDto>.Failure("Ya existe el CODIGO_NOMINA que ingresó por favor ingrese uno diferente", "DUPLICATE_CODE");

        bool dupConcept = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Id != request.Id
                && x.TipoConcepto == tipo && x.Concepto.ToUpper() == concept.ToUpper(), ct);

        if (dupConcept)
            return Result<PayrollGlobalConceptLegacyDto>.Failure("Ya existe el Concepto que ingresó por favor ingrese uno diferente", "DUPLICATE_CONCEPT");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var estatus = string.Equals(request.Estatus?.Trim(), "INACTIVO", StringComparison.OrdinalIgnoreCase) ? "INACTIVO" : "ACTIVO";
        PayrollGlobalConceptDefinitionRecord entity;

        if (request.Id > 0)
        {
            var existing = await _context.PayrollGlobalConceptDefinitionRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<PayrollGlobalConceptLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.", "NOT_FOUND");

            existing.TipoConcepto = tipo;
            existing.CodigoNomina = code;
            existing.Concepto = concept;
            existing.CuentaContable = request.CuentaContable?.Trim();
            existing.IdCuenta = request.IdCuenta;
            existing.EsFiscal = request.EsFiscal;
            existing.CodigoSat = request.CodigoSat?.Trim();
            existing.IdCodigoSat = request.IdCodigoSat;
            existing.Estatus = estatus;
            existing.ManipularEnRecibo = request.ManipularEnRecibo;
            existing.ConceptoDefault = request.ConceptoDefault;
            existing.Observaciones = request.Observaciones?.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new PayrollGlobalConceptDefinitionRecord
            {
                CompanyId = request.CompanyId,
                TipoConcepto = tipo,
                CodigoNomina = code,
                Concepto = concept,
                CuentaContable = request.CuentaContable?.Trim(),
                IdCuenta = request.IdCuenta,
                EsFiscal = request.EsFiscal,
                CodigoSat = request.CodigoSat?.Trim(),
                IdCodigoSat = request.IdCodigoSat,
                Estatus = estatus,
                ManipularEnRecibo = request.ManipularEnRecibo,
                ConceptoDefault = request.ConceptoDefault,
                Observaciones = request.Observaciones?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollGlobalConceptDefinitionRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PayrollGlobalConceptLegacyDto>.Success(MapGlobalConceptDto(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteGlobalDeductionConceptLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.PayrollGlobalConceptDefinitionRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        if (entity.ConceptoDefault)
            return Result<string>.Failure("No se puede eliminar un concepto default del sistema.", "DEFAULT_CONCEPT_PROTECTED");

        entity.IsDeleted = true;
        entity.Estatus = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha eliminado el registro.");
    }

    private static PayrollCatalogLegacyDto MapPayrollCatalogDto(PayrollCatalogDefinitionRecord e, string message)
        => new(
            e.Id, e.CompanyId, e.Codigo, e.Nombre, e.TieneCategorias, e.TipoIsr, e.Porcentaje,
            e.PeriodoIndependiente, e.Timbrar, e.EsAsimilado, e.IntegraLiquidaciones, e.IntegraBitacoras,
            e.TipoAjusteComplemento, e.SoloNomina2, message);

    private static PayrollGlobalConceptLegacyDto MapGlobalConceptDto(PayrollGlobalConceptDefinitionRecord e, string message)
        => new(
            e.Id, e.CompanyId, e.TipoConcepto, e.CodigoNomina, e.Concepto, e.CuentaContable,
            e.IdCuenta, e.EsFiscal, e.CodigoSat, e.IdCodigoSat, e.Estatus,
            e.ManipularEnRecibo, e.ConceptoDefault, e.Observaciones, message);
}
