using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<IEnumerable<SavingsContributionDto>> GetContributionsAsync(int? companyId = null, int? savingsAccountId = null, string? contributionType = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.SavingsContributions.AsNoTracking().Where(c => c.CompanyId == targetCompanyId);

        if (savingsAccountId.HasValue)
        {
            query = query.Where(c => c.SavingsAccountId == savingsAccountId.Value);
        }

        if (!string.IsNullOrWhiteSpace(contributionType))
        {
            query = query.Where(c => c.ContributionType == contributionType);
        }

        var list = await query.OrderByDescending(c => c.ContributionDateUtc).ToListAsync(cancellationToken);
        return list.Select(MapToContributionDto);
    }

    public async Task<SavingsContributionDto> CreateContributionAsync(CreateSavingsContributionDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createContributionValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;
        var policy = _policyProvider.GetPolicy<IEmployeeSavingsPolicy>(targetCompanyId);

        if (dto.ContributionType == "VOLUNTARIA_EXTRAORDINARIA")
        {
            if (!policy.AllowsExtraordinaryContributions())
            {
                throw new InvalidOperationException("La política corporativa no permite aportaciones voluntarias extraordinarias.");
            }

            if (policy.RequiresSpeiOnlyForExtraordinaryContributions() && dto.PaymentModule != "SPEI_BANCARIO")
            {
                throw new InvalidOperationException("Por política de seguridad Seguridad, las aportaciones extraordinarias deben realizarse estrictamente vía transferencia electrónica SPEI.");
            }
        }

        var account = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == dto.SavingsAccountId && a.CompanyId == targetCompanyId, cancellationToken);

        if (account == null)
            throw new KeyNotFoundException($"Cuenta de ahorro #{dto.SavingsAccountId} no encontrada.");

        var count = await _context.SavingsContributions.CountAsync(c => c.CompanyId == targetCompanyId, cancellationToken);
        var folio = $"APOR-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var entity = new SavingsContribution
        {
            CompanyId = targetCompanyId,
            ContributionFolio = folio,
            SavingsAccountId = dto.SavingsAccountId,
            EmployeeId = dto.EmployeeId,
            ContributionType = dto.ContributionType,
            ContributionAmount = dto.ContributionAmount,
            ContributionDateUtc = DateTime.UtcNow,
            PaymentModule = dto.PaymentModule,
            PayrollReceiptFolio = dto.PayrollReceiptFolio?.Trim(),
            SettlementFolio = dto.SettlementFolio?.Trim(),
            Status = "APLICADA",
            Notes = dto.Notes
        };

        account.TotalAccumulatedSavings += dto.ContributionAmount;

        _context.SavingsContributions.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToContributionDto(entity);
    }

    private static SavingsContributionDto MapToContributionDto(SavingsContribution c) => new(
        c.Id,
        c.CompanyId,
        c.ContributionFolio,
        c.SavingsAccountId,
        c.EmployeeId,
        c.ContributionType,
        c.ContributionAmount,
        c.ContributionDateUtc,
        c.PaymentModule,
        c.PayrollReceiptFolio,
        c.SettlementFolio,
        c.Status,
        c.Notes,
        c.CreatedAtUtc
    );
}
