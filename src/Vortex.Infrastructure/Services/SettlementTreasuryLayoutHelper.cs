using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

internal static class SettlementTreasuryLayoutHelper
{
    internal static bool IsValidScope(string? scope) =>
        scope == SettlementTreasuryScopes.Fiscal ||
        scope == SettlementTreasuryScopes.NonFiscal ||
        scope == SettlementTreasuryScopes.Socios;

    internal static async Task<bool> ResolveRequiresEvidenceAsync(
        VortexDbContext db,
        int companyId,
        CancellationToken ct)
    {
        var setting = await db.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.CompanyId == companyId &&
                !p.IsDeleted &&
                (p.ParameterKey == "USA_EVIDENCIA_TESORERIA_PAGO_LIQUIDACIONES" ||
                 p.ParameterKey == "usaEvidenciaTesoreriaPagoLiquidaciones"), ct);

        if (setting is null)
            return false;

        var raw = setting.ParameterValue.Trim().ToUpperInvariant();
        return raw is "1" or "TRUE" or "SI" or "S";
    }

    internal static (byte[] Bytes, string NormalizedFileName, string Extension, string Sha256, string? Error) ValidateEvidencePayload(
        string? fileName,
        string? base64Content)
    {
        if (string.IsNullOrWhiteSpace(base64Content))
            return (Array.Empty<byte>(), string.Empty, string.Empty, string.Empty, "El archivo de evidencia está vacío.");

        var normalizedBase64 = base64Content.Trim();
        var commaIndex = normalizedBase64.IndexOf(',');
        if (commaIndex >= 0 && normalizedBase64.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            normalizedBase64 = normalizedBase64[(commaIndex + 1)..];

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(normalizedBase64);
        }
        catch (FormatException)
        {
            return (Array.Empty<byte>(), string.Empty, string.Empty, string.Empty, "El contenido Base64 de la evidencia es inválido.");
        }

        if (bytes.Length < 3)
            return (Array.Empty<byte>(), string.Empty, string.Empty, string.Empty, "El archivo de evidencia debe contener datos válidos (> 2 bytes).");

        var safeName = string.IsNullOrWhiteSpace(fileName) ? "evidencia.pdf" : fileName.Trim();
        var ext = safeName.Contains(".pdf", StringComparison.OrdinalIgnoreCase) ? "PDF" : "PNG";
        var sha = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(bytes);
        return (bytes, safeName, ext, sha, null);
    }

    internal static async Task<(int Code, string? ErrorMessage)> EvaluateSettlementPeriodAsync(
        VortexDbContext db,
        int companyId,
        DateTime newDepositDateUtc,
        DateTime? previousDepositDateUtc,
        CancellationToken ct)
    {
        var newClosed = await TreasuryLayoutParityHelper.IsAccountingPeriodClosedAsync(db, companyId, newDepositDateUtc, ct);
        var prevClosed = previousDepositDateUtc.HasValue &&
                         await TreasuryLayoutParityHelper.IsAccountingPeriodClosedAsync(db, companyId, previousDepositDateUtc.Value, ct);

        if (!previousDepositDateUtc.HasValue)
        {
            return newClosed
                ? (-1, "No se pudo registrar la referencia ya que el periodo contable de la fecha de depósito esta cerrado.")
                : (0, null);
        }

        if (newClosed && prevClosed)
            return (-4, "No se pudo actualizar la referencia ya que los periodos contables tanto de la nueva fecha de depósito como de la fecha previamente registrada están cerrados.");

        if (newClosed)
            return (-2, "No se pudo actualizar la referencia ya que el periodo contable de la nueva fecha de depósito esta cerrado.");

        if (prevClosed)
            return (-3, "No se pudo actualizar la referencia ya que el periodo contable de la fecha de depósito previamente registrada esta cerrado.");

        return (0, null);
    }

    internal static async Task<TreasuryLayoutExecutionArchive> CreateAndStoreArchiveAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        TreasuryLayoutTemplate? template,
        BankAccount withdrawalAccount,
        IReadOnlyList<TreasuryLayoutDepositItem> items,
        bool isSameBank,
        DateTime execDateUtc,
        string batchToken,
        string actor,
        CancellationToken ct)
    {
        var (fileName, content, sha256) = TreasuryLayoutParityHelper.BuildLayoutPayload(
            scope, template, withdrawalAccount, items, isSameBank, execDateUtc, batchToken);

        var archive = new TreasuryLayoutExecutionArchive
        {
            CompanyId = companyId,
            TreasuryScope = scope,
            BatchToken = batchToken,
            WithdrawalBankAccountId = withdrawalAccount.Id,
            LayoutTemplateId = template?.Id,
            IsSameBank = isSameBank,
            ItemsCount = items.Count,
            TotalAmount = items.Sum(i => i.Amount),
            FileName = fileName,
            LayoutContent = content,
            ContentSha256 = sha256,
            Status = "ACTIVO",
            GeneratedAtUtc = execDateUtc,
            GeneratedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        db.TreasuryLayoutExecutionArchives.Add(archive);
        await db.SaveChangesAsync(ct);
        return archive;
    }

    internal static SettlementTreasuryDepositItemDto MapDto(
        TreasuryLayoutDepositItem item,
        SettlementTreasuryDepositExtension? ext) =>
        new(
            item.Id,
            item.CompanyId,
            item.TreasuryScope,
            ext?.SettlementId ?? item.SourceEntityId,
            ext?.OriginType ?? "LI",
            item.BeneficiaryEmployeeId,
            item.BeneficiaryName,
            item.Folio,
            item.DestinationBankId,
            item.DestinationBankName,
            item.BeneficiaryBankAccount,
            item.BeneficiaryClabe,
            item.Amount,
            item.Currency,
            item.BankReadyFlag,
            item.AccountingReadyFlag,
            item.BatchToken,
            item.WithdrawalBankAccountId,
            item.PaymentMethodCode,
            item.CheckNumber,
            item.ReferenceNumber,
            item.DepositDateUtc,
            item.LinkedJournalVoucherId,
            item.LinkedBankMovementId,
            !string.IsNullOrWhiteSpace(ext?.EvidenceSha256),
            ext?.EvidenceFileName,
            ext?.EvidenceFileExtension,
            ext?.IsCfdiStamped ?? false,
            ext?.CfdiFiscalUuid,
            ext?.CheckLabelPrintCount ?? 0,
            item.Status);
}
