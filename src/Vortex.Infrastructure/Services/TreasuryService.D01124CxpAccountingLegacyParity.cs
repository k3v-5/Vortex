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

public partial class TreasuryService
{
    public async Task<Result<IReadOnlyList<AccountingCxpApplicationRowDto>>> QueryAccountingCxpApplicationsLegacyAsync(
        int companyId,
        bool isSubBrowser = false,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? beneficiaryFilter = null,
        int? policyId = null,
        string? reference = null,
        string? concept = null,
        string? invoiceFolio = null,
        string? policyFolio = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AccountingCxpApplicationRowDto>>.Failure("Empresa requerida.");

        var query = _context.AccountingCxpApplicationRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (isSubBrowser)
            query = query.Where(a => a.ApplicationGroupId > 0);

        if (startDateUtc.HasValue)
        {
            var start = startDateUtc.Value.Date;
            query = query.Where(a => a.ApplicationDateUtc >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = endDateUtc.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(a => a.ApplicationDateUtc <= end);
        }

        if (!string.IsNullOrWhiteSpace(beneficiaryFilter))
        {
            string b = beneficiaryFilter.Trim().ToUpperInvariant();
            query = query.Where(a => a.BeneficiaryName.ToUpper().Contains(b));
        }

        if (policyId.HasValue && policyId.Value > 0)
            query = query.Where(a => a.PolicyId == policyId.Value);

        if (!string.IsNullOrWhiteSpace(reference))
        {
            string r = reference.Trim().ToUpperInvariant();
            query = query.Where(a => a.Reference.ToUpper().Contains(r));
        }

        if (!string.IsNullOrWhiteSpace(concept))
        {
            string c = concept.Trim().ToUpperInvariant();
            query = query.Where(a => a.Concept.ToUpper().Contains(c));
        }

        if (!string.IsNullOrWhiteSpace(invoiceFolio))
        {
            string f = invoiceFolio.Trim().ToUpperInvariant();
            query = query.Where(a => a.InvoiceFolio.ToUpper().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(policyFolio))
        {
            string pf = policyFolio.Trim().ToUpperInvariant();
            query = query.Where(a => a.PolicyFolio.ToUpper().Contains(pf));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string s = status.Trim().ToUpperInvariant();
            query = query.Where(a => a.Status.ToUpper() == s);
        }

        var rows = await query
            .OrderByDescending(a => a.ApplicationDateUtc)
            .ThenByDescending(a => a.Id)
            .Select(a => MapAccountingCxpRow(a))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountingCxpApplicationRowDto>>.Success(rows);
    }

    public async Task<Result<AccountingCxpApplicationRowDto>> SaveAccountingCxpApplicationLegacyAsync(
        int companyId,
        SaveAccountingCxpApplicationRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingCxpApplicationRowDto>.Failure("Empresa requerida.");
        if (request.VendorInvoiceId <= 0 || request.AppliedAmount <= 0m)
            return Result<AccountingCxpApplicationRowDto>.Failure("Factura e importe válidos son requeridos.");

        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;
        var currency = NormalizeUpperOrDefault(request.CurrencyCode, "PESOS");
        var exchangeRate = request.ExchangeRate.HasValue && request.ExchangeRate.Value > 0m
            ? request.ExchangeRate.Value
            : 1.0000m;

        AccountingCxpApplicationRecord? entity = null;
        if (request.Id > 0)
        {
            entity = await _context.AccountingCxpApplicationRecords
                .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.Id && !a.IsDeleted, ct);
            if (entity is null)
                return Result<AccountingCxpApplicationRowDto>.Failure("Aplicación contable CXP no encontrada.", "NOT_FOUND");
        }
        else
        {
            entity = new AccountingCxpApplicationRecord
            {
                CompanyId = companyId,
                Status = "PENDIENTE",
                CreatedAtUtc = now,
                CreatedBy = normalizedActor
            };
            _context.AccountingCxpApplicationRecords.Add(entity);
        }

        entity.PolicyId = request.PolicyId;
        entity.PolicyFolio = (request.PolicyFolio ?? string.Empty).Trim().ToUpperInvariant();
        entity.VendorInvoiceId = request.VendorInvoiceId;
        entity.InvoiceFolio = (request.InvoiceFolio ?? string.Empty).Trim().ToUpperInvariant();
        entity.ApplicationGroupId = request.ApplicationGroupId;
        entity.BeneficiaryId = request.BeneficiaryId;
        entity.BeneficiaryName = (request.BeneficiaryName ?? string.Empty).Trim();
        entity.AppliedAmount = request.AppliedAmount;
        entity.ApplicationType = NormalizeUpperOrDefault(request.ApplicationType, "PAGO");
        entity.Reference = NormalizeUpperOrDefault(request.Reference, string.Empty);
        entity.Concept = NormalizeUpperOrDefault(request.Concept, string.Empty);
        entity.ApplicationDateUtc = request.ApplicationDateUtc ?? now;
        entity.ExchangeRate = exchangeRate;
        entity.CurrencyCode = currency;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = normalizedActor;

        await _context.SaveChangesAsync(ct);
        return Result<AccountingCxpApplicationRowDto>.Success(MapAccountingCxpRow(entity));
    }

    public async Task<Result<BatchApplyCxpAccountingResponseDto>> BatchApplyCxpAccountingLegacyAsync(
        int companyId,
        BatchApplyCxpAccountingRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BatchApplyCxpAccountingResponseDto>.Failure("Empresa requerida.");

        var ids = (request.ApplicationIds ?? Array.Empty<int>()).Where(id => id > 0).Distinct().ToList();
        if (ids.Count == 0)
            return Result<BatchApplyCxpAccountingResponseDto>.Success(new BatchApplyCxpAccountingResponseDto(0, 0, "No se Genero ningúna Aplicacion", Array.Empty<AccountingCxpApplicationRowDto>()));

        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var items = await _context.AccountingCxpApplicationRecords
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && ids.Contains(a.Id))
            .ToListAsync(ct);

        var closedLegacyPeriods = await _context.AccountingPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.Status.ToUpper() == "CERRADO")
            .Select(p => new { p.FiscalYear, Month = p.PeriodNumber })
            .ToListAsync(ct);

