using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<IReadOnlyList<CustomerBankDepositDto>>> GetDepositsAsync(
        int? companyId = null,
        int? beneficiarioId = null,
        string? estatus = null,
        string? search = null,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = companyId ?? _context.CurrentCompanyId;
            var query = _context.CustomerBankDepositRecords.AsNoTracking().AsQueryable();

            if (targetCompanyId > 0)
                query = query.Where(d => d.CompanyId == targetCompanyId);

            if (beneficiarioId.HasValue && beneficiarioId.Value > 0)
                query = query.Where(d => d.BeneficiarioId == beneficiarioId.Value);

            if (!string.IsNullOrWhiteSpace(estatus))
                query = query.Where(d => d.Estatus == estatus);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(d =>
                    d.Folio.ToLower().Contains(s) ||
                    d.ClienteNombre.ToLower().Contains(s) ||
                    d.ReferenciaSpei.ToLower().Contains(s) ||
                    d.ClaveRastreo.ToLower().Contains(s));
            }

            var list = await query
                .OrderByDescending(d => d.FechaDeposito)
                .Select(d => MapDepositToDto(d))
                .ToListAsync(ct);

            return Result<IReadOnlyList<CustomerBankDepositDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo depósitos bancarios de clientes");
            return Result<IReadOnlyList<CustomerBankDepositDto>>.Failure($"Error al consultar depósitos: {ex.Message}");
        }
    }

    public async Task<Result<CustomerBankDepositDto>> GetDepositByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var deposit = await _context.CustomerBankDepositRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (deposit == null)
                return Result<CustomerBankDepositDto>.Failure($"No se encontró el depósito bancario con ID {id}.");

            return Result<CustomerBankDepositDto>.Success(MapDepositToDto(deposit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo depósito bancario {Id}", id);
            return Result<CustomerBankDepositDto>.Failure($"Error al consultar depósito: {ex.Message}");
        }
    }

    public async Task<Result<CustomerBankDepositDto>> CreateDepositAsync(
        RegisterCustomerBankDepositRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await _depositValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<CustomerBankDepositDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

            var policy = GetPolicy(companyId);

            var totalDeclarado = request.ImporteTotal;
            if (!policy.ValidateDepositIntegrity(request.ImporteTotal, request.ComisionBancaria, request.CompensacionReserva, request.Factoraje, totalDeclarado))
            {
                return Result<CustomerBankDepositDto>.Failure("El cuadre aritmético del depósito bancario excede la tolerancia permitida por la empresa.");
            }

            if (policy.RequiresStrictSpeiTracking && string.IsNullOrWhiteSpace(request.ClaveRastreo))
            {
                return Result<CustomerBankDepositDto>.Failure("Para la política especializada es mandatoria la Clave de Rastreo SPEI Banxico de 30 caracteres.");
            }

            var saldoInicial = request.ImporteTotal - request.ComisionBancaria + request.CompensacionReserva - request.Factoraje;
            if (saldoInicial < 0) saldoInicial = 0;

            var nextCount = await _context.CustomerBankDepositRecords.CountAsync(d => d.CompanyId == companyId, ct) + 1;
            var folio = $"DEP-{DateTime.UtcNow:yyyyMM}-{nextCount:D4}";

            var deposit = new CustomerBankDepositRecord
            {
                Folio = folio,
                CompanyId = companyId,
                BeneficiarioId = request.BeneficiarioId,
                ClienteNombre = request.ClienteNombre.Trim(),
                RfcCliente = request.RfcCliente?.Trim() ?? string.Empty,
                BancoCuentaId = request.BancoCuentaId,
                BancoNombre = request.BancoNombre?.Trim() ?? string.Empty,
                CuentaBancaria = request.CuentaBancaria?.Trim() ?? string.Empty,
                ClabeInterbancaria = request.ClabeInterbancaria?.Trim() ?? string.Empty,
                FechaDeposito = request.FechaDeposito,
                ReferenciaSpei = request.ReferenciaSpei?.Trim() ?? string.Empty,
                ClaveRastreo = request.ClaveRastreo?.Trim() ?? string.Empty,
                ImporteTotal = request.ImporteTotal,
                ImporteAplicado = 0m,
                SaldoDisponible = saldoInicial,
                ComisionBancaria = request.ComisionBancaria,
                CompensacionReserva = request.CompensacionReserva,
                Factoraje = request.Factoraje,
                Moneda = request.Moneda,
                TipoCambio = request.TipoCambio,
                TipoDeposito = request.TipoDeposito,
                Estatus = "Pendiente",
                Conciliado = false,
                Notas = request.Notas,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _context.CustomerBankDepositRecords.Add(deposit);
            await _context.SaveChangesAsync(ct);

            var digest = policy.ComputeAuditDigest("CustomerBankDepositRecord", deposit.Id, "CREAR", JsonSerializer.Serialize(new { deposit.Folio, deposit.ImporteTotal, deposit.SaldoDisponible }));
            _context.CustomerPaymentAuditLogs.Add(new CustomerPaymentAuditLog
            {
                CompanyId = companyId,
                Entidad = "CustomerBankDepositRecord",
                EntidadId = deposit.Id,
                Accion = "CREAR",
                Usuario = user,
                DetalleJson = JsonSerializer.Serialize(new { deposit.Folio, deposit.ImporteTotal, deposit.SaldoDisponible, deposit.ClaveRastreo }),
                DigestSha256 = digest,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);

            return Result<CustomerBankDepositDto>.Success(MapDepositToDto(deposit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creando depósito bancario");
            return Result<CustomerBankDepositDto>.Failure($"Error al crear depósito: {ex.Message}");
        }
    }

    public async Task<Result<CustomerBankDepositDto>> ReconcileDepositSpeiAsync(
        ReconcileDepositSpeiRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await _speiValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<CustomerBankDepositDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

            var deposit = await _context.CustomerBankDepositRecords.FirstOrDefaultAsync(d => d.Id == request.DepositoId, ct);
            if (deposit == null)
                return Result<CustomerBankDepositDto>.Failure($"No se encontró el depósito con ID {request.DepositoId}.");

            deposit.Conciliado = true;
            deposit.FechaConciliacion = DateTime.UtcNow;
            deposit.UsuarioConcilia = user;
            deposit.ClaveRastreo = request.ClaveRastreoSpei;
            deposit.Notas = string.IsNullOrWhiteSpace(deposit.Notas)
                ? $"Conciliado SPEI: {request.Observaciones}"
                : $"{deposit.Notas} | Conciliado SPEI: {request.Observaciones}";
            deposit.UpdatedAtUtc = DateTime.UtcNow;
            deposit.UpdatedBy = user;

            var policy = GetPolicy(companyId);
            var digest = policy.ComputeAuditDigest("CustomerBankDepositRecord", deposit.Id, "CONCILIAR_SPEI", JsonSerializer.Serialize(new { request.ClaveRastreoSpei, request.FechaOperacionBanco }));

            _context.CustomerPaymentAuditLogs.Add(new CustomerPaymentAuditLog
            {
                CompanyId = companyId,
                Entidad = "CustomerBankDepositRecord",
                EntidadId = deposit.Id,
                Accion = "CONCILIAR_SPEI",
                Usuario = user,
                DetalleJson = JsonSerializer.Serialize(new { request.ClaveRastreoSpei, request.FechaOperacionBanco, request.BancoEmisorRfc }),
                DigestSha256 = digest,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);
            return Result<CustomerBankDepositDto>.Success(MapDepositToDto(deposit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error conciliando SPEI de depósito {DepositoId}", request.DepositoId);
            return Result<CustomerBankDepositDto>.Failure($"Error al conciliar SPEI: {ex.Message}");
        }
    }
}
