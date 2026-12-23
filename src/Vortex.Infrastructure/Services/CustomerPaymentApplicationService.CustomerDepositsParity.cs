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

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<CustomerBankDepositLegacyResultDto>> SaveCustomerBankDepositLegacyAsync(
        SaveCustomerBankDepositLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (request.BeneficiarioId <= 0)
            return Result<CustomerBankDepositLegacyResultDto>.Failure("Debe seleccionar un cliente.");
        if (request.BancoCuentaId <= 0)
            return Result<CustomerBankDepositLegacyResultDto>.Failure("Debe tener una cuenta seleccionada.");
        if (request.ImporteTotal <= 0m)
            return Result<CustomerBankDepositLegacyResultDto>.Failure("El importe del depósito debe ser mayor a 0.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var comision = request.ComisionBancaria > 0m ? request.ComisionBancaria : request.Comision;
        var saldoDisponible = Math.Max(0m, request.ImporteTotal - comision + request.Compensacion - request.Factoraje);
        var tipoCambio = request.TipoCambio <= 0m ? 1m : request.TipoCambio;
        var moneda = NormalizeIsoCurrency(request.Moneda);

        CustomerBankDepositRecord entity;
        if (request.Id is > 0)
        {
            var found = await _context.CustomerBankDepositRecords
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == companyId && !d.IsDeleted, ct);
            if (found == null)
                return Result<CustomerBankDepositLegacyResultDto>.Failure($"No se encontró el depósito cliente con ID {request.Id.Value}.");
            entity = found;
        }
        else
        {
            var nextCount = await _context.CustomerBankDepositRecords.CountAsync(d => d.CompanyId == companyId, ct) + 1;
            entity = new CustomerBankDepositRecord
            {
                CompanyId = companyId,
                Folio = $"DEP-{DateTime.UtcNow:yyyyMM}-{nextCount:D4}",
                ImporteAplicado = 0m,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.CustomerBankDepositRecords.Add(entity);
        }

        entity.BeneficiarioId = request.BeneficiarioId;
        entity.ClienteNombre = request.ClienteNombre?.Trim() ?? string.Empty;
        entity.BancoCuentaId = request.BancoCuentaId;
        entity.CuentaBancaria = request.CuentaBancaria?.Trim() ?? string.Empty;
        entity.ClabeInterbancaria = request.ClabeInterbancaria?.Trim() ?? string.Empty;
        entity.TipoDeposito = string.IsNullOrWhiteSpace(request.TipoDeposito) ? "03" : request.TipoDeposito.Trim().ToUpperInvariant();
        entity.TipoCambio = tipoCambio;
        entity.ImporteTotal = Math.Round(request.ImporteTotal, 2, MidpointRounding.AwayFromZero);
        entity.SaldoDisponible = Math.Round(saldoDisponible, 2, MidpointRounding.AwayFromZero);
        entity.ComisionBancaria = Math.Round(comision, 2, MidpointRounding.AwayFromZero);
        entity.CompensacionReserva = Math.Round(request.Compensacion, 2, MidpointRounding.AwayFromZero);
        entity.Factoraje = Math.Round(request.Factoraje, 2, MidpointRounding.AwayFromZero);
        entity.FechaDeposito = request.FechaDeposito ?? DateTime.UtcNow;
        entity.ReferenciaSpei = request.Referencia?.Trim() ?? string.Empty;
        entity.Notas = request.Observaciones?.Trim();
        entity.Moneda = moneda;
        entity.Estatus = "Guardado";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        await _context.SaveChangesAsync(ct);

        var msg = $"Deposito Cliente {entity.Id} Guardado";
        return Result<CustomerBankDepositLegacyResultDto>.Success(new CustomerBankDepositLegacyResultDto(
            entity.Id,
            entity.Folio,
            entity.CompanyId,
            entity.ImporteTotal,
            entity.SaldoDisponible,
            msg
        ));
    }

    public async Task<Result<string>> DeleteCustomerBankDepositLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("ID de depósito inválido.");

        var deposit = await _context.CustomerBankDepositRecords
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (deposit == null)
            return Result<string>.Failure($"No se encontró el depósito cliente con ID {id}.");

        deposit.IsDeleted = true;
        deposit.DeletedAtUtc = DateTime.UtcNow;
        deposit.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        deposit.Estatus = "Eliminado";

        await _context.SaveChangesAsync(ct);

        var msg = $"Deposito Cliente {id} Eliminado";
        return Result<string>.Success(msg);
    }

    public async Task<PagedResult<CustomerBankDepositDto>> PickCustomerBankDepositsLegacyAsync(
        string? filter,
        int companyId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var targetPage = page < 1 ? 1 : page;
        var targetPageSize = pageSize < 1 ? 20 : pageSize;

        var query = _context.CustomerBankDepositRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(d =>
                d.Folio.ToLower().Contains(f) ||
                d.ClienteNombre.ToLower().Contains(f) ||
                d.ReferenciaSpei.ToLower().Contains(f) ||
                d.CuentaBancaria.ToLower().Contains(f));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(d => d.FechaDeposito)
            .Skip((targetPage - 1) * targetPageSize)
            .Take(targetPageSize)
            .Select(d => MapDepositToDto(d))
            .ToListAsync(ct);

        return PagedResult<CustomerBankDepositDto>.Create(items, totalCount, targetPage, targetPageSize);
    }
}
