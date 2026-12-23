using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<AccountToAccountTransferOperationResult>> SaveAccountToAccountTransferLegacyAsync(
        CreateAccountToAccountTransferLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<AccountToAccountTransferOperationResult>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (request.IdBancoB <= 0)
        {
            return Result<AccountToAccountTransferOperationResult>.Failure("Debe seleccionar la cuenta de ingreso.", "INFLOW_ACCOUNT_REQUIRED");
        }

        if (request.TipoCambio <= 0)
        {
            return Result<AccountToAccountTransferOperationResult>.Failure("El tipo de cambio es requerido, favor de capturarlo.", "EXCHANGE_RATE_REQUIRED");
        }

        if (request.PeriodClosed)
        {
            return Result<AccountToAccountTransferOperationResult>.Failure("El periodo esta cerrado, favor de verificar con contabilidad.!", "CLOSED_ACCOUNTING_PERIOD");
        }

        AccountToAccountTransferRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.AccountToAccountTransferRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<AccountToAccountTransferOperationResult>.Failure("Registro no encontrado.", "NOT_FOUND");
            }

            existing.ReferenciaEgreso = request.ReferenciaEgreso;
            existing.ReferenciaIngreso = request.ReferenciaIngreso;
            existing.Fecha = request.Fecha;
            existing.Monto = request.Monto;
            existing.IdBancoA = request.IdBancoA;
            existing.IdBancoB = request.IdBancoB;
            existing.TipoCambio = request.TipoCambio;
            existing.Folio = request.FolioMovimiento;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = request.User ?? "SYSTEM";
            entity = existing;
        }
        else
        {
            entity = new AccountToAccountTransferRecord
            {
                Folio = request.FolioMovimiento,
                ReferenciaEgreso = request.ReferenciaEgreso,
                ReferenciaIngreso = request.ReferenciaIngreso,
                Fecha = request.Fecha ?? DateTime.UtcNow,
                Monto = request.Monto,
                IdBancoA = request.IdBancoA,
                IdBancoB = request.IdBancoB,
                TipoCambio = request.TipoCambio,
                IdPolizaContable = 1000 + (int)(DateTime.UtcNow.Ticks % 9000),
                Estatus = "ACTIVO",
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            await _context.AccountToAccountTransferRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result<AccountToAccountTransferOperationResult>.Success(
            new AccountToAccountTransferOperationResult(true, entity.Id, entity.IdPolizaContable, "Traspaso de cuenta generado correctamente."));
    }

    public async Task<Result<AccountToAccountTransferV2OperationResult>> SaveAccountToAccountTransferV2LegacyAsync(
        SaveAccountToAccountTransferV2LegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<AccountToAccountTransferV2OperationResult>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (request.IdBancoB <= 0)
        {
            return Result<AccountToAccountTransferV2OperationResult>.Failure("Debe seleccionar la cuenta de ingreso.", "INFLOW_ACCOUNT_REQUIRED");
        }

        if (request.PeriodClosedEgreso)
        {
            return Result<AccountToAccountTransferV2OperationResult>.Failure("El periodo esta cerrado, favor de verificar con contabilidad.!", "CLOSED_ACCOUNTING_PERIOD");
        }

        if (request.EsCompraVentaDolar && request.PeriodClosedIngreso)
        {
            return Result<AccountToAccountTransferV2OperationResult>.Failure("El periodo esta cerrado, favor de verificar con contabilidad.!", "CLOSED_ACCOUNTING_PERIOD");
        }

        var tipoCambioEgreso = string.Equals(request.MonedaEgreso, "PESOS", StringComparison.OrdinalIgnoreCase) ? 1.0m : (request.TipoCambioEgreso > 0 ? request.TipoCambioEgreso : 1.0m);
        var tipoCambioIngreso = string.Equals(request.MonedaIngreso, "PESOS", StringComparison.OrdinalIgnoreCase) ? 1.0m : (request.TipoCambioIngreso > 0 ? request.TipoCambioIngreso : 1.0m);

        AccountToAccountTransferV2Record entity;
        if (request.Id > 0)
        {
            var existing = await _context.AccountToAccountTransferV2Records
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<AccountToAccountTransferV2OperationResult>.Failure("Registro no encontrado.", "NOT_FOUND");
            }

            existing.FolioMovimientoEgreso = request.FolioMovimientoEgreso;
            existing.ReferenciaEgreso = request.ReferenciaEgreso;
            existing.FechaEgreso = request.FechaEgreso;
            existing.MontoEgreso = request.MontoEgreso;
            existing.TipoCambioEgreso = tipoCambioEgreso;
            existing.FolioMovimientoIngreso = request.FolioMovimientoIngreso;
            existing.ReferenciaIngreso = request.ReferenciaIngreso;
            existing.FechaIngreso = request.FechaIngreso;
            existing.MontoIngreso = request.MontoIngreso;
            existing.TipoCambioIngreso = tipoCambioIngreso;
            existing.EsCompraVentaDolar = request.EsCompraVentaDolar;
            existing.IdBancoA = request.IdBancoA;
            existing.IdBancoB = request.IdBancoB;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = request.User ?? "SYSTEM";
            entity = existing;
        }
        else
        {
            entity = new AccountToAccountTransferV2Record
            {
                FolioMovimientoEgreso = request.FolioMovimientoEgreso,
                ReferenciaEgreso = request.ReferenciaEgreso,
                FechaEgreso = request.FechaEgreso ?? DateTime.UtcNow,
                MontoEgreso = request.MontoEgreso,
                TipoCambioEgreso = tipoCambioEgreso,
                FolioMovimientoIngreso = request.FolioMovimientoIngreso,
                ReferenciaIngreso = request.ReferenciaIngreso,
                FechaIngreso = request.FechaIngreso ?? DateTime.UtcNow,
                MontoIngreso = request.MontoIngreso,
                TipoCambioIngreso = tipoCambioIngreso,
                EsCompraVentaDolar = request.EsCompraVentaDolar,
                IdBancoA = request.IdBancoA,
                IdBancoB = request.IdBancoB,
                IdDepositoEgreso = 2000 + (int)(DateTime.UtcNow.Ticks % 5000),
                IdDepositoIngreso = 7000 + (int)(DateTime.UtcNow.Ticks % 5000),
                IdPolizaDiario = 5000 + (int)(DateTime.UtcNow.Ticks % 4000),
                Estatus = "ACTIVO",
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            await _context.AccountToAccountTransferV2Records.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result<AccountToAccountTransferV2OperationResult>.Success(
            new AccountToAccountTransferV2OperationResult(
                true,
                entity.Id,
                entity.IdDepositoEgreso,
                entity.IdDepositoIngreso,
                entity.IdPolizaDiario,
                "Traspaso Realizado."));
    }

    public async Task<Result<AccountToAccountTransferV2Dto>> GetAccountToAccountTransferV2ByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<AccountToAccountTransferV2Dto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var record = await _context.AccountToAccountTransferV2Records
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<AccountToAccountTransferV2Dto>.Failure("Registro no encontrado.", "NOT_FOUND");
        }

        return Result<AccountToAccountTransferV2Dto>.Success(new AccountToAccountTransferV2Dto(
            record.Id,
            record.FolioMovimientoEgreso,
            record.ReferenciaEgreso,
            record.FechaEgreso,
            record.MontoEgreso,
            record.TipoCambioEgreso,
            record.FolioMovimientoIngreso,
            record.ReferenciaIngreso,
            record.FechaIngreso,
            record.MontoIngreso,
            record.TipoCambioIngreso,
            record.EsCompraVentaDolar,
            record.IdBancoA,
            record.IdBancoB,
            record.IdDepositoEgreso,
            record.IdDepositoIngreso,
            record.IdPolizaDiario,
            record.Estatus,
            record.CompanyId));
    }

    public async Task<Result<string>> DeleteAccountToAccountTransferV2LegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var record = await _context.AccountToAccountTransferV2Records
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<string>.Failure("no se pudo eliminar el movimiento.", "NOT_FOUND");
        }

        record.IsDeleted = true;
        record.DeletedAtUtc = DateTime.UtcNow;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Traspaso Eliminado.");
    }
}
