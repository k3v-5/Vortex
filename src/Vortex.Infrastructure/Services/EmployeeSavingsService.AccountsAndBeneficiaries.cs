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
    public async Task<IEnumerable<EmployeeSavingsAccountDto>> GetSavingsAccountsAsync(int? companyId = null, int? cycleId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.EmployeeSavingsAccounts.AsNoTracking().Where(a => a.CompanyId == targetCompanyId);

        if (cycleId.HasValue)
        {
            query = query.Where(a => a.SavingsCycleId == cycleId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(a => a.Status == status);
        }

        var list = await query.OrderBy(a => a.EmployeeFullName).ToListAsync(cancellationToken);
        return list.Select(MapToAccountDto);
    }

    public async Task<EmployeeSavingsAccountDto?> GetSavingsAccountByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var account = await _context.EmployeeSavingsAccounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == targetCompanyId, cancellationToken);

        return account != null ? MapToAccountDto(account) : null;
    }

    public async Task<EmployeeSavingsAccountDto> EnrollSavingsAccountAsync(EnrollEmployeeSavingsAccountDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _enrollAccountValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;
        var policy = _policyProvider.GetPolicy<IEmployeeSavingsPolicy>(targetCompanyId);

        if (dto.SavingsDeductionType == "MONTO_FIJO" && dto.ScheduledDeductionAmount > policy.GetMaxMonthlySavingsLimit())
        {
            throw new InvalidOperationException($"La cuota de ahorro excede el límite mensual permitido por la empresa (${policy.GetMaxMonthlySavingsLimit():N2} MXN).");
        }

        var count = await _context.EmployeeSavingsAccounts.CountAsync(a => a.CompanyId == targetCompanyId, cancellationToken);
        var accountNumber = $"CTA-AHORRO-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var entity = new EmployeeSavingsAccount
        {
            CompanyId = targetCompanyId,
            AccountNumber = accountNumber,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName.Trim(),
            EmployeeRfc = dto.EmployeeRfc.Trim().ToUpperInvariant(),
            EmployeePosition = dto.EmployeePosition.Trim().ToUpperInvariant(),
            SavingsCycleId = dto.SavingsCycleId,
            EnrollmentDateUtc = DateTime.UtcNow,
            SavingsDeductionType = dto.SavingsDeductionType,
            ScheduledDeductionAmount = dto.ScheduledDeductionAmount,
            TotalAccumulatedSavings = 0m,
            TotalAccumulatedInterest = 0m,
            TotalLoansBorrowed = 0m,
            CurrentOutstandingLoanBalance = 0m,
            Status = "ACTIVO",
            Notes = dto.Notes
        };

        _context.EmployeeSavingsAccounts.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToAccountDto(entity);
    }

    public async Task<EmployeeSavingsAccountDto> UpdateSavingsAccountAsync(int id, UpdateEmployeeSavingsAccountDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _updateAccountValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Cuenta de ahorro #{id} no encontrada.");

        entity.SavingsDeductionType = dto.SavingsDeductionType;
        entity.ScheduledDeductionAmount = dto.ScheduledDeductionAmount;
        entity.Status = dto.Status.Trim();
        entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapToAccountDto(entity);
    }

    public async Task<IEnumerable<SavingsBeneficiaryDto>> GetBeneficiariesAsync(int savingsAccountId, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var list = await _context.SavingsBeneficiaries.AsNoTracking()
            .Where(b => b.SavingsAccountId == savingsAccountId && b.CompanyId == targetCompanyId && b.Status == "ACTIVO")
            .ToListAsync(cancellationToken);

        return list.Select(MapToBeneficiaryDto);
    }

    public async Task<SavingsBeneficiaryDto> CreateBeneficiaryAsync(CreateSavingsBeneficiaryDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createBeneficiaryValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var existingPercentage = await _context.SavingsBeneficiaries
            .Where(b => b.SavingsAccountId == dto.SavingsAccountId && b.CompanyId == targetCompanyId && b.Status == "ACTIVO")
            .SumAsync(b => b.AllocationPercentage, cancellationToken);

        if (existingPercentage + dto.AllocationPercentage > 100m)
        {
            throw new InvalidOperationException($"El porcentaje total de beneficiarios no puede exceder el 100% (actual acumulado: {existingPercentage}%).");
        }

        var entity = new SavingsBeneficiary
        {
            CompanyId = targetCompanyId,
            SavingsAccountId = dto.SavingsAccountId,
            FullName = dto.FullName.Trim(),
            Relationship = dto.Relationship.Trim().ToUpperInvariant(),
            Age = dto.Age,
            AllocationPercentage = dto.AllocationPercentage,
            ContactPhone = dto.ContactPhone?.Trim(),
            Status = "ACTIVO"
        };

        _context.SavingsBeneficiaries.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToBeneficiaryDto(entity);
    }

    public async Task<bool> RemoveBeneficiaryAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var entity = await _context.SavingsBeneficiaries
            .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null) return false;

        entity.Status = "INACTIVO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static EmployeeSavingsAccountDto MapToAccountDto(EmployeeSavingsAccount a) => new(
        a.Id,
        a.CompanyId,
        a.AccountNumber,
        a.EmployeeId,
        a.EmployeeFullName,
        a.EmployeeRfc,
        a.EmployeePosition,
        a.SavingsCycleId,
        a.EnrollmentDateUtc,
        a.SavingsDeductionType,
        a.ScheduledDeductionAmount,
        a.TotalAccumulatedSavings,
        a.TotalAccumulatedInterest,
        a.TotalLoansBorrowed,
        a.CurrentOutstandingLoanBalance,
        a.Status,
        a.Notes,
        a.CreatedAtUtc
    );

    private static SavingsBeneficiaryDto MapToBeneficiaryDto(SavingsBeneficiary b) => new(
        b.Id,
        b.CompanyId,
        b.SavingsAccountId,
        b.FullName,
        b.Relationship,
        b.Age,
        b.AllocationPercentage,
        b.ContactPhone,
        b.Status,
        b.CreatedAtUtc
    );
}
