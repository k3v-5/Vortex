using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryReconciliationService
{
    public async Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> GetTreasuryAdvanceExpenseSelectionLegacyAsync(
        int companyId,
        string? depositKind = null,
        string? status = null,
        int? bankId = null,
        int? employeeId = null,
        string? businessUnit = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.TreasuryScope == "ANTICIPOS_GASTOS" && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(depositKind) && !string.Equals(depositKind, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.DepositKind == depositKind.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());
        if (bankId.HasValue && bankId.Value > 0)
            query = query.Where(x => x.DestinationBankId == bankId.Value);
        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(x => x.BeneficiaryEmployeeId == employeeId.Value);
        if (!string.IsNullOrWhiteSpace(businessUnit))
            query = query.Where(x => x.BusinessUnitName == businessUnit.Trim());
        if (fromDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) <= toDate.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => x.Folio.ToLower().Contains(term)
                                     || x.BeneficiaryName.ToLower().Contains(term)
                                     || (x.BatchToken != null && x.BatchToken.ToLower().Contains(term)));
        }

        var rows = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Success(
            rows.Select(TreasuryLayoutParityHelper.MapDepositItemDto).ToList());
    }

    public async Task<Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>> GetTreasuryWithdrawalBankAccountsLegacyAsync(
        int companyId,
        string? treasuryType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var onlyPettyCash = string.Equals(treasuryType, "CAJA_CHICA", StringComparison.OrdinalIgnoreCase) ? true : (bool?)null;
        var onlyAdvances = string.IsNullOrWhiteSpace(treasuryType)
                           || string.Equals(treasuryType, "ANTICIPOS_GASTOS", StringComparison.OrdinalIgnoreCase)
            ? true : (bool?)null;

        var accounts = await TreasuryLayoutParityHelper.QueryTreasuryBankAccountsAsync(
            _dbContext, companyId, onlyPettyCash, onlyAdvances, ct);
        return Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>.Success(accounts);
    }

    public async Task<Result<IReadOnlyList<TreasuryBusinessUnitLookupDto>>> GetTreasuryBusinessUnitsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryBusinessUnitLookupDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var areas = await _dbContext.WorkAreas
            .AsNoTracking()
            .Where(a => a.IdEmpresa == companyId && !a.IsDeleted && a.Estatus == "ACTIVO")
            .OrderBy(a => a.Orden).ThenBy(a => a.Nombre)
            .Select(a => new TreasuryBusinessUnitLookupDto(a.Id, $"UN-{a.Id}", a.Nombre))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TreasuryBusinessUnitLookupDto>>.Success(areas);
    }

    public async Task<Result<TreasuryLayoutDepositItemDto>> StageTreasuryAdvanceExpenseItemLegacyAsync(
        StageTreasuryLayoutDepositItemRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TreasuryLayoutDepositItemDto>.Failure("CompanyId inválido.", "VALIDATION");

        var entity = new TreasuryLayoutDepositItem
        {
            CompanyId = companyId,
            TreasuryScope = "ANTICIPOS_GASTOS",
            SourceEntityType = string.IsNullOrWhiteSpace(request.SourceEntityType) ? "ADVANCE_DEPOSIT" : request.SourceEntityType.Trim().ToUpperInvariant(),
            SourceEntityId = request.SourceEntityId,
            Folio = request.Folio.Trim().ToUpperInvariant(),
            DepositKind = string.IsNullOrWhiteSpace(request.DepositKind) ? "ANTICIPO" : request.DepositKind.Trim().ToUpperInvariant(),
            BusinessUnitName = (request.BusinessUnitName ?? string.Empty).Trim(),
            BeneficiaryEmployeeId = request.BeneficiaryEmployeeId,
            BeneficiaryName = request.BeneficiaryName.Trim(),
            DestinationBankId = request.DestinationBankId,
            DestinationBankName = request.DestinationBankName.Trim().ToUpperInvariant(),
            BeneficiaryBankAccount = (request.BeneficiaryBankAccount ?? string.Empty).Trim(),
            BeneficiaryClabe = (request.BeneficiaryClabe ?? string.Empty).Trim(),
            BeneficiaryCardNumber = (request.BeneficiaryCardNumber ?? string.Empty).Trim(),
            Amount = request.Amount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            ExchangeRate = request.ExchangeRate > 0m ? request.ExchangeRate : 1.0m,
            BankReadyFlag = request.BankReadyFlag,
            AccountingReadyFlag = request.AccountingReadyFlag,
            LinkedAgreementId = request.LinkedAgreementId,
            LinkedSettlementId = request.LinkedSettlementId,
            HasPendingExpenseSettlement = request.HasPendingExpenseSettlement,
            DepositDateUtc = request.DepositDateUtc,
            Status = "PENDIENTE",
            Notes = request.Notes?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = TreasuryLayoutParityHelper.NormalizeActor(user)
        };

        _dbContext.TreasuryLayoutDepositItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TreasuryLayoutDepositItemDto>.Success(TreasuryLayoutParityHelper.MapDepositItemDto(entity));
    }
}
