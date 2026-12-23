using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.FixedAssets.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetsService
{
    public async Task<Result<AssetBillingInvoiceDto>> CreateInvoiceAsync(
        RegisterAssetInvoicePayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _invoiceValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<AssetBillingInvoiceDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            string assetEco = string.Empty;
            if (payload.AssetId.HasValue && payload.AssetId.Value > 0)
            {
                var asset = await _dbContext.CapitalizableAssets
                    .FirstOrDefaultAsync(a => a.Id == payload.AssetId.Value && a.CompanyId == companyId, cancellationToken);
                if (asset != null)
                    assetEco = asset.EconomicNumber;
            }

            var invoice = new AssetBillingInvoice
            {
                CompanyId = companyId,
                AssetId = payload.AssetId,
                InvoiceFolio = payload.InvoiceFolio.Trim().ToUpperInvariant(),
                FiscalUuid = payload.FiscalUuid.Trim().ToUpperInvariant(),
                BeneficiaryId = payload.BeneficiaryId,
                BeneficiaryName = payload.BeneficiaryName.Trim(),
                BeneficiaryTaxId = payload.BeneficiaryTaxId.Trim().ToUpperInvariant(),
                InvoiceDate = payload.InvoiceDate,
                Currency = payload.Currency.Trim().ToUpperInvariant(),
                ExchangeRate = payload.ExchangeRate <= 0 ? 1.0m : payload.ExchangeRate,
                SubtotalAmount = payload.SubtotalAmount,
                TaxesAmount = payload.TaxesAmount,
                TotalAmount = payload.TotalAmount,
                ConceptDescription = payload.ConceptDescription.Trim(),
                IsExportUsa = payload.IsExportUsa,
                AccountingEntryFolio = string.IsNullOrWhiteSpace(payload.AccountingEntryFolio) ? $"POL-ACT-{DateTime.UtcNow:yyyyMMdd}" : payload.AccountingEntryFolio.Trim(),
                IsCancelled = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.AssetBillingInvoices.Add(invoice);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new AssetBillingInvoiceDto(
                invoice.Id,
                invoice.CompanyId,
                invoice.AssetId,
                assetEco,
                invoice.InvoiceFolio,
                invoice.FiscalUuid,
                invoice.BeneficiaryId,
                invoice.BeneficiaryName,
                invoice.BeneficiaryTaxId,
                invoice.InvoiceDate,
                invoice.Currency,
                invoice.ExchangeRate,
                invoice.SubtotalAmount,
                invoice.TaxesAmount,
                invoice.TotalAmount,
                invoice.ConceptDescription,
                invoice.IsExportUsa,
                invoice.AccountingEntryFolio,
                invoice.IsCancelled
            );

            return Result<AssetBillingInvoiceDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar factura de activo.");
            return Result<AssetBillingInvoiceDto>.Failure($"Error al registrar factura: {ex.Message}");
        }
    }

    public async Task<Result<AssetDepreciationPeriodDto>> CalculateDepreciationAsync(
        CalculateAssetDepreciationPayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _depreciationValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<AssetDepreciationPeriodDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();
            var policy = _policyProvider.GetPolicy<IFixedAssetsPolicy>(companyId);

            var asset = await _dbContext.CapitalizableAssets
                .FirstOrDefaultAsync(a => a.Id == payload.AssetId && a.CompanyId == companyId, cancellationToken);
            if (asset == null)
                return Result<AssetDepreciationPeriodDto>.Failure("El activo especificado no existe.");

            var category = await _dbContext.FixedAssetCategories
                .FirstOrDefaultAsync(c => c.Id == asset.CategoryId && c.CompanyId == companyId, cancellationToken);

            string categoryCode = category?.Code ?? "TRACTO";
            decimal rate = policy.GetAnnualDepreciationRate(categoryCode);
            decimal monthlyRate = (rate / 100.0m) / 12.0m;

            decimal previousAccDep = await _dbContext.AssetDepreciationPeriods
                .Where(p => p.CompanyId == companyId && p.AssetId == asset.Id)
                .SumAsync(p => p.PeriodDepreciationAmount, cancellationToken);

            decimal openingBookValue = asset.AcquisitionCost - previousAccDep;
            if (openingBookValue < policy.MinimumBookValueThreshold())
                openingBookValue = policy.MinimumBookValueThreshold();

            decimal periodDep = Math.Round(asset.AcquisitionCost * monthlyRate, 2);
            if (openingBookValue - periodDep < policy.MinimumBookValueThreshold())
            {
                periodDep = Math.Max(0, openingBookValue - policy.MinimumBookValueThreshold());
            }

            decimal endingBookValue = openingBookValue - periodDep;
            decimal newAccumulated = previousAccDep + periodDep;

            var existingPeriod = await _dbContext.AssetDepreciationPeriods
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.AssetId == asset.Id && p.FiscalYear == payload.FiscalYear && p.FiscalMonth == payload.FiscalMonth, cancellationToken);

            if (existingPeriod != null)
            {
                existingPeriod.OpeningBookValue = openingBookValue;
                existingPeriod.PeriodDepreciationAmount = periodDep;
                existingPeriod.AccumulatedDepreciationAmount = newAccumulated;
                existingPeriod.EndingBookValue = endingBookValue;
                existingPeriod.UpdatedAtUtc = DateTime.UtcNow;
                existingPeriod.UpdatedBy = user;
            }
            else
            {
                existingPeriod = new AssetDepreciationPeriod
                {
                    CompanyId = companyId,
                    AssetId = asset.Id,
                    FiscalYear = payload.FiscalYear,
                    FiscalMonth = payload.FiscalMonth,
                    OpeningBookValue = openingBookValue,
                    PeriodDepreciationAmount = periodDep,
                    AccumulatedDepreciationAmount = newAccumulated,
                    EndingBookValue = endingBookValue,
                    JournalEntryFolio = $"DEP-{payload.FiscalYear}{payload.FiscalMonth:D2}-{asset.EconomicNumber}",
                    IsProcessed = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.AssetDepreciationPeriods.Add(existingPeriod);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new AssetDepreciationPeriodDto(
                existingPeriod.Id,
                existingPeriod.CompanyId,
                existingPeriod.AssetId,
                asset.EconomicNumber,
                existingPeriod.FiscalYear,
                existingPeriod.FiscalMonth,
                existingPeriod.OpeningBookValue,
                existingPeriod.PeriodDepreciationAmount,
                existingPeriod.AccumulatedDepreciationAmount,
                existingPeriod.EndingBookValue,
                existingPeriod.JournalEntryFolio,
                existingPeriod.IsProcessed
            );

            return Result<AssetDepreciationPeriodDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular depreciación de activo.");
            return Result<AssetDepreciationPeriodDto>.Failure($"Error al calcular depreciación: {ex.Message}");
        }
    }

    public async Task<List<AssetBillingInvoiceDto>> GetInvoicesAsync(
        bool? isExportUsa = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            var query = _dbContext.AssetBillingInvoices
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId);

            if (isExportUsa.HasValue)
                query = query.Where(i => i.IsExportUsa == isExportUsa.Value);

            var list = await query
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync(cancellationToken);

            var assets = await _dbContext.CapitalizableAssets
                .Where(a => a.CompanyId == companyId)
                .ToDictionaryAsync(a => a.Id, a => a.EconomicNumber, cancellationToken);

            return list.Select(i => new AssetBillingInvoiceDto(
                i.Id,
                i.CompanyId,
                i.AssetId,
                i.AssetId.HasValue && assets.TryGetValue(i.AssetId.Value, out var eco) ? eco : string.Empty,
                i.InvoiceFolio,
                i.FiscalUuid,
                i.BeneficiaryId,
                i.BeneficiaryName,
                i.BeneficiaryTaxId,
                i.InvoiceDate,
                i.Currency,
                i.ExchangeRate,
                i.SubtotalAmount,
                i.TaxesAmount,
                i.TotalAmount,
                i.ConceptDescription,
                i.IsExportUsa,
                i.AccountingEntryFolio,
                i.IsCancelled
            )).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener facturas de activos.");
            return new List<AssetBillingInvoiceDto>();
        }
    }
}
