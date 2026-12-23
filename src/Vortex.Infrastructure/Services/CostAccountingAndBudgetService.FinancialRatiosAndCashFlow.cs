using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService
{
    public async Task<Result<PagedResult<FinancialRatioAnalysisDto>>> GetFinancialRatiosAsync(int companyId, string? fiscalPeriod = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.FinancialRatioAnalyses
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(fiscalPeriod))
            {
                query = query.Where(r => r.FiscalPeriod == fiscalPeriod);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(r => r.CalculatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new FinancialRatioAnalysisDto(
                    r.Id,
                    r.CompanyId,
                    r.FiscalPeriod,
                    r.LiquidityRatio,
                    r.AcidTestRatio,
                    r.WorkingCapital,
                    r.DebtToEquityRatio,
                    r.OperatingMarginPercentage,
                    r.NetMarginPercentage,
                    r.ReturnOnAssetsRoa,
                    r.ReturnOnEquityRoe,
                    r.CalculatedAtUtc,
                    r.EvaluatorUser,
                    r.FinancialHealthGrade,
                    r.ExecutiveSummaryNotes
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<FinancialRatioAnalysisDto>>.Success(new PagedResult<FinancialRatioAnalysisDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar razones financieras para CompanyId {CompanyId}", companyId);
            return Result<PagedResult<FinancialRatioAnalysisDto>>.Failure("Error al consultar el histórico de razones financieras.");
        }
    }

    public async Task<Result<FinancialRatioAnalysisDto>> CalculateFinancialRatiosAsync(CalculateFinancialRatiosRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var liquidity = request.CurrentLiabilities > 0 ? request.CurrentAssets / request.CurrentLiabilities : 0m;
            var acidTest = request.CurrentLiabilities > 0 ? (request.CurrentAssets - request.InventoryAmount) / request.CurrentLiabilities : 0m;
            var workingCapital = request.CurrentAssets - request.CurrentLiabilities;
            var debtToEquity = request.StockholdersEquity > 0 ? request.TotalLiabilities / request.StockholdersEquity : 0m;
            var opMargin = request.NetSales > 0 ? (request.OperatingIncome / request.NetSales) * 100m : 0m;
            var netMargin = request.NetSales > 0 ? (request.NetIncome / request.NetSales) * 100m : 0m;
            var roa = request.TotalAssets > 0 ? (request.NetIncome / request.TotalAssets) * 100m : 0m;
            var roe = request.StockholdersEquity > 0 ? (request.NetIncome / request.StockholdersEquity) * 100m : 0m;

            string grade;
            if (liquidity >= 1.5m && netMargin >= 10.0m) grade = "A+";
            else if (liquidity >= 1.2m && netMargin >= 5.0m) grade = "A";
            else if (liquidity >= 1.0m && netMargin >= 0m) grade = "B";
            else if (liquidity >= 0.8m) grade = "C";
            else grade = "D";

            var entity = new FinancialRatioAnalysis
            {
                CompanyId = request.CompanyId,
                FiscalPeriod = request.FiscalPeriod.Trim(),
                LiquidityRatio = Math.Round(liquidity, 4),
                AcidTestRatio = Math.Round(acidTest, 4),
                WorkingCapital = Math.Round(workingCapital, 2),
                DebtToEquityRatio = Math.Round(debtToEquity, 4),
                OperatingMarginPercentage = Math.Round(opMargin, 2),
                NetMarginPercentage = Math.Round(netMargin, 2),
                ReturnOnAssetsRoa = Math.Round(roa, 2),
                ReturnOnEquityRoe = Math.Round(roe, 2),
                CalculatedAtUtc = DateTime.UtcNow,
                EvaluatorUser = request.EvaluatorUser ?? "Analista Financiero",
                FinancialHealthGrade = grade,
                ExecutiveSummaryNotes = request.ExecutiveSummaryNotes ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.EvaluatorUser ?? "System"
            };

            _dbContext.FinancialRatioAnalyses.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<FinancialRatioAnalysisDto>.Success(new FinancialRatioAnalysisDto(
                entity.Id,
                entity.CompanyId,
                entity.FiscalPeriod,
                entity.LiquidityRatio,
                entity.AcidTestRatio,
                entity.WorkingCapital,
                entity.DebtToEquityRatio,
                entity.OperatingMarginPercentage,
                entity.NetMarginPercentage,
                entity.ReturnOnAssetsRoa,
                entity.ReturnOnEquityRoe,
                entity.CalculatedAtUtc,
                entity.EvaluatorUser,
                entity.FinancialHealthGrade,
                entity.ExecutiveSummaryNotes
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular razones financieras para período {FiscalPeriod}", request.FiscalPeriod);
            return Result<FinancialRatioAnalysisDto>.Failure("No fue posible calcular las razones financieras.");
        }
    }

    public async Task<Result<PagedResult<CashFlowForecastScheduleDto>>> GetCashFlowForecastsAsync(int companyId, string? forecastType = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CashFlowForecastSchedules
                .Where(f => f.CompanyId == companyId && !f.IsDeleted);

            if (!string.IsNullOrWhiteSpace(forecastType))
            {
                query = query.Where(f => f.ForecastType == forecastType);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(f => f.DueDateUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(f => new CashFlowForecastScheduleDto(
                    f.Id,
                    f.CompanyId,
                    f.ForecastFolio,
                    f.ForecastType,
                    f.PartnerId,
                    f.PartnerName,
                    f.InvoiceNumber,
                    f.InvoiceFiscalUuid,
                    f.DueDateUtc,
                    f.ForecastedPaymentDateUtc,
                    f.ActualPaymentDateUtc,
                    f.ExpectedAmount,
                    f.ActualReceivedAmount,
                    f.Currency,
                    f.VarianceAmount,
                    f.ProbabilityPercentage,
                    f.Status,
                    f.Notes,
                    f.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<CashFlowForecastScheduleDto>>.Success(new PagedResult<CashFlowForecastScheduleDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar pronósticos de flujo de efectivo para CompanyId {CompanyId}", companyId);
            return Result<PagedResult<CashFlowForecastScheduleDto>>.Failure("Error al consultar el calendario de flujo de efectivo.");
        }
    }

    public async Task<Result<CashFlowForecastScheduleDto>> CreateCashFlowForecastAsync(CreateCashFlowForecastRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var folio = $"PNC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";

            var entity = new CashFlowForecastSchedule
            {
                CompanyId = request.CompanyId,
                ForecastFolio = folio,
                ForecastType = request.ForecastType.Trim(),
                PartnerId = request.PartnerId,
                PartnerName = request.PartnerName.Trim(),
                InvoiceNumber = request.InvoiceNumber ?? string.Empty,
                InvoiceFiscalUuid = request.InvoiceFiscalUuid ?? string.Empty,
                DueDateUtc = request.DueDateUtc,
                ForecastedPaymentDateUtc = request.ForecastedPaymentDateUtc,
                ExpectedAmount = request.ExpectedAmount,
                ActualReceivedAmount = 0.00m,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
                VarianceAmount = 0.00m,
                ProbabilityPercentage = request.ProbabilityPercentage,
                Status = "Programado",
                Notes = request.Notes ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.CashFlowForecastSchedules.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CashFlowForecastScheduleDto>.Success(new CashFlowForecastScheduleDto(
                entity.Id,
                entity.CompanyId,
                entity.ForecastFolio,
                entity.ForecastType,
                entity.PartnerId,
                entity.PartnerName,
                entity.InvoiceNumber,
                entity.InvoiceFiscalUuid,
                entity.DueDateUtc,
                entity.ForecastedPaymentDateUtc,
                null,
                entity.ExpectedAmount,
                entity.ActualReceivedAmount,
                entity.Currency,
                entity.VarianceAmount,
                entity.ProbabilityPercentage,
                entity.Status,
                entity.Notes,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al programar flujo de efectivo para {PartnerName}", request.PartnerName);
            return Result<CashFlowForecastScheduleDto>.Failure("No se pudo programar el pronóstico de flujo.");
        }
    }

    public async Task<Result<CashFlowForecastScheduleDto>> ReconcileCashFlowForecastAsync(ReconcileCashFlowForecastRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _dbContext.CashFlowForecastSchedules
                .FirstOrDefaultAsync(f => f.Id == request.ForecastId && f.CompanyId == request.CompanyId && !f.IsDeleted, cancellationToken);

            if (item == null)
            {
                return Result<CashFlowForecastScheduleDto>.Failure($"No se localizó el pronóstico {request.ForecastId}.");
            }

            item.ActualReceivedAmount = request.ActualReceivedAmount;
            item.ActualPaymentDateUtc = request.PaymentDateUtc;
            item.VarianceAmount = item.ExpectedAmount - request.ActualReceivedAmount;
            item.Status = "Conciliado";
            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                item.Notes = $"{item.Notes} | Conciliación: {request.Notes}";
            }
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = userName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CashFlowForecastScheduleDto>.Success(new CashFlowForecastScheduleDto(
                item.Id,
                item.CompanyId,
                item.ForecastFolio,
                item.ForecastType,
                item.PartnerId,
                item.PartnerName,
                item.InvoiceNumber,
                item.InvoiceFiscalUuid,
                item.DueDateUtc,
                item.ForecastedPaymentDateUtc,
                item.ActualPaymentDateUtc,
                item.ExpectedAmount,
                item.ActualReceivedAmount,
                item.Currency,
                item.VarianceAmount,
                item.ProbabilityPercentage,
                item.Status,
                item.Notes,
                item.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conciliar flujo {ForecastId}", request.ForecastId);
            return Result<CashFlowForecastScheduleDto>.Failure("No se pudo conciliar el pronóstico de flujo.");
        }
    }
}
