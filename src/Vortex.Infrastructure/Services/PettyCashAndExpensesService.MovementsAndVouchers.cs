using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.PettyCash.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashAndExpensesService
{
    public async Task<Result<PettyCashMovementDto>> CreateMovementAsync(
        CreatePettyCashMovementPayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _movementValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<PettyCashMovementDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();
            var policy = _policyProvider.GetPolicy<IPettyCashAndExpensesPolicy>(companyId);

            var fund = await _dbContext.OperationalCashFunds
                .FirstOrDefaultAsync(f => f.Id == payload.FundId && f.CompanyId == companyId, cancellationToken);
            if (fund == null)
                return Result<PettyCashMovementDto>.Failure("El fondo de caja chica especificado no existe.");

            if (!Enum.TryParse<OperationalCashMovementType>(payload.MovementType, true, out var movementType))
                movementType = OperationalCashMovementType.EGRESO_GASTO;

            if (movementType == OperationalCashMovementType.EGRESO_GASTO)
            {
                decimal maxCashLimit = policy.GetMaxCashVoucherLimitMxn();
                if (payload.TotalAmount > maxCashLimit)
                {
                    return Result<PettyCashMovementDto>.Failure(
                        $"El importe (${payload.TotalAmount:N2} MXN) excede el límite máximo de efectivo (${maxCashLimit:N2} MXN) permitido por política empresarial.");
                }

                if (fund.CurrentBalance < payload.TotalAmount)
                {
                    return Result<PettyCashMovementDto>.Failure(
                        $"Saldo insuficiente en el fondo '{fund.FundName}'. Saldo disponible: ${fund.CurrentBalance:N2} MXN.");
                }

                fund.CurrentBalance -= payload.TotalAmount;
            }
            else if (movementType == OperationalCashMovementType.REPOSICION_FONDO || movementType == OperationalCashMovementType.INGRESO_REEMBOLSO)
            {
                fund.CurrentBalance += payload.TotalAmount;
                if (fund.CurrentBalance > fund.AssignedAmount)
                {
                    fund.CurrentBalance = fund.AssignedAmount;
                }
            }

            string folio = $"MOV-{fund.FundCode}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

            var movement = new OperationalCashMovement
            {
                CompanyId = companyId,
                FundId = payload.FundId,
                MovementFolio = folio,
                MovementType = movementType,
                MovementDate = payload.MovementDate,
                RequestingEmployeeId = payload.RequestingEmployeeId,
                RequestingEmployeeName = payload.RequestingEmployeeName ?? string.Empty,
                SubtotalAmount = payload.SubtotalAmount,
                TaxesAmount = payload.TaxesAmount,
                TotalAmount = payload.TotalAmount,
                BeneficiaryOrPayee = payload.BeneficiaryOrPayee ?? string.Empty,
                ConceptReason = payload.ConceptReason.Trim(),
                ReferenceFolio = payload.ReferenceFolio ?? string.Empty,
                ApprovalStatus = OperationalCashApprovalStatus.CONFIRMADO,
                Notes = payload.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.OperationalCashMovements.Add(movement);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new PettyCashMovementDto(
                movement.Id,
                movement.CompanyId,
                movement.FundId,
                fund.FundName,
                movement.MovementFolio,
                movement.MovementType.ToString(),
                movement.MovementDate,
                movement.RequestingEmployeeId,
                movement.RequestingEmployeeName,
                movement.SubtotalAmount,
                movement.TaxesAmount,
                movement.TotalAmount,
                movement.BeneficiaryOrPayee,
                movement.ConceptReason,
                movement.ReferenceFolio,
                movement.ApprovalStatus.ToString(),
                movement.ApprovedBy,
                movement.ApprovedAtUtc,
                movement.Notes,
                0,
                movement.CreatedAtUtc
            );

            return Result<PettyCashMovementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registrando movimiento en fondo {FundId}", payload.FundId);
            return Result<PettyCashMovementDto>.Failure($"Error al crear el movimiento de caja chica: {ex.Message}");
        }
    }

    public async Task<List<PettyCashMovementDto>> GetMovementsAsync(int? fundId = null, CancellationToken cancellationToken = default)
    {
        int companyId = GetCurrentCompanyId();
        var query = _dbContext.OperationalCashMovements
            .AsNoTracking()
            .Include(m => m.Fund)
            .Include(m => m.VoucherDetails)
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (fundId.HasValue && fundId.Value > 0)
        {
            query = query.Where(m => m.FundId == fundId.Value);
        }

        return await query
            .OrderByDescending(m => m.MovementDate)
            .Select(m => new PettyCashMovementDto(
                m.Id,
                m.CompanyId,
                m.FundId,
                m.Fund != null ? m.Fund.FundName : "N/A",
                m.MovementFolio,
                m.MovementType.ToString(),
                m.MovementDate,
                m.RequestingEmployeeId,
                m.RequestingEmployeeName,
                m.SubtotalAmount,
                m.TaxesAmount,
                m.TotalAmount,
                m.BeneficiaryOrPayee,
                m.ConceptReason,
                m.ReferenceFolio,
                m.ApprovalStatus.ToString(),
                m.ApprovedBy,
                m.ApprovedAtUtc,
                m.Notes,
                m.VoucherDetails.Count,
                m.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<PettyCashVoucherDetailDto>> CreateVoucherDetailAsync(
        AddVoucherDetailPayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _voucherValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<PettyCashVoucherDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();
            var policy = _policyProvider.GetPolicy<IPettyCashAndExpensesPolicy>(companyId);

            var movement = await _dbContext.OperationalCashMovements
                .FirstOrDefaultAsync(m => m.Id == payload.MovementId && m.CompanyId == companyId, cancellationToken);
            if (movement == null)
                return Result<PettyCashVoucherDetailDto>.Failure("El movimiento de caja chica especificado no existe.");

            if (policy.RequiresFiscalCfdi(payload.Total, payload.ExpenseConceptCode) && string.IsNullOrWhiteSpace(payload.FiscalUuid))
            {
                return Result<PettyCashVoucherDetailDto>.Failure(
                    $"Por política empresarial, comprobantes superiores al umbral o de combustible requieren UUID de CFDI fiscal obligatorio.");
            }

            var voucher = new OperationalCashVoucher
            {
                CompanyId = companyId,
                MovementId = payload.MovementId,
                ExpenseConceptId = payload.ExpenseConceptId,
                ExpenseConceptCode = payload.ExpenseConceptCode?.Trim() ?? string.Empty,
                ExpenseConceptName = payload.ExpenseConceptName.Trim(),
                FiscalUuid = payload.FiscalUuid?.Trim() ?? string.Empty,
                InvoiceFolio = payload.InvoiceFolio?.Trim() ?? string.Empty,
                SupplierTaxId = payload.SupplierTaxId?.Trim() ?? string.Empty,
                SupplierName = payload.SupplierName?.Trim() ?? string.Empty,
                Subtotal = payload.Subtotal,
                Taxes = payload.Taxes,
                Total = payload.Total,
                IsDeductibleSat = payload.IsDeductibleSat,
                AttachmentFileName = payload.AttachmentFileName,
                Notes = payload.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.OperationalCashVouchers.Add(voucher);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new PettyCashVoucherDetailDto(
                voucher.Id,
                voucher.CompanyId,
                voucher.MovementId,
                voucher.ExpenseConceptId,
                voucher.ExpenseConceptCode,
                voucher.ExpenseConceptName,
                voucher.FiscalUuid,
                voucher.InvoiceFolio,
                voucher.SupplierTaxId,
                voucher.SupplierName,
                voucher.Subtotal,
                voucher.Taxes,
                voucher.Total,
                voucher.IsDeductibleSat,
                voucher.AttachmentFileName,
                voucher.Notes
            );

            return Result<PettyCashVoucherDetailDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error agregando comprobante al movimiento {MovementId}", payload.MovementId);
            return Result<PettyCashVoucherDetailDto>.Failure($"Error al agregar comprobante de gasto: {ex.Message}");
        }
    }

    public async Task<List<PettyCashVoucherDetailDto>> GetVoucherDetailsAsync(int movementId, CancellationToken cancellationToken = default)
    {
        int companyId = GetCurrentCompanyId();
        return await _dbContext.OperationalCashVouchers
            .AsNoTracking()
            .Where(v => v.MovementId == movementId && v.CompanyId == companyId && !v.IsDeleted)
            .OrderBy(v => v.Id)
            .Select(v => new PettyCashVoucherDetailDto(
                v.Id,
                v.CompanyId,
                v.MovementId,
                v.ExpenseConceptId,
                v.ExpenseConceptCode,
                v.ExpenseConceptName,
                v.FiscalUuid,
                v.InvoiceFolio,
                v.SupplierTaxId,
                v.SupplierName,
                v.Subtotal,
                v.Taxes,
                v.Total,
                v.IsDeductibleSat,
                v.AttachmentFileName,
                v.Notes
            ))
            .ToListAsync(cancellationToken);
    }
}
