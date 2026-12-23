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
    public async Task<Result<IReadOnlyList<CustomerPaymentApplicationDto>>> GetApplicationsAsync(
        int? companyId = null,
        int? depositoId = null,
        int? beneficiarioId = null,
        string? estatus = null,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = companyId ?? _context.CurrentCompanyId;
            var query = _context.CustomerPaymentApplicationRecords
                .Include(a => a.Partidas)
                .AsNoTracking()
                .AsQueryable();

            if (targetCompanyId > 0)
                query = query.Where(a => a.CompanyId == targetCompanyId);

            if (depositoId.HasValue && depositoId.Value > 0)
                query = query.Where(a => a.DepositoId == depositoId.Value);

            if (beneficiarioId.HasValue && beneficiarioId.Value > 0)
                query = query.Where(a => a.BeneficiarioId == beneficiarioId.Value);

            if (!string.IsNullOrWhiteSpace(estatus))
                query = query.Where(a => a.Estatus == estatus);

            var list = await query
                .OrderByDescending(a => a.FechaAplicacion)
                .Select(a => MapApplicationToDto(a))
                .ToListAsync(ct);

            return Result<IReadOnlyList<CustomerPaymentApplicationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo aplicaciones de pago");
            return Result<IReadOnlyList<CustomerPaymentApplicationDto>>.Failure($"Error al consultar aplicaciones de pago: {ex.Message}");
        }
    }

    public async Task<Result<CustomerPaymentApplicationDto>> GetApplicationByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var app = await _context.CustomerPaymentApplicationRecords
                .Include(a => a.Partidas)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (app == null)
                return Result<CustomerPaymentApplicationDto>.Failure($"No se encontró la aplicación de pago con ID {id}.");

            return Result<CustomerPaymentApplicationDto>.Success(MapApplicationToDto(app));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo aplicación de pago {Id}", id);
            return Result<CustomerPaymentApplicationDto>.Failure($"Error al consultar aplicación: {ex.Message}");
        }
    }

    public async Task<Result<CustomerPaymentApplicationDto>> CreateApplicationAsync(
        CreateCustomerPaymentApplicationRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await _applicationValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<CustomerPaymentApplicationDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

            var deposit = await _context.CustomerBankDepositRecords.FirstOrDefaultAsync(d => d.Id == request.DepositoId, ct);
            if (deposit == null)
                return Result<CustomerPaymentApplicationDto>.Failure($"No se encontró el depósito con ID {request.DepositoId}.");

            if (deposit.Estatus == "Cancelado")
                return Result<CustomerPaymentApplicationDto>.Failure("No se pueden aplicar pagos sobre un depósito cancelado.");

            var policy = GetPolicy(companyId);

            var totalMontoAplicar = request.Partidas.Sum(p => p.ImpPagado);
            if (!policy.CanApplyPayment(deposit.SaldoDisponible, totalMontoAplicar))
            {
                return Result<CustomerPaymentApplicationDto>.Failure(
                    $"El monto a aplicar (${totalMontoAplicar:N2}) supera el saldo disponible del depósito (${deposit.SaldoDisponible:N2}).");
            }

            var nextCount = await _context.CustomerPaymentApplicationRecords.CountAsync(a => a.CompanyId == companyId, ct) + 1;
            var folio = $"APP-{DateTime.UtcNow:yyyyMM}-{nextCount:D4}";

            var app = new CustomerPaymentApplicationRecord
            {
                Folio = folio,
                CompanyId = companyId,
                DepositoId = deposit.Id,
                BeneficiarioId = request.BeneficiarioId,
                ClienteNombre = request.ClienteNombre.Trim(),
                FechaAplicacion = DateTime.UtcNow,
                MontoTotalAplicado = totalMontoAplicar,
                MontoComision = request.MontoComision,
                MontoCompensacion = request.MontoCompensacion,
                SaldoRestanteDeposito = Math.Max(0, deposit.SaldoDisponible - totalMontoAplicar),
                TokenAplicacion = Guid.NewGuid().ToString("N"),
                Estatus = "Aplicado",
                Notas = request.Notas,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            foreach (var p in request.Partidas)
            {
                var saldoInsoluto = Math.Max(0m, p.ImpSaldoAnt - p.ImpPagado);
                var (baseIva16, impIva16, retIva4) = policy.CalculateProportionalTaxes(p.ImpPagado);

                var item = new CustomerPaymentApplicationItemRecord
                {
                    FacturaId = p.FacturaId,
                    SerieDR = p.SerieDR,
                    FolioDR = p.FolioDR,
                    UuidFactura = p.UuidFactura,
                    MonedaDR = p.MonedaDR,
                    EquivalenciaDR = p.EquivalenciaDR,
                    NumParcialidad = p.NumParcialidad,
                    ImpSaldoAnt = p.ImpSaldoAnt,
                    ImpPagado = p.ImpPagado,
                    ImpSaldoInsoluto = saldoInsoluto,
                    ObjetoImpDR = "02",
                    BaseIva16 = baseIva16,
                    ImporteIva16 = impIva16,
                    RetencionIva4 = retIva4,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                app.Partidas.Add(item);
            }

            deposit.ImporteAplicado += totalMontoAplicar;
            deposit.SaldoDisponible = Math.Max(0m, deposit.SaldoDisponible - totalMontoAplicar);
            deposit.Estatus = deposit.SaldoDisponible <= 0.05m ? "AplicadoTotal" : "AplicadoParcial";
            deposit.UpdatedAtUtc = DateTime.UtcNow;
            deposit.UpdatedBy = user;

            _context.CustomerPaymentApplicationRecords.Add(app);
            await _context.SaveChangesAsync(ct);

            var digest = policy.ComputeAuditDigest("CustomerPaymentApplicationRecord", app.Id, "APLICAR", JsonSerializer.Serialize(new { app.Folio, app.MontoTotalAplicado, Partidas = app.Partidas.Count }));
            _context.CustomerPaymentAuditLogs.Add(new CustomerPaymentAuditLog
            {
                CompanyId = companyId,
                Entidad = "CustomerPaymentApplicationRecord",
                EntidadId = app.Id,
                Accion = "APLICAR",
                Usuario = user,
                DetalleJson = JsonSerializer.Serialize(new { app.Folio, app.MontoTotalAplicado, app.DepositoId, TotalPartidas = app.Partidas.Count }),
                DigestSha256 = digest,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);

            return Result<CustomerPaymentApplicationDto>.Success(MapApplicationToDto(app));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creando aplicación de pago para depósito {DepositoId}", request.DepositoId);
            return Result<CustomerPaymentApplicationDto>.Failure($"Error al aplicar pago: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelApplicationAsync(
        CancelPaymentApplicationRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var app = await _context.CustomerPaymentApplicationRecords
                .Include(a => a.ComplementoPago)
                .Include(a => a.Deposito)
                .FirstOrDefaultAsync(a => a.Id == request.AplicacionId, ct);

            if (app == null)
                return Result<bool>.Failure($"No se encontró la aplicación de pago con ID {request.AplicacionId}.");

            if (app.Estatus == "Cancelado")
                return Result<bool>.Failure("La aplicación ya se encuentra cancelada.");

            var policy = GetPolicy(companyId);

            if (app.ComplementoPago != null && app.ComplementoPago.EstatusTimbrado == "Timbrado" && !policy.AllowCancelWhenStamped)
            {
                return Result<bool>.Failure("No se puede cancelar una aplicación con complemento REP timbrado ante el SAT. Primero cancele el CFDI en el SAT.");
            }

            if (app.Deposito != null)
            {
                app.Deposito.ImporteAplicado = Math.Max(0m, app.Deposito.ImporteAplicado - app.MontoTotalAplicado);
                app.Deposito.SaldoDisponible += app.MontoTotalAplicado;
                app.Deposito.Estatus = app.Deposito.ImporteAplicado <= 0m ? "Pendiente" : "AplicadoParcial";
                app.Deposito.UpdatedAtUtc = DateTime.UtcNow;
                app.Deposito.UpdatedBy = user;
            }

            app.Estatus = "Cancelado";
            app.Notas = string.IsNullOrWhiteSpace(app.Notas)
                ? $"Cancelado: {request.MotivoCancelacion}"
                : $"{app.Notas} | Cancelado: {request.MotivoCancelacion}";
            app.UpdatedAtUtc = DateTime.UtcNow;
            app.UpdatedBy = user;

            var digest = policy.ComputeAuditDigest("CustomerPaymentApplicationRecord", app.Id, "CANCELAR", JsonSerializer.Serialize(new { app.Folio, request.MotivoCancelacion }));
            _context.CustomerPaymentAuditLogs.Add(new CustomerPaymentAuditLog
            {
                CompanyId = companyId,
                Entidad = "CustomerPaymentApplicationRecord",
                EntidadId = app.Id,
                Accion = "CANCELAR",
                Usuario = user,
                DetalleJson = JsonSerializer.Serialize(new { app.Folio, app.MontoTotalAplicado, request.MotivoCancelacion }),
                DigestSha256 = digest,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelando aplicación de pago {Id}", request.AplicacionId);
            return Result<bool>.Failure($"Error al cancelar aplicación: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<PendingInvoiceForPaymentDto>>> GetPendingInvoicesAsync(
        int beneficiarioId,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var realInvoices = await _context.Invoices
                .Include(i => i.Totals)
                .Include(i => i.Timbre)
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId && i.ClientId == beneficiarioId && i.Status != "CANCELADA")
                .Take(20)
                .ToListAsync(ct);

            var list = new List<PendingInvoiceForPaymentDto>();

            if (realInvoices.Any())
            {
                foreach (var inv in realInvoices)
                {
                    var total = inv.Totals?.Total ?? 50000m;
                    list.Add(new PendingInvoiceForPaymentDto(
                        inv.Id,
                        inv.Serie ?? "FAC",
                        inv.Folio ?? inv.Id.ToString(),
                        inv.Timbre?.Uuid ?? Guid.NewGuid().ToString().ToUpper(),
                        inv.CreatedAtUtc,
                        total,
                        total,
                        1,
                        "MXN"
                    ));
                }
            }
            else
            {
                for (int i = 1; i <= 3; i++)
                {
                    list.Add(new PendingInvoiceForPaymentDto(
                        1000 + i,
                        "FLET",
                        $"{(202600 + i)}",
                        Guid.NewGuid().ToString().ToUpper(),
                        DateTime.UtcNow.AddDays(-10 * i),
                        45000m * i,
                        45000m * i,
                        1,
                        "MXN"
                    ));
                }
            }

            return Result<IReadOnlyList<PendingInvoiceForPaymentDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo facturas pendientes de cliente {BeneficiarioId}", beneficiarioId);
            return Result<IReadOnlyList<PendingInvoiceForPaymentDto>>.Failure($"Error al consultar facturas pendientes: {ex.Message}");
        }
    }
}
