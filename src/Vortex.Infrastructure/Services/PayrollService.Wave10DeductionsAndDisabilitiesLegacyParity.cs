using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<decimal>> UpdateScheduledDeductionAmountWave10Async(
        int companyId, UpdateScheduledDeductionWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var acct = await _dbContext.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == request.EmployeeSavingsAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (acct == null)
            return Result<decimal>.Failure("Deduccion programada no encontrada.", "SAVINGS_ACCT_NOT_FOUND");

        acct.ScheduledDeductionAmount = request.NewScheduledAmount;
        acct.UpdatedAtUtc = DateTime.UtcNow;
        acct.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<decimal>.Success(acct.ScheduledDeductionAmount);
    }

    public async Task<Result<int>> ManageDisabilityAttachmentWave10Async(
        int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _dbContext.DigitalAttachmentRecords
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<int>.Failure("Evidencia de incapacidad no encontrada.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(att.Id);
        }

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "INCAPACIDAD",
            EntityId = request.EntityId,
            Folio = $"INC-{request.EntityId}",
            DocumentCategory = "IncapacidadImss",
            DocumentTypeName = request.DocumentTypeName,
            FileName = request.FileName,
            FilePath = request.FilePath,
            ValidationStatus = "Vigente",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
