using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CommercialCrmService
{
    public async Task<PagedResult<CrmCompanyAccountDto>> GetCompanyAccountsPagedAsync(int companyId, int page, int pageSize, string? searchTerm, string? status, CancellationToken ct = default)
    {

        var query = _dbContext.CrmCompanyAccounts.AsNoTracking().Where(c => c.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(c => c.AccountCode.ToLower().Contains(term) ||
                                     c.LegalName.ToLower().Contains(term) ||
                                     c.TradeName.ToLower().Contains(term) ||
                                     c.TaxIdRfc.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.AccountStatus == status);
        }

        int total = await query.CountAsync(ct);

        var items = await query.OrderByDescending(c => c.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CrmCompanyAccountDto(
                c.Id,
                c.CompanyId,
                c.AccountCode,
                c.TaxIdRfc,
                c.LegalName,
                c.TradeName,
                c.IndustryGiro,
                c.Website,
                c.MainPhoneNumber,
                c.MainEmail,
                c.AssignedExecutiveId,
                null,
                c.AccountStatus,
                c.CreditTermsDays,
                c.CreditLimitAmount,
                c.OperationalNotes,
                c.CreatedAtUtc
            )).ToListAsync(ct);

        return PagedResult<CrmCompanyAccountDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<CrmCompanyAccountDto>> GetCompanyAccountByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var acc = await _dbContext.CrmCompanyAccounts.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id, ct);
        if (acc == null) return Result<CrmCompanyAccountDto>.Failure("Cuenta comercial no encontrada.");

        return Result<CrmCompanyAccountDto>.Success(new CrmCompanyAccountDto(
            acc.Id,
            acc.CompanyId,
            acc.AccountCode,
            acc.TaxIdRfc,
            acc.LegalName,
            acc.TradeName,
            acc.IndustryGiro,
            acc.Website,
            acc.MainPhoneNumber,
            acc.MainEmail,
            acc.AssignedExecutiveId,
            null,
            acc.AccountStatus,
            acc.CreditTermsDays,
            acc.CreditLimitAmount,
            acc.OperationalNotes,
            acc.CreatedAtUtc
        ));
    }

    public async Task<Result<CrmCompanyAccountDto>> CreateCompanyAccountAsync(int companyId, CreateCrmCompanyAccountRequest request, string user, CancellationToken ct = default)
    {
        if (await _dbContext.CrmCompanyAccounts.AnyAsync(c => c.CompanyId == companyId && c.AccountCode == request.AccountCode, ct))
        {
            return Result<CrmCompanyAccountDto>.Failure($"Ya existe una cuenta comercial con el código '{request.AccountCode}'.");
        }

        var policy = _tenantPolicyProvider.GetPolicy<ICommercialCrmPolicy>(companyId);

        var entity = new CrmCompanyAccount
        {
            CompanyId = companyId,
            AccountCode = request.AccountCode.Trim().ToUpperInvariant(),
            TaxIdRfc = request.TaxIdRfc.Trim().ToUpperInvariant(),
            LegalName = request.LegalName.Trim(),
            TradeName = request.TradeName.Trim(),
            IndustryGiro = request.IndustryGiro.Trim(),
            Website = request.Website ?? string.Empty,
            MainPhoneNumber = request.MainPhoneNumber.Trim(),
            MainEmail = request.MainEmail.Trim().ToLowerInvariant(),
            AssignedExecutiveId = request.AssignedExecutiveId,
            AccountStatus = "PROSPECT",
            CreditTermsDays = request.CreditTermsDays > 0 ? request.CreditTermsDays : policy.DefaultPaymentTermsDays,
            CreditLimitAmount = request.CreditLimitAmount,
            OperationalNotes = request.OperationalNotes ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.CrmCompanyAccounts.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return await GetCompanyAccountByIdAsync(companyId, entity.Id, ct);
    }

    public async Task<Result<CrmCompanyAccountDto>> UpdateCompanyAccountAsync(int companyId, UpdateCrmCompanyAccountRequest request, string user, CancellationToken ct = default)
    {
        var entity = await _dbContext.CrmCompanyAccounts.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.Id, ct);
        if (entity == null) return Result<CrmCompanyAccountDto>.Failure("Cuenta comercial no encontrada.");

        entity.LegalName = request.LegalName.Trim();
        entity.TradeName = request.TradeName.Trim();
        entity.IndustryGiro = request.IndustryGiro.Trim();
        entity.Website = request.Website ?? string.Empty;
        entity.MainPhoneNumber = request.MainPhoneNumber.Trim();
        entity.MainEmail = request.MainEmail.Trim().ToLowerInvariant();
        entity.AssignedExecutiveId = request.AssignedExecutiveId;
        entity.AccountStatus = request.AccountStatus;
        entity.CreditTermsDays = request.CreditTermsDays;
        entity.CreditLimitAmount = request.CreditLimitAmount;
        entity.OperationalNotes = request.OperationalNotes ?? string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return await GetCompanyAccountByIdAsync(companyId, entity.Id, ct);
    }

    public async Task<Result<List<CrmContactPersonDto>>> GetContactsByAccountIdAsync(int companyId, int accountId, CancellationToken ct = default)
    {
        var contacts = await _dbContext.CrmContactPersons.AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.CrmCompanyAccountId == accountId)
            .Select(c => new CrmContactPersonDto(
                c.Id,
                c.CompanyId,
                c.CrmCompanyAccountId,
                c.FirstName,
                c.LastName,
                c.JobTitle,
                c.Department,
                c.EmailAddress,
                c.PhoneNumber,
                c.MobileNumber,
                c.DecisionLevel,
                c.IsPrimaryContact
            )).ToListAsync(ct);

        return Result<List<CrmContactPersonDto>>.Success(contacts);
    }

    public async Task<Result<CrmContactPersonDto>> CreateContactAsync(int companyId, RegisterCrmContactRequest request, string user, CancellationToken ct = default)
    {
        var acc = await _dbContext.CrmCompanyAccounts.AnyAsync(c => c.CompanyId == companyId && c.Id == request.CrmCompanyAccountId, ct);
        if (!acc) return Result<CrmContactPersonDto>.Failure("Cuenta comercial no válida.");

        var contact = new CrmContactPerson
        {
            CompanyId = companyId,
            CrmCompanyAccountId = request.CrmCompanyAccountId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            JobTitle = request.JobTitle.Trim(),
            Department = request.Department.Trim(),
            EmailAddress = request.EmailAddress.Trim().ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber.Trim(),
            MobileNumber = request.MobileNumber.Trim(),
            DecisionLevel = request.DecisionLevel,
            IsPrimaryContact = request.IsPrimaryContact,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.CrmContactPersons.Add(contact);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CrmContactPersonDto>.Success(new CrmContactPersonDto(
            contact.Id,
            contact.CompanyId,
            contact.CrmCompanyAccountId,
            contact.FirstName,
            contact.LastName,
            contact.JobTitle,
            contact.Department,
            contact.EmailAddress,
            contact.PhoneNumber,
            contact.MobileNumber,
            contact.DecisionLevel,
            contact.IsPrimaryContact
        ));
    }

    public async Task<Result<List<CrmExecutiveAccountDto>>> GetExecutivesAsync(int companyId, CancellationToken ct = default)
    {

        var execs = await _dbContext.CrmExecutiveAccounts.AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.IsActive)
            .Select(e => new CrmExecutiveAccountDto(
                e.Id,
                e.CompanyId,
                e.EmployeeNumber,
                e.FullName,
                e.CorporateEmail,
                e.PhoneNumber,
                e.MonthlySalesQuota,
                e.CommissionPercentage,
                e.IsActive
            )).ToListAsync(ct);

        return Result<List<CrmExecutiveAccountDto>>.Success(execs);
    }

    public async Task<Result<CrmExecutiveAccountDto>> CreateExecutiveAsync(int companyId, RegisterCrmExecutiveRequest request, string user, CancellationToken ct = default)
    {
        var exec = new CrmExecutiveAccount
        {
            CompanyId = companyId,
            EmployeeNumber = request.EmployeeNumber.Trim().ToUpperInvariant(),
            FullName = request.FullName.Trim(),
            CorporateEmail = request.CorporateEmail.Trim().ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber.Trim(),
            MonthlySalesQuota = request.MonthlySalesQuota,
            CommissionPercentage = request.CommissionPercentage,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.CrmExecutiveAccounts.Add(exec);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CrmExecutiveAccountDto>.Success(new CrmExecutiveAccountDto(
            exec.Id,
            exec.CompanyId,
            exec.EmployeeNumber,
            exec.FullName,
            exec.CorporateEmail,
            exec.PhoneNumber,
            exec.MonthlySalesQuota,
            exec.CommissionPercentage,
            exec.IsActive
        ));
    }
}
