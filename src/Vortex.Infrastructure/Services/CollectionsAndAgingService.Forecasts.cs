using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CollectionsAndAgingService
{
    public async Task<Result<CashFlowCollectionForecastDto>> CreateForecastAsync(CreateCollectionForecastRequest request, CancellationToken ct = default)
    {
        var validator = new CreateCollectionForecastRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CashFlowCollectionForecastDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        var count = await _dbContext.CashFlowCollectionForecasts.CountAsync(ct) + 1;
        var folio = $"PRON-{DateTime.UtcNow:yyyyMM}-{count:D4}";

        var forecast = new CashFlowCollectionForecast
        {
            CompanyId = request.CompanyId > 0 ? request.CompanyId : EffectiveCompanyId,
            ForecastFolio = folio,
            PeriodDescription = request.PeriodDescription,
            CutoffDateUtc = request.CutoffDateUtc,
            ProjectedPaymentDateUtc = request.ProjectedPaymentDateUtc,
            TotalProjectedAmount = 0m,
            TotalCollectedAmount = 0m,
            VarianceAmount = 0m,
            ComplianceRatePercentage = 0m,
            IsClosed = false,
            ClosedByUsername = string.Empty,
            Notes = request.Notes,
            CreatedBy = request.CreatedByUsername
        };

        if (request.InitialInvoiceIds != null && request.InitialInvoiceIds.Count > 0)
        {
            var invoices = await _dbContext.AccountsReceivableInvoices
                .Where(i => request.InitialInvoiceIds.Contains(i.Id))
                .ToListAsync(ct);

            foreach (var inv in invoices)
            {
                var detail = new CashFlowForecastDetail
                {
                    CompanyId = forecast.CompanyId,
                    CashFlowCollectionForecastId = forecast.Id,
                    AccountsReceivableInvoiceId = inv.Id,
                    InvoiceFolio = inv.InvoiceFolio,
                    CustomerId = inv.CustomerId,
                    CustomerName = inv.CustomerName,
                    ProjectedAmount = inv.OutstandingBalance,
                    ActualCollectedAmount = 0m,
                    Probability = ForecastCollectionProbability.Alta,
                    ExpectedChannel = CollectionChannel.TransferenciaSpei,
                    Status = ForecastStatus.Proyectado,
                    Notes = $"Proyectado corte {request.PeriodDescription}"
                };
                forecast.Details.Add(detail);
                forecast.TotalProjectedAmount += detail.ProjectedAmount;
            }
        }

        forecast.VarianceAmount = forecast.TotalProjectedAmount;
        _dbContext.CashFlowCollectionForecasts.Add(forecast);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CashFlowCollectionForecastDto>.Success(MapToDto(forecast));
    }

    public async Task<Result<CashFlowCollectionForecastDto>> GetForecastByIdAsync(int forecastId, CancellationToken ct = default)
    {
        var f = await _dbContext.CashFlowCollectionForecasts
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == forecastId, ct);

        if (f == null)
            return Result<CashFlowCollectionForecastDto>.Failure($"Pronóstico {forecastId} no encontrado.");

        return Result<CashFlowCollectionForecastDto>.Success(MapToDto(f));
    }

    public async Task<Result<List<CashFlowCollectionForecastDto>>> GetForecastsAsync(bool? isClosed = null, CancellationToken ct = default)
    {
        var query = _dbContext.CashFlowCollectionForecasts
            .Include(x => x.Details)
            .AsNoTracking();

        if (isClosed.HasValue)
            query = query.Where(x => x.IsClosed == isClosed.Value);

        var list = await query.OrderByDescending(x => x.CutoffDateUtc).ToListAsync(ct);
        return Result<List<CashFlowCollectionForecastDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<CashFlowForecastDetailDto>> ReconcileForecastCollectionAsync(ReconcileForecastCollectionRequest request, CancellationToken ct = default)
    {
        var validator = new ReconcileForecastCollectionRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CashFlowForecastDetailDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        var detail = await _dbContext.CashFlowForecastDetails
            .Include(d => d.Invoice)
            .Include(d => d.Forecast)
            .FirstOrDefaultAsync(d => d.Id == request.ForecastDetailId, ct);

        if (detail == null)
            return Result<CashFlowForecastDetailDto>.Failure($"Partida de pronóstico {request.ForecastDetailId} no encontrada.");

        detail.ActualCollectedAmount = request.ActualCollectedAmount;
        detail.BankReferenceTrackingKey = request.BankReferenceTrackingKey;
        detail.ReconciledAtUtc = DateTime.UtcNow;
        detail.ReconciledByUsername = request.ReconciledByUsername;
        detail.Notes = request.Notes;

        if (detail.ActualCollectedAmount >= detail.ProjectedAmount)
            detail.Status = ForecastStatus.CobradoTotal;
        else if (detail.ActualCollectedAmount > 0)
            detail.Status = ForecastStatus.CobradoParcial;
        else
            detail.Status = ForecastStatus.ReprogramadoSiguienteCorte;

        if (detail.Invoice != null)
        {
            detail.Invoice.PaidAmount += request.ActualCollectedAmount;
            detail.Invoice.OutstandingBalance = Math.Max(0m, detail.Invoice.TotalAmount - detail.Invoice.PaidAmount);
            detail.Invoice.CurrentBucket = CurrentPolicy.DetermineBucket(detail.Invoice.DueDateUtc, DateTime.UtcNow, out int overdue);
            detail.Invoice.OverdueDays = overdue;
        }

        if (detail.Forecast != null)
        {
            var allDetails = await _dbContext.CashFlowForecastDetails
                .Where(d => d.CashFlowCollectionForecastId == detail.Forecast.Id)
                .ToListAsync(ct);

            detail.Forecast.TotalCollectedAmount = allDetails.Sum(d => d.Id == detail.Id ? request.ActualCollectedAmount : d.ActualCollectedAmount);
            detail.Forecast.VarianceAmount = detail.Forecast.TotalProjectedAmount - detail.Forecast.TotalCollectedAmount;
            detail.Forecast.ComplianceRatePercentage = detail.Forecast.TotalProjectedAmount > 0
                ? Math.Round((detail.Forecast.TotalCollectedAmount / detail.Forecast.TotalProjectedAmount) * 100m, 2)
                : 100m;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CashFlowForecastDetailDto>.Success(MapToDto(detail));
    }

    public async Task<Result<CashFlowCollectionForecastDto>> CloseForecastAsync(CloseCollectionForecastRequest request, CancellationToken ct = default)
    {
        var validator = new CloseCollectionForecastRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CashFlowCollectionForecastDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        var forecast = await _dbContext.CashFlowCollectionForecasts
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == request.ForecastId, ct);

        if (forecast == null)
            return Result<CashFlowCollectionForecastDto>.Failure($"Pronóstico {request.ForecastId} no encontrado.");

        if (forecast.IsClosed)
            return Result<CashFlowCollectionForecastDto>.Failure($"El pronóstico {forecast.ForecastFolio} ya se encuentra cerrado.");

        var policy = CurrentPolicy;
        if (forecast.ComplianceRatePercentage < policy.MinimumComplianceForecastThreshold)
        {
            return Result<CashFlowCollectionForecastDto>.Failure(
                $"No se puede cerrar el corte de cobranza: Tasa de cumplimiento {forecast.ComplianceRatePercentage}% es inferior al umbral mínimo de política ({policy.MinimumComplianceForecastThreshold}%).");
        }

        forecast.IsClosed = true;
        forecast.ClosedAtUtc = DateTime.UtcNow;
        forecast.ClosedByUsername = request.ClosedByUsername;
        forecast.Notes = string.IsNullOrWhiteSpace(forecast.Notes) ? request.ClosingNotes : $"{forecast.Notes} | {request.ClosingNotes}";

        forecast.DigitalSealSha256 = policy.GenerateForecastClosingDigitalSeal(
            forecast.ForecastFolio,
            forecast.CutoffDateUtc,
            forecast.TotalProjectedAmount,
            forecast.TotalCollectedAmount,
            forecast.ComplianceRatePercentage,
            forecast.ClosedByUsername,
            forecast.CompanyId
        );

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Pronóstico {Folio} cerrado exitosamente con sello digital {Seal}", forecast.ForecastFolio, forecast.DigitalSealSha256);

        return Result<CashFlowCollectionForecastDto>.Success(MapToDto(forecast));
    }
}
