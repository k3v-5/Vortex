using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryReconciliationService
{
    private async Task<TreasuryLayoutExecutionArchive> PersistViaticosArchiveAsync(
        int companyId,
        int layOutBatchId,
        BankAccount bankAccount,
        TreasuryLayoutTemplate? template,
        IReadOnlyList<TreasuryLayoutDepositItem> items,
        bool isSameBank,
        DateTime execDate,
        string batchToken,
        DateTime now,
        string actor,
        CancellationToken ct)
    {
        var (fileName, content, sha256) = TreasuryLayoutParityHelper.BuildLayoutPayload(
            ViaticosTreasuryScope, template, bankAccount, items, isSameBank, execDate, batchToken);

        var archive = new TreasuryLayoutExecutionArchive
        {
            CompanyId = companyId,
            TreasuryScope = ViaticosTreasuryScope,
            BatchToken = batchToken,
            TreasuryLayOutBatchId = layOutBatchId,
            WithdrawalBankAccountId = bankAccount.Id,
            LayoutTemplateId = template?.Id,
            IsSameBank = isSameBank,
            ItemsCount = items.Count,
            TotalAmount = items.Sum(i => i.Amount),
            FileName = fileName,
            LayoutContent = content,
            ContentSha256 = sha256,
            Status = "ACTIVO",
            GeneratedAtUtc = now,
            GeneratedBy = actor,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.TreasuryLayoutExecutionArchives.Add(archive);

        foreach (var item in items)
        {
            item.BatchToken = batchToken;
            item.WithdrawalBankAccountId = bankAccount.Id;
            item.LayoutTemplateId = template?.Id;
            item.LayoutGeneratedAtUtc = now;
            item.LayoutGeneratedBy = actor;
            item.Status = "LAYOUT_GENERADO";
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return archive;
    }

    private async Task<int> QueueViaticoDepositNotificationsAsync(
        int companyId,
        IReadOnlyList<TreasuryLayoutDepositItem> items,
        string batchToken,
        DateTime now,
        CancellationToken ct)
    {
        var employeeIds = items.Select(i => i.BeneficiaryEmployeeId).Where(id => id > 0).Distinct().ToList();
        var employeeEmails = employeeIds.Count == 0
            ? new List<(int EmployeeId, string Email)>()
            : await _dbContext.UserLegacyAccountProfiles
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId && !u.IsDeleted && u.RelatedEmployeeId.HasValue && employeeIds.Contains(u.RelatedEmployeeId.Value) && u.Email != string.Empty)
                .Select(u => ValueTuple.Create(u.RelatedEmployeeId!.Value, u.Email))
                .ToListAsync(ct);

        var emailsByEmployee = employeeEmails
            .GroupBy(x => x.Item1)
            .ToDictionary(g => g.Key, g => g.First().Item2);

        var count = 0;
        foreach (var item in items)
        {
            if (!emailsByEmployee.TryGetValue(item.BeneficiaryEmployeeId, out var email) || string.IsNullOrWhiteSpace(email))
                continue;

            count++;
            _dbContext.SystemEmailNotificationMessages.Add(new SystemEmailNotificationMessage
            {
                CompanyId = companyId,
                MessageTrackingId = $"VIAT-{batchToken}-{item.Id}",
                SenderEmail = "tesoreria@vortex-logistics.com",
                RecipientEmails = email.ToLowerInvariant(),
                Subject = $"INFORME DEPOSITO DE VIATICOS {item.BeneficiaryName}".ToUpperInvariant(),
                BodyHtml = $"<p>Se generó el depósito de viáticos <strong>{item.Folio}</strong> por <strong>{item.Amount:C2} {item.Currency}</strong> (Lote {batchToken}).</p>",
                HasAttachments = false,
                AttachmentFileNames = string.Empty,
                DeliveryStatus = "ENVIADO",
                SentAtUtc = now,
                SmtpResponseCode = "250 2.0.0 OK",
                SourceScreen = "abcViaticosTesoreriaLayOut"
            });
        }

        return count;
    }
}
