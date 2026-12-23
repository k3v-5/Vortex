using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FinalMonolithCompletionService
{
    public async Task<IReadOnlyList<SavingsFundPeriodEnrollmentDto>> GetSavingsFundEnrollmentsAsync(int? year = null, CancellationToken ct = default)
    {
        var query = _db.SavingsFundPeriodEnrollments.AsNoTracking();
        if (year.HasValue)
            query = query.Where(x => x.SavingsPeriodYear == year.Value);

        return await query
            .OrderBy(x => x.EmployeeFullName)
            .Select(x => new SavingsFundPeriodEnrollmentDto(
                x.Id,
                x.CompanyId,
                x.SavingsPeriodYear,
                x.EmployeeId,
                x.EmployeeFullName,
                x.EmployeeTaxIdRfc,
                x.BiweeklyContributionAmountMxn,
                x.CompanyMatchingPercentage,
                x.TotalAccumulatedBalanceMxn,
                x.EnrollmentDateUtc,
                x.Status
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<SavingsFundPeriodEnrollmentDto>> EnrollEmployeeSavingsFundAsync(EnrollEmployeeSavingsFundRequest request, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;

        var enrollment = new SavingsFundPeriodEnrollment
        {
            CompanyId = companyId,
            SavingsPeriodYear = request.SavingsPeriodYear,
            EmployeeId = request.EmployeeId,
            EmployeeFullName = request.EmployeeFullName,
            EmployeeTaxIdRfc = request.EmployeeTaxIdRfc,
            BiweeklyContributionAmountMxn = request.BiweeklyContributionAmountMxn,
            CompanyMatchingPercentage = request.CompanyMatchingPercentage,
            TotalAccumulatedBalanceMxn = request.BiweeklyContributionAmountMxn,
            EnrollmentDateUtc = DateTime.UtcNow,
            Status = "ACTIVO"
        };

        _db.SavingsFundPeriodEnrollments.Add(enrollment);
        await _db.SaveChangesAsync(ct);

        return Result<SavingsFundPeriodEnrollmentDto>.Success(new SavingsFundPeriodEnrollmentDto(
            enrollment.Id,
            enrollment.CompanyId,
            enrollment.SavingsPeriodYear,
            enrollment.EmployeeId,
            enrollment.EmployeeFullName,
            enrollment.EmployeeTaxIdRfc,
            enrollment.BiweeklyContributionAmountMxn,
            enrollment.CompanyMatchingPercentage,
            enrollment.TotalAccumulatedBalanceMxn,
            enrollment.EnrollmentDateUtc,
            enrollment.Status
        ));
    }

    public async Task<IReadOnlyList<TravelAdvanceConsolidationDto>> GetTravelAdvanceConsolidationsAsync(CancellationToken ct = default)
    {
        return await _db.TravelAdvanceConsolidations
            .AsNoTracking()
            .OrderByDescending(x => x.ConsolidatedAtUtc)
            .Select(x => new TravelAdvanceConsolidationDto(
                x.Id,
                x.CompanyId,
                x.ConsolidationFolio,
                x.OperatorId,
                x.OperatorFullName,
                x.UnifiedRequestsCount,
                x.TotalUnifiedAmountMxn,
                x.DisbursementBankClabe,
                x.AuthorizedByUserId,
                x.ConsolidatedAtUtc,
                x.Status
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<TravelAdvanceConsolidationDto>> ConsolidateTravelAdvancesAsync(ConsolidateTravelAdvancesRequest request, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<IFinalMonolithCompletionPolicy>(companyId);

        if (request.TotalUnifiedAmountMxn > policy.MaxTravelAdvanceConsolidationMxn)
        {
            return Result<TravelAdvanceConsolidationDto>.Failure(
                $"El importe unificado (${request.TotalUnifiedAmountMxn:N2} MXN) excede el límite máximo por consolidación (${policy.MaxTravelAdvanceConsolidationMxn:N2} MXN).");
        }

        var consolidation = new TravelAdvanceConsolidation
        {
            CompanyId = companyId,
            ConsolidationFolio = request.ConsolidationFolio,
            OperatorId = request.OperatorId,
            OperatorFullName = request.OperatorFullName,
            UnifiedRequestsCount = request.UnifiedRequestsCount,
            TotalUnifiedAmountMxn = request.TotalUnifiedAmountMxn,
            DisbursementBankClabe = request.DisbursementBankClabe,
            AuthorizedByUserId = _tenantContext.CurrentUser,
            ConsolidatedAtUtc = DateTime.UtcNow,
            Status = "CONSOLIDADO"
        };

        _db.TravelAdvanceConsolidations.Add(consolidation);
        await _db.SaveChangesAsync(ct);

        return Result<TravelAdvanceConsolidationDto>.Success(new TravelAdvanceConsolidationDto(
            consolidation.Id,
            consolidation.CompanyId,
            consolidation.ConsolidationFolio,
            consolidation.OperatorId,
            consolidation.OperatorFullName,
            consolidation.UnifiedRequestsCount,
            consolidation.TotalUnifiedAmountMxn,
            consolidation.DisbursementBankClabe,
            consolidation.AuthorizedByUserId,
            consolidation.ConsolidatedAtUtc,
            consolidation.Status
        ));
    }

    public async Task<IReadOnlyList<CommercialAgreementSupplementDto>> GetAgreementSupplementsAsync(int? agreementId = null, CancellationToken ct = default)
    {
        var query = _db.CommercialAgreementSupplements.AsNoTracking();
        if (agreementId.HasValue)
            query = query.Where(x => x.BaseAgreementId == agreementId.Value);

        return await query
            .OrderByDescending(x => x.ValidFromUtc)
            .Select(x => new CommercialAgreementSupplementDto(
                x.Id,
                x.CompanyId,
                x.BaseAgreementId,
                x.SupplementFolio,
                x.ClientBusinessName,
                x.SupplementType,
                x.AdjustedRateMxn,
                x.ValidFromUtc,
                x.ValidToUtc,
                x.Notes,
                x.Status
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<CommercialAgreementSupplementDto>> CreateAgreementSupplementAsync(CreateAgreementSupplementRequest request, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;

        var supplement = new CommercialAgreementSupplement
        {
            CompanyId = companyId,
            BaseAgreementId = request.BaseAgreementId,
            SupplementFolio = request.SupplementFolio,
            ClientBusinessName = request.ClientBusinessName,
            SupplementType = request.SupplementType,
            AdjustedRateMxn = request.AdjustedRateMxn,
            ValidFromUtc = request.ValidFromUtc,
            ValidToUtc = request.ValidToUtc,
            Notes = request.Notes,
            Status = "VIGENTE"
        };

        _db.CommercialAgreementSupplements.Add(supplement);
        await _db.SaveChangesAsync(ct);

        return Result<CommercialAgreementSupplementDto>.Success(new CommercialAgreementSupplementDto(
            supplement.Id,
            supplement.CompanyId,
            supplement.BaseAgreementId,
            supplement.SupplementFolio,
            supplement.ClientBusinessName,
            supplement.SupplementType,
            supplement.AdjustedRateMxn,
            supplement.ValidFromUtc,
            supplement.ValidToUtc,
            supplement.Notes,
            supplement.Status
        ));
    }

    public async Task<IReadOnlyList<SystemChangelogAndHelpArticleDto>> GetHelpArticlesAsync(string? section = null, CancellationToken ct = default)
    {
        var query = _db.SystemChangelogAndHelpArticles.AsNoTracking();
        if (!string.IsNullOrEmpty(section))
            query = query.Where(x => x.ModuleSection == section);

        return await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new SystemChangelogAndHelpArticleDto(
                x.Id,
                x.CompanyId,
                x.ArticleCode,
                x.Title,
                x.ModuleSection,
                x.ContentHtml,
                x.ReleaseVersion,
                x.IsReleaseChangelog,
                x.TargetUserRole,
                x.Status,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<SystemChangelogAndHelpArticleDto>> CreateHelpArticleAsync(CreateHelpArticleRequest request, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;

        var article = new SystemChangelogAndHelpArticle
        {
            CompanyId = companyId,
            ArticleCode = request.ArticleCode,
            Title = request.Title,
            ModuleSection = request.ModuleSection,
            ContentHtml = request.ContentHtml,
            ReleaseVersion = request.ReleaseVersion,
            IsReleaseChangelog = request.IsReleaseChangelog,
            TargetUserRole = request.TargetUserRole,
            Status = "PUBLICADO"
        };

        _db.SystemChangelogAndHelpArticles.Add(article);
        await _db.SaveChangesAsync(ct);

        return Result<SystemChangelogAndHelpArticleDto>.Success(new SystemChangelogAndHelpArticleDto(
            article.Id,
            article.CompanyId,
            article.ArticleCode,
            article.Title,
            article.ModuleSection,
            article.ContentHtml,
            article.ReleaseVersion,
            article.IsReleaseChangelog,
            article.TargetUserRole,
            article.Status,
            article.CreatedAtUtc
        ));
    }
}
