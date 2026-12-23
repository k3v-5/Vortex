using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetManagementService
{
    public async Task<Result<IReadOnlyList<UnitDepreciationReportItemLegacyDto>>> QueryUnitDepreciationReportLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        int? fiscalPeriodMonth = null,
        string? policyStatus = null,
        int? accountingPolicyId = null,
        string? assetIdentifier = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitDepreciationReportItemLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var year = fiscalYear ?? DateTime.UtcNow.Year;

        var query = _context.FixedAssetDepreciationLedgerRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.FiscalYear == year);

        if (fiscalPeriodMonth is > 0)
            query = query.Where(x => x.FiscalPeriodMonth == fiscalPeriodMonth.Value);

        if (accountingPolicyId is > 0)
            query = query.Where(x => x.AccountingPolicyId == accountingPolicyId.Value);

        if (!string.IsNullOrWhiteSpace(policyStatus) && !string.Equals(policyStatus, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = policyStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.PolicyStatus.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(assetIdentifier))
        {
            var term = assetIdentifier.Trim();
            query = query.Where(x => x.AssetIdentifier.Contains(term) || x.AssetDescription.Contains(term));
        }

        var items = await query
            .OrderByDescending(x => x.FiscalPeriodMonth)
            .ThenBy(x => x.AssetIdentifier)
            .Select(x => new UnitDepreciationReportItemLegacyDto(
                x.Id,
                x.FiscalYear,
                x.FiscalPeriodMonth,
                x.AssetId,
                x.AssetIdentifier,
                x.AssetDescription,
                x.AcquisitionCostMoi,
                x.PriorAccumulatedDepreciation,
                x.MonthlyDepreciationAmount,
                x.NewAccumulatedDepreciation,
                x.CurrentBookValue,
                x.AppliedMonthlyPercentage,
                x.AccountingPolicyId,
                x.AccountingPolicyFolio,
                x.PolicyStatus,
                x.AccountingPolicyId > 0 && !x.IsCanceled,
                x.CanCancel && !x.PeriodIsClosed && !x.IsCanceled,
                x.IsCanceled || x.AccountingPolicyId <= 0))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitDepreciationReportItemLegacyDto>>.Success(items);
    }

    public async Task<Result<UnitDepreciationPolicyActionResultLegacyDto>> GenerateUnitDepreciationPolicyLegacyAsync(
        GenerateUnitDepreciationPolicyLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new GenerateUnitDepreciationPolicyLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<UnitDepreciationPolicyActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var year = request.FiscalYear ?? nowUtc.Year;
        var month = request.FiscalPeriodMonth ?? nowUtc.Month;

        var exists = await _context.FixedAssetDepreciationLedgerRecords
            .AnyAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.AssetId == request.AssetId
                && x.FiscalYear == year
                && x.FiscalPeriodMonth == month
                && !x.IsCanceled, ct);

        if (exists)
        {
            return Result<UnitDepreciationPolicyActionResultLegacyDto>.Failure(
                "Ya existe una póliza de depreciación para este mes.",
                "ALREADY_EXISTS");
        }

        var monthlyPct = decimal.Round(request.AnnualRatePercentage / 12m, 4, MidpointRounding.AwayFromZero);
        var monthlyAmount = decimal.Round(request.AcquisitionCostMoi * (monthlyPct / 100m), 2, MidpointRounding.AwayFromZero);
        var nextPolicyId = (await _context.FixedAssetDepreciationLedgerRecords
            .Where(x => x.CompanyId == request.CompanyId)
            .MaxAsync(x => (int?)x.AccountingPolicyId, ct) ?? 1000) + 1;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        var record = new FixedAssetDepreciationLedgerRecord
        {
            CompanyId = request.CompanyId,
            FiscalYear = year,
            FiscalPeriodMonth = month,
            AssetId = request.AssetId,
            AssetIdentifier = request.AssetIdentifier.Trim(),
            AssetDescription = request.AssetDescription.Trim(),
            AcquisitionCostMoi = request.AcquisitionCostMoi,
            PriorAccumulatedDepreciation = 0m,
            MonthlyDepreciationAmount = monthlyAmount,
            NewAccumulatedDepreciation = monthlyAmount,
            CurrentBookValue = Math.Max(0m, request.AcquisitionCostMoi - monthlyAmount),
            AppliedMonthlyPercentage = monthlyPct,
            AccountingPolicyId = nextPolicyId,
            AccountingPolicyFolio = $"DEP-{year}-{month:D2}-{nextPolicyId}",
            PolicyStatus = "Aplicada",
            PeriodIsClosed = false,
            CanCancel = true,
            IsCanceled = false,
            GeneratedAtUtc = nowUtc,
            GeneratedBy = actor,
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _context.FixedAssetDepreciationLedgerRecords.Add(record);
        await _context.SaveChangesAsync(ct);

        return Result<UnitDepreciationPolicyActionResultLegacyDto>.Success(
            new UnitDepreciationPolicyActionResultLegacyDto(
                record.Id,
                record.AccountingPolicyId,
                record.PolicyStatus,
                $"Póliza generada exitosamente. ID: {record.AccountingPolicyId}"));
    }

    public async Task<Result<UnitDepreciationPolicyActionResultLegacyDto>> CancelUnitDepreciationPolicyLegacyAsync(
        int companyId,
        int ledgerRecordId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || ledgerRecordId <= 0)
            return Result<UnitDepreciationPolicyActionResultLegacyDto>.Failure("CompanyId y LedgerRecordId son obligatorios.", "VALIDATION_ERROR");

        var record = await _context.FixedAssetDepreciationLedgerRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == ledgerRecordId, ct);

        if (record == null)
            return Result<UnitDepreciationPolicyActionResultLegacyDto>.Failure("Póliza de depreciación no encontrada.", "NOT_FOUND");

        if (record.PeriodIsClosed || !record.CanCancel || record.IsCanceled)
        {
            return Result<UnitDepreciationPolicyActionResultLegacyDto>.Failure(
                "No se puede cancelar esta póliza. El periodo está cerrado o la póliza ya fue cancelada.",
                "CANNOT_CANCEL");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();

        record.IsCanceled = true;
        record.CanCancel = false;
        record.PolicyStatus = "CANCELADA";
        record.CanceledAtUtc = nowUtc;
        record.CanceledBy = actor;
        record.CancellationReason = "Cancelación desde reporte";
        record.UpdatedAtUtc = nowUtc;
        record.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);

        return Result<UnitDepreciationPolicyActionResultLegacyDto>.Success(
            new UnitDepreciationPolicyActionResultLegacyDto(
                record.Id,
                record.AccountingPolicyId,
                record.PolicyStatus,
                "Póliza de depreciación cancelada exitosamente."));
    }
}