        var closedControlPeriods = await _context.AccountingPeriodControls
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.Status.ToUpper() == "CERRADO")
            .Select(c => new { c.FiscalYear, Month = c.FiscalMonth })
            .ToListAsync(ct);

        var closedPeriodKeys = closedLegacyPeriods
            .Concat(closedControlPeriods)
            .Select(p => $"{p.FiscalYear:D4}-{p.Month:D2}")
            .ToHashSet(StringComparer.Ordinal);

        int appliedCount = 0;
        int closedPeriodCount = 0;
        var updatedDtos = new List<AccountingCxpApplicationRowDto>();
        var now = DateTime.UtcNow;

        foreach (var item in items)
        {
            var periodKey = $"{item.ApplicationDateUtc.Year:D4}-{item.ApplicationDateUtc.Month:D2}";
            if (closedPeriodKeys.Contains(periodKey))
            {
                closedPeriodCount++;
                continue;
            }

            if (item.Status == "CANCELADO")
                continue;

            item.Status = "APLICADO";
            item.CreditNoteId = null;
            item.CreditNoteXmlId = null;
            item.CreditNotePdfId = null;
            item.UpdatedAtUtc = now;
            item.UpdatedBy = normalizedActor;
            appliedCount++;
            updatedDtos.Add(MapAccountingCxpRow(item));
        }

        if (appliedCount > 0)
            await _context.SaveChangesAsync(ct);

        string message = appliedCount == 0
            ? (closedPeriodCount > 0
                ? "No se Genero ningúna Aplicacion, revise la fecha, periodo cerrado!"
                : "No se Genero ningúna Aplicacion")
            : "Aplicaciones Generadas.";

        return Result<BatchApplyCxpAccountingResponseDto>.Success(
            new BatchApplyCxpAccountingResponseDto(appliedCount, closedPeriodCount, message, updatedDtos));
    }

    private static string NormalizeUpperOrDefault(string? value, string fallback)
        => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim().ToUpperInvariant();

    private static AccountingCxpApplicationRowDto MapAccountingCxpRow(AccountingCxpApplicationRecord e) => new(
        e.Id,
        e.CompanyId,
        e.PolicyId,
        e.PolicyFolio,
        e.VendorInvoiceId,
        e.InvoiceFolio,
        e.ApplicationGroupId,
        e.BeneficiaryId,
        e.BeneficiaryName,
        e.AppliedAmount,
        e.ApplicationType,
        e.Reference,
        e.Concept,
        e.ApplicationDateUtc,
        e.ExchangeRate,
        e.CurrencyCode,
        e.CreditNoteId,
        e.CreditNoteXmlId,
        e.CreditNotePdfId,
        e.Status);
}
