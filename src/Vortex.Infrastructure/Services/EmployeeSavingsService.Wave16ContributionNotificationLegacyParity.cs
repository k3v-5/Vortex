using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<string>> GenerateSavingsContributionNotificationWave16Async(
        int companyId, SavingsFundNotificationWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var acct = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(x => x.Id == request.SavingsAccountId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (acct == null)
            return Result<string>.Failure("Cuenta de caja de ahorro no encontrada.", "SAVINGS_ACCOUNT_NOT_FOUND");

        acct.ScheduledDeductionAmount = request.EstablishedAmount > 0m ? request.EstablishedAmount : request.RequestedAmount;
        acct.Notes = $"[NOTIF_CAJA] Solicitud {request.RequestedAmount:0.00} {request.Notes?.Trim()}".Trim();
        acct.UpdatedAtUtc = DateTime.UtcNow;
        acct.UpdatedBy = user;

        _context.SavingsContributions.Add(new SavingsContribution
        {
            CompanyId = companyId,
            ContributionFolio = $"AP-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            SavingsAccountId = acct.Id,
            EmployeeId = acct.EmployeeId,
            ContributionAmount = request.RequestedAmount,
            Status = "NOTIFICADA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        });
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Solicitud de aportacion notificada para {acct.AccountNumber}.");
    }
}
