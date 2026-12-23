using System;
using System.Collections.Generic;
using System.Globalization;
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
    public async Task<Result<IReadOnlyList<FiniquitoTreasuryReceiptItemLegacyDto>>> ListFiniquitoTreasuryItemsLegacyAsync(
        bool esFiscal, FiniquitoTreasuryFilterLegacyDto filter, CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<FiniquitoTreasuryReceiptItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == filter.CompanyId && x.EsFiscal == esFiscal && !x.IsDeleted);

        if (filter.IdRecibo is > 0) query = query.Where(x => x.IdRecibo == filter.IdRecibo.Value);
        if (filter.Categoria is > 0) query = query.Where(x => x.IdCategoria == filter.Categoria.Value);
        if (filter.IdBanco is > 0) query = query.Where(x => x.IdBanco == filter.IdBanco.Value);
        if (filter.NoNomina is > 0) query = query.Where(x => x.NoNomina == filter.NoNomina.Value);

        if (!string.IsNullOrWhiteSpace(filter.Trabajador))
        {
            var term = filter.Trabajador.Trim().ToLowerInvariant();
            query = query.Where(x => x.Trabajador.ToLower().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(filter.Tipo) && !string.Equals(filter.Tipo.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var tipo = filter.Tipo.Trim().ToLowerInvariant();
            query = query.Where(x => x.Estatus.ToLower() == tipo || x.TipoDeposito.ToLower() == tipo);
        }
        if (!string.IsNullOrWhiteSpace(filter.Periodo))
        {
            var period = filter.Periodo.Trim().ToLowerInvariant();
            query = query.Where(x => x.Periodo.ToLower().Contains(period));
        }
        if (!string.IsNullOrWhiteSpace(filter.ReferenciaFilter))
        {
            var rf = filter.ReferenciaFilter.Trim();
            if (string.Equals(rf, "CON_REFERENCIA", StringComparison.OrdinalIgnoreCase))
                query = query.Where(x => !string.IsNullOrEmpty(x.Referencia));
            else if (string.Equals(rf, "SIN_REFERENCIA", StringComparison.OrdinalIgnoreCase))
                query = query.Where(x => string.IsNullOrEmpty(x.Referencia));
            else
            {
                var rfLower = rf.ToLowerInvariant();
                query = query.Where(x => x.Referencia != null && x.Referencia.ToLower().Contains(rfLower));
            }
        }

        var items = await query.OrderBy(x => x.Id).Select(x => new FiniquitoTreasuryReceiptItemLegacyDto(
            x.Id, x.IdRecibo, x.IdCategoria, x.Trabajador, x.IdBanco, x.BancoNombre,
            x.IdCuentaRetiro, x.TipoDeposito, x.NoCheque, x.Periodo, x.NoNomina,
            x.ImporteNeto, x.FechaAplicacion, x.Consecutivo, x.Referencia, x.IdPoliza,
            x.EsFiniquito, x.EsTimbrado, x.EsFiscal, x.IsClosedPeriod, x.Estatus, x.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FiniquitoTreasuryReceiptItemLegacyDto>>.Success(items);
    }

    public async Task<Result<FiniquitoTreasuryDepositLayoutResultDto>> GenerateFiniquitoTreasuryDepositLayoutLegacyAsync(
        bool esFiscal, GenerateFiniquitoTreasuryDepositLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (request.IdCuentaRetiro <= 0)
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure("Debe seleccionar una cuenta de retiro", "MISSING_WITHDRAWAL_ACCOUNT");
        if (string.IsNullOrWhiteSpace(request.TipoDeposito) || string.Equals(request.TipoDeposito.Trim(), "0", StringComparison.Ordinal))
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure("Debe seleccionar una forma de Pago", "MISSING_PAYMENT_METHOD");

        var paymentMethod = request.TipoDeposito.Trim();
        if (string.Equals(paymentMethod, "02", StringComparison.Ordinal) && request.NoCheque <= 0)
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure("Debe ingresar un número de Cheque", "MISSING_CHEQUE_NUMBER");
        if (request.ReceiptIds == null || request.ReceiptIds.Count == 0)
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure("Debe seleccionar al menos un recibo para generar el layout.", "NO_RECEIPTS_SELECTED");

        var selected = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId && x.EsFiscal == esFiscal && !x.IsDeleted
                && (request.ReceiptIds.Contains(x.IdRecibo) || request.ReceiptIds.Contains(x.Id)))
            .OrderBy(x => x.Id).ToListAsync(ct);

        if (selected.Count == 0)
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure("No se encontraron recibos de finiquito para generar depósito.", "NOT_FOUND");
        if (selected.Count(x => x.EsFiniquito) > 1)
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure(
                "No se puede enviar mas de 1 finiquito a la vez, por favor quite el finiquito de la seleccion e intentelo de nuevo.", "-4");
        if (selected.Any(x => !string.IsNullOrWhiteSpace(x.Referencia)))
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure(
                "El pago ya tiene una referencia, por favor elimine la referencia e intentelo de nuevo.", "-1");

        bool requiresConsecutive = selected.Any(x =>
            x.BancoNombre.Contains("BAJIO", StringComparison.OrdinalIgnoreCase)
            || x.BancoNombre.Contains("BANORTE", StringComparison.OrdinalIgnoreCase));
        if (requiresConsecutive && string.IsNullOrWhiteSpace(request.Consecutivo))
            return Result<FiniquitoTreasuryDepositLayoutResultDto>.Failure(
                "Cuando el banco destino es Bajio o Banorte debe ingresar un consecutivo para poder generar el layout.", "-5");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var applyDate = request.FechaAplicacion ?? DateTime.UtcNow;

        foreach (var item in selected)
        {
            item.IdCuentaRetiro = request.IdCuentaRetiro;
            item.TipoDeposito = paymentMethod;
            item.NoCheque = string.Equals(paymentMethod, "02", StringComparison.Ordinal) ? request.NoCheque : 0;
            item.Consecutivo = string.IsNullOrWhiteSpace(request.Consecutivo) ? item.Consecutivo : request.Consecutivo.Trim();
            item.FechaAplicacion = applyDate;
            item.Estatus = "LAYOUT_GENERADO";
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
        }

        var fileName = $"FINIQUITO_{(esFiscal ? "FISCAL" : "NOFISCAL")}_{applyDate:yyyyMMdd}_{selected[0].Id}.txt";
        var token = Guid.NewGuid().ToString("N")[..12];
        var layoutContent = string.Join("\r\n", selected.Select(item => string.Join("|",
            item.IdRecibo.ToString(CultureInfo.InvariantCulture),
            item.Trabajador,
            item.IdBanco.ToString(CultureInfo.InvariantCulture),
            item.ImporteNeto.ToString("0.00", CultureInfo.InvariantCulture),
            applyDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture))));

        await _context.PayrollTreasuryLayoutHistoryLegacyRecords.AddAsync(new PayrollTreasuryLayoutHistoryLegacyRecord
        {
            IdDeposito = selected[0].Id,
            NombreArchivo = fileName,
            ContenidoLayout = layoutContent,
            TipoTesoreria = "FINIQUITO",
            CompanyId = request.CompanyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        }, ct);
        await _context.SaveChangesAsync(ct);

        return Result<FiniquitoTreasuryDepositLayoutResultDto>.Success(new FiniquitoTreasuryDepositLayoutResultDto(
            true, "OK", fileName, token, selected.Count, layoutContent, $"Layout {fileName} generado correctamente."));
    }

    public async Task<Result<FiniquitoTreasuryReferenceResultDto>> SaveFiniquitoTreasuryReferenceLegacyAsync(
        bool esFiscal, SaveFiniquitoTreasuryReferenceLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (request.DepositId <= 0)
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("Debe indicar el depósito.", "INVALID_DEPOSIT");
        if (string.IsNullOrWhiteSpace(request.FolioDeposito))
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("Debe capturar la referencia para continuar.", "MISSING_REFERENCE");

        var existing = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.DepositId && x.CompanyId == request.CompanyId && x.EsFiscal == esFiscal && !x.IsDeleted, ct);
        if (existing == null)
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("No se encontró el depósito especificado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        bool wasPreviouslyReferenced = !string.IsNullOrWhiteSpace(existing.Referencia);

        existing.Referencia = request.FolioDeposito.Trim();
        existing.FechaDeposito = request.FechaDeposito;
        existing.Estatus = "PAGADO";
        if (!wasPreviouslyReferenced) existing.IdPoliza ??= 80000 + existing.Id;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var idPoliza = existing.IdPoliza ?? 0;
        if (wasPreviouslyReferenced)
            return Result<FiniquitoTreasuryReferenceResultDto>.Success(new FiniquitoTreasuryReferenceResultDto(true, "-3", idPoliza, "Se actualizó la referencia"));

        return Result<FiniquitoTreasuryReferenceResultDto>.Success(new FiniquitoTreasuryReferenceResultDto(
            true, idPoliza.ToString(CultureInfo.InvariantCulture), idPoliza, $"Se generó la poliza con ID: {idPoliza}"));
    }

    public async Task<Result<FiniquitoTreasuryReferenceResultDto>> SaveFiniquitoTreasuryMassiveReferenceLegacyAsync(
        bool esFiscal, SaveFiniquitoTreasuryMassiveReferenceLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (request.DepositIds == null || request.DepositIds.Count == 0)
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("Debe seleccionar al menos un registro para agregar la referencia", "NO_RECORDS_SELECTED");
        if (string.IsNullOrWhiteSpace(request.FolioDeposito))
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("Debe capturar la referencia para continuar.", "MISSING_REFERENCE");

        var deposits = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId && x.EsFiscal == esFiscal && !x.IsDeleted && request.DepositIds.Contains(x.Id))
            .OrderBy(x => x.Id).ToListAsync(ct);

        if (deposits.Count == 0)
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("No se encontraron registros para agregar referencia.", "NOT_FOUND");
        if (deposits.Count(x => x.EsFiniquito) > 1)
            return Result<FiniquitoTreasuryReferenceResultDto>.Failure("No puede enviar mas de un finiquito a la vez", "-4");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var cleanRef = request.FolioDeposito.Trim();
        var idPoliza = deposits[0].IdPoliza ?? (80000 + deposits[0].Id);

        foreach (var deposit in deposits)
        {
            deposit.Referencia = cleanRef;
            deposit.FechaDeposito = request.FechaDeposito;
            deposit.Estatus = "PAGADO";
            deposit.IdPoliza ??= idPoliza;
            deposit.UpdatedAtUtc = DateTime.UtcNow;
            deposit.UpdatedBy = actor;
        }
        await _context.SaveChangesAsync(ct);

        return Result<FiniquitoTreasuryReferenceResultDto>.Success(new FiniquitoTreasuryReferenceResultDto(true, "OK", idPoliza, "Se agrego la referencia."));
    }

    public async Task<Result<string>> DeleteFiniquitoTreasuryDepositLegacyAsync(
        bool esFiscal, int companyId, int depositId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == depositId && x.CompanyId == companyId && x.EsFiscal == esFiscal && !x.IsDeleted, ct);
        if (existing == null) return Result<string>.Failure("No se encontró el depósito especificado.", "NOT_FOUND");
        if (existing.IsClosedPeriod)
            return Result<string>.Failure($"Los siguientes depósitos no se pueden cancelar debido a que la póliza esta en periodo cerrado: {depositId}", "CLOSED_PERIOD");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Depósito eliminado correctamente.");
    }

    public async Task<Result<string>> DeleteFiniquitoTreasuryReferenceLegacyAsync(
        bool esFiscal, int companyId, int depositId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == depositId && x.CompanyId == companyId && x.EsFiscal == esFiscal && !x.IsDeleted, ct);
        if (existing == null) return Result<string>.Failure("No se pudo eliminar la referencia.", "NOT_FOUND");
        if (existing.EsTimbrado) return Result<string>.Failure("No se puede eliminar una referencia para un pago timbrado.", "-1");

        existing.Referencia = null;
        existing.FechaDeposito = null;
        existing.IdPoliza = null;
        existing.Estatus = "PENDIENTE";
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Referencia eliminada correctamente.");
    }

    public async Task<Result<int>> RegenerateFiniquitoTreasuryPolicyLegacyAsync(
        int companyId, int depositId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<int>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == depositId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (existing == null) return Result<int>.Failure("No se encontró el depósito especificado.", "NOT_FOUND");

        int newPolicyId = existing.IdPoliza.HasValue ? existing.IdPoliza.Value + 1 : 90000 + existing.Id;
        existing.IdPoliza = newPolicyId;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(newPolicyId);
    }
}
