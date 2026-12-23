using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TravelExpenseAuditService
{
    public async Task<Result<ExpenseVoucherAuditDetailDto>> CreateVoucherDetailAsync(
        AddExpenseVoucherDetailRequest request,
        CancellationToken cancellationToken = default)
    {
        var header = await _context.ExpenseVoucherAuditHeaders
            .Include(h => h.VoucherDetails)
            .FirstOrDefaultAsync(h => h.Id == request.ExpenseHeaderId && h.CompanyId == CurrentCompanyId && !h.IsDeleted, cancellationToken);

        if (header == null)
            return Result<ExpenseVoucherAuditDetailDto>.Failure($"No se encontró la solicitud de viáticos con ID {request.ExpenseHeaderId}.");

        var policy = _policyProvider.GetPolicy<IExpenseVoucherAuditPolicy>(CurrentCompanyId);

        if (!policy.ValidateVoucherDeductibility(
            request.NetTotalAmount,
            request.DocumentType,
            request.FiscalUuid,
            request.SupplierRfc,
            out var deductError))
        {
            return Result<ExpenseVoucherAuditDetailDto>.Failure(deductError);
        }

        if (header.ReturnDate.HasValue)
        {
            if (!policy.ValidateVerificationTimeWindow(header.ReturnDate.Value, DateTime.UtcNow, out var timeError))
            {
                return Result<ExpenseVoucherAuditDetailDto>.Failure(timeError);
            }
        }

        var detail = new ExpenseVoucherAuditDetail
        {
            CompanyId = CurrentCompanyId,
            ExpenseHeaderId = header.Id,
            DocumentType = request.DocumentType,
            DocumentFolio = request.DocumentFolio,
            DocumentSeries = request.DocumentSeries,
            FiscalUuid = request.FiscalUuid,
            SupplierRfc = request.SupplierRfc,
            SupplierName = request.SupplierName,
            DocumentDate = request.DocumentDate,
            ExpenseCategory = request.ExpenseCategory,
            IsTaxDeductible = request.IsTaxDeductible,
            SubtotalAmount = request.SubtotalAmount,
            VatPercentage = request.VatPercentage,
            VatAmount = request.VatAmount,
            VatRetainedAmount = request.VatRetainedAmount,
            OtherTaxesAmount = request.OtherTaxesAmount,
            NetTotalAmount = request.NetTotalAmount,
            AuthorizedAmount = request.NetTotalAmount,
            Status = "REGISTRADO",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Operador / Tráfico"
        };

        _context.ExpenseVoucherAuditDetails.Add(detail);

        header.Status = "EN_REVISION";
        header.VerifiedAmount += detail.AuthorizedAmount;
        header.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<ExpenseVoucherAuditDetailDto>.Success(MapDetailToDto(detail));
    }

    public async Task<Result<ExpenseVoucherAuditDetailDto>> AuditVoucherDetailAsync(
        int detailId,
        AuditExpenseVoucherDetailRequest request,
        CancellationToken cancellationToken = default)
    {
        var detail = await _context.ExpenseVoucherAuditDetails
            .Include(d => d.ExpenseHeader)
            .FirstOrDefaultAsync(d => d.Id == detailId && d.CompanyId == CurrentCompanyId && !d.IsDeleted, cancellationToken);

        if (detail == null)
            return Result<ExpenseVoucherAuditDetailDto>.Failure($"No se encontró la partida de comprobación con ID {detailId}.");

        if (request.IsApprovedByAccounting)
        {
            detail.AccountingAuditor = request.AuditorName;
            detail.AccountingAuditDate = DateTime.UtcNow;
            detail.Status = "AUDITADO_CONTABILIDAD";
            detail.AuthorizedAmount = request.AuthorizedAmount > 0 ? request.AuthorizedAmount : detail.NetTotalAmount;
        }
        else if (request.IsApprovedByImmediateBoss)
        {
            detail.ImmediateBossAuditor = request.AuditorName;
            detail.ImmediateBossAuditDate = DateTime.UtcNow;
            detail.Status = "REVISADO_OPERATIVO";
            detail.AuthorizedAmount = request.AuthorizedAmount > 0 ? request.AuthorizedAmount : detail.NetTotalAmount;
        }
        else
        {
            detail.Status = "RECHAZADO";
            detail.AuthorizedAmount = 0;
        }

        if (!string.IsNullOrWhiteSpace(request.Notes))
            detail.Notes = $"{detail.Notes} | Dictamen: {request.Notes}";

        detail.UpdatedAtUtc = DateTime.UtcNow;
        detail.UpdatedBy = request.AuditorName;

        if (detail.ExpenseHeader != null)
        {
            var allDetails = await _context.ExpenseVoucherAuditDetails
                .Where(d => d.ExpenseHeaderId == detail.ExpenseHeaderId && !d.IsDeleted)
                .ToListAsync(cancellationToken);

            detail.ExpenseHeader.VerifiedAmount = allDetails.Where(d => d.Id != detail.Id).Sum(d => d.AuthorizedAmount) + detail.AuthorizedAmount;
            detail.ExpenseHeader.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<ExpenseVoucherAuditDetailDto>.Success(MapDetailToDto(detail));
    }
}
