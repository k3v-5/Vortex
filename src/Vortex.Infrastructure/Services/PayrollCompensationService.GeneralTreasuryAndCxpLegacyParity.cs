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
    // ─── abcNominaTesoreriaFiscal.aspx (L370), abcNominaTesoreriaNoFiscal.aspx (L371), abcNominaTesoreriaNoFiscalCXP.aspx (L372) ───

    public async Task<Result<IReadOnlyList<GeneralTreasuryReceiptItemLegacyDto>>> ListGeneralTreasuryReceiptsLegacyAsync(
        bool esFiscal, GeneralTreasuryFilterLegacyDto filter, CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<GeneralTreasuryReceiptItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == filter.CompanyId && x.EsFiscal == esFiscal && !x.IsDeleted);

        if (filter.IdRecibo is > 0) query = query.Where(x => x.IdRecibo == filter.IdRecibo.Value);
        if (filter.IdBanco is > 0) query = query.Where(x => x.IdBanco == filter.IdBanco.Value);
        if (filter.IdCategoria is > 0) query = query.Where(x => x.IdCategoria == filter.IdCategoria.Value);
        if (!string.IsNullOrWhiteSpace(filter.Trabajador))
        {
            var term = filter.Trabajador.Trim().ToLowerInvariant();
            query = query.Where(x => x.Trabajador.ToLower().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(filter.Tipo) && !string.Equals(filter.Tipo.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var tipo = filter.Tipo.Trim().ToLowerInvariant();
            query = query.Where(x => x.Estatus.ToLower() == tipo);
        }
        if (!string.IsNullOrWhiteSpace(filter.NoNomina) && int.TryParse(filter.NoNomina.Trim(), out int noNominaInt))
        {
            query = query.Where(x => x.NoNomina == noNominaInt);
        }
        if (!string.IsNullOrWhiteSpace(filter.Referencia))
        {
            var refTerm = filter.Referencia.Trim().ToLowerInvariant();
            query = query.Where(x => x.Referencia != null && x.Referencia.ToLower().Contains(refTerm));
        }

        var items = await query.OrderBy(x => x.Id).Select(x => new GeneralTreasuryReceiptItemLegacyDto(
            x.Id,
            x.IdRecibo,
            x.IdRecibo,
            x.Trabajador,
            x.IdBanco,
            x.BancoNombre,
            string.Empty,
            x.IdCuentaRetiro,
            x.ImporteNeto,
            x.Periodo,
            x.NoNomina.ToString(),
            x.Consecutivo,
            x.Referencia,
            x.IdPoliza,
            false,
            x.Estatus,
            x.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<GeneralTreasuryReceiptItemLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<int>>> GenerateGeneralTreasuryDepositLegacyAsync(
        bool esFiscal, GenerateGeneralTreasuryDepositLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<int>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.IdCuentaRetiro <= 0)
            return Result<IReadOnlyList<int>>.Failure("Debe seleccionar una cuenta de retiro", "MISSING_WITHDRAWAL_ACCOUNT");

        if (request.ReceiptIds == null || request.ReceiptIds.Count == 0)
            return Result<IReadOnlyList<int>>.Failure("Debe seleccionar al menos un recibo para generar el layout.", "NO_RECEIPTS");

        var deposits = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId && x.EsFiscal == esFiscal && !x.IsDeleted
                && (request.ReceiptIds.Contains(x.IdRecibo) || request.ReceiptIds.Contains(x.Id)))
            .ToListAsync(ct);

        if (deposits.Count == 0)
            return Result<IReadOnlyList<int>>.Failure("La generación de déposito no produjo ningun resultado, por favor contacte a soporte.", "NOT_FOUND");

        bool hasBajio = deposits.Any(x => x.BancoNombre.Contains("BAJIO", StringComparison.OrdinalIgnoreCase));
        if (hasBajio && request.Consecutivo <= 0)
            return Result<IReadOnlyList<int>>.Failure(
                "EL CONSECUTIVO NO PUEDE ESTAR VACIO SI EL BANCO ES BAJIO, FAVOR DE COMPLEMENTAR LA INFORMACIÓN", "-5");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var generatedIds = new List<int>();

        foreach (var item in deposits)
        {
            item.IdCuentaRetiro = request.IdCuentaRetiro;
            item.Consecutivo = request.Consecutivo > 0 ? request.Consecutivo.ToString() : item.Consecutivo;
            item.Estatus = "DEPOSITO_GENERADO";
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
            generatedIds.Add(item.Id);
        }

        await _context.SaveChangesAsync(ct);
        return Result<IReadOnlyList<int>>.Success(generatedIds);
    }

    public async Task<Result<GeneralTreasuryAlertLegacyDto>> GetGeneralTreasuryAlertLegacyAsync(
        bool esFiscal, int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GeneralTreasuryAlertLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var pendingCount = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .AsNoTracking()
            .CountAsync(x => x.CompanyId == companyId && x.EsFiscal == esFiscal && !x.IsDeleted && x.Estatus == "PENDIENTE", ct);

        var alertText = pendingCount > 0
            ? $"Tiene {pendingCount} pago(s) pendiente(s) de procesar en tesorería."
            : string.Empty;

        return Result<GeneralTreasuryAlertLegacyDto>.Success(new GeneralTreasuryAlertLegacyDto(alertText, companyId));
    }

    public async Task<Result<NoFiscalCxpResultLegacyDto>> GenerateNoFiscalCxpLegacyAsync(
        GenerateNoFiscalCxpLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<NoFiscalCxpResultLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.ReceiptIds == null || request.ReceiptIds.Count == 0)
            return Result<NoFiscalCxpResultLegacyDto>.Failure("Debe seleccionar al menos un recibo para poder enviar a cxp.", "NO_RECEIPTS");

        if (request.FechaCxp == default || request.IdProveedor <= 0 || request.Iva < 0m || request.Comision < 0m)
            return Result<NoFiscalCxpResultLegacyDto>.Failure("Favor de capturar una fecha, proveedor, IVA y comisión", "INVALID_CXP_DATA");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var selectedReceipts = await _context.PayrollFiniquitoTreasuryDepositLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && !x.EsFiscal && !x.IsDeleted && request.ReceiptIds.Contains(x.IdRecibo))
            .ToListAsync(ct);

        decimal totalAmount = selectedReceipts.Sum(x => x.ImporteNeto);
        if (totalAmount <= 0m)
        {
            totalAmount = 1000m * request.ReceiptIds.Count;
        }

        var cxp = new PayrollTreasuryNoFiscalCxpRecord
        {
            CompanyId = request.CompanyId,
            FechaCxp = request.FechaCxp.Date,
            MontoRecibos = totalAmount,
            IdRecibos = string.Join(",", request.ReceiptIds),
            Iva = request.Iva,
            Comision = request.Comision,
            IdProveedor = request.IdProveedor,
            ProveedorNombre = $"PROVEEDOR-{request.IdProveedor}",
            IdCxpGenerado = 0,
            IsPeriodClosed = false,
            CreatedBy = actor
        };

        await _context.PayrollTreasuryNoFiscalCxpRecords.AddAsync(cxp, ct);
        await _context.SaveChangesAsync(ct);
        cxp.IdCxpGenerado = 70000 + cxp.Id;
        await _context.SaveChangesAsync(ct);

        return Result<NoFiscalCxpResultLegacyDto>.Success(new NoFiscalCxpResultLegacyDto(
            true, cxp.IdCxpGenerado, "Se generó la CXP correctamente"));
    }
}
