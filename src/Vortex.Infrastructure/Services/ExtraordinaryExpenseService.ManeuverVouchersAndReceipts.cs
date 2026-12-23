using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseService
{
    public async Task<Result<List<ManeuverVoucherDto>>> GetManeuverVouchersAsync(
        int companyId,
        ExtraordinaryManeuverVoucherStatus? status = null,
        int? vendorId = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ManeuverVouchers
                .Where(v => v.CompanyId == companyId && !v.IsDeleted);

            if (status.HasValue)
                query = query.Where(v => v.Status == status.Value);

            if (vendorId.HasValue && vendorId.Value > 0)
                query = query.Where(v => v.VendorId == vendorId.Value);

            var list = await query
                .OrderByDescending(v => v.VoucherDateUtc)
                .Select(v => MapManeuverToDto(v))
                .ToListAsync(ct);

            return Result<List<ManeuverVoucherDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar vales de maniobra para empresa {CompanyId}", companyId);
            return Result<List<ManeuverVoucherDto>>.Failure($"Error al listar vales: {ex.Message}");
        }
    }

    public async Task<Result<ManeuverVoucherDto>> GetManeuverVoucherByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ManeuverVouchers
                .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);

            if (entity == null)
                return Result<ManeuverVoucherDto>.Failure("Vale de maniobra no encontrado.");

            return Result<ManeuverVoucherDto>.Success(MapManeuverToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener vale de maniobra {Id}", id);
            return Result<ManeuverVoucherDto>.Failure($"Error al obtener vale: {ex.Message}");
        }
    }

    public async Task<Result<ManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateManeuverVoucherDto dto, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IExtraordinaryExpensePolicy>(dto.CompanyId);

            var count = await _dbContext.ManeuverVouchers.CountAsync(v => v.CompanyId == dto.CompanyId, ct);
            var folio = $"VMN-{DateTime.UtcNow:yyyy}-{count + 1:D5}";

            var entity = new ManeuverVoucher
            {
                CompanyId = dto.CompanyId,
                Folio = folio,
                VendorId = dto.VendorId,
                VendorName = dto.VendorName,
                RelatedToTrip = dto.RelatedToTrip,
                TripAssignmentOrderId = dto.TripAssignmentOrderId,
                TripFolio = dto.TripFolio ?? string.Empty,
                TractorUnitId = dto.TractorUnitId,
                TractorUnitCode = dto.TractorUnitCode ?? string.Empty,
                DriverEmployeeId = dto.DriverEmployeeId,
                DriverFullName = dto.DriverFullName,
                RequestingDriverId = dto.RequestingDriverId,
                RequestingDriverFullName = dto.RequestingDriverFullName,
                VoucherDateUtc = dto.VoucherDateUtc,
                Amount = dto.Amount,
                Status = ExtraordinaryManeuverVoucherStatus.Emitido,
                Comments = dto.Comments,
                BaseLocationCode = dto.BaseLocationCode,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DESPACHADOR_PATIO"
            };

            if (!policy.IsManeuverVoucherValid(entity, out var validationError))
            {
                return Result<ManeuverVoucherDto>.Failure(validationError);
            }

            var signatureRaw = $"{entity.CompanyId}|{entity.Folio}|{entity.VendorId}|{entity.Amount}|{entity.VoucherDateUtc:O}";
            entity.DigitalSignatureSha256 = ComputeSha256(signatureRaw);

            _dbContext.ManeuverVouchers.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ManeuverVoucherDto>.Success(MapManeuverToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear vale de maniobra");
            return Result<ManeuverVoucherDto>.Failure($"Error al crear vale: {ex.Message}");
        }
    }

    public async Task<Result<ManeuverVoucherDto>> AuthorizeManeuverVoucherAsync(AuthorizeExtraordinaryManeuverVoucherDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ManeuverVouchers
                .FirstOrDefaultAsync(v => v.Id == dto.VoucherId && !v.IsDeleted, ct);

            if (entity == null)
                return Result<ManeuverVoucherDto>.Failure("Vale de maniobra no encontrado.");

            if (dto.Approved)
            {
                entity.Status = ExtraordinaryManeuverVoucherStatus.AutorizadoOperaciones;
                entity.AuthorizedBy = dto.AuthorizerUser;
                entity.AuthorizedAtUtc = DateTime.UtcNow;
                entity.DigitalSignatureSha256 = ComputeSha256($"{entity.CompanyId}|{entity.Folio}|AUTORIZADO|{dto.AuthorizerUser}|{DateTime.UtcNow:O}");
            }
            else
            {
                entity.Status = ExtraordinaryManeuverVoucherStatus.Cancelado;
                entity.CancellationReason = dto.Comments ?? "Cancelado por supervisión de maniobras.";
            }

            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = dto.AuthorizerUser;

            await _dbContext.SaveChangesAsync(ct);
            return Result<ManeuverVoucherDto>.Success(MapManeuverToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar vale de maniobra {VoucherId}", dto.VoucherId);
            return Result<ManeuverVoucherDto>.Failure($"Error al autorizar vale: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelManeuverVoucherAsync(int id, string reason, string user, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ManeuverVouchers
                .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);

            if (entity == null)
                return Result<bool>.Failure("Vale de maniobra no encontrado.");

            if (entity.Status == ExtraordinaryManeuverVoucherStatus.ConciliadoCXP)
                return Result<bool>.Failure("El vale ya se encuentra conciliado en Cuentas por Pagar; no puede cancelarse.");

            entity.Status = ExtraordinaryManeuverVoucherStatus.Cancelado;
            entity.CancellationReason = reason;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar vale de maniobra {Id}", id);
            return Result<bool>.Failure($"Error al cancelar vale: {ex.Message}");
        }
    }

    public async Task<Result<ExpenseSettlementReceiptDto>> GenerateExpenseReceiptAsync(GenerateExpenseReceiptDto dto, CancellationToken ct = default)
    {
        try
        {
            var expenses = await _dbContext.ExtraordinaryExpenses
                .Where(e => dto.ExpenseIds.Contains(e.Id) && e.CompanyId == dto.CompanyId && !e.IsDeleted)
                .ToListAsync(ct);

            if (expenses.Count == 0)
                return Result<ExpenseSettlementReceiptDto>.Failure("No se encontraron gastos válidos para generar el recibo.");

            var count = await _dbContext.ExpenseSettlementReceipts.CountAsync(r => r.CompanyId == dto.CompanyId, ct);
            var folio = $"REC-GEX-{DateTime.UtcNow:yyyy}-{count + 1:D5}";

            var totalPerceptions = expenses.Where(e => e.ExpenseType == 1).Sum(e => e.Amount);
            var totalDeductions = expenses.Where(e => e.ExpenseType == -1).Sum(e => e.Amount);
            var netAmount = totalPerceptions - totalDeductions;

            var receiptHash = ComputeSha256($"{dto.CompanyId}|{folio}|{dto.DriverEmployeeId}|{netAmount}|{expenses.Count}|{DateTime.UtcNow:O}");

            var receipt = new ExpenseSettlementReceipt
            {
                CompanyId = dto.CompanyId,
                ReceiptFolio = folio,
                DriverEmployeeId = dto.DriverEmployeeId,
                DriverFullName = dto.DriverFullName,
                SettlementDateUtc = DateTime.UtcNow,
                TotalExpensesPerception = totalPerceptions,
                TotalDeductions = totalDeductions,
                NetSettlementAmount = netAmount,
                Status = "GENERADO",
                GeneratedByUser = dto.GeneratedByUser,
                ReceiptHashSha256 = receiptHash,
                Comments = dto.Comments,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.GeneratedByUser
            };

            _dbContext.ExpenseSettlementReceipts.Add(receipt);
            await _dbContext.SaveChangesAsync(ct);

            foreach (var exp in expenses)
            {
                exp.ReceiptId = receipt.Id;
                exp.ReceiptGenerated = true;
                exp.Status = ExtraordinaryExpenseStatus.ComprobadoEnRecibo;
                exp.UpdatedAtUtc = DateTime.UtcNow;
                exp.UpdatedBy = dto.GeneratedByUser;
            }

            await _dbContext.SaveChangesAsync(ct);

            var itemsDto = expenses.Select(e => MapToDto(e)).ToList();

            var receiptDto = new ExpenseSettlementReceiptDto(
                receipt.Id,
                receipt.CompanyId,
                receipt.ReceiptFolio,
                receipt.DriverEmployeeId,
                receipt.DriverFullName,
                receipt.SettlementDateUtc,
                receipt.TotalExpensesPerception,
                receipt.TotalDeductions,
                receipt.NetSettlementAmount,
                receipt.Status,
                receipt.GeneratedByUser,
                receipt.ReceiptHashSha256,
                receipt.Comments,
                itemsDto,
                receipt.CreatedAtUtc
            );

            return Result<ExpenseSettlementReceiptDto>.Success(receiptDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar recibo de liquidación de gastos");
            return Result<ExpenseSettlementReceiptDto>.Failure($"Error al generar recibo: {ex.Message}");
        }
    }

    public async Task<Result<List<ExpenseSettlementReceiptDto>>> GetExpenseReceiptsAsync(int companyId, int? driverId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ExpenseSettlementReceipts
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (driverId.HasValue && driverId.Value > 0)
                query = query.Where(r => r.DriverEmployeeId == driverId.Value);

            var list = await query
                .OrderByDescending(r => r.SettlementDateUtc)
                .ToListAsync(ct);

            var result = new List<ExpenseSettlementReceiptDto>();
            foreach (var r in list)
            {
                var items = await _dbContext.ExtraordinaryExpenses
                    .Where(e => e.ReceiptId == r.Id && !e.IsDeleted)
                    .Select(e => MapToDto(e))
                    .ToListAsync(ct);

                result.Add(new ExpenseSettlementReceiptDto(
                    r.Id,
                    r.CompanyId,
                    r.ReceiptFolio,
                    r.DriverEmployeeId,
                    r.DriverFullName,
                    r.SettlementDateUtc,
                    r.TotalExpensesPerception,
                    r.TotalDeductions,
                    r.NetSettlementAmount,
                    r.Status,
                    r.GeneratedByUser,
                    r.ReceiptHashSha256,
                    r.Comments,
                    items,
                    r.CreatedAtUtc
                ));
            }

            return Result<List<ExpenseSettlementReceiptDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar recibos para empresa {CompanyId}", companyId);
            return Result<List<ExpenseSettlementReceiptDto>>.Failure($"Error al listar recibos: {ex.Message}");
        }
    }
}
