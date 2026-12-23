using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<string>> ChangeEmployeeStatusLegacyAsync(
        EmployeeStatusChangeLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var employee = await _dbContext.EmployeeMasters
            .Include(e => e.EmploymentRecord)
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (employee is null)
            return Result<string>.Failure($"No existe el trabajador con ID {request.EmployeeId}.", "NOT_FOUND");

        var normalized = (request.NewStatus ?? string.Empty).Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        employee.EmploymentStatus = normalized is "BAJA" or "TERMINATED" ? "TERMINATED" : "ACTIVE";
        employee.UpdatedBy = actor;
        employee.UpdatedAtUtc = now;

        if (employee.EmploymentRecord is not null)
        {
            if (employee.EmploymentStatus == "TERMINATED")
            {
                employee.EmploymentRecord.TerminationDate = request.EffectiveDateUtc ?? now;
                employee.EmploymentRecord.TerminationReason = request.Reason ?? request.SubStatus ?? "BAJA";
            }
            else
            {
                employee.EmploymentRecord.LastRehireDate = request.EffectiveDateUtc ?? now;
            }
            employee.EmploymentRecord.UpdatedBy = actor;
            employee.EmploymentRecord.UpdatedAtUtc = now;
        }

        var profile = await _dbContext.EmployeeLegacyProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.EmployeeId == employee.Id && !p.IsDeleted, cancellationToken);
        if (profile is not null)
        {
            profile.IsRehireable = request.IsRehireable;
            profile.UpdatedBy = actor;
            profile.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Estatus actualizado a {employee.EmploymentStatus}.");
    }

    public async Task<Result<EmployeeBankAccountDto>> SaveEmployeeBankAccountStrictLegacyAsync(
        SaveEmployeeBankAccountStrictRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<EmployeeBankAccountDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var account = (request.AccountNumber ?? string.Empty).Trim();
        var clabe = (request.ClabeInterbancaria ?? string.Empty).Trim();

        if (!StrictAccountDigitsRegex.IsMatch(account))
            return Result<EmployeeBankAccountDto>.Failure("La cuenta debe tener solo números y puede incluir ceros a la izquierda.", "VALIDATION_ERROR");

        if (!StrictAccountDigitsRegex.IsMatch(clabe))
            return Result<EmployeeBankAccountDto>.Failure("La CLABE debe tener solo números y puede incluir ceros a la izquierda.", "VALIDATION_ERROR");

        var exists = await _dbContext.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (!exists)
            return Result<EmployeeBankAccountDto>.Failure($"No existe el trabajador con ID {request.EmployeeId}.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        if (request.IsPrimary)
        {
            var primaries = await _dbContext.EmployeeBankAccounts
                .IgnoreQueryFilters()
                .Where(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId && !b.IsDeleted && b.IsPrimaryPayrollAccount)
                .ToListAsync(cancellationToken);
            foreach (var p in primaries)
                p.IsPrimaryPayrollAccount = false;
        }

        var bankId = int.TryParse((request.BankCode ?? string.Empty).Trim(), out var parsedBankId) ? parsedBankId : 0;

        var entity = new EmployeeBankAccount
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            BankId = bankId,
            BankName = request.BankName.Trim(),
            AccountingAccountCode = request.BranchCode?.Trim(),
            AccountNumber = account,
            ClabeNumber = clabe,
            IsPrimaryPayrollAccount = request.IsPrimary,
            IsActive = true,
            CreatedBy = actor,
            CreatedAtUtc = now
        };
        _dbContext.EmployeeBankAccounts.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeBankAccountDto>.Success(new EmployeeBankAccountDto(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            entity.BankId,
            entity.BankName,
            entity.AccountNumber,
            entity.ClabeNumber,
            entity.DebitCardNumber,
            entity.AccountingAccountCode,
            entity.IsPrimaryPayrollAccount,
            entity.IsActive));
    }
}
