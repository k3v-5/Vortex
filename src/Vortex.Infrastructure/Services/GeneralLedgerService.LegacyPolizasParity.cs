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
    public async Task<Result<AccountLookupLegacyDto>> GetAccountByCodeLegacyAsync(
        int companyId,
        string accountCode,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(accountCode))
            return Result<AccountLookupLegacyDto>.Failure("Empresa y código de cuenta son obligatorios.");

        var code = accountCode.Trim();
        var account = await _dbContext.GeneralLedgerAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.AccountCode == code && !a.IsDeleted, ct);

        if (account == null)
            return Result<AccountLookupLegacyDto>.Failure($"Cuenta Contable '{code}' no encontrada.");

        return Result<AccountLookupLegacyDto>.Success(
            new AccountLookupLegacyDto(account.Id, account.AccountCode, account.AccountName, account.IsPostable, account.IsActive));
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> SaveOrGenerateFolioLegacyAsync(
        SaveJournalEntryHeaderLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyPolizaOperationResultDto>.Failure("Debe especificar una empresa válida.");
        if (string.IsNullOrWhiteSpace(request.Concept))
            return Result<LegacyPolizaOperationResultDto>.Failure("Concepto es Requerido");
        if (request.FiscalMonth is < 1 or > 13)
            return Result<LegacyPolizaOperationResultDto>.Failure("El periodo fiscal debe estar entre 1 y 13.");
        if (request.FiscalMonth <= 12)
        {
            if (request.FiscalMonth != request.EntryDateUtc.Month)
                return Result<LegacyPolizaOperationResultDto>.Failure("Para guardar, el campo <b>Periodo</b> tiene que coincidir con la fecha de la póliza.");
            if (request.FiscalYear != request.EntryDateUtc.Year)
                return Result<LegacyPolizaOperationResultDto>.Failure("Para guardar, el campo <b>Ejercicio</b> tiene que coincidir con la fecha de la póliza.");
        }

        if (!request.AccountingBalanceEnabled && !request.FiscalBalanceEnabled)
            return Result<LegacyPolizaOperationResultDto>.Failure("Debe permanecer activa al menos una balanza (Contable o Fiscal).");

        var periodCheck = await ValidateOpenPeriodAndPosteriorAsync(request.CompanyId, request.FiscalYear, request.FiscalMonth, ct);
        if (!periodCheck.IsSuccess)
            return Result<LegacyPolizaOperationResultDto>.Failure(periodCheck.Error!);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        AccountingJournalEntry entry;

        if (request.JournalEntryId.HasValue && request.JournalEntryId.Value > 0)
        {
            var found = await _dbContext.AccountingJournalEntries
                .Include(e => e.Items.Where(i => !i.IsDeleted))
                .Include(e => e.Vouchers.Where(v => !v.IsDeleted))
                .FirstOrDefaultAsync(e => e.Id == request.JournalEntryId.Value && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
            if (found == null)
                return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza #{request.JournalEntryId.Value} no encontrada.");
            if (found.Status != JournalEntryStatus.Draft)
                return Result<LegacyPolizaOperationResultDto>.Failure("La póliza no es modificable porque no está en borrador.");
            entry = found;
            entry.UpdatedAtUtc = DateTime.UtcNow;
            entry.UpdatedBy = actor;
        }
        else
        {
            int count = await _dbContext.AccountingJournalEntries
                .CountAsync(e => e.CompanyId == request.CompanyId &&
                                 e.FiscalYear == request.FiscalYear &&
                                 e.FiscalMonth == request.FiscalMonth, ct);

            string series = string.IsNullOrWhiteSpace(request.Series)
                ? request.EntryType switch
                {
                    JournalEntryType.Ingreso => "ING",
                    JournalEntryType.Egreso => "EGR",
                    JournalEntryType.Diario => "DR",
                    _ => "PLZ"
                }
                : request.Series.Trim();

            entry = new AccountingJournalEntry
            {
                CompanyId = request.CompanyId,
                Series = series,
                Folio = $"{series}-{request.FiscalYear}{request.FiscalMonth:D2}-{(count + 1):D4}",
                Status = JournalEntryStatus.Draft,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.AccountingJournalEntries.Add(entry);
        }

        entry.FiscalYear = request.FiscalYear;
        entry.FiscalMonth = request.FiscalMonth;
        entry.EntryType = request.EntryType;
        entry.EntryDateUtc = request.EntryDateUtc.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(request.EntryDateUtc, DateTimeKind.Utc)
            : request.EntryDateUtc.ToUniversalTime();
        entry.Concept = request.Concept.Trim();
        entry.AccountingBalanceEnabled = request.AccountingBalanceEnabled;
        entry.FiscalBalanceEnabled = request.FiscalBalanceEnabled;
        entry.BeneficiaryName = request.BeneficiaryName?.Trim();
        entry.BeneficiaryType = request.BeneficiaryType?.Trim();
        entry.OriginSource = request.OriginSource?.Trim();
        entry.ModuleId = request.ModuleId;
        entry.IsTemplate = request.IsTemplate;
        entry.CryptographicHash = SecurityHelper.ComputeSha256Hash(
            $"{entry.CompanyId}|{entry.Folio}|{entry.TotalDebits}|{entry.TotalCredits}|{entry.CreatedAtUtc:O}");

        await _dbContext.SaveChangesAsync(ct);
        var detail = await GetJournalEntryByIdAsync(entry.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(
            new LegacyPolizaOperationResultDto(detail.Value, "Póliza guardada correctamente."));
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> AddOrUpdateJournalLineLegacyAsync(
        AddOrUpdateJournalEntryLineLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.JournalEntryId <= 0)
            return Result<LegacyPolizaOperationResultDto>.Failure("Empresa y póliza son obligatorias.");

        var entry = await _dbContext.AccountingJournalEntries
            .Include(e => e.Items.Where(i => !i.IsDeleted))
            .Include(e => e.Vouchers.Where(v => !v.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == request.JournalEntryId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (entry == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza #{request.JournalEntryId} no encontrada.");
        if (entry.Status != JournalEntryStatus.Draft)
            return Result<LegacyPolizaOperationResultDto>.Failure("No fue posible modificar la póliza porque ya está aplicada o cancelada.");

        var periodCheck = await ValidateOpenPeriodAndPosteriorAsync(entry.CompanyId, entry.FiscalYear, entry.FiscalMonth, ct);
        if (!periodCheck.IsSuccess)
            return Result<LegacyPolizaOperationResultDto>.Failure(periodCheck.Error!);

        var code = request.AccountCode.Trim();
        var account = await _dbContext.GeneralLedgerAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && a.AccountCode == code && !a.IsDeleted, ct);
        if (account == null || !account.IsActive)
            return Result<LegacyPolizaOperationResultDto>.Failure($"La Cuenta Contable '{code}' no existe o está inactiva.");
        if (!account.IsPostable)
            return Result<LegacyPolizaOperationResultDto>.Failure("La Cuenta Contable no es de tipo Afectable!");

        if (request.Debit < 0 || request.Credit < 0 || (request.Debit == 0 && request.Credit == 0))
            return Result<LegacyPolizaOperationResultDto>.Failure("Cada partida debe tener un importe positivo en Cargos o Abonos.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        AccountingJournalEntryItem? line = null;
        if (request.LineId is > 0)
            line = entry.Items.FirstOrDefault(i => i.Id == request.LineId.Value && !i.IsDeleted);

        if (line == null)
        {
            int nextNum = entry.Items.Where(i => !i.IsDeleted).Select(i => i.LineNumber).DefaultIfEmpty(0).Max() + 1;
            line = new AccountingJournalEntryItem
            {
                AccountingJournalEntryId = entry.Id,
                LineNumber = nextNum,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            entry.Items.Add(line);
        }
        else
        {
            line.UpdatedAtUtc = DateTime.UtcNow;
            line.UpdatedBy = actor;
        }

        line.AccountCode = account.AccountCode;
        line.AccountName = account.AccountName;
        line.CostCenterCode = request.CostCenterCode?.Trim();
        line.Debit = Math.Round(request.Debit, 2);
        line.Credit = Math.Round(request.Credit, 2);
        line.Reference = request.Reference?.Trim() ?? string.Empty;
        line.LineConcept = request.LineConcept?.Trim() ?? string.Empty;

        RecalculateEntryTotals(entry, actor);
        await _dbContext.SaveChangesAsync(ct);

        var detail = await GetJournalEntryByIdAsync(entry.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(
            new LegacyPolizaOperationResultDto(detail.Value, "Partida registrada correctamente."));
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> ApplyJournalEntryLegacyAsync(
        int companyId,
        int journalEntryId,
        string user,
        CancellationToken ct = default)
    {
        var entry = await _dbContext.AccountingJournalEntries
            .Include(e => e.Items.Where(i => !i.IsDeleted))
            .Include(e => e.Vouchers.Where(v => !v.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == journalEntryId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (entry == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza #{journalEntryId} no encontrada.");
        if (entry.Status != JournalEntryStatus.Draft)
            return Result<LegacyPolizaOperationResultDto>.Failure("La póliza no se encuentra en borrador.");

        var periodCheck = await ValidateOpenPeriodAndPosteriorAsync(entry.CompanyId, entry.FiscalYear, entry.FiscalMonth, ct);
        if (!periodCheck.IsSuccess)
            return Result<LegacyPolizaOperationResultDto>.Failure(periodCheck.Error!);

        RecalculateEntryTotals(entry, user);
        if (Math.Round(entry.TotalDebits, 2) != Math.Round(entry.TotalCredits, 2))
            return Result<LegacyPolizaOperationResultDto>.Failure("Los cargos y abonos de la poliza no coinciden, favor de verificarlos.");

        bool isDirectPayment = string.Equals(entry.OriginSource, "PAGOS_DIRECTOS", StringComparison.OrdinalIgnoreCase);
        bool touchesVat = entry.Items.Any(i => !i.IsDeleted && i.AccountName.Contains("IVA", StringComparison.OrdinalIgnoreCase));
        if (isDirectPayment && touchesVat && !entry.Vouchers.Any(v => !v.IsDeleted))
            return Result<LegacyPolizaOperationResultDto>.Failure("Por la cuenta de Iva, es necesario ligar un CFDI primero");

        entry.Status = JournalEntryStatus.Applied;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        var detail = await GetJournalEntryByIdAsync(entry.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(
            new LegacyPolizaOperationResultDto(detail.Value, "Póliza aplicada correctamente."));
    }

    public async Task<Result<LegacyPolizaOperationResultDto>> CancelJournalEntryLegacyAsync(
        CancelJournalEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var entry = await _dbContext.AccountingJournalEntries
            .Include(e => e.Items.Where(i => !i.IsDeleted))
            .Include(e => e.Vouchers.Where(v => !v.IsDeleted))
            .FirstOrDefaultAsync(e => e.Id == request.JournalEntryId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (entry == null)
            return Result<LegacyPolizaOperationResultDto>.Failure($"Póliza #{request.JournalEntryId} no encontrada.");
        if (entry.Status == JournalEntryStatus.Cancelled)
            return Result<LegacyPolizaOperationResultDto>.Failure("La póliza ya se encuentra cancelada.");

        var periodCheck = await ValidateOpenPeriodAndPosteriorAsync(entry.CompanyId, entry.FiscalYear, entry.FiscalMonth, ct);
        if (!periodCheck.IsSuccess)
            return Result<LegacyPolizaOperationResultDto>.Failure(periodCheck.Error!);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        int? affectedCxpId = null;
        string cancelMessage = "Póliza Cancelada";

        if (entry.DirectPaymentPayableInvoiceId is > 0)
        {
            int cxpId = entry.DirectPaymentPayableInvoiceId.Value;
            bool hasScheduledPayments =
                await _dbContext.PaymentSchedulingItems.AnyAsync(
                    p => p.CompanyId == entry.CompanyId && p.SupplierInvoiceId == cxpId && p.PaymentStatus != "CANCELADO" && !p.IsDeleted, ct)
                || await _dbContext.VendorPayablePaymentApplications.AnyAsync(
                    a => a.VendorPayableInvoiceId == cxpId && !a.IsDeleted, ct);

            if (hasScheduledPayments)
                return Result<LegacyPolizaOperationResultDto>.Failure("No se puede cancelar, ya que tiene pago(s) programado(s).");

            var cxp = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(v => v.Id == cxpId && v.CompanyId == entry.CompanyId && !v.IsDeleted, ct);
            if (cxp != null)
            {
                cxp.Status = "CANCELLED";
                cxp.IsDeleted = true;
                cxp.DeletedAtUtc = DateTime.UtcNow;
                cxp.DeletedBy = actor;
                affectedCxpId = cxp.Id;
                cancelMessage = "Poliza y CXP Cancelada";
            }
            else
            {
                cancelMessage = "Se eliminó la poliza pero no se pudo eliminar la CXP, por favor eliminela de manera manual.";
            }
        }

        entry.Status = JournalEntryStatus.Cancelled;
        entry.CancellationReason = string.IsNullOrWhiteSpace(request.CancellationReason) ? "Cancelación de póliza" : request.CancellationReason.Trim();
        entry.CancelledAtUtc = DateTime.UtcNow;
        entry.CancelledByUser = actor;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        var detail = await GetJournalEntryByIdAsync(entry.Id, ct);
        return Result<LegacyPolizaOperationResultDto>.Success(
            new LegacyPolizaOperationResultDto(detail.Value, cancelMessage, affectedCxpId));
    }

    private async Task<Result<bool>> ValidateOpenPeriodAndPosteriorAsync(int companyId, int year, int month, CancellationToken ct)
    {
        var period = await _dbContext.GeneralLedgerPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FiscalYear == year && p.FiscalMonth == month && !p.IsDeleted, ct);

        if (period != null && period.Status != GeneralLedgerPeriodStatus.Open)
            return Result<bool>.Failure("No fue posible guardar la póliza. Verifique que el periodo esté abierto.");

        bool hasPosteriorClosed = await _dbContext.GeneralLedgerPeriods
            .AsNoTracking()
            .AnyAsync(p => p.CompanyId == companyId &&
                           p.FiscalYear == year &&
                           p.FiscalMonth > month &&
                           p.Status == GeneralLedgerPeriodStatus.Closed &&
                           !p.IsDeleted, ct);

        if (hasPosteriorClosed)
            return Result<bool>.Failure("El periodo esta cerrado o hay periodos cerrados posteriores, favor de verificar con contabilidad!");

        return Result<bool>.Success(true);
    }

    private static void RecalculateEntryTotals(AccountingJournalEntry entry, string? actor)
    {
        entry.TotalDebits = entry.Items.Where(i => !i.IsDeleted).Sum(i => i.Debit);
        entry.TotalCredits = entry.Items.Where(i => !i.IsDeleted).Sum(i => i.Credit);
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedBy = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
    }
}
