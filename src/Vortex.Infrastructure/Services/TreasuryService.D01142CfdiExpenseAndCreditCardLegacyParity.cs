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
    private int ResolveD01142CompanyId(int requestedCompanyId) =>
        requestedCompanyId > 0 ? requestedCompanyId : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

    public async Task<Result<List<CfdiExpenseReconciliationLinkLegacyDto>>> SearchCfdiExpenseReconciliationsLegacyAsync(
        CfdiExpenseInvoiceSearchLegacyRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var hasFilter = !string.IsNullOrWhiteSpace(request.CfdiInvoiceFolio)
                        || !string.IsNullOrWhiteSpace(request.CfdiUuid)
                        || (request.VendorId.HasValue && request.VendorId.Value > 0)
                        || !string.IsNullOrWhiteSpace(request.VendorRfc)
                        || !string.IsNullOrWhiteSpace(request.VendorName)
                        || request.StartDateUtc.HasValue
                        || request.EndDateUtc.HasValue;

        if (!hasFilter)
            return Result<List<CfdiExpenseReconciliationLinkLegacyDto>>.Failure("Debe especificar al menos un filtro de búsqueda para CFDI de gastos.");

        var query = _context.CfdiExpenseReconciliationLinkRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.CfdiInvoiceFolio))
        {
            var folio = request.CfdiInvoiceFolio.Trim();
            query = query.Where(x => x.CfdiInvoiceFolio.Contains(folio));
        }
        if (!string.IsNullOrWhiteSpace(request.CfdiUuid))
        {
            var uuid = request.CfdiUuid.Trim();
            query = query.Where(x => x.CfdiUuid.Contains(uuid));
        }
        if (request.VendorId.HasValue && request.VendorId.Value > 0)
            query = query.Where(x => x.VendorId == request.VendorId.Value);

        if (!string.IsNullOrWhiteSpace(request.VendorRfc))
        {
            var rfc = request.VendorRfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.VendorRfc.Contains(rfc));
        }
        if (!string.IsNullOrWhiteSpace(request.VendorName))
        {
            var vName = request.VendorName.Trim();
            query = query.Where(x => x.VendorName.Contains(vName));
        }
        if (request.StartDateUtc.HasValue)
            query = query.Where(x => x.InvoiceDateUtc >= request.StartDateUtc.Value);

        if (request.EndDateUtc.HasValue)
            query = query.Where(x => x.InvoiceDateUtc <= request.EndDateUtc.Value);

        var items = await query
            .OrderByDescending(x => x.InvoiceDateUtc)
            .ThenByDescending(x => x.Id)
            .Take(200)
            .Select(x => MapCfdiExpenseLinkDto(x))
            .ToListAsync(ct);

        return Result<List<CfdiExpenseReconciliationLinkLegacyDto>>.Success(items);
    }

    public async Task<Result<CfdiExpenseReconciliationBatchResultDto>> ReconcileCfdiWithExpensesLegacyAsync(
        ReconcileCfdiWithExpensesLegacyRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        if (request.VendorId <= 0 || request.VendorId == 862)
            return Result<CfdiExpenseReconciliationBatchResultDto>.Failure("falta proveedor!");

        if (request.Expenses == null || request.Expenses.Count == 0)
            return Result<CfdiExpenseReconciliationBatchResultDto>.Failure("Debe seleccionar al menos un gasto a conciliar.");

        var normalizedUuid = request.CfdiUuid.Trim().ToUpperInvariant();
        var totalExpenses = request.Expenses.Sum(x => x.ExpenseAmount);
        var variance = Math.Abs(request.CfdiNetAmount - totalExpenses);

        if (request.ValidateTollAmount)
        {
            if (totalExpenses > request.CfdiNetAmount)
                return Result<CfdiExpenseReconciliationBatchResultDto>.Failure("El total de gastos seleccionados excede el neto del CFDI.");

            var maxAllowedVariance = Math.Round(request.CfdiNetAmount * (request.TolerancePercent / 100m), 4);
            if (variance > maxAllowedVariance)
                return Result<CfdiExpenseReconciliationBatchResultDto>.Failure(
                    $"La diferencia ({variance:F2}) supera el porcentaje de tolerancia permitido ({request.TolerancePercent:F2}% = {maxAllowedVariance:F2}).");
        }

        var existingFolios = await _context.CfdiExpenseReconciliationLinkRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.CfdiUuid == normalizedUuid && x.Status == "CONCILIADO")
            .Select(x => x.LiquidationFolio)
            .ToListAsync(ct);

        var duplicateFolio = request.Expenses.Select(e => e.LiquidationFolio.Trim()).FirstOrDefault(f => existingFolios.Contains(f));
        if (duplicateFolio != null)
            return Result<CfdiExpenseReconciliationBatchResultDto>.Failure($"El gasto {duplicateFolio} ya se encuentra vinculado al CFDI {normalizedUuid}.");

        var now = DateTime.UtcNow;
        var links = new List<CfdiExpenseReconciliationLinkRecord>(request.Expenses.Count);
        foreach (var item in request.Expenses)
        {
            links.Add(new CfdiExpenseReconciliationLinkRecord
            {
                CompanyId = companyId,
                CfdiInvoiceFolio = request.CfdiInvoiceFolio.Trim(),
                CfdiUuid = normalizedUuid,
                VendorId = request.VendorId,
                VendorRfc = request.VendorRfc.Trim().ToUpperInvariant(),
                VendorName = request.VendorName.Trim(),
                InvoiceDateUtc = request.InvoiceDateUtc,
                CfdiNetAmount = request.CfdiNetAmount,
                LiquidationFolio = item.LiquidationFolio.Trim(),
                TripFolio = item.TripFolio.Trim(),
                EmployeeName = item.EmployeeName.Trim(),
                ExpenseConcept = item.ExpenseConcept.Trim(),
                ExpenseAmount = item.ExpenseAmount,
                ValidateTollAmount = request.ValidateTollAmount,
                TolerancePercent = request.TolerancePercent,
                VarianceAmount = variance,
                Status = "CONCILIADO",
                DocumentFileName = string.IsNullOrWhiteSpace(request.DocumentFileName) ? null : request.DocumentFileName.Trim(),
                CreatedAtUtc = now,
                CreatedBy = request.User.Trim()
            });
        }

        _context.CfdiExpenseReconciliationLinkRecords.AddRange(links);
        await _context.SaveChangesAsync(ct);

        return Result<CfdiExpenseReconciliationBatchResultDto>.Success(new CfdiExpenseReconciliationBatchResultDto(
            normalizedUuid,
            request.CfdiNetAmount,
            totalExpenses,
            variance,
            links.Count,
            "CONCILIADO"));
    }

    public async Task<Result<int>> DeleteCfdiExpenseReconciliationLegacyAsync(
        DeleteCfdiExpenseReconciliationLegacyRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var now = DateTime.UtcNow;
        var actor = request.User.Trim();

        List<CfdiExpenseReconciliationLinkRecord> toRemove;
        if (request.DeleteAllForCfdi && !string.IsNullOrWhiteSpace(request.CfdiUuid))
        {
            var uuid = request.CfdiUuid.Trim().ToUpperInvariant();
            toRemove = await _context.CfdiExpenseReconciliationLinkRecords
                .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.CfdiUuid == uuid)
                .ToListAsync(ct);
        }
        else
        {
            toRemove = await _context.CfdiExpenseReconciliationLinkRecords
                .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Id == (request.LinkRecordId ?? 0))
                .ToListAsync(ct);
        }

        if (toRemove.Count == 0)
            return Result<int>.Failure("No se encontraron relaciones CFDI de gastos para eliminar.");

        foreach (var rec in toRemove)
        {
            rec.Status = "DESVINCULADO";
            rec.IsDeleted = true;
            rec.DeletedAtUtc = now;
            rec.DeletedBy = actor;
            rec.UpdatedAtUtc = now;
            rec.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(toRemove.Count);
    }

    public async Task<Result<List<CorporateCardStatementLineLegacyDto>>> BrowseCorporateCardStatementLinesLegacyAsync(
        CorporateCardStatementFilterRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var query = _context.CorporateCreditCardStatementLineRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (request.CorporateExpenseCardId.HasValue && request.CorporateExpenseCardId.Value > 0)
            query = query.Where(x => x.CorporateExpenseCardId == request.CorporateExpenseCardId.Value);

        if (!string.IsNullOrWhiteSpace(request.StatementPeriod))
        {
            var period = request.StatementPeriod.Trim();
            query = query.Where(x => x.StatementPeriod == period);
        }

        if (!string.IsNullOrWhiteSpace(request.ReconciliationStatus) && request.ReconciliationStatus != "TODOS")
            query = query.Where(x => x.ReconciliationStatus == request.ReconciliationStatus);

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var term = request.SearchText.Trim();
            query = query.Where(x => x.MerchantName.Contains(term)
                                  || x.AuthorizationCode.Contains(term)
                                  || x.CardNumberMasked.Contains(term)
                                  || (x.MatchedExpenseFolio != null && x.MatchedExpenseFolio.Contains(term)));
        }

        var list = await query
            .OrderByDescending(x => x.TransactionDateUtc)
            .ThenByDescending(x => x.Id)
            .Take(200)
            .Select(x => MapCorporateCardStatementDto(x))
            .ToListAsync(ct);

        return Result<List<CorporateCardStatementLineLegacyDto>>.Success(list);
    }

    public async Task<Result<CorporateCardStatementLineLegacyDto>> RegisterCorporateCardStatementLineLegacyAsync(
        RegisterCorporateCardStatementLineRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var card = await _context.CorporateExpenseCards
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.CorporateExpenseCardId && !c.IsDeleted, ct);

        if (card == null)
            return Result<CorporateCardStatementLineLegacyDto>.Failure("Tarjeta corporativa no encontrada para la empresa.");

        if (string.Equals(card.Status, "CANCELADA", StringComparison.OrdinalIgnoreCase)
            || string.Equals(card.Status, "BAJA", StringComparison.OrdinalIgnoreCase))
        {
            return Result<CorporateCardStatementLineLegacyDto>.Failure("No se pueden registrar cargos en una tarjeta cancelada o dada de baja.");
        }

        var authCode = request.AuthorizationCode.Trim();
        var duplicate = await _context.CorporateCreditCardStatementLineRecords
            .AnyAsync(x => x.CompanyId == companyId
                        && !x.IsDeleted
                        && x.CorporateExpenseCardId == request.CorporateExpenseCardId
                        && x.AuthorizationCode == authCode
                        && x.TransactionDateUtc == request.TransactionDateUtc, ct);

        if (duplicate)
            return Result<CorporateCardStatementLineLegacyDto>.Failure("El movimiento de tarjeta con este código de autorización ya fue importado.");

        var entity = new CorporateCreditCardStatementLineRecord
        {
            CompanyId = companyId,
            CorporateExpenseCardId = card.Id,
            CardNumberMasked = card.CardNumberMasked,
            StatementPeriod = request.StatementPeriod.Trim(),
            TransactionDateUtc = request.TransactionDateUtc,
            MerchantName = request.MerchantName.Trim(),
            AuthorizationCode = authCode,
            ChargedAmount = request.ChargedAmount,
            MatchedExpenseFolio = null,
            MatchedExpenseAmount = 0m,
            VarianceAmount = request.ChargedAmount,
            CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant(),
            ReconciliationStatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        card.CurrentBalanceMxn += request.ChargedAmount;
        card.UpdatedAtUtc = DateTime.UtcNow;
        card.UpdatedBy = request.User.Trim();

        _context.CorporateCreditCardStatementLineRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<CorporateCardStatementLineLegacyDto>.Success(MapCorporateCardStatementDto(entity));
    }

    public async Task<Result<CorporateCardStatementLineLegacyDto>> ReconcileCorporateCardStatementLineLegacyAsync(
        ReconcileCorporateCardStatementLineRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var line = await _context.CorporateCreditCardStatementLineRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.StatementLineId && !x.IsDeleted, ct);

        if (line == null)
            return Result<CorporateCardStatementLineLegacyDto>.Failure("Cargo de estado de cuenta de tarjeta no encontrado.");

        if (line.ReconciliationStatus == "CONCILIADO")
            return Result<CorporateCardStatementLineLegacyDto>.Failure("El cargo seleccionado ya fue conciliado previamente.");

        var variance = line.ChargedAmount - request.MatchedExpenseAmount;
        line.MatchedExpenseFolio = request.MatchedExpenseFolio.Trim();
        line.MatchedExpenseAmount = request.MatchedExpenseAmount;
        line.VarianceAmount = variance;
        line.ReconciliationStatus = Math.Abs(variance) == 0m ? "CONCILIADO" : "ACLARACION";
        line.Notes = string.IsNullOrWhiteSpace(request.Notes) ? line.Notes : request.Notes.Trim();
        line.UpdatedAtUtc = DateTime.UtcNow;
        line.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<CorporateCardStatementLineLegacyDto>.Success(MapCorporateCardStatementDto(line));
    }

    public async Task<Result<CorporateCardStatementLineLegacyDto>> UnreconcileCorporateCardStatementLineLegacyAsync(
        int companyId,
        int statementLineId,
        string user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveD01142CompanyId(companyId);
        var line = await _context.CorporateCreditCardStatementLineRecords
            .FirstOrDefaultAsync(x => x.CompanyId == resolvedCompanyId && x.Id == statementLineId && !x.IsDeleted, ct);

        if (line == null)
            return Result<CorporateCardStatementLineLegacyDto>.Failure("Cargo de estado de cuenta de tarjeta no encontrado.");

        line.MatchedExpenseFolio = null;
        line.MatchedExpenseAmount = 0m;
        line.VarianceAmount = line.ChargedAmount;
        line.ReconciliationStatus = "PENDIENTE";
        line.UpdatedAtUtc = DateTime.UtcNow;
        line.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<CorporateCardStatementLineLegacyDto>.Success(MapCorporateCardStatementDto(line));
    }

    private static CfdiExpenseReconciliationLinkLegacyDto MapCfdiExpenseLinkDto(CfdiExpenseReconciliationLinkRecord x) => new(
        x.Id,
        x.CompanyId,
        x.CfdiInvoiceFolio,
        x.CfdiUuid,
        x.VendorId,
        x.VendorRfc,
        x.VendorName,
        x.InvoiceDateUtc,
        x.CfdiNetAmount,
        x.LiquidationFolio,
        x.TripFolio,
        x.EmployeeName,
        x.ExpenseConcept,
        x.ExpenseAmount,
        x.ValidateTollAmount,
        x.TolerancePercent,
        x.VarianceAmount,
        x.Status,
        x.DocumentFileName ?? string.Empty,
        x.CreatedAtUtc,
        x.CreatedBy);

    private static CorporateCardStatementLineLegacyDto MapCorporateCardStatementDto(CorporateCreditCardStatementLineRecord x) => new(
        x.Id,
        x.CompanyId,
        x.CorporateExpenseCardId,
        x.CardNumberMasked,
        x.StatementPeriod,
        x.TransactionDateUtc,
        x.MerchantName,
        x.AuthorizationCode,
        x.ChargedAmount,
        x.MatchedExpenseFolio ?? string.Empty,
        x.MatchedExpenseAmount,
        x.VarianceAmount,
        x.CurrencyCode,
        x.ReconciliationStatus,
        x.Notes ?? string.Empty);
}
