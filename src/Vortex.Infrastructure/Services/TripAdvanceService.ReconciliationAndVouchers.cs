using System;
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

public partial class TripAdvanceService
{
    public async Task<Result<PagedResult<TripExpenseVoucherExpenseDto>>> GetExpenseVouchersAsync(
        int companyId, int? advanceRequestId, string? reviewStatus, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TripExpenseVouchers
                .Where(v => v.CompanyId == companyId && !v.IsDeleted);

            if (advanceRequestId.HasValue)
            {
                query = query.Where(v => v.TripAdvanceRequestId == advanceRequestId.Value);
            }

            if (!string.IsNullOrWhiteSpace(reviewStatus))
            {
                query = query.Where(v => v.ReviewStatus == reviewStatus);
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(v => v.ExpenseDateUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(v => MapToVoucherDto(v))
                .ToListAsync(ct);

            return Result<PagedResult<TripExpenseVoucherExpenseDto>>.Success(
                new PagedResult<TripExpenseVoucherExpenseDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar comprobaciones para empresa {CompanyId}", companyId);
            return Result<PagedResult<TripExpenseVoucherExpenseDto>>.Failure($"Error al consultar comprobaciones: {ex.Message}");
        }
    }

    public async Task<Result<TripExpenseVoucherExpenseDto>> CreateExpenseVoucherAsync(
        int companyId, RegisterExpenseVoucherDto dto, string createdBy, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITripAdvancePolicy>(companyId);

            var advance = await _dbContext.TripAdvanceRequests
                .FirstOrDefaultAsync(a => a.Id == dto.TripAdvanceRequestId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (advance == null)
                return Result<TripExpenseVoucherExpenseDto>.Failure($"No se encontró la solicitud de anticipo con ID {dto.TripAdvanceRequestId}.");

            var expense = new TripExpenseVoucherExpense
            {
                CompanyId = companyId,
                TripAdvanceRequestId = dto.TripAdvanceRequestId,
                ExpenseCategory = dto.ExpenseCategory,
                IsFiscalCfdi = dto.IsFiscalCfdi,
                CfdiUuid = dto.CfdiUuid,
                VendorRfc = dto.VendorRfc,
                VendorBusinessName = dto.VendorBusinessName,
                InvoiceFolio = dto.InvoiceFolio,
                ExpenseDateUtc = dto.ExpenseDateUtc,
                SubtotalAmount = dto.SubtotalAmount,
                VatAmount = dto.VatAmount,
                IepsAmount = dto.IepsAmount,
                RetentionAmount = dto.RetentionAmount,
                TotalAmount = dto.TotalAmount,
                Currency = dto.Currency,
                ExchangeRate = dto.ExchangeRate,
                IsDeductible = dto.IsFiscalCfdi || policy.AllowNonFiscalExpensesWithoutReceipt,
                IsFacilidadesAdministrativasRmf = dto.IsFacilidadesAdministrativasRmf,
                AttachmentFileName = dto.AttachmentFileName,
                AttachmentUrl = dto.AttachmentUrl,
                Notes = dto.Notes,
                ReviewStatus = "PENDIENTE_REVISION",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            var (isValid, errorMessage) = policy.ValidateExpenseVoucher(expense);
            if (!isValid)
            {
                return Result<TripExpenseVoucherExpenseDto>.Failure(errorMessage ?? "Comprobación rechazada por política tenant.");
            }

            _dbContext.TripExpenseVouchers.Add(expense);

            advance.TotalVouchedAmount += dto.TotalAmount;
            advance.BalanceDifferenceAmount = advance.TotalDisbursedAmount - advance.TotalVouchedAmount;
            if (advance.Status == "DISPERSADO_PAGADO")
            {
                advance.Status = "EN_COMPROBACION";
            }
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = createdBy;

            await _dbContext.SaveChangesAsync(ct);
            return Result<TripExpenseVoucherExpenseDto>.Success(MapToVoucherDto(expense));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar comprobante de gasto para anticipo {TripAdvanceRequestId}", dto.TripAdvanceRequestId);
            return Result<TripExpenseVoucherExpenseDto>.Failure($"Error al registrar gasto: {ex.Message}");
        }
    }

    public async Task<Result<TripExpenseVoucherExpenseDto>> ReviewExpenseVoucherAsync(
        int id, int companyId, ReviewExpenseVoucherDto dto, CancellationToken ct = default)
    {
        try
        {
            var voucher = await _dbContext.TripExpenseVouchers
                .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, ct);

            if (voucher == null)
                return Result<TripExpenseVoucherExpenseDto>.Failure($"No se encontró el comprobante con ID {id}.");

            voucher.ReviewStatus = dto.ReviewStatus;
            voucher.ReviewedBy = dto.ReviewedBy;
            voucher.ReviewedAtUtc = DateTime.UtcNow;
            voucher.ObjectionReason = dto.ObjectionReason;
            voucher.UpdatedAtUtc = DateTime.UtcNow;
            voucher.UpdatedBy = dto.ReviewedBy;

            await _dbContext.SaveChangesAsync(ct);
            return Result<TripExpenseVoucherExpenseDto>.Success(MapToVoucherDto(voucher));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al auditar comprobante {Id}", id);
            return Result<TripExpenseVoucherExpenseDto>.Failure($"Error al auditar comprobante: {ex.Message}");
        }
    }

    public async Task<Result<AdvanceLiquidationBalanceDto>> GenerateLiquidationBalanceAsync(
        int advanceRequestId, int companyId, string settledBy, string settlementAction, string? notes, CancellationToken ct = default)
    {
        try
        {
            var advance = await _dbContext.TripAdvanceRequests
                .FirstOrDefaultAsync(a => a.Id == advanceRequestId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (advance == null)
                return Result<AdvanceLiquidationBalanceDto>.Failure($"No se encontró la solicitud de anticipo con ID {advanceRequestId}.");

            var vouchers = await _dbContext.TripExpenseVouchers
                .Where(v => v.TripAdvanceRequestId == advanceRequestId && v.CompanyId == companyId && !v.IsDeleted && v.ReviewStatus != "OBJETADO_RECHAZADO")
                .ToListAsync(ct);

            var disbursed = advance.TotalDisbursedAmount;
            var fiscalTotal = vouchers.Where(v => v.IsFiscalCfdi).Sum(v => v.TotalAmount);
            var nonFiscalTotal = vouchers.Where(v => !v.IsFiscalCfdi).Sum(v => v.TotalAmount);
            var totalVouched = fiscalTotal + nonFiscalTotal;
            var netDiff = disbursed - totalVouched;

            string resolutionType = netDiff switch
            {
                > 0 => "OPERATOR_DEBT_TO_COMPANY",
                < 0 => "COMPANY_DEBT_TO_OPERATOR",
                _ => "SQUARE_BALANCED"
            };

            var balance = await _dbContext.AdvanceLiquidationBalances
                .FirstOrDefaultAsync(b => b.TripAdvanceRequestId == advanceRequestId && b.CompanyId == companyId && !b.IsDeleted, ct);

            if (balance == null)
            {
                balance = new AdvanceLiquidationBalance
                {
                    CompanyId = companyId,
                    TripAdvanceRequestId = advanceRequestId,
                    AssignmentOrderId = advance.AssignmentOrderId,
                    OperatorEmployeeId = advance.OperatorEmployeeId,
                    OperatorName = advance.OperatorName,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = settledBy
                };
                _dbContext.AdvanceLiquidationBalances.Add(balance);
            }

            balance.DisbursedAdvanceTotal = disbursed;
            balance.FiscalVouchedTotal = fiscalTotal;
            balance.NonFiscalVouchedTotal = nonFiscalTotal;
            balance.TotalVouchedAmount = totalVouched;
            balance.NetBalanceDifference = netDiff;
            balance.BalanceResolutionType = resolutionType;
            balance.SettlementAction = settlementAction;
            balance.SettledAtUtc = DateTime.UtcNow;
            balance.SettledBy = settledBy;
            balance.Status = "CONCILIADO_CERRADO";
            balance.SettlementNotes = notes;
            balance.UpdatedAtUtc = DateTime.UtcNow;
            balance.UpdatedBy = settledBy;

            advance.TotalVouchedAmount = totalVouched;
            advance.BalanceDifferenceAmount = netDiff;
            if (resolutionType == "SQUARE_BALANCED")
            {
                advance.Status = "COMPROBADO_CUADRADO";
            }
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = settledBy;

            await _dbContext.SaveChangesAsync(ct);

            return Result<AdvanceLiquidationBalanceDto>.Success(MapToBalanceDto(balance));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar balance de liquidación para anticipo {AdvanceRequestId}", advanceRequestId);
            return Result<AdvanceLiquidationBalanceDto>.Failure($"Error al generar balance: {ex.Message}");
        }
    }

    public async Task<Result<AdvanceLiquidationBalanceDto>> GetLiquidationBalanceByAdvanceIdAsync(
        int advanceRequestId, int companyId, CancellationToken ct = default)
    {
        try
        {
            var balance = await _dbContext.AdvanceLiquidationBalances
                .FirstOrDefaultAsync(b => b.TripAdvanceRequestId == advanceRequestId && b.CompanyId == companyId && !b.IsDeleted, ct);

            if (balance == null)
                return Result<AdvanceLiquidationBalanceDto>.Failure($"No se ha generado balance de liquidación para el anticipo {advanceRequestId}.");

            return Result<AdvanceLiquidationBalanceDto>.Success(MapToBalanceDto(balance));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener balance de liquidación para anticipo {AdvanceRequestId}", advanceRequestId);
            return Result<AdvanceLiquidationBalanceDto>.Failure($"Error al obtener balance: {ex.Message}");
        }
    }
}
