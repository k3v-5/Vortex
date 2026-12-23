using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TravelExpenseService
{
    public async Task<Result<TravelExpenseExpenseVoucherDto>> CreateExpenseVoucherAsync(int advanceId, RegisterTravelExpenseVoucherRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _voucherValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TravelExpenseExpenseVoucherDto>.Failure(validation.Errors.First().ErrorMessage);

        var advance = await _dbContext.TravelExpenseAdvances
            .Include(a => a.ExpenseVouchers)
            .FirstOrDefaultAsync(a => a.Id == advanceId, cancellationToken);

        if (advance == null)
            return Result<TravelExpenseExpenseVoucherDto>.Failure("No se encontró el anticipo de viáticos especificado.");

        if (advance.Status != TravelExpenseStatus.Dispersado && advance.Status != TravelExpenseStatus.EnComprobacion && advance.Status != TravelExpenseStatus.Comprobado)
            return Result<TravelExpenseExpenseVoucherDto>.Failure("El anticipo debe estar dispersado o en comprobación para registrar gastos.");

        var policy = _policyProvider.GetPolicy<ITravelExpensePolicy>(advance.CompanyId);

        if (!request.IsDeductible)
        {
            var baseAmount = advance.DisbursedAmount > 0 ? advance.DisbursedAmount : advance.AuthorizedAmount;
            var maxNonDeductibleCap = baseAmount * policy.MaxNonDeductiblePercentageAllowed;
            var projectedNonDeductible = advance.TotalNonDeductibleAmount + request.TotalAmount;

            if (projectedNonDeductible > maxNonDeductibleCap && !policy.AllowCashExpensesWithoutXml)
            {
                return Result<TravelExpenseExpenseVoucherDto>.Failure(
                    $"NON_DEDUCTIBLE_CAP_EXCEEDED: El gasto no deducible acumularía ${projectedNonDeductible:N2} MXN, superando el tope corporativo permitido del {policy.MaxNonDeductiblePercentageAllowed * 100:F0}% (${maxNonDeductibleCap:N2} MXN). Todo excedente requerirá autorización especial o descuento en nómina.");
            }
        }

        var voucher = new TravelExpenseExpenseVoucher
        {
            CompanyId = advance.CompanyId,
            TravelExpenseAdvanceId = advance.Id,
            ExpenseConceptCode = request.ExpenseConceptCode?.Trim() ?? "GASTO-GEN",
            ExpenseConceptName = request.ExpenseConceptName.Trim(),
            Category = request.Category,
            DocumentType = request.DocumentType,
            DocumentFolio = request.DocumentFolio?.Trim() ?? string.Empty,
            VendorRfc = request.VendorRfc?.Trim().ToUpperInvariant() ?? string.Empty,
            VendorName = request.VendorName?.Trim() ?? string.Empty,
            ExpenseDateUtc = request.ExpenseDateUtc,
            SubtotalAmount = request.SubtotalAmount,
            TaxAmount = request.TaxAmount,
            TotalAmount = request.TotalAmount,
            IsDeductible = request.IsDeductible,
            NonDeductibleReason = request.NonDeductibleReason?.Trim() ?? string.Empty,
            FiscalUuid = request.FiscalUuid?.Trim() ?? string.Empty,
            XmlVerificationStatus = request.DocumentType == ExpenseDocumentType.CfdiFactura ? "ValidoSAT" : "SinXml",
            OperationalVerificationStatus = VerificationStatus.Pendiente,
            AccountingVerificationStatus = VerificationStatus.Pendiente,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "OPERADOR"
        };

        if (request.Taxes != null && request.Taxes.Count > 0)
        {
            foreach (var t in request.Taxes)
            {
                voucher.Taxes.Add(new TravelExpenseVoucherTax
                {
                    TaxType = t.TaxType,
                    TaxRate = t.TaxRate,
                    BaseAmount = t.BaseAmount,
                    TaxAmount = t.TaxAmount,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "OPERADOR"
                });
            }
        }
        else if (request.TaxAmount > 0)
        {
            voucher.Taxes.Add(new TravelExpenseVoucherTax
            {
                TaxType = "IVA_16",
                TaxRate = 0.16m,
                BaseAmount = request.SubtotalAmount,
                TaxAmount = request.TaxAmount,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "OPERADOR"
            });
        }

        _dbContext.TravelExpenseExpenseVouchers.Add(voucher);

        advance.TotalVoucherExpenses += request.TotalAmount;
        if (request.IsDeductible)
            advance.TotalDeductibleAmount += request.TotalAmount;
        else
            advance.TotalNonDeductibleAmount += request.TotalAmount;

        advance.BalanceDifference = advance.DisbursedAmount - advance.TotalVoucherExpenses;
        advance.Status = TravelExpenseStatus.EnComprobacion;
        advance.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TravelExpenseExpenseVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<TravelExpenseExpenseVoucherDto>> ReviewOperationalVoucherAsync(int voucherId, VerifyVoucherOperationalRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _operationalValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TravelExpenseExpenseVoucherDto>.Failure(validation.Errors.First().ErrorMessage);

        var voucher = await _dbContext.TravelExpenseExpenseVouchers
            .Include(v => v.Taxes)
            .FirstOrDefaultAsync(v => v.Id == voucherId, cancellationToken);

        if (voucher == null)
            return Result<TravelExpenseExpenseVoucherDto>.Failure("No se encontró el comprobante de gasto especificado.");

        voucher.OperationalVerificationStatus = request.Approved ? VerificationStatus.Aprobado : VerificationStatus.Rechazado;
        voucher.OperationalVerifiedBy = request.VerifiedBy.Trim();
        voucher.OperationalVerifiedAtUtc = DateTime.UtcNow;
        if (!request.Approved && !string.IsNullOrWhiteSpace(request.RejectionReason))
        {
            voucher.Notes = string.IsNullOrWhiteSpace(voucher.Notes)
                ? $"Rechazo operativo: {request.RejectionReason.Trim()}"
                : $"{voucher.Notes} | Rechazo operativo: {request.RejectionReason.Trim()}";
        }
        voucher.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TravelExpenseExpenseVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<TravelExpenseExpenseVoucherDto>> ReviewAccountingVoucherAsync(int voucherId, VerifyVoucherAccountingRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _accountingValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TravelExpenseExpenseVoucherDto>.Failure(validation.Errors.First().ErrorMessage);

        var voucher = await _dbContext.TravelExpenseExpenseVouchers
            .Include(v => v.Taxes)
            .FirstOrDefaultAsync(v => v.Id == voucherId, cancellationToken);

        if (voucher == null)
            return Result<TravelExpenseExpenseVoucherDto>.Failure("No se encontró el comprobante de gasto especificado.");

        var wasDeductible = voucher.IsDeductible;
        voucher.AccountingVerificationStatus = request.Approved ? VerificationStatus.Aprobado : VerificationStatus.Rechazado;
        voucher.AccountingVerifiedBy = request.VerifiedBy.Trim();
        voucher.AccountingVerifiedAtUtc = DateTime.UtcNow;
        voucher.IsDeductible = request.IsDeductibleSat;
        if (!request.IsDeductibleSat && !string.IsNullOrWhiteSpace(request.NonDeductibleReason))
        {
            voucher.NonDeductibleReason = request.NonDeductibleReason.Trim();
        }
        voucher.UpdatedAtUtc = DateTime.UtcNow;

        if (wasDeductible != request.IsDeductibleSat)
        {
            var advance = await _dbContext.TravelExpenseAdvances.FirstOrDefaultAsync(a => a.Id == voucher.TravelExpenseAdvanceId, cancellationToken);
            if (advance != null)
            {
                if (request.IsDeductibleSat)
                {
                    advance.TotalDeductibleAmount += voucher.TotalAmount;
                    advance.TotalNonDeductibleAmount = Math.Max(0, advance.TotalNonDeductibleAmount - voucher.TotalAmount);
                }
                else
                {
                    advance.TotalNonDeductibleAmount += voucher.TotalAmount;
                    advance.TotalDeductibleAmount = Math.Max(0, advance.TotalDeductibleAmount - voucher.TotalAmount);
                }
                advance.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TravelExpenseExpenseVoucherDto>.Success(MapVoucherToDto(voucher));
    }
}
