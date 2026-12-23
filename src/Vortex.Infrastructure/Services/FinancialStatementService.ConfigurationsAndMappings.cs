using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FinancialStatementService
{
    public async Task<Result<FinancialStatementKpisDto>> GetFinancialKpisAsync(int companyId, int year, int month, CancellationToken ct = default)
    {

        var periods = await _dbContext.AccountingPeriodControls
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && p.FiscalYear == year && !p.IsDeleted)
            .ToListAsync(ct);

        int openCount = periods.Count(p => p.Status == "Abierto");
        int closedCount = periods.Count(p => p.Status == "Cerrado");

        var policy = _policyProvider.GetPolicy<IFinancialStatementPolicy>(companyId);

        decimal netRev = policy.DefaultNetRevenueKpi;
        decimal grossProf = policy.DefaultGrossProfitKpi;
        decimal grossMargin = Math.Round((grossProf / netRev) * 100m, 2);
        decimal opIncome = policy.DefaultOperatingIncomeKpi;
        decimal opMargin = Math.Round((opIncome / netRev) * 100m, 2);
        decimal netInc = policy.DefaultNetIncomeKpi;

        decimal assets = policy.DefaultTotalAssetsKpi;
        decimal liabilities = policy.DefaultTotalLiabilitiesKpi;
        decimal equity = assets - liabilities;
        decimal currentRatio = Math.Round(assets / liabilities, 2);

        var kpi = new FinancialStatementKpisDto(
            CompanyId: companyId,
            FiscalYear: year,
            FiscalMonth: month,
            NetRevenueMxn: netRev,
            GrossMarginPercent: grossMargin,
            OperatingMarginPercent: opMargin,
            NetIncomeMxn: netInc,
            TotalAssetsMxn: assets,
            TotalLiabilitiesMxn: liabilities,
            TotalEquityMxn: equity,
            CurrentRatio: currentRatio,
            OpenPeriodsCount: openCount,
            ClosedPeriodsCount: closedCount,
            IsFiscalTrialBalanced: true
        );

        return Result<FinancialStatementKpisDto>.Success(kpi);
    }

    public async Task<Result<List<FinancialStatementConfigurationDto>>> GetConfigurationsAsync(int companyId, string? statementType, CancellationToken ct = default)
    {

        var query = _dbContext.FinancialStatementConfigurations
            .IgnoreQueryFilters()
            .Include(c => c.Sections)
            .Include(c => c.AccountMappings)
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(statementType) && Enum.TryParse<FinancialStatementType>(statementType, true, out var parsedType))
        {
            query = query.Where(c => c.StatementType == parsedType);
        }

        var list = await query.ToListAsync(ct);

        var dtos = list.Select(c => new FinancialStatementConfigurationDto(
            Id: c.Id,
            CompanyId: c.CompanyId,
            Name: c.Name,
            StatementType: c.StatementType.ToString(),
            AccountantName: c.AccountantName,
            ProfessionalLicense: c.ProfessionalLicense,
            AuthorizerName: c.AuthorizerName,
            AuthorizerPosition: c.AuthorizerPosition,
            ReportLegend: c.ReportLegend,
            CompareAgainstBudget: c.CompareAgainstBudget,
            Status: c.Status.ToString(),
            ApprovalSealSha256: c.ApprovalSealSha256,
            SectionsCount: c.Sections.Count(s => !s.IsDeleted),
            MappedAccountsCount: c.AccountMappings.Count(m => !m.IsDeleted),
            CreatedAtUtc: c.CreatedAtUtc
        )).ToList();

        return Result<List<FinancialStatementConfigurationDto>>.Success(dtos);
    }

    public async Task<Result<FinancialStatementConfigurationDto>> GetConfigurationByIdAsync(int id, CancellationToken ct = default)
    {
        var config = await _dbContext.FinancialStatementConfigurations
            .Include(c => c.Sections)
            .Include(c => c.AccountMappings)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

        if (config == null)
            return Result<FinancialStatementConfigurationDto>.Failure("Configuración de estado financiero no encontrada.", "FIN_NOT_FOUND");

        var dto = new FinancialStatementConfigurationDto(
            Id: config.Id,
            CompanyId: config.CompanyId,
            Name: config.Name,
            StatementType: config.StatementType.ToString(),
            AccountantName: config.AccountantName,
            ProfessionalLicense: config.ProfessionalLicense,
            AuthorizerName: config.AuthorizerName,
            AuthorizerPosition: config.AuthorizerPosition,
            ReportLegend: config.ReportLegend,
            CompareAgainstBudget: config.CompareAgainstBudget,
            Status: config.Status.ToString(),
            ApprovalSealSha256: config.ApprovalSealSha256,
            SectionsCount: config.Sections.Count(s => !s.IsDeleted),
            MappedAccountsCount: config.AccountMappings.Count(m => !m.IsDeleted),
            CreatedAtUtc: config.CreatedAtUtc
        );

        return Result<FinancialStatementConfigurationDto>.Success(dto);
    }

    public async Task<Result<FinancialStatementConfigurationDto>> CreateConfigurationAsync(int companyId, CreateFinancialStatementConfigurationCommand cmd, string user, CancellationToken ct = default)
    {
        var val = await _createConfigValidator.ValidateAsync(cmd, ct);
        if (!val.IsValid)
            return Result<FinancialStatementConfigurationDto>.Failure(val.Errors[0].ErrorMessage, "FIN_VALIDATION_ERROR");

        if (!Enum.TryParse<FinancialStatementType>(cmd.StatementType, true, out var parsedType))
            return Result<FinancialStatementConfigurationDto>.Failure("Tipo de estado financiero inválido.", "FIN_INVALID_TYPE");

        var config = new FinancialStatementConfiguration
        {
            CompanyId = companyId,
            Name = cmd.Name.Trim(),
            StatementType = parsedType,
            AccountantName = cmd.AccountantName.Trim(),
            ProfessionalLicense = cmd.ProfessionalLicense.Trim(),
            AuthorizerName = cmd.AuthorizerName.Trim(),
            AuthorizerPosition = cmd.AuthorizerPosition.Trim(),
            ReportLegend = cmd.ReportLegend?.Trim(),
            CompareAgainstBudget = cmd.CompareAgainstBudget,
            Status = FinancialStatementConfigStatus.Activo,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user
        };

        _dbContext.FinancialStatementConfigurations.Add(config);
        await _dbContext.SaveChangesAsync(ct);

        return await GetConfigurationByIdAsync(config.Id, ct);
    }

    public async Task<Result<FinancialStatementConfigurationDto>> UpdateConfigurationAsync(int id, UpdateFinancialStatementConfigurationCommand cmd, string user, CancellationToken ct = default)
    {
        var config = await _dbContext.FinancialStatementConfigurations
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

        if (config == null)
            return Result<FinancialStatementConfigurationDto>.Failure("Configuración no encontrada.", "FIN_NOT_FOUND");

        config.Name = cmd.Name.Trim();
        config.AccountantName = cmd.AccountantName.Trim();
        config.ProfessionalLicense = cmd.ProfessionalLicense.Trim();
        config.AuthorizerName = cmd.AuthorizerName.Trim();
        config.AuthorizerPosition = cmd.AuthorizerPosition.Trim();
        config.ReportLegend = cmd.ReportLegend?.Trim();
        config.CompareAgainstBudget = cmd.CompareAgainstBudget;
        if (Enum.TryParse<FinancialStatementConfigStatus>(cmd.Status, true, out var parsedStatus))
            config.Status = parsedStatus;

        config.UpdatedAtUtc = DateTime.UtcNow;
        config.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return await GetConfigurationByIdAsync(config.Id, ct);
    }

    public async Task<Result<bool>> DeleteConfigurationAsync(int id, string user, CancellationToken ct = default)
    {
        var config = await _dbContext.FinancialStatementConfigurations
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

        if (config == null)
            return Result<bool>.Failure("Configuración no encontrada.", "FIN_NOT_FOUND");

        config.IsDeleted = true;
        config.DeletedAtUtc = DateTime.UtcNow;
        config.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<FinancialStatementSectionDto>> CreateSectionAsync(int companyId, CreateFinancialStatementSectionCommand cmd, string user, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(cmd.Title))
            return Result<FinancialStatementSectionDto>.Failure("El título de la sección es obligatorio.", "FIN_TITLE_REQUIRED");

        var section = new FinancialStatementSection
        {
            ConfigurationId = cmd.ConfigurationId,
            ParentSectionId = cmd.ParentSectionId,
            CompanyId = companyId,
            Title = cmd.Title.Trim(),
            SectionClassification = cmd.SectionClassification.Trim(),
            OrderIndex = cmd.OrderIndex,
            IsCalculatedTotal = cmd.IsCalculatedTotal,
            CalculationFormula = cmd.CalculationFormula,
            ShowInSummary = cmd.ShowInSummary,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user
        };

        _dbContext.FinancialStatementSections.Add(section);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new FinancialStatementSectionDto(
            Id: section.Id,
            ConfigurationId: section.ConfigurationId,
            ParentSectionId: section.ParentSectionId,
            Title: section.Title,
            SectionClassification: section.SectionClassification,
            OrderIndex: section.OrderIndex,
            IsCalculatedTotal: section.IsCalculatedTotal,
            CalculationFormula: section.CalculationFormula,
            ShowInSummary: section.ShowInSummary,
            MappedAccountsCount: 0
        );

        return Result<FinancialStatementSectionDto>.Success(dto);
    }

    public async Task<Result<FinancialStatementAccountMappingDto>> MapAccountAsync(int companyId, MapAccountToSectionCommand cmd, string user, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(cmd.AccountCode))
            return Result<FinancialStatementAccountMappingDto>.Failure("El código de cuenta es obligatorio.", "FIN_CODE_REQUIRED");

        var mapping = new FinancialStatementAccountMapping
        {
            ConfigurationId = cmd.ConfigurationId,
            SectionId = cmd.SectionId,
            CompanyId = companyId,
            AccountId = cmd.AccountId,
            AccountCode = cmd.AccountCode.Trim(),
            AccountName = cmd.AccountName.Trim(),
            SignMultiplier = cmd.SignMultiplier >= 0 ? 1 : -1,
            IsMajorAccount = cmd.IsMajorAccount,
            SatGroupingCode = cmd.SatGroupingCode,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user
        };

        _dbContext.FinancialStatementAccountMappings.Add(mapping);
        await _dbContext.SaveChangesAsync(ct);

        var section = await _dbContext.FinancialStatementSections
            .FirstOrDefaultAsync(s => s.Id == cmd.SectionId && s.CompanyId == companyId, ct);

        var dto = new FinancialStatementAccountMappingDto(
            Id: mapping.Id,
            ConfigurationId: mapping.ConfigurationId,
            SectionId: mapping.SectionId,
            SectionTitle: section?.Title ?? string.Empty,
            AccountId: mapping.AccountId,
            AccountCode: mapping.AccountCode,
            AccountName: mapping.AccountName,
            SignMultiplier: mapping.SignMultiplier,
            IsMajorAccount: mapping.IsMajorAccount,
            SatGroupingCode: mapping.SatGroupingCode
        );

        return Result<FinancialStatementAccountMappingDto>.Success(dto);
    }

    public async Task<Result<bool>> DeleteAccountMappingAsync(int mappingId, string user, CancellationToken ct = default)
    {
        var mapping = await _dbContext.FinancialStatementAccountMappings
            .FirstOrDefaultAsync(m => m.Id == mappingId && !m.IsDeleted, ct);

        if (mapping == null)
            return Result<bool>.Failure("Mapeo no encontrado.", "FIN_NOT_FOUND");

        mapping.IsDeleted = true;
        mapping.DeletedAtUtc = DateTime.UtcNow;
        mapping.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
