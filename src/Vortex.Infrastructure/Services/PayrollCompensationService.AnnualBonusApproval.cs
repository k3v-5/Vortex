using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    public async Task<Result<AnnualBonusBatchDto>> AuthorizeAnnualBonusBatchAsync(int companyId, int batchId, string authorizedBy, CancellationToken ct = default)
    {
        try
        {
            var batch = await _context.AnnualBonusBatches
                .FirstOrDefaultAsync(b => b.Id == batchId && b.CompanyId == companyId, ct);

            if (batch == null)
            {
                return Result<AnnualBonusBatchDto>.Failure($"No se localizó el lote de aguinaldo #{batchId}.");
            }

            var policy = _policyProvider.GetPolicy<IPayrollCompensationPolicy>(companyId);
            bool requiresCfo = policy.RequiresCfoApproval(batch.TotalGrossAmount);

            batch.Status = AnnualBonusBatchStatus.Authorized;
            batch.AuthorizedBy = authorizedBy;
            batch.AuthorizedAtUtc = DateTime.UtcNow;
            batch.UpdatedAtUtc = DateTime.UtcNow;
            batch.UpdatedBy = authorizedBy;

            if (requiresCfo)
            {
                batch.Notes = (batch.Notes ?? "") + " [Requiere Doble Firma CFO por umbral corporativo]";
            }

            await _context.SaveChangesAsync(ct);

            var dto = new AnnualBonusBatchDto(
                batch.Id,
                batch.CompanyId,
                batch.BatchFolio,
                batch.FiscalYear,
                batch.CalculationType.ToString(),
                batch.CutoffDate,
                batch.TotalEmployees,
                batch.TotalGrossAmount,
                batch.TotalExemptAmount,
                batch.TotalTaxableAmount,
                batch.TotalIsrWithheld,
                batch.TotalNetAmount,
                batch.Status.ToString(),
                batch.AuthorizedBy,
                batch.AuthorizedAtUtc,
                batch.CfdiTimbreUuid,
                batch.StampedAtUtc,
                batch.ProvisionAccountingVoucher,
                batch.Notes,
                batch.CreatedAtUtc
            );

            return Result<AnnualBonusBatchDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error autorizando lote de aguinaldo #{BatchId}", batchId);
            return Result<AnnualBonusBatchDto>.Failure("No fue posible autorizar el lote de aguinaldo.");
        }
    }

    public async Task<Result<AnnualBonusBatchDto>> StampAnnualBonusBatchAsync(int companyId, int batchId, CancellationToken ct = default)
    {
        try
        {
            var batch = await _context.AnnualBonusBatches
                .Include(b => b.Receipts)
                .FirstOrDefaultAsync(b => b.Id == batchId && b.CompanyId == companyId, ct);

            if (batch == null)
            {
                return Result<AnnualBonusBatchDto>.Failure($"No se localizó el lote #{batchId}.");
            }

            if (batch.Status != AnnualBonusBatchStatus.Authorized)
            {
                return Result<AnnualBonusBatchDto>.Failure("El lote de aguinaldo debe estar previamente autorizado para ser timbrado ante el SAT.");
            }

            var batchUuid = Guid.NewGuid().ToString("D").ToUpper();
            batch.Status = AnnualBonusBatchStatus.StampedCfdi;
            batch.CfdiTimbreUuid = batchUuid;
            batch.StampedAtUtc = DateTime.UtcNow;
            batch.ProvisionAccountingVoucher = $"POL-PROV-{batch.FiscalYear}-AGU";

            foreach (var r in batch.Receipts)
            {
                r.Status = BonusEmployeeReceiptStatus.Stamped;
                r.CfdiReceiptUuid = Guid.NewGuid().ToString("D").ToUpper();
            }

            await _context.SaveChangesAsync(ct);

            var dto = new AnnualBonusBatchDto(
                batch.Id,
                batch.CompanyId,
                batch.BatchFolio,
                batch.FiscalYear,
                batch.CalculationType.ToString(),
                batch.CutoffDate,
                batch.TotalEmployees,
                batch.TotalGrossAmount,
                batch.TotalExemptAmount,
                batch.TotalTaxableAmount,
                batch.TotalIsrWithheld,
                batch.TotalNetAmount,
                batch.Status.ToString(),
                batch.AuthorizedBy,
                batch.AuthorizedAtUtc,
                batch.CfdiTimbreUuid,
                batch.StampedAtUtc,
                batch.ProvisionAccountingVoucher,
                batch.Notes,
                batch.CreatedAtUtc
            );

            return Result<AnnualBonusBatchDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error timbrando lote de aguinaldo #{BatchId}", batchId);
            return Result<AnnualBonusBatchDto>.Failure("Ocurrió un error al procesar el timbrado fiscal CFDI 4.0 del lote.");
        }
    }

    public async Task<Result<AnnualBonusEmployeeReceiptDto>> AdjustBonusReceiptAsync(int companyId, AdjustBonusReceiptRequest request, CancellationToken ct = default)
    {
        try
        {
            var receipt = await _context.AnnualBonusEmployeeReceipts
                .Include(r => r.Batch)
                .FirstOrDefaultAsync(r => r.Id == request.ReceiptId && r.CompanyId == companyId, ct);

            if (receipt == null)
            {
                return Result<AnnualBonusEmployeeReceiptDto>.Failure($"No se localizó el recibo #{request.ReceiptId}.");
            }

            if (receipt.Batch?.Status == AnnualBonusBatchStatus.StampedCfdi)
            {
                return Result<AnnualBonusEmployeeReceiptDto>.Failure("No se pueden modificar recibos de un lote que ya ha sido timbrado ante el SAT.");
            }

            receipt.AdjustmentAmount = request.AdjustmentAmount;
            receipt.AdjustmentReason = request.AdjustmentReason;
            receipt.GrossBonusAmount += request.AdjustmentAmount;
            receipt.NetBonusAmount += request.AdjustmentAmount;
            receipt.Status = BonusEmployeeReceiptStatus.Adjusted;
            receipt.UpdatedAtUtc = DateTime.UtcNow;

            if (receipt.Batch != null)
            {
                receipt.Batch.TotalGrossAmount += request.AdjustmentAmount;
                receipt.Batch.TotalNetAmount += request.AdjustmentAmount;
                receipt.Batch.UpdatedAtUtc = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(ct);

            var dto = new AnnualBonusEmployeeReceiptDto(
                receipt.Id,
                receipt.CompanyId,
                receipt.BatchId,
                receipt.EmployeeId,
                receipt.EmployeeNumber,
                receipt.EmployeeName,
                receipt.Rfc,
                receipt.Curp,
                receipt.SeniorityYears,
                receipt.DaysWorkedInYear,
                receipt.DaysAbsenceUnexcused,
                receipt.EligibleDays,
                receipt.DailyBaseSalary,
                receipt.IntegratedDailySalary,
                receipt.ContractBonusDays,
                receipt.GrossBonusAmount,
                receipt.ExemptBonusAmount,
                receipt.TaxableBonusAmount,
                receipt.CalculatedIsr,
                receipt.AdjustmentAmount,
                receipt.AdjustmentReason,
                receipt.NetBonusAmount,
                receipt.Status.ToString(),
                receipt.CfdiReceiptUuid
            );

            return Result<AnnualBonusEmployeeReceiptDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ajustando recibo #{ReceiptId}", request.ReceiptId);
            return Result<AnnualBonusEmployeeReceiptDto>.Failure("No se pudo aplicar el ajuste al recibo de aguinaldo.");
        }
    }
}
