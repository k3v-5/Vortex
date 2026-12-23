using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AccountingBudgetAndXmlLedgerService
{
    public async Task<Result<PolicyRegenerationOriginLegacyDto>> GetPolicyRegenerationOriginLegacyAsync(
        int companyId,
        int voucherId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || voucherId <= 0)
            return Result<PolicyRegenerationOriginLegacyDto>.Failure("CompanyId y VoucherId son obligatorios.", "VALIDATION_ERROR");

        var voucher = await _db.AccountingVouchers
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == voucherId && !v.IsDeleted, ct);

        if (voucher is null || string.IsNullOrWhiteSpace(voucher.ReferenceOrigin))
            return Result<PolicyRegenerationOriginLegacyDto>.Failure(
                "Por favor, verifica el origen de la póliza, ya que no se ha podido encontrar información sobre su procedencia.",
                "ORIGIN_NOT_FOUND");

        var (year, month, status, isOpen) = await ResolveFiscalPeriodAsync(companyId, voucher, ct);
        var operation = $"usp_Treasury_{voucher.ReferenceOrigin.Trim()}_RegenerateByVoucher";
        var paramNames = new List<string> { "@idPoliza", "@idReferencia", "@idEmpresa", "@Usuario" };

        return Result<PolicyRegenerationOriginLegacyDto>.Success(new PolicyRegenerationOriginLegacyDto(
            voucher.Id,
            voucher.CompanyId,
            voucher.Folio,
            voucher.VoucherType,
            voucher.AccountingDateUtc,
            voucher.ReferenceOrigin,
            voucher.ReferenceId,
            voucher.AccountingFiscalPeriodId,
            year,
            month,
            status,
            isOpen,
            voucher.TotalDebit,
            voucher.TotalCredit,
            operation,
            paramNames));
    }

    public async Task<Result<PolicyPeriodOpenStatusLegacyDto>> ValidatePolicyPeriodOpenLegacyAsync(
        int companyId,
        int voucherId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || voucherId <= 0)
            return Result<PolicyPeriodOpenStatusLegacyDto>.Failure("CompanyId y VoucherId son obligatorios.", "VALIDATION_ERROR");

        var voucher = await _db.AccountingVouchers
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == voucherId && !v.IsDeleted, ct);
        if (voucher is null)
            return Result<PolicyPeriodOpenStatusLegacyDto>.Failure("Póliza contable no encontrada.", "NOT_FOUND");

        var (year, month, status, isOpen) = await ResolveFiscalPeriodAsync(companyId, voucher, ct);
        return Result<PolicyPeriodOpenStatusLegacyDto>.Success(new PolicyPeriodOpenStatusLegacyDto(
            voucher.Id, companyId, year, month, status, isOpen));
    }

    public async Task<Result<ExecutePolicyRegenerationResultLegacyDto>> ExecutePolicyRegenerationLegacyAsync(
        ExecutePolicyRegenerationLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.VoucherId <= 0)
            return Result<ExecutePolicyRegenerationResultLegacyDto>.Failure("CompanyId y VoucherId son obligatorios.", "VALIDATION_ERROR");

        var voucher = await _db.AccountingVouchers
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.VoucherId && !v.IsDeleted, ct);
        if (voucher is null)
            return Result<ExecutePolicyRegenerationResultLegacyDto>.Failure("Póliza contable no encontrada.", "NOT_FOUND");

        var (year, month, _, isOpen) = await ResolveFiscalPeriodAsync(request.CompanyId, voucher, ct);
        if (!isOpen)
            return Result<ExecutePolicyRegenerationResultLegacyDto>.Failure(
                "El periodo de la póliza seleccionada no está abierto.",
                "PERIOD_CLOSED");

        var diff = Math.Abs(voucher.TotalDebit - voucher.TotalCredit);
        if (diff >= 0.01m)
            return Result<ExecutePolicyRegenerationResultLegacyDto>.Failure(
                $"Póliza descuadrada (Cargos {voucher.TotalDebit:N2} vs Abonos {voucher.TotalCredit:N2}).",
                "UNBALANCED_VOUCHER");

        var sourceModule = string.IsNullOrWhiteSpace(request.SourceModule)
            ? (voucher.ReferenceOrigin ?? "CONTABILIDAD")
            : request.SourceModule.Trim().ToUpperInvariant();

        var folio = $"REG-PLZ-{request.CompanyId}-{year}{month:D2}-{voucher.Id}-{Guid.NewGuid().ToString("N")[..4]}".ToUpperInvariant();
        var hash = ComputeSha256($"{folio}:{voucher.Id}:{sourceModule}:{voucher.TotalDebit}:{voucher.TotalCredit}");
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var batch = new JournalPolicyRegenerationBatch
        {
            CompanyId = request.CompanyId,
            BatchFolio = folio,
            OperationType = "REGENERACION_POR_ID",
            SourceModule = sourceModule,
            FiscalYear = year,
            FiscalMonth = month,
            TotalPoliciesProcessed = 1,
            TotalDebitsAmount = voucher.TotalDebit,
            TotalCreditsAmount = voucher.TotalCredit,
            ValidationErrorsCount = 0,
            ExecutionLog = string.IsNullOrWhiteSpace(request.ExecutionNotes)
                ? $"Regeneración individual de póliza #{voucher.Id} ({voucher.Folio})."
                : request.ExecutionNotes.Trim(),
            IntegritySignatureSha256 = hash,
            Status = "COMPLETADO",
            CreatedBy = actor
        };

        await _db.JournalPolicyRegenerationBatches.AddAsync(batch, ct);
        await LogAuditAsync(request.CompanyId, nameof(JournalPolicyRegenerationBatch), voucher.Id, "REGENERACION_POR_ID", $"Póliza #{voucher.Id} ({folio})", ct);
        await _db.SaveChangesAsync(ct);

        return Result<ExecutePolicyRegenerationResultLegacyDto>.Success(new ExecutePolicyRegenerationResultLegacyDto(
            batch.Id,
            voucher.Id,
            batch.BatchFolio,
            batch.SourceModule,
            true,
            batch.TotalDebitsAmount,
            batch.TotalCreditsAmount,
            batch.IsBalanced,
            batch.Status,
            "Poliza regenerada correctamente."));
    }

    private async Task<(int Year, int Month, string PeriodStatus, bool IsOpen)> ResolveFiscalPeriodAsync(
        int companyId,
        AccountingVoucher voucher,
        CancellationToken ct)
    {
        AccountingFiscalPeriod? period = null;
        if (voucher.AccountingFiscalPeriodId.HasValue && voucher.AccountingFiscalPeriodId.Value > 0)
        {
            period = await _db.AccountingFiscalPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == voucher.AccountingFiscalPeriodId.Value && p.CompanyId == companyId && !p.IsDeleted, ct);
        }

        period ??= await _db.AccountingFiscalPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId
                                      && p.FiscalYear == voucher.AccountingDateUtc.Year
                                      && p.FiscalMonth == voucher.AccountingDateUtc.Month
                                      && !p.IsDeleted, ct);

        if (period is null)
            return (voucher.AccountingDateUtc.Year, voucher.AccountingDateUtc.Month, "CERRADO", false);

        bool isOpen = string.Equals(period.PeriodStatus?.Trim(), "ABIERTO", StringComparison.OrdinalIgnoreCase);
        return (period.FiscalYear, period.FiscalMonth, period.PeriodStatus ?? string.Empty, isOpen);
    }
}
