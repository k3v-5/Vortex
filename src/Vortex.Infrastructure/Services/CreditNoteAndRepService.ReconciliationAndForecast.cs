using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CreditNoteAndRepService
{
    public async Task<Result<PagedResult<CollectionForecastItemDto>>> GetCollectionForecastAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        CollectionForecastRiskLevel? riskLevel,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.CollectionForecastRecords
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(x => x.CustomerName.ToLower().Contains(term) ||
                                         x.InvoiceFolio.ToLower().Contains(term));
            }

            if (riskLevel.HasValue)
            {
                query = query.Where(x => x.RiskLevel == riskLevel.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(x => x.DueDateUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new CollectionForecastItemDto(
                    x.Id,
                    x.CompanyId,
                    x.CustomerId,
                    x.CustomerName,
                    x.FreightInvoiceId,
                    x.InvoiceFolio,
                    x.InvoiceIssueDateUtc,
                    x.DueDateUtc,
                    x.OverdueDays,
                    x.TotalInvoiceAmount,
                    x.TotalAppliedCreditNotes,
                    x.TotalPaidAmount,
                    x.CurrentBalance,
                    x.ProjectedCollectionAmount,
                    x.CustomerPromiseDateUtc,
                    x.RiskLevel,
                    x.CollectorNotes))
                .ToListAsync(ct);

            return Result<PagedResult<CollectionForecastItemDto>>.Success(
                new PagedResult<CollectionForecastItemDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar pronóstico de cobranza para la empresa {CompanyId}", companyId);
            return Result<PagedResult<CollectionForecastItemDto>>.Failure($"Error al consultar pronóstico de cobranza: {ex.Message}");
        }
    }

    public async Task<Result<CreditNotesAndRepStatsDto>> GetStatsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var creditNotes = await _dbContext.CreditNotes
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId)
                .ToListAsync(ct);

            var reps = await _dbContext.PaymentReceiptComplements
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId)
                .ToListAsync(ct);

            var forecasts = await _dbContext.CollectionForecastRecords
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId)
                .ToListAsync(ct);

            var stats = new CreditNotesAndRepStatsDto(
                CompanyId: companyId,
                TotalCreditNotesCount: creditNotes.Count,
                PendingApprovalCount: creditNotes.Count(x => x.RequiresDualApproval && !x.IsApproved),
                StampedCreditNotesCount: creditNotes.Count(x => x.Status == CreditNoteStatus.Stamped || x.Status == CreditNoteStatus.PartiallyApplied || x.Status == CreditNoteStatus.FullyApplied),
                TotalCreditNotesAmount: creditNotes.Sum(x => x.TotalAmount),
                TotalAvailableBalance: creditNotes.Sum(x => x.AvailableBalance),
                TotalRepReceiptsCount: reps.Count,
                StampedRepCount: reps.Count(x => x.Status == PaymentReceiptStatus.Stamped),
                TotalRepAmountCollected: reps.Where(x => x.Status == PaymentReceiptStatus.Stamped).Sum(x => x.TotalAmountPaid),
                TotalForecastProjectedAmount: forecasts.Sum(x => x.ProjectedCollectionAmount));

            return Result<CreditNotesAndRepStatsDto>.Success(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular estadísticas para la empresa {CompanyId}", companyId);
            return Result<CreditNotesAndRepStatsDto>.Failure($"Error al calcular estadísticas: {ex.Message}");
        }
    }
}
