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
    public async Task<PagedResult<RestructuredDebtAgreementDto>> GetDebtAgreementsAsync(
        int companyId, int pageNumber, int pageSize, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.RestructuredDebtAgreements
                .AsNoTracking()
                .Include(a => a.Installments)
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(a => a.CreatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new RestructuredDebtAgreementDto(
                    a.Id,
                    a.CompanyId,
                    a.AgreementFolio,
                    a.LitigationCaseId,
                    a.CustomerId,
                    a.CustomerName,
                    a.AgreementType,
                    a.OriginalTotalDebtMxn,
                    a.AgreedDiscountQuitaMxn,
                    a.NetRestructuredDebtMxn,
                    a.InstallmentsCount,
                    a.PaymentFrequency,
                    a.FirstDueDateUtc,
                    a.IsPromissoryNoteBacked,
                    a.PromissoryNoteCount,
                    a.IsApprovedByCourt,
                    a.CourtApprovalDateUtc,
                    a.CourtAgreementFolio,
                    a.IsSuspendedDueToDefault,
                    a.SuspendedDateUtc,
                    a.SuspensionReason,
                    a.DigitalSignatureSha256,
                    a.Status,
                    a.Installments.Where(i => i.Status == "PAID" || i.Status == "PARTIALLY_PAID").Sum(i => i.PaidAmountMxn),
                    a.Installments.Where(i => i.Status != "CANCELLED").Sum(i => i.RemainingBalanceMxn)
                ))
                .ToListAsync(cancellationToken);

            return new PagedResult<RestructuredDebtAgreementDto>(items, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenios de adeudo para la empresa {CompanyId}", companyId);
            return new PagedResult<RestructuredDebtAgreementDto>(new List<RestructuredDebtAgreementDto>(), 0, pageNumber, pageSize);
        }
    }

    public async Task<Result<RestructuredDebtAgreementDto>> GetDebtAgreementByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.RestructuredDebtAgreements
                .AsNoTracking()
                .Include(a => a.Installments)
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<RestructuredDebtAgreementDto>.Failure($"Convenio de reestructuración ID {id} no encontrado.");

            var dto = new RestructuredDebtAgreementDto(
                entity.Id,
                entity.CompanyId,
                entity.AgreementFolio,
                entity.LitigationCaseId,
                entity.CustomerId,
                entity.CustomerName,
                entity.AgreementType,
                entity.OriginalTotalDebtMxn,
                entity.AgreedDiscountQuitaMxn,
                entity.NetRestructuredDebtMxn,
                entity.InstallmentsCount,
                entity.PaymentFrequency,
                entity.FirstDueDateUtc,
                entity.IsPromissoryNoteBacked,
                entity.PromissoryNoteCount,
                entity.IsApprovedByCourt,
                entity.CourtApprovalDateUtc,
                entity.CourtAgreementFolio,
                entity.IsSuspendedDueToDefault,
                entity.SuspendedDateUtc,
                entity.SuspensionReason,
                entity.DigitalSignatureSha256,
                entity.Status,
                entity.Installments.Where(i => i.Status == "PAID" || i.Status == "PARTIALLY_PAID").Sum(i => i.PaidAmountMxn),
                entity.Installments.Where(i => i.Status != "CANCELLED").Sum(i => i.RemainingBalanceMxn)
            );

            return Result<RestructuredDebtAgreementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenio ID {Id}", id);
            return Result<RestructuredDebtAgreementDto>.Failure($"Error al consultar convenio: {ex.Message}");
        }
    }

    public async Task<Result<RestructuredDebtAgreementDto>> CreateDebtAgreementAsync(
        int companyId, CreateRestructuredDebtAgreementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ILegalDebtCollectionPolicy>(companyId);

            if (request.AgreedDiscountQuitaMxn > 0 && !policy.CanAuthorizeQuita(request.OriginalTotalDebtMxn, request.AgreedDiscountQuitaMxn))
            {
                return Result<RestructuredDebtAgreementDto>.Failure(
                    $"La política multi-tenant ({policy.PolicyName}) no permite una quita del " +
                    $"{(request.AgreedDiscountQuitaMxn / request.OriginalTotalDebtMxn) * 100m:F1}%. El límite permitido es {policy.MaxDiscountQuitaPercentage}%.");
            }

            if (request.InstallmentsCount > policy.MaxInstallmentsMonthsAllowed)
            {
                return Result<RestructuredDebtAgreementDto>.Failure(
                    $"El número de cuotas ({request.InstallmentsCount}) excede el plazo máximo permitido de {policy.MaxInstallmentsMonthsAllowed} meses para esta empresa.");
            }

            var netDebt = Math.Max(0m, request.OriginalTotalDebtMxn - request.AgreedDiscountQuitaMxn);
            var count = await _dbContext.RestructuredDebtAgreements.CountAsync(a => a.CompanyId == companyId, cancellationToken);
            var agreementFolio = $"CONV-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

            var rawSig = $"{policy.CryptoSealPrefix}|CONV:{agreementFolio}|CLI:{request.CustomerId}|ORIG:{request.OriginalTotalDebtMxn:F2}|NET:{netDebt:F2}|QUOTA:{request.InstallmentsCount}";
            var digitalSignature = ComputeSha256(rawSig);

            var entity = new RestructuredDebtAgreement
            {
                CompanyId = companyId,
                AgreementFolio = agreementFolio,
                LitigationCaseId = request.LitigationCaseId,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                AgreementType = request.AgreementType,
                OriginalTotalDebtMxn = request.OriginalTotalDebtMxn,
                AgreedDiscountQuitaMxn = request.AgreedDiscountQuitaMxn,
                NetRestructuredDebtMxn = netDebt,
                InstallmentsCount = request.InstallmentsCount,
                PaymentFrequency = request.PaymentFrequency,
                FirstDueDateUtc = request.FirstDueDateUtc,
                IsPromissoryNoteBacked = request.IsPromissoryNoteBacked,
                PromissoryNoteCount = request.IsPromissoryNoteBacked ? request.InstallmentsCount : 0,
                IsApprovedByCourt = !string.IsNullOrWhiteSpace(request.CourtAgreementFolio),
                CourtAgreementFolio = request.CourtAgreementFolio?.Trim() ?? string.Empty,
                CourtApprovalDateUtc = !string.IsNullOrWhiteSpace(request.CourtAgreementFolio) ? DateTime.UtcNow : null,
                DigitalSignatureSha256 = digitalSignature,
                Status = "ACTIVE",
                CreatedBy = "CREDIT_OFFICER"
            };

            var installmentAmount = Math.Round(netDebt / request.InstallmentsCount, 2);
            var daysStep = request.PaymentFrequency switch
            {
                "Weekly" => 7,
                "Biweekly" => 15,
                _ => 30 
            };

            for (int i = 1; i <= request.InstallmentsCount; i++)
            {
                var dueDate = request.FirstDueDateUtc.AddDays((i - 1) * daysStep);

                var quotaPrincipal = (i == request.InstallmentsCount)
                    ? (netDebt - (installmentAmount * (request.InstallmentsCount - 1)))
                    : installmentAmount;

                var promissoryFolio = $"PAG-{agreementFolio}-{i:D2}/{request.InstallmentsCount:D2}";

                entity.Installments.Add(new PromissoryNoteInstallment
                {
                    InstallmentNumber = i,
                    PromissoryNoteFolio = promissoryFolio,
                    DueDateUtc = dueDate,
                    PrincipalAmountMxn = quotaPrincipal,
                    InterestAmountMxn = 0m,
                    TotalInstallmentAmountMxn = quotaPrincipal,
                    PaidAmountMxn = 0m,
                    RemainingBalanceMxn = quotaPrincipal,
                    Status = "PENDING",
                    CreatedBy = "CREDIT_OFFICER"
                });
            }

            if (request.LitigationCaseId.HasValue && request.LitigationCaseId.Value > 0)
            {
                var litCase = await _dbContext.CommercialLitigationCases.FirstOrDefaultAsync(c => c.Id == request.LitigationCaseId.Value, cancellationToken);
                if (litCase != null)
                {
                    litCase.LitigationStage = "JudicialSettlement";
                    litCase.LastActionDateUtc = DateTime.UtcNow;
                }
            }

            _dbContext.RestructuredDebtAgreements.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new RestructuredDebtAgreementDto(
                entity.Id,
                entity.CompanyId,
                entity.AgreementFolio,
                entity.LitigationCaseId,
                entity.CustomerId,
                entity.CustomerName,
                entity.AgreementType,
                entity.OriginalTotalDebtMxn,
                entity.AgreedDiscountQuitaMxn,
                entity.NetRestructuredDebtMxn,
                entity.InstallmentsCount,
                entity.PaymentFrequency,
                entity.FirstDueDateUtc,
                entity.IsPromissoryNoteBacked,
                entity.PromissoryNoteCount,
                entity.IsApprovedByCourt,
                entity.CourtApprovalDateUtc,
                entity.CourtAgreementFolio,
                entity.IsSuspendedDueToDefault,
                entity.SuspendedDateUtc,
                entity.SuspensionReason,
                entity.DigitalSignatureSha256,
                entity.Status,
                0m,
                netDebt
            );

            return Result<RestructuredDebtAgreementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear convenio de reestructuración para el cliente {CustomerName}", request.CustomerName);
            return Result<RestructuredDebtAgreementDto>.Failure($"Error al crear convenio de pago: {ex.Message}");
        }
    }

    public async Task<Result<RestructuredDebtAgreementDto>> SuspendDebtAgreementAsync(
        int id, SuspendAgreementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.RestructuredDebtAgreements
                .Include(a => a.Installments)
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<RestructuredDebtAgreementDto>.Failure($"Convenio de reestructuración ID {id} no encontrado.");

            entity.IsSuspendedDueToDefault = true;
            entity.SuspendedDateUtc = request.SuspensionDateUtc;
            entity.SuspensionReason = request.SuspensionReason.Trim();
            entity.Status = "SUSPENDED";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "LEGAL_OFFICER";

            if (entity.LitigationCaseId.HasValue && entity.LitigationCaseId.Value > 0)
            {
                var litCase = await _dbContext.CommercialLitigationCases.FirstOrDefaultAsync(c => c.Id == entity.LitigationCaseId.Value, cancellationToken);
                if (litCase != null)
                {
                    litCase.LitigationStage = "EmbargoExecuted";
                    litCase.LegalStrategyNotes = $"{litCase.LegalStrategyNotes}\n[{DateTime.UtcNow:yyyy-MM-dd}] Reactivación procesal por incumplimiento del convenio {entity.AgreementFolio}: {request.SuspensionReason}".Trim();
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new RestructuredDebtAgreementDto(
                entity.Id,
                entity.CompanyId,
                entity.AgreementFolio,
                entity.LitigationCaseId,
                entity.CustomerId,
                entity.CustomerName,
                entity.AgreementType,
                entity.OriginalTotalDebtMxn,
                entity.AgreedDiscountQuitaMxn,
                entity.NetRestructuredDebtMxn,
                entity.InstallmentsCount,
                entity.PaymentFrequency,
                entity.FirstDueDateUtc,
                entity.IsPromissoryNoteBacked,
                entity.PromissoryNoteCount,
                entity.IsApprovedByCourt,
                entity.CourtApprovalDateUtc,
                entity.CourtAgreementFolio,
                entity.IsSuspendedDueToDefault,
                entity.SuspendedDateUtc,
                entity.SuspensionReason,
                entity.DigitalSignatureSha256,
                entity.Status,
                entity.Installments.Where(i => i.Status == "PAID" || i.Status == "PARTIALLY_PAID").Sum(i => i.PaidAmountMxn),
                entity.Installments.Where(i => i.Status != "CANCELLED").Sum(i => i.RemainingBalanceMxn)
            );

            return Result<RestructuredDebtAgreementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al suspender convenio ID {Id}", id);
            return Result<RestructuredDebtAgreementDto>.Failure($"Error al suspender convenio: {ex.Message}");
        }
    }
}
