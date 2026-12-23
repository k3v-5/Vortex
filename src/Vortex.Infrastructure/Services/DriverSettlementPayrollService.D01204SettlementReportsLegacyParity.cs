using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementPayrollService
{
    public async Task<Result<DriverSettlementsReportResultLegacyDto>> QueryDriverSettlementsReportLegacyAsync(
        int companyId,
        int? settlementId = null,
        string? driverName = null,
        int? driverEmployeeId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? folio = null,
        string? statusMode = null,
        DateTime? stampStartDateUtc = null,
        DateTime? stampEndDateUtc = null,
        string? bankReference = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DriverSettlementsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var normalizedMode = statusMode?.Trim().ToUpperInvariant() ?? "ALL";

        var query = _context.DriverPayrollSettlements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.SettlementDateUtc >= start && s.SettlementDateUtc <= end);

        if (settlementId is > 0)
            query = query.Where(s => s.Id == settlementId.Value);

        if (driverEmployeeId is > 0)
            query = query.Where(s => s.DriverEmployeeId == driverEmployeeId.Value);

        if (!string.IsNullOrWhiteSpace(driverName))
        {
            var term = driverName.Trim();
            query = query.Where(s => s.DriverFullName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(s => s.SettlementFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bankReference))
        {
            var term = bankReference.Trim();
            query = query.Where(s => (s.SpeiTrackingKey != null && s.SpeiTrackingKey.Contains(term))
                                  || (s.BankLayoutToken != null && s.BankLayoutToken.Contains(term)));
        }

        if (normalizedMode == "PENDIENTE")
            query = query.Where(s => s.Status != DriverPayrollSettlementStatus.StampedCfdi && s.Status != DriverPayrollSettlementStatus.Cancelled);
        else if (normalizedMode == "TIMBRADA")
            query = query.Where(s => s.Status == DriverPayrollSettlementStatus.StampedCfdi);
        else if (normalizedMode == "CANCELADO")
            query = query.Where(s => s.Status == DriverPayrollSettlementStatus.Cancelled);

        if (stampStartDateUtc.HasValue)
        {
            var ss = DateTime.SpecifyKind(stampStartDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(s => s.CfdiStampedAtUtc != null && s.CfdiStampedAtUtc >= ss);
        }

        if (stampEndDateUtc.HasValue)
        {
            var se = DateTime.SpecifyKind(stampEndDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(s => s.CfdiStampedAtUtc != null && s.CfdiStampedAtUtc <= se);
        }

        var items = await query
            .OrderByDescending(s => s.SettlementDateUtc)
            .ThenByDescending(s => s.Id)
            .Select(s => new DriverSettlementReportItemLegacyDto(
                s.Id,
                s.SettlementFolio,
                s.PeriodNumber,
                s.DriverEmployeeId,
                s.DriverFullName,
                s.DriverRfc,
                s.TractorUnitCode,
                s.SettlementDateUtc,
                s.TotalPerceptions,
                s.TotalDeductions,
                s.NetPayableAmount,
                s.Status.ToString(),
                s.CfdiFiscalUuid ?? string.Empty,
                s.CfdiStampedAtUtc,
                s.BankLayoutToken ?? string.Empty,
                s.SpeiTrackingKey ?? string.Empty,
                s.EmailNotificationSent,
                s.CancellationReason ?? string.Empty))
            .ToListAsync(ct);

        return Result<DriverSettlementsReportResultLegacyDto>.Success(
            new DriverSettlementsReportResultLegacyDto(
                companyId,
                start,
                end,
                normalizedMode,
                items.Count,
                items.Sum(i => i.TotalPerceptions),
                items.Sum(i => i.TotalDeductions),
                items.Sum(i => i.NetPayableAmount),
                items));
    }

    public async Task<Result<BatchSettlementOperationResultLegacyDto>> ExecuteBatchSettlementOperationLegacyAsync(
        BatchSettlementOperationLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new BatchSettlementOperationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BatchSettlementOperationResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var targets = await _context.DriverPayrollSettlements
            .IgnoreQueryFilters()
            .Where(s => !s.IsDeleted && s.CompanyId == request.CompanyId && request.SettlementIds.Contains(s.Id))
            .ToListAsync(ct);

        if (targets.Count == 0)
            return Result<BatchSettlementOperationResultLegacyDto>.Failure("No se encontraron liquidaciones seleccionadas.", "NOT_FOUND");

        var mode = request.ActionMode.Trim().ToUpperInvariant();
        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var processedFolios = new List<string>();
        var failedCount = 0;

        foreach (var s in targets)
        {
            if (mode == "STAMP")
            {
                if (string.IsNullOrWhiteSpace(s.CfdiFiscalUuid))
                    s.CfdiFiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant();
                s.Status = DriverPayrollSettlementStatus.StampedCfdi;
                s.CfdiStampedAtUtc ??= nowUtc;
            }
            else if (mode == "CANCEL")
            {
                if (string.IsNullOrWhiteSpace(s.CfdiFiscalUuid))
                {
                    failedCount++;
                    continue;
                }
                s.Status = DriverPayrollSettlementStatus.Cancelled;
                s.CancellationReason = string.IsNullOrWhiteSpace(request.CancellationReason) ? "MOTIVO_03" : request.CancellationReason.Trim();
            }

            s.UpdatedAtUtc = nowUtc;
            s.UpdatedBy = actor;
            processedFolios.Add(s.SettlementFolio);
        }

        await _context.SaveChangesAsync(ct);

        var msg = mode switch
        {
            "STAMP" => "Proceso de Timbrado Completado",
            "CANCEL" => "Proceso de Cancelación Completado",
            "EXPORT_ZIP" => $"Liquidaciones_{nowUtc:yyyyMMddHHmmss}.zip",
            "REGENERATE_PDF" => $"PDF regenerado para {processedFolios.Count} liquidación(es).",
            _ => "Estatus SAT actualizado."
        };

        return Result<BatchSettlementOperationResultLegacyDto>.Success(
            new BatchSettlementOperationResultLegacyDto(processedFolios.Count, failedCount, processedFolios, msg));
    }

    public async Task<Result<StampedOrNegativeSettlementsReportResultLegacyDto>> QueryStampedOrNegativeSettlementsReportLegacyAsync(
        int companyId,
        string? operatorName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? mode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<StampedOrNegativeSettlementsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReporteLiquidacionesTimbradas.aspx.cs L25-26): 1st day of month .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var normMode = mode?.Trim().ToLowerInvariant() ?? "all";

        var settlements = await _context.DriverPayrollSettlements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.SettlementDateUtc >= start && s.SettlementDateUtc <= end)
            .ToListAsync(ct);

        var extraordinary = await _context.ExtraordinaryPayrollReceiptRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(g => !g.IsDeleted && g.CompanyId == companyId && g.IssueDate >= start && g.IssueDate <= end)
            .ToListAsync(ct);

        var policies = await _context.AccountingJournalEntries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId && p.SourceEntityId.HasValue)
            .ToListAsync(ct);

        var policyBySource = policies
            .GroupBy(p => p.SourceEntityId!.Value)
            .ToDictionary(g => g.Key, g => g.First().Folio);

        var items = new List<StampedOrNegativeSettlementItemLegacyDto>();

        foreach (var s in settlements)
        {
            var isStamped = s.Status == DriverPayrollSettlementStatus.StampedCfdi;
            if (normMode == "pendientes" && isStamped) continue;
            if (normMode == "timbradas" && !isStamped) continue;
            if (!string.IsNullOrWhiteSpace(operatorName) && !s.DriverFullName.Contains(operatorName.Trim(), StringComparison.OrdinalIgnoreCase)) continue;

            policyBySource.TryGetValue(s.Id, out var polFolio);
            items.Add(new StampedOrNegativeSettlementItemLegacyDto(
                s.Id,
                "LI",
                s.SettlementFolio,
                s.DriverEmployeeId,
                s.DriverFullName,
                s.SettlementDateUtc,
                s.NetPayableAmount,
                s.Status.ToString(),
                s.CfdiFiscalUuid ?? string.Empty,
                !string.IsNullOrEmpty(polFolio),
                polFolio ?? string.Empty));
        }

        foreach (var g in extraordinary)
        {
            var isStamped = string.Equals(g.Status, "STAMPED", StringComparison.OrdinalIgnoreCase);
            if (normMode == "pendientes" && isStamped) continue;
            if (normMode == "timbradas" && !isStamped) continue;
            if (!string.IsNullOrWhiteSpace(operatorName) && !g.EmployeeName.Contains(operatorName.Trim(), StringComparison.OrdinalIgnoreCase)) continue;

            policyBySource.TryGetValue(g.Id, out var polFolio);
            items.Add(new StampedOrNegativeSettlementItemLegacyDto(
                g.Id,
                "GE",
                g.ReceiptFolio,
                g.EmployeeId,
                g.EmployeeName,
                g.IssueDate,
                g.NetAmount,
                g.Status,
                g.CfdiUuid ?? string.Empty,
                !string.IsNullOrEmpty(polFolio),
                polFolio ?? string.Empty));
        }

        var ordered = items.OrderByDescending(i => i.DocumentDateUtc).ThenByDescending(i => i.RecordId).ToList();
        return Result<StampedOrNegativeSettlementsReportResultLegacyDto>.Success(
            new StampedOrNegativeSettlementsReportResultLegacyDto(
                companyId,
                start,
                end,
                normMode,
                ordered.Count,
                ordered.Count(i => string.IsNullOrEmpty(i.CfdiUuid)),
                ordered.Count(i => !string.IsNullOrEmpty(i.CfdiUuid)),
                ordered.Sum(i => i.NetAmountMxn),
                ordered));
    }

    public async Task<Result<BatchStampPositiveNegativeResultLegacyDto>> BatchStampPositiveNegativeSettlementsLegacyAsync(
        BatchStampPositiveNegativeLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new BatchStampPositiveNegativeLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BatchStampPositiveNegativeResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var uuids = new List<string>();
        var policiesCreated = 0;

        foreach (var item in request.Items)
        {
            var origin = item.OriginKind.Trim().ToUpperInvariant();
            decimal amountForPolicy = 0m;
            string beneficiaryName = string.Empty;
            string sourceFolio = string.Empty;
            var stampedNow = false;

            if (origin == "LI")
            {
                var liq = await _context.DriverPayrollSettlements
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.Id == item.RecordId, ct);
                if (liq == null) continue;
                if (string.IsNullOrWhiteSpace(liq.CfdiFiscalUuid))
                    liq.CfdiFiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant();
                liq.Status = DriverPayrollSettlementStatus.StampedCfdi;
                liq.CfdiStampedAtUtc ??= nowUtc;
                liq.UpdatedAtUtc = nowUtc;
                liq.UpdatedBy = actor;
                uuids.Add(liq.CfdiFiscalUuid);
                amountForPolicy = Math.Abs(liq.NetPayableAmount);
                beneficiaryName = liq.DriverFullName;
                sourceFolio = liq.SettlementFolio;
                stampedNow = true;
            }
            else if (origin == "GE")
            {
                var ge = await _context.ExtraordinaryPayrollReceiptRecords
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == item.RecordId, ct);
                if (ge == null) continue;
                if (string.IsNullOrWhiteSpace(ge.CfdiUuid))
                    ge.CfdiUuid = Guid.NewGuid().ToString().ToUpperInvariant();
                ge.Status = "STAMPED";
                ge.AuthorizedAtUtc ??= nowUtc;
                ge.AuthorizedBy ??= actor;
                ge.UpdatedAtUtc = nowUtc;
                ge.UpdatedBy = actor;
                uuids.Add(ge.CfdiUuid);
                amountForPolicy = Math.Abs(ge.NetAmount);
                beneficiaryName = ge.EmployeeName;
                sourceFolio = ge.ReceiptFolio;
                stampedNow = true;
            }

            if (stampedNow && request.GenerateMissingAccountingPolicy)
            {
                var hasPolicy = await _context.AccountingJournalEntries
                    .IgnoreQueryFilters()
                    .AnyAsync(p => !p.IsDeleted && p.CompanyId == request.CompanyId && p.SourceEntityId == item.RecordId && p.OriginSource == origin, ct);
                if (!hasPolicy)
                {
                    var polFolio = $"POL-{origin}-{item.RecordId}-{nowUtc:yyyyMMddHHmmss}";
                    var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{request.CompanyId}|{polFolio}|{amountForPolicy}");
                    _context.AccountingJournalEntries.Add(new AccountingJournalEntry
                    {
                        CompanyId = request.CompanyId,
                        Folio = polFolio,
                        Series = "D",
                        EntryType = JournalEntryType.Diario,
                        EntryDateUtc = nowUtc,
                        FiscalYear = nowUtc.Year,
                        FiscalMonth = nowUtc.Month,
                        Concept = $"Póliza automática {origin} {sourceFolio}",
                        TotalDebits = amountForPolicy,
                        TotalCredits = amountForPolicy,
                        Status = JournalEntryStatus.Applied,
                        OriginSource = origin,
                        SourceModule = origin == "LI" ? "LIQUIDACIONES" : "GASTOS_EXTRAORDINARIOS",
                        SourceEntityId = item.RecordId,
                        BeneficiaryName = beneficiaryName,
                        CryptographicHash = hash,
                        CreatedAtUtc = nowUtc,
                        CreatedBy = actor
                    });
                    policiesCreated++;
                }
            }
        }

        await _context.SaveChangesAsync(ct);

        return Result<BatchStampPositiveNegativeResultLegacyDto>.Success(
            new BatchStampPositiveNegativeResultLegacyDto(
                uuids.Count,
                policiesCreated,
                uuids,
                $"Timbrados {uuids.Count} registro(s); pólizas creadas: {policiesCreated}."));
    }
}
