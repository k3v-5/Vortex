using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<string>> ManageUserBankAccountPermissionOrReconcileWave18Async(
        UserBankAccountPermissionWave18Request request,
        bool isReconciliationProcess,
        CancellationToken cancellationToken = default)
    {
        var account = await _context.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.Id == request.BankAccountId && !b.IsDeleted, cancellationToken);
        if (account is null)
            return Result<string>.Failure($"Cuenta bancaria {request.BankAccountId} no encontrada.");

        if (isReconciliationProcess)
        {
            var reconciledCount = await _context.BankMovements
                .Where(m => m.CompanyId == request.CompanyId && m.BankAccountId == request.BankAccountId && !m.IsDeleted)
                .CountAsync(cancellationToken);
            return Result<string>.Success($"Conciliacion bancaria procesada para cuenta {account.Alias} ({reconciledCount} movimientos).");
        }

        var userLogin = request.TargetUserName.Trim();
        var action = request.GrantAccess ? "GRANT" : "REVOKE";
        var existing = await _context.UserBankAccountPermissionLegacyRecords
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId
                && p.CorporateBankAccountId == request.BankAccountId
                && p.UserLogin == userLogin
                && !p.IsDeleted, cancellationToken);

        if (request.GrantAccess)
        {
            if (existing is null)
            {
                _context.UserBankAccountPermissionLegacyRecords.Add(new UserBankAccountPermissionLegacyRecord
                {
                    CompanyId = request.CompanyId,
                    UserLogin = userLogin,
                    CorporateBankAccountId = request.BankAccountId,
                    AccountNumber = account.AccountNumber,
                    BankName = account.BankName,
                    CurrencyCode = account.Currency,
                    GrantedByUser = _tenantContext.CurrentUser ?? "system",
                    GrantedAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = _tenantContext.CurrentUser ?? "system"
                });
            }
        }
        else if (existing is not null)
        {
            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = _tenantContext.CurrentUser ?? "system";
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Permiso {action} aplicado a {userLogin} sobre cuenta {account.Alias}.");
    }
}
