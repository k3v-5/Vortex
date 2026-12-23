using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<CompanyDownloadFileNamePolicyLegacyDto>> GetCompanyDownloadFileNamePolicyLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;

        var policy = await _dbContext.CompanyDownloadFileNamePolicyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId, ct);

        var dynamicDocs = await _dbContext.CompanyDynamicDocumentFileNameRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId)
            .OrderBy(x => x.DocumentId)
            .Select(x => new DynamicDocumentFileNameLegacyDto(x.Id, x.DocumentId, x.DocumentName, x.KeywordType, x.FileNamePattern))
            .ToListAsync(ct);

        return Result<CompanyDownloadFileNamePolicyLegacyDto>.Success(new CompanyDownloadFileNamePolicyLegacyDto(
            policy?.Id ?? 0,
            resolvedCompanyId,
            policy?.InvoiceFileName,
            policy?.CreditNoteFileName,
            policy?.DebitNoteFileName,
            policy?.PaymentsFileName,
            policy?.ActiveBillingReportFileName,
            dynamicDocs));
    }

    public async Task<Result<CompanyDownloadFileNamePolicyLegacyDto>> SaveCompanyDownloadFileNamePolicyLegacyAsync(
        SaveCompanyDownloadFileNamePolicyLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCompanyDownloadFileNamePolicyLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyDownloadFileNamePolicyLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var policy = await _dbContext.CompanyDownloadFileNamePolicyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId, ct);

        if (policy == null)
        {
            policy = new CompanyDownloadFileNamePolicyRecord
            {
                CompanyId = request.CompanyId,
                InvoiceFileName = NormalizeOptionalPattern(request.InvoiceFileName),
                CreditNoteFileName = NormalizeOptionalPattern(request.CreditNoteFileName),
                DebitNoteFileName = NormalizeOptionalPattern(request.DebitNoteFileName),
                PaymentsFileName = NormalizeOptionalPattern(request.PaymentsFileName),
                ActiveBillingReportFileName = NormalizeOptionalPattern(request.ActiveBillingReportFileName),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CompanyDownloadFileNamePolicyRecords.Add(policy);
        }
        else
        {
            policy.InvoiceFileName = NormalizeOptionalPattern(request.InvoiceFileName);
            policy.CreditNoteFileName = NormalizeOptionalPattern(request.CreditNoteFileName);
            policy.DebitNoteFileName = NormalizeOptionalPattern(request.DebitNoteFileName);
            policy.PaymentsFileName = NormalizeOptionalPattern(request.PaymentsFileName);
            policy.ActiveBillingReportFileName = NormalizeOptionalPattern(request.ActiveBillingReportFileName);
            policy.UpdatedAtUtc = nowUtc;
            policy.UpdatedBy = actor;
        }

        if (request.DynamicDocuments is { Count: > 0 })
        {
            var existingDocs = await _dbContext.CompanyDynamicDocumentFileNameRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId)
                .ToListAsync(ct);

            foreach (var doc in request.DynamicDocuments)
            {
                var found = existingDocs.FirstOrDefault(x => x.DocumentId == doc.DocumentId);
                if (found == null)
                {
                    _dbContext.CompanyDynamicDocumentFileNameRecords.Add(new CompanyDynamicDocumentFileNameRecord
                    {
                        CompanyId = request.CompanyId,
                        DocumentId = doc.DocumentId,
                        DocumentName = doc.DocumentName.Trim(),
                        KeywordType = string.IsNullOrWhiteSpace(doc.KeywordType) ? "FACTURA" : doc.KeywordType.Trim().ToUpperInvariant(),
                        FileNamePattern = NormalizeOptionalPattern(doc.FileNamePattern),
                        CreatedAtUtc = nowUtc,
                        CreatedBy = actor
                    });
                }
                else
                {
                    found.DocumentName = doc.DocumentName.Trim();
                    found.KeywordType = string.IsNullOrWhiteSpace(doc.KeywordType) ? found.KeywordType : doc.KeywordType.Trim().ToUpperInvariant();
                    found.FileNamePattern = NormalizeOptionalPattern(doc.FileNamePattern);
                    found.UpdatedAtUtc = nowUtc;
                    found.UpdatedBy = actor;
                }
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetCompanyDownloadFileNamePolicyLegacyAsync(request.CompanyId, ct);
    }

    private static string? NormalizeOptionalPattern(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
