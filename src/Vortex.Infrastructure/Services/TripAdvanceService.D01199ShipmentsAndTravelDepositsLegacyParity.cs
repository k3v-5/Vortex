using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<DispatchShipmentsReportResultLegacyDto>> QueryDispatchShipmentsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? advanceId = null,
        string? unitNumber = null,
        string? operatorName = null,
        decimal? minAmount = null,
        string? bitacoraFolio = null,
        string? statusFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DispatchShipmentsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteDeEnvios.aspx.cs L23-24): Today-5d .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? endBase.AddDays(-5)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? endBase;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.TripAdvanceRequests
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.RequestDateUtc >= start && x.RequestDateUtc <= end);

        if (advanceId is > 0)
            query = query.Where(x => x.Id == advanceId.Value);

        if (!string.IsNullOrWhiteSpace(unitNumber))
        {
            var term = unitNumber.Trim();
            query = query.Where(x => x.UnitEconomicNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var term = operatorName.Trim();
            query = query.Where(x => x.OperatorName.Contains(term));
        }

        if (minAmount is > 0m)
            query = query.Where(x => x.TotalRequestedAmount >= minAmount.Value || x.TotalDisbursedAmount >= minAmount.Value);

        if (!string.IsNullOrWhiteSpace(bitacoraFolio))
        {
            var term = bitacoraFolio.Trim();
            query = query.Where(x => x.AssignmentOrderFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) && !string.Equals(statusFilter, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = statusFilter.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == st);
        }

        var items = await query
            .OrderByDescending(x => x.RequestDateUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new DispatchShipmentReportItemLegacyDto(
                x.Id,
                x.AdvanceFolio,
                x.AssignmentOrderId,
                x.AssignmentOrderFolio,
                x.OperatorName,
                x.UnitEconomicNumber,
                x.RouteName,
                x.RequestDateUtc,
                x.TotalRequestedAmount,
                x.TotalDisbursedAmount,
                x.Currency,
                x.Status,
                x.Observations ?? string.Empty))
            .ToListAsync(ct);

        var totalAmount = items.Sum(i => i.DisbursedAmount > 0m ? i.DisbursedAmount : i.RequestedAmount);

        return Result<DispatchShipmentsReportResultLegacyDto>.Success(
            new DispatchShipmentsReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                totalAmount,
                items));
    }

    public async Task<Result<ChangeDispatchShipmentDateResultLegacyDto>> ChangeDispatchShipmentDateLegacyAsync(
        ChangeDispatchShipmentDateLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new ChangeDispatchShipmentDateLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<ChangeDispatchShipmentDateResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.TripAdvanceRequests
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.AdvanceId, ct);

        if (entity == null)
        {
            return Result<ChangeDispatchShipmentDateResultLegacyDto>.Failure(
                "Ocurrió un error al guardar la fecha, contacte a soporte",
                "NOT_FOUND");
        }

        var normalizedDate = DateTime.SpecifyKind(request.NewDateUtc, DateTimeKind.Utc);
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        entity.RequestDateUtc = normalizedDate;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<ChangeDispatchShipmentDateResultLegacyDto>.Success(
            new ChangeDispatchShipmentDateResultLegacyDto(
                entity.Id,
                normalizedDate,
                "La fecha se cambió correctamente"));
    }

    public async Task<Result<TravelExpenseDepositsReportResultLegacyDto>> QueryTravelExpenseDepositsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? operatorName = null,
        string? unitNumber = null,
        string? bankDepositReference = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TravelExpenseDepositsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.DriverTravelAdvances
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.RequestDateUtc >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(x => x.RequestDateUtc <= end);
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var term = operatorName.Trim();
            query = query.Where(x => x.OperatorName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(unitNumber))
        {
            var term = unitNumber.Trim();
            query = query.Where(x => x.UnitEconomicNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bankDepositReference))
        {
            var term = bankDepositReference.Trim();
            query = query.Where(x => x.BankDepositReference != null && x.BankDepositReference.Contains(term));
        }

        var items = await query
            .OrderByDescending(x => x.RequestDateUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new TravelExpenseDepositReportItemLegacyDto(
                x.Id,
                x.Folio,
                x.OperatorEmployeeId,
                x.OperatorName,
                x.UnitEconomicNumber,
                x.RouteName,
                x.OriginCity,
                x.DestinationCity,
                x.RequestDateUtc,
                x.DisbursedAtUtc,
                x.RequestedAmount,
                x.AuthorizedAmount,
                x.DisbursedAmount,
                x.BalanceAmount,
                x.BankDepositReference ?? string.Empty,
                x.Status.ToString()))
            .ToListAsync(ct);

        return Result<TravelExpenseDepositsReportResultLegacyDto>.Success(
            new TravelExpenseDepositsReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.AuthorizedAmount),
                items.Sum(i => i.DisbursedAmount),
                items));
    }
}
