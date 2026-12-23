using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedPayrollService
{
    public async Task<Result<IReadOnlyList<AlimonyTreasuryDepositItemDto>>> ListAlimonyTreasuryItemsLegacyAsync(
        AlimonyTreasuryFilterDto filter)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<AlimonyTreasuryDepositItemDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _dbContext.PayrollAlimonyTreasuryDepositLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == filter.CompanyId && !x.IsDeleted);

        if (filter.ReceiptId.HasValue && filter.ReceiptId.Value > 0)
            query = query.Where(x => x.ReceiptId == filter.ReceiptId.Value);

        if (!string.IsNullOrWhiteSpace(filter.WorkerOrBeneficiary))
        {
            var term = filter.WorkerOrBeneficiary.Trim().ToUpperInvariant();
            query = query.Where(x => x.Trabajador.ToUpper().Contains(term) || x.NombrePensionado.ToUpper().Contains(term));
        }

        if (filter.BankId.HasValue && filter.BankId.Value > 0)
            query = query.Where(x => x.IdBanco == filter.BankId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Estatus == filter.Status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(filter.PeriodCode))
            query = query.Where(x => x.Periodo == filter.PeriodCode.Trim());

        if (filter.PayrollNumber.HasValue && filter.PayrollNumber.Value > 0)
            query = query.Where(x => x.NoNomina == filter.PayrollNumber.Value);

        var items = await query.OrderByDescending(x => x.Id).Select(x => MapAlimonyDto(x)).ToListAsync();
        return Result<IReadOnlyList<AlimonyTreasuryDepositItemDto>>.Success(items);
    }

    public async Task<Result<AlimonyTreasuryDepositItemDto>> StageAlimonyTreasuryDepositLegacyAsync(
        StageAlimonyTreasuryDepositRequest request)
    {
        if (request.CompanyId <= 0 || request.ReceiptId <= 0)
            return Result<AlimonyTreasuryDepositItemDto>.Failure("Empresa y recibo requeridos.", "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PayrollAlimonyTreasuryDepositLegacyRecord
        {
            CompanyId = request.CompanyId,
            ReceiptId = request.ReceiptId,
            Trabajador = request.Trabajador.Trim().ToUpperInvariant(),
            NombrePensionado = request.NombrePensionado.Trim().ToUpperInvariant(),
            NoOficio = request.NoOficio?.Trim().ToUpperInvariant(),
            IdBanco = request.IdBanco,
            BancoNombre = request.BancoNombre.Trim().ToUpperInvariant(),
            Periodo = request.Periodo.Trim().ToUpperInvariant(),
            NoNomina = request.NoNomina,
            ImporteNeto = request.ImporteNeto,
            FechaAplicacion = DateTime.UtcNow.Date,
            EsFiniquito = request.EsFiniquito,
            EsTimbrado = request.EsTimbrado,
            Estatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.PayrollAlimonyTreasuryDepositLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync();
        return Result<AlimonyTreasuryDepositItemDto>.Success(MapAlimonyDto(entity));
    }

    public async Task<Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>> GetAlimonyCompanyBankAccountsLegacyAsync(
        int companyId)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var list = await TreasuryLayoutParityHelper.QueryTreasuryBankAccountsAsync(_dbContext, companyId, null, null, default);
        return Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>.Success(list);
    }

    public async Task<Result<GenerateAlimonyTreasuryLayoutResultDto>> GenerateAlimonyTreasuryLayoutLegacyAsync(
        GenerateAlimonyTreasuryLayoutRequest request)
    {
        if (request.CompanyId <= 0)
            return Result<GenerateAlimonyTreasuryLayoutResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (request.IdCuentaRetiro <= 0)
            return Result<GenerateAlimonyTreasuryLayoutResultDto>.Failure("Debe seleccionar una cuenta de retiro.", "MISSING_WITHDRAWAL_ACCOUNT");
        if (request.ReceiptIds == null || request.ReceiptIds.Count == 0)
            return Result<GenerateAlimonyTreasuryLayoutResultDto>.Failure("Debe seleccionar al menos un recibo.", "NO_RECEIPTS_SELECTED");

        var selected = await _dbContext.PayrollAlimonyTreasuryDepositLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted && request.ReceiptIds.Contains(x.ReceiptId))
            .ToListAsync();

        if (selected.Count == 0)
            return Result<GenerateAlimonyTreasuryLayoutResultDto>.Failure("No se encontraron recibos de pensión alimenticia válidos.", "NOT_FOUND");

        if (selected.Count(x => x.EsFiniquito) > 1)
        {
            return Result<GenerateAlimonyTreasuryLayoutResultDto>.Failure(
                "No se puede enviar mas de 1 finiquito a la vez, por favor quite el finiquito de la seleccion e intentelo de nuevo.", "-4");
        }

        if (selected.Any(x => !string.IsNullOrWhiteSpace(x.Referencia)))
        {
            return Result<GenerateAlimonyTreasuryLayoutResultDto>.Failure(
                "El pago ya tiene una referencia, por favor elimine la referencia e intentelo de nuevo.", "-1");
        }

        bool hasBajio = selected.Any(x => x.IdBanco == 30 || x.BancoNombre.Contains("BAJIO", StringComparison.OrdinalIgnoreCase));
        if (hasBajio && string.IsNullOrWhiteSpace(request.ConsecutivoBajio))
        {
            return Result<GenerateAlimonyTreasuryLayoutResultDto>.Failure(
                "Cuando el banco destino es Bajio debe ingresar un consecutivo para poder generar el layout.", "-5");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var applyDate = request.FechaAplicacion ?? DateTime.UtcNow.Date;
        var batchToken = TreasuryLayoutParityHelper.GenerateLegacyBatchToken(actor, DateTime.UtcNow);
        const string tipoTesoreria = "PENSION ALIMENTICIA";

        foreach (var item in selected)
        {
            item.IdCuentaRetiro = request.IdCuentaRetiro;
            item.ConsecutivoBajio = request.ConsecutivoBajio?.Trim();
            item.FechaAplicacion = applyDate;
            item.BatchToken = batchToken;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
        }

        var fileName = $"LayoutPension_{batchToken}.txt";
        var layoutContent = string.Join("\r\n", selected.Select(item => string.Join("|",
            item.ReceiptId.ToString(CultureInfo.InvariantCulture),
            item.NombrePensionado,
            item.Trabajador,
            item.IdBanco.ToString(CultureInfo.InvariantCulture),
            item.ImporteNeto.ToString("0.00", CultureInfo.InvariantCulture),
            applyDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture))));

        _dbContext.PayrollTreasuryLayoutHistoryLegacyRecords.Add(new PayrollTreasuryLayoutHistoryLegacyRecord
        {
            IdDeposito = selected[0].Id,
            NombreArchivo = fileName,
            ContenidoLayout = layoutContent,
            TipoTesoreria = tipoTesoreria,
            CompanyId = request.CompanyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });

        await _dbContext.SaveChangesAsync();

        return Result<GenerateAlimonyTreasuryLayoutResultDto>.Success(new GenerateAlimonyTreasuryLayoutResultDto(
            true, 0, selected[0].Id, batchToken, fileName, layoutContent, tipoTesoreria, selected.Count,
            $"Layout {fileName} generado correctamente."));
    }

    public async Task<Result<SaveAlimonyTreasuryReferencesResultDto>> SaveAlimonyTreasuryReferencesLegacyAsync(
        SaveAlimonyTreasuryReferencesRequest request)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.Referencia) || request.DepositIds == null || request.DepositIds.Count == 0)
            return Result<SaveAlimonyTreasuryReferencesResultDto>.Failure("Datos incompletos para guardar referencia.", "VALIDATION");

        var deposits = await _dbContext.PayrollAlimonyTreasuryDepositLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted && request.DepositIds.Contains(x.Id))
            .ToListAsync();

        if (deposits.Count == 0)
            return Result<SaveAlimonyTreasuryReferencesResultDto>.Failure("No se encontraron registros para actualizar.", "NOT_FOUND");

        if (deposits.Count(x => x.EsFiniquito) > 1)
            return Result<SaveAlimonyTreasuryReferencesResultDto>.Failure("No puede enviar mas de un finiquito a la vez.", "-4");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var cleanRef = request.Referencia.Trim().ToUpperInvariant();
        bool allHadRef = deposits.All(x => !string.IsNullOrWhiteSpace(x.Referencia));
        int? generatedPolicyId = allHadRef ? null : 80000 + deposits[0].Id;

        foreach (var d in deposits)
        {
            d.Referencia = cleanRef;
            d.Estatus = "PAGADO";
            if (!allHadRef)
                d.IdPoliza ??= generatedPolicyId;
            d.UpdatedAtUtc = DateTime.UtcNow;
            d.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync();

        if (allHadRef)
            return Result<SaveAlimonyTreasuryReferencesResultDto>.Success(new SaveAlimonyTreasuryReferencesResultDto(true, -3, deposits[0].IdPoliza, "Se actualizó la referencia."));

        return Result<SaveAlimonyTreasuryReferencesResultDto>.Success(
            new SaveAlimonyTreasuryReferencesResultDto(true, generatedPolicyId!.Value, generatedPolicyId, $"Se generó la poliza con ID: {generatedPolicyId}"));
    }

    public async Task<Result<string>> DeleteAlimonyTreasuryDepositLegacyAsync(
        int companyId, int depositId, string user)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.PayrollAlimonyTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == depositId && x.CompanyId == companyId && !x.IsDeleted);

        if (existing == null || !string.IsNullOrWhiteSpace(existing.Referencia))
            return Result<string>.Failure("No se pudo eliminar el depósito por favor contacte a soporte.", "DELETE_DEPOSIT_FAILED");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync();
        return Result<string>.Success("Depósito eliminado correctamente.");
    }

    public async Task<Result<string>> DeleteAlimonyTreasuryReferenceLegacyAsync(
        int companyId, int depositId, string user)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.PayrollAlimonyTreasuryDepositLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == depositId && x.CompanyId == companyId && !x.IsDeleted);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar la referencia, por favor notifique a soporte.", "NOT_FOUND");
        if (existing.EsTimbrado)
            return Result<string>.Failure("No se puede eliminar una referencia para un pago timbrado.", "-1");

        existing.Referencia = null;
        existing.IdPoliza = null;
        existing.Estatus = "PENDIENTE";
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync();
        return Result<string>.Success("Referencia eliminada correctamente.");
    }

    private static AlimonyTreasuryDepositItemDto MapAlimonyDto(PayrollAlimonyTreasuryDepositLegacyRecord x) =>
        new(x.Id, x.CompanyId, x.ReceiptId, x.Trabajador, x.NombrePensionado, x.NoOficio, x.IdBanco, x.BancoNombre,
            x.IdCuentaRetiro, x.Periodo, x.NoNomina, x.ImporteNeto, x.FechaAplicacion, x.ConsecutivoBajio, x.Referencia,
            x.IdPoliza, x.EsFiniquito, x.EsTimbrado, x.BatchToken, x.Estatus);
}
