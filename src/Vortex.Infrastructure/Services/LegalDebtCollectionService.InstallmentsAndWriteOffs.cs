using System.Security.Cryptography;
using System.Text;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class LegalDebtCollectionService
{
    public async Task<PagedResult<PromissoryNoteInstallmentDto>> GetAgreementInstallmentsAsync(
        int agreementId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.PromissoryNoteInstallments
                .AsNoTracking()
                .Where(i => i.AgreementId == agreementId);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(i => i.InstallmentNumber)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new PromissoryNoteInstallmentDto(
                    i.Id,
                    i.AgreementId,
                    i.InstallmentNumber,
                    i.PromissoryNoteFolio,
                    i.DueDateUtc,
                    i.PrincipalAmountMxn,
                    i.InterestAmountMxn,
                    i.TotalInstallmentAmountMxn,
                    i.PaidAmountMxn,
                    i.RemainingBalanceMxn,
                    i.PaymentDateUtc,
                    i.BankDepositReference,
                    i.Status
                ))
                .ToListAsync(cancellationToken);

            return new PagedResult<PromissoryNoteInstallmentDto>(items, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cuotas/pagarés del convenio {AgreementId}", agreementId);
            return new PagedResult<PromissoryNoteInstallmentDto>(new List<PromissoryNoteInstallmentDto>(), 0, pageNumber, pageSize);
        }
    }

    public async Task<Result<PromissoryNoteInstallmentDto>> CreateInstallmentPaymentAsync(
        RecordPromissoryNotePaymentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.PromissoryNoteInstallments
                .Include(i => i.Agreement)
                .FirstOrDefaultAsync(i => i.Id == request.InstallmentId, cancellationToken);

            if (entity == null)
                return Result<PromissoryNoteInstallmentDto>.Failure($"Pagaré/cuota ID {request.InstallmentId} no encontrado.");

            entity.PaidAmountMxn += request.PaidAmountMxn;
            entity.RemainingBalanceMxn = Math.Max(0m, entity.TotalInstallmentAmountMxn - entity.PaidAmountMxn);
            entity.PaymentDateUtc = request.PaymentDateUtc;
            entity.BankDepositReference = request.BankDepositReference.Trim();
            entity.Status = entity.RemainingBalanceMxn <= 0.001m ? "PAID" : "PARTIALLY_PAID";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "CASHIER_OFFICER";

            if (entity.Agreement != null)
            {
                var allInstallments = await _dbContext.PromissoryNoteInstallments
                    .Where(i => i.AgreementId == entity.AgreementId)
                    .ToListAsync(cancellationToken);

                if (allInstallments.All(i => i.Id == entity.Id ? entity.Status == "PAID" : i.Status == "PAID"))
                {
                    entity.Agreement.Status = "COMPLETED";
                    entity.Agreement.UpdatedAtUtc = DateTime.UtcNow;

                    if (entity.Agreement.LitigationCaseId.HasValue)
                    {
                        var litCase = await _dbContext.CommercialLitigationCases.FirstOrDefaultAsync(c => c.Id == entity.Agreement.LitigationCaseId.Value, cancellationToken);
                        if (litCase != null)
                        {
                            litCase.LitigationStage = "ClosedRecovered";
                            litCase.Status = "CLOSED";
                            litCase.ClosedDateUtc = DateTime.UtcNow;
                        }
                    }
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new PromissoryNoteInstallmentDto(
                entity.Id,
                entity.AgreementId,
                entity.InstallmentNumber,
                entity.PromissoryNoteFolio,
                entity.DueDateUtc,
                entity.PrincipalAmountMxn,
                entity.InterestAmountMxn,
                entity.TotalInstallmentAmountMxn,
                entity.PaidAmountMxn,
                entity.RemainingBalanceMxn,
                entity.PaymentDateUtc,
                entity.BankDepositReference,
                entity.Status
            );

            return Result<PromissoryNoteInstallmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar pago de pagaré {InstallmentId}", request.InstallmentId);
            return Result<PromissoryNoteInstallmentDto>.Failure($"Error al registrar abono al pagaré: {ex.Message}");
        }
    }

    public async Task<PagedResult<UncollectibleDebtWriteOffDto>> GetDebtWriteOffsAsync(
        int companyId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.UncollectibleDebtWriteOffs
                .AsNoTracking()
                .Where(w => w.CompanyId == companyId && !w.IsDeleted);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(w => w.AuthorizedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(w => new UncollectibleDebtWriteOffDto(
                    w.Id,
                    w.CompanyId,
                    w.WriteOffFolio,
                    w.CustomerId,
                    w.CustomerName,
                    w.InvoiceId,
                    w.InvoiceFolio,
                    w.OutstandingAmountMxn,
                    w.UncollectibleReason,
                    w.TaxDeductionApproved,
                    w.AccountingJournalEntryFolio,
                    w.AuthorizedByUser,
                    w.AuthorizedAtUtc,
                    w.Notes,
                    w.DigitalSealSha256,
                    w.Status
                ))
                .ToListAsync(cancellationToken);

            return new PagedResult<UncollectibleDebtWriteOffDto>(items, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar quebrantos fiscales de la empresa {CompanyId}", companyId);
            return new PagedResult<UncollectibleDebtWriteOffDto>(new List<UncollectibleDebtWriteOffDto>(), 0, pageNumber, pageSize);
        }
    }

    public async Task<Result<UncollectibleDebtWriteOffDto>> AuthorizeDebtWriteOffAsync(
        int companyId, AuthorizeDebtWriteOffRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ILegalDebtCollectionPolicy>(companyId);

            var count = await _dbContext.UncollectibleDebtWriteOffs.CountAsync(w => w.CompanyId == companyId, cancellationToken);
            var writeOffFolio = $"WRT-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

            var rawSeal = $"{policy.CryptoSealPrefix}|WRITEOFF:{writeOffFolio}|INV:{request.InvoiceId}|AMT:{request.OutstandingAmountMxn:F2}|MOTIVO:{request.UncollectibleReason}|AUTH:{request.AuthorizedByUser}";
            var digitalSeal = ComputeSha256(rawSeal);

            var entity = new UncollectibleDebtWriteOff
            {
                CompanyId = companyId,
                WriteOffFolio = writeOffFolio,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                InvoiceId = request.InvoiceId,
                InvoiceFolio = request.InvoiceFolio.Trim(),
                OutstandingAmountMxn = request.OutstandingAmountMxn,
                UncollectibleReason = request.UncollectibleReason,
                TaxDeductionApproved = request.TaxDeductionApproved,
                AccountingJournalEntryFolio = request.AccountingJournalEntryFolio?.Trim() ?? $"POL-QUEB-{DateTime.UtcNow:yyyyMMdd}",
                AuthorizedByUser = request.AuthorizedByUser.Trim(),
                AuthorizedAtUtc = DateTime.UtcNow,
                Notes = request.Notes?.Trim() ?? string.Empty,
                DigitalSealSha256 = digitalSeal,
                Status = "WRITTEN_OFF",
                CreatedBy = request.AuthorizedByUser.Trim()
            };

            _dbContext.UncollectibleDebtWriteOffs.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new UncollectibleDebtWriteOffDto(
                entity.Id,
                entity.CompanyId,
                entity.WriteOffFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.InvoiceId,
                entity.InvoiceFolio,
                entity.OutstandingAmountMxn,
                entity.UncollectibleReason,
                entity.TaxDeductionApproved,
                entity.AccountingJournalEntryFolio,
                entity.AuthorizedByUser,
                entity.AuthorizedAtUtc,
                entity.Notes,
                entity.DigitalSealSha256,
                entity.Status
            );

            return Result<UncollectibleDebtWriteOffDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar castigo de cartera para la factura {InvoiceFolio}", request.InvoiceFolio);
            return Result<UncollectibleDebtWriteOffDto>.Failure($"Error al autorizar castigo de cartera: {ex.Message}");
        }
    }
}
