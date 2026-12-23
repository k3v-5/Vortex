using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<LegacyPolizaOperationResultDto>> AttachVoucherToJournalEntryLegacyAsync(
        AttachJournalEntryVoucherLegacyRequest request,
        CancellationToken ct = default)
    {
        var entry = await _dbContext.AccountingJournalEntries
            .Include(e => e.Vouchers.Where(v => !v.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == request.JournalEntryId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (entry == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza #{request.JournalEntryId} no encontrada.");

        if (string.IsNullOrWhiteSpace(request.FiscalUuid))
            return Result<LegacyPolizaOperationResultDto>.Failure("El UUID del CFDI es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        _dbContext.AccountingJournalEntryVouchers.Add(new AccountingJournalEntryVoucher
        {
            AccountingJournalEntryId = entry.Id,
            FiscalUuid = request.FiscalUuid.Trim().ToUpperInvariant(),
            IssuerRfc = request.IssuerRfc.Trim().ToUpperInvariant(),
            ReceiverRfc = request.ReceiverRfc.Trim().ToUpperInvariant(),
            Amount = Math.Round(request.Amount, 2),
            VoucherDateUtc = request.VoucherDateUtc.ToUniversalTime(),
            PaymentMethodSat = request.PaymentMethodSat?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });

        await _dbContext.SaveChangesAsync(ct);
        var detail = await GetJournalEntryByIdAsync(entry.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(
            new LegacyPolizaOperationResultDto(detail.Value, "Comprobante CFDI ligado correctamente."));
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> GenerateNegativeContraEntryLegacyAsync(
        GenerateNegativeContraEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var source = await _dbContext.AccountingJournalEntries
            .Include(e => e.Items.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == request.SourceJournalEntryId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (source == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza origen #{request.SourceJournalEntryId} no encontrada.");

        var periodCheck = await ValidateOpenPeriodAndPosteriorAsync(source.CompanyId, source.FiscalYear, source.FiscalMonth, ct);
        if (!periodCheck.IsSuccess)
            return Result<LegacyPolizaOperationResultDto>.Failure(periodCheck.Error!);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        int count = await _dbContext.AccountingJournalEntries.CountAsync(
            e => e.CompanyId == source.CompanyId && e.FiscalYear == source.FiscalYear && e.FiscalMonth == source.FiscalMonth, ct);

        var contra = new AccountingJournalEntry
        {
            CompanyId = source.CompanyId,
            Series = source.Series,
            Folio = $"{source.Series}-{source.FiscalYear}{source.FiscalMonth:D2}-{(count + 1):D4}",
            EntryType = source.EntryType,
            EntryDateUtc = source.EntryDateUtc,
            FiscalYear = source.FiscalYear,
            FiscalMonth = source.FiscalMonth,
            Concept = $"CONTRAPÓLIZA {source.Concept}",
            TotalDebits = source.TotalCredits,
            TotalCredits = source.TotalDebits,
            Status = JournalEntryStatus.Draft,
            SourceModule = source.SourceModule,
            BeneficiaryName = source.BeneficiaryName,
            BeneficiaryType = source.BeneficiaryType,
            OriginSource = source.OriginSource,
            AccountingBalanceEnabled = source.AccountingBalanceEnabled,
            FiscalBalanceEnabled = source.FiscalBalanceEnabled,
            ReversedFromJournalEntryId = source.Id,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        foreach (var item in source.Items.Where(i => !i.IsDeleted))
        {
            contra.Items.Add(new AccountingJournalEntryItem
            {
                LineNumber = item.LineNumber,
                AccountCode = item.AccountCode,
                AccountName = item.AccountName,
                CostCenterCode = item.CostCenterCode,
                Debit = item.Credit,
                Credit = item.Debit,
                Reference = item.Reference,
                LineConcept = $"CONTRAPARTIDA {item.LineConcept}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
        }

        contra.CryptographicHash = SecurityHelper.ComputeSha256Hash(
            $"{contra.CompanyId}|{contra.Folio}|{contra.TotalDebits}|{contra.TotalCredits}|{contra.CreatedAtUtc:O}");
        _dbContext.AccountingJournalEntries.Add(contra);
        await _dbContext.SaveChangesAsync(ct);

        var detail = await GetJournalEntryByIdAsync(contra.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(
            new LegacyPolizaOperationResultDto(detail.Value, "Contrapóliza generada correctamente."));
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> CloneJournalEntryLegacyAsync(
        CloneJournalEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var source = await _dbContext.AccountingJournalEntries
            .Include(e => e.Items.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == request.SourceJournalEntryId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (source == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza origen #{request.SourceJournalEntryId} no encontrada.");

        return await CreateDerivedEntryAsync(
            source, request.TargetEntryDateUtc, request.TargetFiscalYear, request.TargetFiscalMonth,
            request.User, source.Concept, "Póliza clonada correctamente.", ct);
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> GenerateFromTemplateLegacyAsync(
        GenerateFromTemplateLegacyRequest request,
        CancellationToken ct = default)
    {
        var template = await _dbContext.AccountingJournalEntries
            .Include(e => e.Items.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == request.TemplateJournalEntryId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (template == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Plantilla #{request.TemplateJournalEntryId} no encontrada.");
        if (!template.IsTemplate)
            return Result<LegacyPolizaOperationResultDto>.Failure("La póliza seleccionada no está marcada como plantilla.");

        return await CreateDerivedEntryAsync(
            template, request.TargetEntryDateUtc, request.TargetFiscalYear, request.TargetFiscalMonth,
            request.User, template.Concept, string.Empty, ct);
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> ReopenAppliedJournalEntryLegacyAsync(
        ReopenJournalEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var entry = await _dbContext.AccountingJournalEntries
            .FirstOrDefaultAsync(e => e.Id == request.JournalEntryId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (entry == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza #{request.JournalEntryId} no encontrada.");
        if (entry.Status != JournalEntryStatus.Applied)
            return Result<LegacyPolizaOperationResultDto>.Failure("Solo se pueden reabrir pólizas en estatus aplicada.");

        var periodCheck = await ValidateOpenPeriodAndPosteriorAsync(entry.CompanyId, entry.FiscalYear, entry.FiscalMonth, ct);
        if (!periodCheck.IsSuccess)
            return Result<LegacyPolizaOperationResultDto>.Failure(periodCheck.Error!);

        if (entry.DirectPaymentPayableInvoiceId is > 0)
        {
            int cxpId = entry.DirectPaymentPayableInvoiceId.Value;
            bool isScheduled = await _dbContext.PaymentSchedulingItems.AnyAsync(
                p => p.CompanyId == entry.CompanyId && p.SupplierInvoiceId == cxpId && p.PaymentStatus != "CANCELADO" && !p.IsDeleted, ct);
            if (isScheduled)
                return Result<LegacyPolizaOperationResultDto>.Failure("La Factura ya se encuentra programada a pago, no se permitirá abrir la póliza.");
        }

        entry.Status = JournalEntryStatus.Draft;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _dbContext.SaveChangesAsync(ct);

        var detail = await GetJournalEntryByIdAsync(entry.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(
            new LegacyPolizaOperationResultDto(detail.Value, "Póliza reabierta para edición."));
    }

    public async Task<Result<JournalEntryDetailDto>> NavigateJournalEntryLegacyAsync(
        int companyId,
        int currentId,
        string direction,
        CancellationToken ct = default)
    {
        bool goNext = string.Equals(direction, "next", StringComparison.OrdinalIgnoreCase);
        var query = _dbContext.AccountingJournalEntries
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted);

        int? targetId = goNext
            ? await query.Where(e => e.Id > currentId).OrderBy(e => e.Id).Select(e => (int?)e.Id).FirstOrDefaultAsync(ct)
            : await query.Where(e => e.Id < currentId).OrderByDescending(e => e.Id).Select(e => (int?)e.Id).FirstOrDefaultAsync(ct);

        if (!targetId.HasValue)
            return Result<JournalEntryDetailDto>.Failure("No hay más pólizas en esa dirección.");

        return await GetJournalEntryByIdAsync(targetId.Value, ct);
    }

    private async Task<Result<LegacyPolizaOperationResultDto>> CreateDerivedEntryAsync(
        AccountingJournalEntry source,
        DateTime targetDate,
        int targetYear,
        int targetMonth,
        string user,
        string concept,
        string explicitMessage,
        CancellationToken ct)
    {
        if (targetMonth <= 12 && (targetMonth != targetDate.Month || targetYear != targetDate.Year))
            return Result<LegacyPolizaOperationResultDto>.Failure("Para guardar, el campo <b>Periodo</b> y <b>Ejercicio</b> deben coincidir con la fecha.");

        var periodCheck = await ValidateOpenPeriodAndPosteriorAsync(source.CompanyId, targetYear, targetMonth, ct);
        if (!periodCheck.IsSuccess)
            return Result<LegacyPolizaOperationResultDto>.Failure(periodCheck.Error!);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        int count = await _dbContext.AccountingJournalEntries.CountAsync(
            e => e.CompanyId == source.CompanyId && e.FiscalYear == targetYear && e.FiscalMonth == targetMonth, ct);

        var copy = new AccountingJournalEntry
        {
            CompanyId = source.CompanyId,
            Series = source.Series,
            Folio = $"{source.Series}-{targetYear}{targetMonth:D2}-{(count + 1):D4}",
            EntryType = source.EntryType,
            EntryDateUtc = targetDate.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(targetDate, DateTimeKind.Utc) : targetDate.ToUniversalTime(),
            FiscalYear = targetYear,
            FiscalMonth = targetMonth,
            Concept = concept,
            TotalDebits = source.TotalDebits,
            TotalCredits = source.TotalCredits,
            Status = JournalEntryStatus.Draft,
            SourceModule = source.SourceModule,
            BeneficiaryName = source.BeneficiaryName,
            BeneficiaryType = source.BeneficiaryType,
            OriginSource = source.OriginSource,
            AccountingBalanceEnabled = source.AccountingBalanceEnabled,
            FiscalBalanceEnabled = source.FiscalBalanceEnabled,
            IsTemplate = false,
            ReversedFromJournalEntryId = source.Id,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        foreach (var item in source.Items.Where(i => !i.IsDeleted))
        {
            copy.Items.Add(new AccountingJournalEntryItem
            {
                LineNumber = item.LineNumber,
                AccountCode = item.AccountCode,
                AccountName = item.AccountName,
                CostCenterCode = item.CostCenterCode,
                Debit = item.Debit,
                Credit = item.Credit,
                Reference = item.Reference,
                LineConcept = item.LineConcept,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
        }

        copy.CryptographicHash = SecurityHelper.ComputeSha256Hash(
            $"{copy.CompanyId}|{copy.Folio}|{copy.TotalDebits}|{copy.TotalCredits}|{copy.CreatedAtUtc:O}");
        _dbContext.AccountingJournalEntries.Add(copy);
        await _dbContext.SaveChangesAsync(ct);

        var msg = string.IsNullOrWhiteSpace(explicitMessage)
            ? $"Póliza {copy.Folio} generada correctamente."
            : explicitMessage;
        var detail = await GetJournalEntryByIdAsync(copy.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(new LegacyPolizaOperationResultDto(detail.Value, msg));
    }
}
