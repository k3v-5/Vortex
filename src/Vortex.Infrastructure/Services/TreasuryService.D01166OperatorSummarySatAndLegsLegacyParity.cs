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

public partial class TreasuryService
{
    public async Task<Result<List<OperatorSettlementSummaryLegacyDto>>> QueryOperatorSettlementSummariesLegacyAsync(
        int companyId,
        string? status = null,
        string? settlementType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<OperatorSettlementSummaryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.OperatorSettlementSummaryLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(settlementType) && !string.Equals(settlementType, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.SettlementType == settlementType.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.SettlementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<OperatorSettlementSummaryLegacyDto>>.Success(rows.Select(MapOperatorSummaryDto).ToList());
    }

    public async Task<Result<OperatorSettlementSummaryLegacyDto>> UpsertOperatorSettlementSummaryLegacyAsync(
        UpsertOperatorSettlementSummaryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertOperatorSettlementSummaryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OperatorSettlementSummaryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new OperatorSettlementSummaryLegacyRecord
        {
            CompanyId = request.CompanyId,
            SettlementFolio = request.SettlementFolio.Trim(),
            SettlementDateUtc = request.SettlementDateUtc,
            OperatorName = request.OperatorName.Trim(),
            SettlementType = string.IsNullOrWhiteSpace(request.SettlementType) ? "PORCENTAJE" : request.SettlementType.Trim().ToUpperInvariant(),
            TotalDistanceKm = request.TotalDistanceKm,
            TotalFreightInvoicedAmount = request.TotalFreightInvoicedAmount,
            TotalPerceptionsAmount = request.TotalPerceptionsAmount,
            TotalDeductionsAmount = request.TotalDeductionsAmount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            Status = string.IsNullOrWhiteSpace(request.Status) ? "APLICADA" : request.Status.Trim().ToUpperInvariant(),
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.OperatorSettlementSummaryLegacyRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<OperatorSettlementSummaryLegacyDto>.Success(MapOperatorSummaryDto(entity));
    }

    public async Task<Result<List<SettlementPayrollSatReceiptLegacyDto>>> QuerySettlementPayrollSatReceiptsLegacyAsync(
        int companyId,
        string? stampingStatus = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<SettlementPayrollSatReceiptLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.SettlementPayrollSatReceiptRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(stampingStatus) && !string.Equals(stampingStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.StampingStatus == stampingStatus.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.SettlementFolio.Contains(term) ||
                x.OperatorName.Contains(term) ||
                x.SatUuid.Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<SettlementPayrollSatReceiptLegacyDto>>.Success(rows.Select(MapSatReceiptDto).ToList());
    }

    public async Task<Result<SettlementPayrollSatReceiptLegacyDto>> UpsertSettlementPayrollSatReceiptLegacyAsync(
        UpsertSettlementPayrollSatReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSettlementPayrollSatReceiptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SettlementPayrollSatReceiptLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var status = request.StampingStatus.Trim().ToUpperInvariant();
        if (status == "TIMBRADO" && string.IsNullOrWhiteSpace(request.SatUuid))
            return Result<SettlementPayrollSatReceiptLegacyDto>.Failure("El UUID SAT es obligatorio cuando el estatus es TIMBRADO.", "MISSING_SAT_UUID");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new SettlementPayrollSatReceiptRecord
        {
            CompanyId = request.CompanyId,
            SettlementFolio = request.SettlementFolio.Trim(),
            OperatorName = request.OperatorName.Trim(),
            SatUuid = request.SatUuid.Trim(),
            StampedAtUtc = status == "TIMBRADO" ? DateTime.UtcNow : null,
            NetPayableAmount = request.NetPayableAmount,
            StampingStatus = status,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.SettlementPayrollSatReceiptRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<SettlementPayrollSatReceiptLegacyDto>.Success(MapSatReceiptDto(entity));
    }

    public async Task<Result<List<OperatorSettlementRouteLegPaymentLegacyDto>>> QueryOperatorSettlementRouteLegsLegacyAsync(
        int companyId,
        int? driverTripSettlementId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<OperatorSettlementRouteLegPaymentLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.OperatorSettlementRouteLegPaymentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (driverTripSettlementId is > 0)
            query = query.Where(x => x.DriverTripSettlementId == driverTripSettlementId.Value);

        var rows = await query.OrderBy(x => x.Id).ToListAsync(ct);
        return Result<List<OperatorSettlementRouteLegPaymentLegacyDto>>.Success(rows.Select(MapRouteLegDto).ToList());
    }

    public async Task<Result<OperatorSettlementRouteLegPaymentLegacyDto>> UpsertOperatorSettlementRouteLegLegacyAsync(
        UpsertOperatorSettlementRouteLegLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertOperatorSettlementRouteLegLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OperatorSettlementRouteLegPaymentLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new OperatorSettlementRouteLegPaymentRecord
        {
            CompanyId = request.CompanyId,
            DriverTripSettlementId = request.DriverTripSettlementId,
            AssignmentOrderFolio = request.AssignmentOrderFolio.Trim(),
            RouteOrigin = request.RouteOrigin.Trim(),
            RouteDestination = request.RouteDestination.Trim(),
            DistanceKm = request.DistanceKm,
            IsLoadedLeg = request.IsLoadedLeg,
            FreightBilledAmount = request.FreightBilledAmount,
            RatePerKmOrPercent = request.RatePerKmOrPercent,
            CalculationMode = request.CalculationMode.Trim().ToUpperInvariant(),
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.OperatorSettlementRouteLegPaymentRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<OperatorSettlementRouteLegPaymentLegacyDto>.Success(MapRouteLegDto(entity));
    }

    private static OperatorSettlementSummaryLegacyDto MapOperatorSummaryDto(OperatorSettlementSummaryLegacyRecord x) => new(
        x.Id, x.CompanyId, x.SettlementFolio, x.SettlementDateUtc, x.OperatorName, x.SettlementType,
        x.TotalDistanceKm, x.TotalFreightInvoicedAmount, x.TotalPerceptionsAmount,
        x.TotalDeductionsAmount, x.TotalPerceptionsAmount - x.TotalDeductionsAmount,
        x.Currency, x.Status);

    private static SettlementPayrollSatReceiptLegacyDto MapSatReceiptDto(SettlementPayrollSatReceiptRecord x) => new(
        x.Id, x.CompanyId, x.SettlementFolio, x.OperatorName, x.SatUuid,
        x.StampedAtUtc, x.NetPayableAmount, x.StampingStatus, x.StampError);

    private static OperatorSettlementRouteLegPaymentLegacyDto MapRouteLegDto(OperatorSettlementRouteLegPaymentRecord x)
    {
        var earnings = x.CalculationMode == "PORCENTAJE"
            ? Math.Round(x.FreightBilledAmount * (x.RatePerKmOrPercent / 100m), 4)
            : Math.Round(x.DistanceKm * x.RatePerKmOrPercent, 4);
        return new OperatorSettlementRouteLegPaymentLegacyDto(
            x.Id, x.CompanyId, x.DriverTripSettlementId, x.AssignmentOrderFolio,
            x.RouteOrigin, x.RouteDestination, x.DistanceKm, x.IsLoadedLeg,
            x.FreightBilledAmount, x.RatePerKmOrPercent, x.CalculationMode, earnings);
    }
}
