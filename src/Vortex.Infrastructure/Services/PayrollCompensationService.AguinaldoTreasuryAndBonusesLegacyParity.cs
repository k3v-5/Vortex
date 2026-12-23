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
    public async Task<Result<IReadOnlyList<AguinaldoTreasuryReceiptItemLegacyDto>>> ListAguinaldoTreasuryItemsLegacyAsync(
        bool esFiscal,
        AguinaldoTreasuryFilterLegacyDto filter,
        CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<AguinaldoTreasuryReceiptItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollAguinaldoTreasuryDepositLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == filter.CompanyId && x.EsFiscal == esFiscal && !x.IsDeleted);

        if (filter.IdRecibo.HasValue && filter.IdRecibo.Value > 0)
            query = query.Where(x => x.IdRecibo == filter.IdRecibo.Value);

        if (!string.IsNullOrWhiteSpace(filter.Trabajador))
        {
            var term = filter.Trabajador.Trim().ToUpperInvariant();
            query = query.Where(x => x.Trabajador.ToUpper().Contains(term));
        }

        if (filter.IdBanco.HasValue && filter.IdBanco.Value > 0)
            query = query.Where(x => x.IdBanco == filter.IdBanco.Value);

        if (!string.IsNullOrWhiteSpace(filter.Tipo) && !string.Equals(filter.Tipo.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var estatusFilter = filter.Tipo.Trim().ToUpperInvariant();
            query = query.Where(x => x.Estatus == estatusFilter);
        }

        if (!string.IsNullOrWhiteSpace(filter.Periodo))
            query = query.Where(x => x.Periodo == filter.Periodo.Trim());

        if (filter.NoNomina.HasValue && filter.NoNomina.Value > 0)
            query = query.Where(x => x.NoNomina == filter.NoNomina.Value);

        var items = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new AguinaldoTreasuryReceiptItemLegacyDto(
                x.Id,
                x.IdRecibo,
                x.Trabajador,
                x.IdBanco,
                x.BancoNombre,
                x.IdCuentaRetiro,
                x.Periodo,
                x.NoNomina,
                x.ImporteNeto,
                x.FechaAplicacion,
                x.ConsecutivoBajio,
                x.Referencia,
                x.IdPoliza,
                x.EsFiniquito,
                x.EsTimbrado,
                x.EsFiscal,
                x.Estatus,
                x.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AguinaldoTreasuryReceiptItemLegacyDto>>.Success(items);
    }

    public async Task<Result<AguinaldoTreasuryDepositLayoutResultDto>> GenerateAguinaldoTreasuryDepositLayoutLegacyAsync(
        bool esFiscal,
        GenerateAguinaldoTreasuryDepositLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<AguinaldoTreasuryDepositLayoutResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdCuentaRetiro <= 0)
        {
            return Result<AguinaldoTreasuryDepositLayoutResultDto>.Failure(
                "Debe seleccionar una cuenta de retiro",
                "MISSING_WITHDRAWAL_ACCOUNT");
        }

        if (request.ReceiptIds == null || request.ReceiptIds.Count == 0)
        {
            return Result<AguinaldoTreasuryDepositLayoutResultDto>.Failure(
                "Debe seleccionar al menos un recibo para generar el layout.",
                "NO_RECEIPTS_SELECTED");
        }

        var selected = await _context.PayrollAguinaldoTreasuryDepositLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId
                && x.EsFiscal == esFiscal
                && !x.IsDeleted
                && request.ReceiptIds.Contains(x.IdRecibo))
            .ToListAsync(ct);

        if (selected.Count == 0)
        {
            return Result<AguinaldoTreasuryDepositLayoutResultDto>.Failure(
                "No se encontraron recibos válidos para generar el layout.",
                "NOT_FOUND");
        }

        if (esFiscal && selected.Count(x => x.EsFiniquito) > 1)
        {
            return Result<AguinaldoTreasuryDepositLayoutResultDto>.Failure(
                "No se puede enviar mas de 1 finiquito a la vez, por favor quite el finiquito de la seleccion e intentelo de nuevo.",
                "-4");
        }

        if (selected.Any(x => !string.IsNullOrWhiteSpace(x.Referencia)))
        {
            return Result<AguinaldoTreasuryDepositLayoutResultDto>.Failure(
                "El pago ya tiene una referencia, por favor elimine la referencia e intentelo de nuevo.",
                "-1");
        }

        bool isBajioDestination = selected.Any(x =>
            x.IdBanco == 30 || x.BancoNombre.Contains("BAJIO", StringComparison.OrdinalIgnoreCase));
        if (isBajioDestination && string.IsNullOrWhiteSpace(request.ConsecutivoBajio))
        {
            return Result<AguinaldoTreasuryDepositLayoutResultDto>.Failure(
                "Cuando el banco destino es Bajio debe ingresar un consecutivo para poder generar el layout.",
                "-5");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var applyDate = request.FechaAplicacion ?? DateTime.UtcNow.Date;
        var tipoTesoreria = esFiscal ? "AGUINALDO" : "AGUINALDONOFISCAL";

        foreach (var item in selected)
        {
            item.IdCuentaRetiro = request.IdCuentaRetiro;
            item.ConsecutivoBajio = request.ConsecutivoBajio?.Trim();
            item.FechaAplicacion = applyDate;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
        }

        var fileName = $"LayoutNomina_{actor}_{DateTime.UtcNow:ddMMyyyyHHmmss}.txt";
        var layoutLines = selected.Select(item => string.Join("|",
            item.IdRecibo.ToString(CultureInfo.InvariantCulture),
            item.Trabajador,
            item.IdBanco.ToString(CultureInfo.InvariantCulture),
            item.ImporteNeto.ToString("0.00", CultureInfo.InvariantCulture),
            applyDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture)));
        var layoutContent = string.Join("\r\n", layoutLines);

        var history = new PayrollTreasuryLayoutHistoryLegacyRecord
        {
            IdDeposito = selected[0].Id,
            NombreArchivo = fileName,
            ContenidoLayout = layoutContent,
            TipoTesoreria = tipoTesoreria,
            CompanyId = request.CompanyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _context.PayrollTreasuryLayoutHistoryLegacyRecords.AddAsync(history, ct);
        await _context.SaveChangesAsync(ct);

        return Result<AguinaldoTreasuryDepositLayoutResultDto>.Success(new AguinaldoTreasuryDepositLayoutResultDto(
            true,
            selected[0].Id,
            fileName,
            layoutContent,
            tipoTesoreria,
            selected.Count,
            $"Layout {fileName} generado correctamente."));
    }

    public async Task<Result<AguinaldoTreasuryReferenceResultDto>> SaveAguinaldoTreasuryReferenceLegacyAsync(
        bool esFiscal,
        SaveAguinaldoTreasuryReferenceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<AguinaldoTreasuryReferenceResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.Referencia))
        {
            return Result<AguinaldoTreasuryReferenceResultDto>.Failure(
                "Debe capturar la referencia para continuar.",
                "MISSING_REFERENCE");
        }

        if (request.DepositIds == null || request.DepositIds.Count == 0)
        {
            return Result<AguinaldoTreasuryReferenceResultDto>.Failure(
                "Debe seleccionar al menos un registro para agregar la referencia.",
                "NO_RECORDS_SELECTED");
        }

        var deposits = await _context.PayrollAguinaldoTreasuryDepositLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId
                && x.EsFiscal == esFiscal
                && !x.IsDeleted
                && request.DepositIds.Contains(x.Id))
            .ToListAsync(ct);

        if (deposits.Count == 0)
        {
            return Result<AguinaldoTreasuryReferenceResultDto>.Failure(
                "No se encontraron depósitos para actualizar referencia.",
                "NOT_FOUND");
        }

        if (esFiscal && deposits.Count(x => x.EsFiniquito) > 1)
        {
            return Result<AguinaldoTreasuryReferenceResultDto>.Failure(
                "No puede enviar mas de un finiquito a la vez",
                "-4");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var cleanRef = request.Referencia.Trim();
        bool allPreviouslyReferenced = deposits.All(x => !string.IsNullOrWhiteSpace(x.Referencia));
        int? generatedPolicyId = allPreviouslyReferenced ? null : 70000 + deposits[0].Id;

        foreach (var deposit in deposits)
        {
            deposit.Referencia = cleanRef;
            deposit.Estatus = "PAGADO";
            if (!allPreviouslyReferenced)
                deposit.IdPoliza ??= generatedPolicyId;
            deposit.UpdatedAtUtc = DateTime.UtcNow;
            deposit.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        if (allPreviouslyReferenced)
        {
            int updateCode = esFiscal ? -3 : -2;
            return Result<AguinaldoTreasuryReferenceResultDto>.Success(
                new AguinaldoTreasuryReferenceResultDto(true, updateCode, deposits[0].IdPoliza, "Se actualizó la referencia"));
        }

        string msg = esFiscal ? $"Se generó la poliza con ID: {generatedPolicyId}" : "Se generó la poliza.";
        return Result<AguinaldoTreasuryReferenceResultDto>.Success(
            new AguinaldoTreasuryReferenceResultDto(true, generatedPolicyId!.Value, generatedPolicyId, msg));
    }

    public async Task<Result<string>> DeleteAguinaldoTreasuryDepositLegacyAsync(
        bool esFiscal,
        int companyId,
        int depositId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollAguinaldoTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == depositId && x.CompanyId == companyId && x.EsFiscal == esFiscal && !x.IsDeleted, ct);

        if (existing == null || !string.IsNullOrWhiteSpace(existing.Referencia))
        {
            return Result<string>.Failure(
                "No se pudo eliminar el depósito por favor contacte a soporte.",
                "DELETE_DEPOSIT_FAILED");
        }

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Depósito eliminado correctamente.");
    }

    public async Task<Result<string>> DeleteAguinaldoTreasuryReferenceLegacyAsync(
        bool esFiscal,
        int companyId,
        int depositId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _context.PayrollAguinaldoTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == depositId && x.CompanyId == companyId && x.EsFiscal == esFiscal && !x.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar la referencia, por favor notifique a soporte.", "NOT_FOUND");

        if (existing.EsTimbrado)
            return Result<string>.Failure("No se puede eliminar una referencia para un pago timbrado.", "-1");

        existing.Referencia = null;
        existing.IdPoliza = null;
        existing.Estatus = "PENDIENTE";
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Referencia eliminada correctamente.");
    }
}
