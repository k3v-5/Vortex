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

public partial class BankingAndReconciliationService
{
    public async Task<Result<List<BankingInstitutionDto>>> GetBankingInstitutionsAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _context.BankingInstitutions
            .Where(b => b.CompanyId == companyId)
            .OrderBy(b => b.BankCode)
            .Select(b => new BankingInstitutionDto(
                b.Id,
                b.CompanyId,
                b.BankCode,
                b.Name,
                b.BusinessName,
                b.Rfc,
                b.TaxName,
                b.FiscalCodeXml,
                b.Status,
                b.ShowInCatalogList,
                b.Comments
            ))
            .ToListAsync(ct);

        return Result<List<BankingInstitutionDto>>.Success(list);
    }

    public async Task<Result<BankingInstitutionDto>> UpdateBankingInstitutionAsync(int companyId, UpsertBankingInstitutionDto dto, int? id = null, CancellationToken ct = default)
    {

        BankingInstitution entity;
        if (id.HasValue && id.Value > 0)
        {
            var existing = await _context.BankingInstitutions
                .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id.Value, ct);
            if (existing == null)
                return Result<BankingInstitutionDto>.Failure($"Institución bancaria con ID {id.Value} no encontrada.");

            entity = existing;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "SYSTEM";
        }
        else
        {
            var duplicate = await _context.BankingInstitutions
                .AnyAsync(b => b.CompanyId == companyId && b.BankCode == dto.BankCode, ct);
            if (duplicate)
                return Result<BankingInstitutionDto>.Failure($"Ya existe una institución bancaria registrada con la clave SAT '{dto.BankCode}'.");

            entity = new BankingInstitution
            {
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _context.BankingInstitutions.Add(entity);
        }

        entity.BankCode = dto.BankCode.Trim();
        entity.Name = dto.Name.Trim();
        entity.BusinessName = dto.BusinessName.Trim();
        entity.Rfc = dto.Rfc.Trim().ToUpperInvariant();
        entity.TaxName = dto.TaxName?.Trim() ?? string.Empty;
        entity.FiscalCodeXml = dto.FiscalCodeXml?.Trim() ?? dto.BankCode.Trim();
        entity.Comments = dto.Comments?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync(ct);

        var resultDto = new BankingInstitutionDto(
            entity.Id,
            entity.CompanyId,
            entity.BankCode,
            entity.Name,
            entity.BusinessName,
            entity.Rfc,
            entity.TaxName,
            entity.FiscalCodeXml,
            entity.Status,
            entity.ShowInCatalogList,
            entity.Comments
        );

        return Result<BankingInstitutionDto>.Success(resultDto);
    }

    public async Task<Result<List<CorporateBankAccountDto>>> GetCompanyBankAccountsAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _context.CompanyBankAccounts
            .Include(a => a.Bank)
            .Where(a => a.CompanyId == companyId)
            .OrderBy(a => a.Alias)
            .Select(a => new CorporateBankAccountDto(
                a.Id,
                a.CompanyId,
                a.BankId,
                a.Bank != null ? a.Bank.BankCode : string.Empty,
                a.Bank != null ? a.Bank.Name : string.Empty,
                a.AccountNumber,
                a.Clabe,
                a.Currency,
                a.Alias,
                a.AccountType,
                a.AccountingAccount,
                a.ComplementaryAccountingAccount,
                a.InitialBalance,
                a.CurrentBalance,
                a.LedgerBalance,
                a.ContactName,
                a.ContactPhone,
                a.AffinityGroup,
                a.Status,
                a.VisibleInMobile,
                a.VisibleInPayrollFiscal,
                a.VisibleInPayables,
                a.Comments
            ))
            .ToListAsync(ct);

        return Result<List<CorporateBankAccountDto>>.Success(list);
    }

    public async Task<Result<CorporateBankAccountDto>> UpdateCompanyBankAccountAsync(int companyId, UpsertCorporateBankAccountDto dto, int? id = null, CancellationToken ct = default)
    {

        var bankExists = await _context.BankingInstitutions
            .AnyAsync(b => b.CompanyId == companyId && b.Id == dto.BankId, ct);
        if (!bankExists)
            return Result<CorporateBankAccountDto>.Failure("La institución bancaria seleccionada no es válida.");

        CompanyBankAccount entity;
        if (id.HasValue && id.Value > 0)
        {
            var existing = await _context.CompanyBankAccounts
                .Include(a => a.Bank)
                .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == id.Value, ct);
            if (existing == null)
                return Result<CorporateBankAccountDto>.Failure($"Cuenta bancaria corporativa con ID {id.Value} no encontrada.");

            entity = existing;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "SYSTEM";
        }
        else
        {
            var duplicate = await _context.CompanyBankAccounts
                .AnyAsync(a => a.CompanyId == companyId && a.AccountNumber == dto.AccountNumber, ct);
            if (duplicate)
                return Result<CorporateBankAccountDto>.Failure($"Ya existe una cuenta corporativa registrada con el número '{dto.AccountNumber}'.");

            entity = new CompanyBankAccount
            {
                CompanyId = companyId,
                InitialBalance = dto.InitialBalance,
                InitialBalanceDate = DateTime.UtcNow,
                CurrentBalance = dto.InitialBalance,
                LedgerBalance = dto.InitialBalance,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _context.CompanyBankAccounts.Add(entity);
        }

        entity.BankId = dto.BankId;
        entity.AccountNumber = dto.AccountNumber.Trim();
        entity.Clabe = dto.Clabe.Trim();
        entity.Currency = dto.Currency.Trim().ToUpperInvariant();
        entity.Alias = dto.Alias.Trim();
        entity.AccountType = dto.AccountType.Trim().ToUpperInvariant();
        entity.AccountingAccount = dto.AccountingAccount.Trim();
        entity.ComplementaryAccountingAccount = dto.ComplementaryAccountingAccount?.Trim() ?? string.Empty;
        entity.ContactName = dto.ContactName?.Trim() ?? string.Empty;
        entity.ContactPhone = dto.ContactPhone?.Trim() ?? string.Empty;
        entity.AffinityGroup = dto.AffinityGroup?.Trim() ?? "GENERAL";
        entity.VisibleInMobile = dto.VisibleInMobile;
        entity.VisibleInPayrollFiscal = dto.VisibleInPayrollFiscal;
        entity.VisibleInPayables = dto.VisibleInPayables;
        entity.Comments = dto.Comments?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync(ct);

        var bank = await _context.BankingInstitutions.FindAsync(new object[] { entity.BankId }, ct);

        var resultDto = new CorporateBankAccountDto(
            entity.Id,
            entity.CompanyId,
            entity.BankId,
            bank?.BankCode ?? string.Empty,
            bank?.Name ?? string.Empty,
            entity.AccountNumber,
            entity.Clabe,
            entity.Currency,
            entity.Alias,
            entity.AccountType,
            entity.AccountingAccount,
            entity.ComplementaryAccountingAccount,
            entity.InitialBalance,
            entity.CurrentBalance,
            entity.LedgerBalance,
            entity.ContactName,
            entity.ContactPhone,
            entity.AffinityGroup,
            entity.Status,
            entity.VisibleInMobile,
            entity.VisibleInPayrollFiscal,
            entity.VisibleInPayables,
            entity.Comments
        );

        return Result<CorporateBankAccountDto>.Success(resultDto);
    }

    public async Task<Result<List<BeneficiaryBankAccountDto>>> GetBeneficiaryBankAccountsAsync(int companyId, string? beneficiaryType = null, CancellationToken ct = default)
    {

        var query = _context.BeneficiaryBankAccounts
            .Include(b => b.Bank)
            .Where(b => b.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(beneficiaryType))
            query = query.Where(b => b.BeneficiaryType == beneficiaryType.Trim().ToUpperInvariant());

        var list = await query
            .OrderBy(b => b.BeneficiaryName)
            .Select(b => new BeneficiaryBankAccountDto(
                b.Id,
                b.CompanyId,
                b.BeneficiaryType,
                b.BeneficiaryId,
                b.BeneficiaryName,
                b.BankId,
                b.Bank != null ? b.Bank.Name : string.Empty,
                b.AccountNumber,
                b.Clabe,
                b.Currency,
                b.Branch,
                b.Contact,
                b.Phone,
                b.Email,
                b.Reference,
                b.Concept,
                b.Alias,
                b.Status
            ))
            .ToListAsync(ct);

        return Result<List<BeneficiaryBankAccountDto>>.Success(list);
    }

    public async Task<Result<BeneficiaryBankAccountDto>> UpdateBeneficiaryBankAccountAsync(int companyId, UpsertBeneficiaryBankAccountDto dto, int? id = null, CancellationToken ct = default)
    {

        var bankExists = await _context.BankingInstitutions
            .AnyAsync(b => b.CompanyId == companyId && b.Id == dto.BankId, ct);
        if (!bankExists)
            return Result<BeneficiaryBankAccountDto>.Failure("La institución bancaria receptora seleccionada no es válida.");

        BeneficiaryBankAccount entity;
        if (id.HasValue && id.Value > 0)
        {
            var existing = await _context.BeneficiaryBankAccounts
                .Include(b => b.Bank)
                .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id.Value, ct);
            if (existing == null)
                return Result<BeneficiaryBankAccountDto>.Failure($"Cuenta de beneficiario con ID {id.Value} no encontrada.");

            entity = existing;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "SYSTEM";
        }
        else
        {
            entity = new BeneficiaryBankAccount
            {
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _context.BeneficiaryBankAccounts.Add(entity);
        }

        entity.BeneficiaryType = dto.BeneficiaryType.Trim().ToUpperInvariant();
        entity.BeneficiaryId = dto.BeneficiaryId;
        entity.BeneficiaryName = dto.BeneficiaryName.Trim();
        entity.BankId = dto.BankId;
        entity.AccountNumber = dto.AccountNumber.Trim();
        entity.Clabe = dto.Clabe.Trim();
        entity.Currency = dto.Currency.Trim().ToUpperInvariant();
        entity.Branch = dto.Branch?.Trim() ?? string.Empty;
        entity.Contact = dto.Contact?.Trim() ?? string.Empty;
        entity.Phone = dto.Phone?.Trim() ?? string.Empty;
        entity.Email = dto.Email?.Trim() ?? string.Empty;
        entity.Reference = dto.Reference?.Trim() ?? string.Empty;
        entity.Concept = dto.Concept?.Trim() ?? string.Empty;
        entity.Alias = dto.Alias?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync(ct);

        var bank = await _context.BankingInstitutions.FindAsync(new object[] { entity.BankId }, ct);

        var resultDto = new BeneficiaryBankAccountDto(
            entity.Id,
            entity.CompanyId,
            entity.BeneficiaryType,
            entity.BeneficiaryId,
            entity.BeneficiaryName,
            entity.BankId,
            bank?.Name ?? string.Empty,
            entity.AccountNumber,
            entity.Clabe,
            entity.Currency,
            entity.Branch,
            entity.Contact,
            entity.Phone,
            entity.Email,
            entity.Reference,
            entity.Concept,
            entity.Alias,
            entity.Status
        );

        return Result<BeneficiaryBankAccountDto>.Success(resultDto);
    }
}
