using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AccountingBudgetAndXmlLedgerService
{
    public async Task<PagedResult<CompanyAccountingParameterRecordDto>> GetAccountingParametersAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _db.CompanyAccountingParameterRecords.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.ParameterGroup)
            .ThenBy(x => x.ParameterKey)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CompanyAccountingParameterRecordDto(
                x.Id, x.CompanyId, x.ParameterGroup, x.ParameterKey, x.ParameterValue,
                x.PossibleValues, x.RequiresAccountingAccount, x.LinkedAccountId,
                x.LinkedAccountCode, x.Description, x.AllowManualOverride, x.IsActive
            ))
            .ToListAsync(ct);

        return PagedResult<CompanyAccountingParameterRecordDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<CompanyAccountingParameterRecordDto>> UpdateAccountingParameterAsync(UpsertCompanyAccountingParameterDto dto, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(dto.CompanyId, ct);

        var existing = await _db.CompanyAccountingParameterRecords.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == dto.CompanyId && x.ParameterKey == dto.ParameterKey && !x.IsDeleted, ct);

        if (existing != null)
        {
            existing.ParameterGroup = dto.ParameterGroup.Trim().ToUpperInvariant();
            existing.ParameterValue = dto.ParameterValue.Trim();
            existing.LinkedAccountCode = dto.LinkedAccountCode;
            existing.Description = dto.Description.Trim();
            existing.AllowManualOverride = dto.AllowManualOverride;
            existing.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            existing = new CompanyAccountingParameterRecord
            {
                CompanyId = dto.CompanyId,
                ParameterGroup = dto.ParameterGroup.Trim().ToUpperInvariant(),
                ParameterKey = dto.ParameterKey.Trim().ToUpperInvariant(),
                ParameterValue = dto.ParameterValue.Trim(),
                PossibleValues = dto.ParameterValue.Trim(),
                RequiresAccountingAccount = !string.IsNullOrWhiteSpace(dto.LinkedAccountCode),
                LinkedAccountCode = dto.LinkedAccountCode,
                Description = dto.Description.Trim(),
                AllowManualOverride = dto.AllowManualOverride,
                IsActive = true
            };
            await _db.CompanyAccountingParameterRecords.AddAsync(existing, ct);
        }

        await LogAuditAsync(dto.CompanyId, nameof(CompanyAccountingParameterRecord), existing.Id, "UPSERT_PARAMETRO_CONTABLE", $"{existing.ParameterKey} = {existing.ParameterValue}", ct);
        await _db.SaveChangesAsync(ct);

        return Result<CompanyAccountingParameterRecordDto>.Success(new CompanyAccountingParameterRecordDto(
            existing.Id, existing.CompanyId, existing.ParameterGroup, existing.ParameterKey, existing.ParameterValue,
            existing.PossibleValues, existing.RequiresAccountingAccount, existing.LinkedAccountId,
            existing.LinkedAccountCode, existing.Description, existing.AllowManualOverride, existing.IsActive
        ));
    }

    public async Task<PagedResult<EmployerContributionAccountMappingDto>> GetContributionMappingsAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _db.EmployerContributionAccountMappings.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.PayrollConceptCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new EmployerContributionAccountMappingDto(
                x.Id, x.CompanyId, x.PayrollConceptCode, x.ContributionName,
                x.DebitAccountCode, x.CreditAccountCode, x.ContributionRatePercentage,
                x.IsActive, x.Notes
            ))
            .ToListAsync(ct);

        return PagedResult<EmployerContributionAccountMappingDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<EmployerContributionAccountMappingDto>> CreateContributionMappingAsync(CreateEmployerContributionMappingDto dto, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(dto.CompanyId, ct);

        if (dto.DebitAccountCode.Trim() == dto.CreditAccountCode.Trim())
            return Result<EmployerContributionAccountMappingDto>.Failure("La cuenta contable de cargo y la cuenta de abono no pueden ser idénticas para una provisión patronal.");

        var entity = new EmployerContributionAccountMapping
        {
            CompanyId = dto.CompanyId,
            PayrollConceptCode = dto.PayrollConceptCode.Trim().ToUpperInvariant(),
            ContributionName = dto.ContributionName.Trim(),
            DebitAccountCode = dto.DebitAccountCode.Trim(),
            CreditAccountCode = dto.CreditAccountCode.Trim(),
            ContributionRatePercentage = dto.ContributionRatePercentage,
            IsActive = true,
            Notes = dto.Notes
        };

        await _db.EmployerContributionAccountMappings.AddAsync(entity, ct);
        await LogAuditAsync(dto.CompanyId, nameof(EmployerContributionAccountMapping), entity.Id, "ALTA_MAPEO_APORTACION_PATRONAL", $"{entity.PayrollConceptCode}: Cargo {entity.DebitAccountCode} / Abono {entity.CreditAccountCode}", ct);
        await _db.SaveChangesAsync(ct);

        return Result<EmployerContributionAccountMappingDto>.Success(new EmployerContributionAccountMappingDto(
            entity.Id, entity.CompanyId, entity.PayrollConceptCode, entity.ContributionName,
            entity.DebitAccountCode, entity.CreditAccountCode, entity.ContributionRatePercentage,
            entity.IsActive, entity.Notes
        ));
    }
}
