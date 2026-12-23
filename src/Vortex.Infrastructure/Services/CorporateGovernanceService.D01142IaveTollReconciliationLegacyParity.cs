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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<IaveTollReconciliationItemLegacyDto>>> BrowsePendingIaveCrossingsLegacyAsync(
        IaveTollReconciliationFilterRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var query = _dbContext.IaveTagTransactions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.ReconciliationStatus == "Pending");

        if (!string.IsNullOrWhiteSpace(request.TagNumber))
        {
            var tag = request.TagNumber.Trim();
            query = query.Where(x => x.TagNumber.Contains(tag));
        }
        if (!string.IsNullOrWhiteSpace(request.VehicleUnitNumber))
        {
            var unit = request.VehicleUnitNumber.Trim();
            query = query.Where(x => x.VehicleUnitNumber.Contains(unit));
        }
        if (!string.IsNullOrWhiteSpace(request.TollBoothName))
        {
            var booth = request.TollBoothName.Trim();
            query = query.Where(x => x.TollBoothName.Contains(booth));
        }
        if (request.StartDateUtc.HasValue)
            query = query.Where(x => x.CrossingDateTimeUtc >= request.StartDateUtc.Value);
        if (request.EndDateUtc.HasValue)
            query = query.Where(x => x.CrossingDateTimeUtc <= request.EndDateUtc.Value);

        var list = await query
            .OrderByDescending(x => x.CrossingDateTimeUtc)
            .Take(200)
            .Select(x => new IaveTollReconciliationItemLegacyDto(
                0,
                x.Id,
                x.CompanyId,
                x.TagNumber,
                x.VehicleUnitNumber,
                x.TripAssignmentId,
                string.Empty,
                x.OperatorName ?? string.Empty,
                x.TollBoothName,
                x.CrossingDateTimeUtc,
                x.DebitedAmount,
                0m,
                0m,
                "PENDIENTE",
                false,
                0m,
                x.ReconciliationStatus))
            .ToListAsync(ct);

        return Result<List<IaveTollReconciliationItemLegacyDto>>.Success(list);
    }

    public async Task<Result<List<IaveTollReconciliationItemLegacyDto>>> BrowseReconciledIaveCrossingsLegacyAsync(
        IaveTollReconciliationFilterRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var query = _dbContext.IaveTollReconciliationMatchRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.TagNumber))
        {
            var tag = request.TagNumber.Trim();
            query = query.Where(x => x.TagNumber.Contains(tag));
        }
        if (!string.IsNullOrWhiteSpace(request.VehicleUnitNumber))
        {
            var unit = request.VehicleUnitNumber.Trim();
            query = query.Where(x => x.VehicleUnitNumber.Contains(unit));
        }
        if (!string.IsNullOrWhiteSpace(request.ReconciliationStatus) && request.ReconciliationStatus != "TODOS")
            query = query.Where(x => x.Status == request.ReconciliationStatus);

        var list = await query
            .OrderByDescending(x => x.CrossingDateTimeUtc)
            .Take(200)
            .Select(x => MapIaveReconciliationDto(x))
            .ToListAsync(ct);

        return Result<List<IaveTollReconciliationItemLegacyDto>>.Success(list);
    }

    public async Task<Result<IaveTollReconciliationItemLegacyDto>> ReconcileIaveCrossingManualLegacyAsync(
        ReconcileIaveCrossingMatchRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var tx = await _dbContext.IaveTagTransactions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.IaveTagTransactionId && !x.IsDeleted, ct);
        if (tx == null)
            return Result<IaveTollReconciliationItemLegacyDto>.Failure("Cruce IAVE no encontrado.");

        var activeExists = await _dbContext.IaveTollReconciliationMatchRecords
            .AnyAsync(x => x.CompanyId == companyId && x.IaveTagTransactionId == tx.Id && !x.IsDeleted && x.Status != "CANCELADO", ct);
        if (activeExists)
            return Result<IaveTollReconciliationItemLegacyDto>.Failure("El cruce IAVE ya cuenta con una conciliación activa.");

        var variance = tx.DebitedAmount - request.ExpectedAmount;
        var match = new IaveTollReconciliationMatchRecord
        {
            CompanyId = companyId,
            IaveTagTransactionId = tx.Id,
            TagNumber = tx.TagNumber,
            VehicleUnitNumber = tx.VehicleUnitNumber,
            TripAssignmentId = request.TripAssignmentId,
            TripFolio = request.TripFolio.Trim(),
            OperatorName = string.IsNullOrWhiteSpace(request.OperatorName) ? tx.OperatorName : request.OperatorName.Trim(),
            TollBoothName = tx.TollBoothName,
            CrossingDateTimeUtc = tx.CrossingDateTimeUtc,
            DebitedAmount = tx.DebitedAmount,
            ExpectedAmount = request.ExpectedAmount,
            VarianceAmount = variance,
            ConciliationMode = "MANUAL",
            ChargedToOperator = false,
            OperatorChargeAmount = 0m,
            Status = "CONCILIADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        tx.TripAssignmentId = request.TripAssignmentId;
        tx.OperatorName = match.OperatorName;
        tx.ReconciliationStatus = Math.Abs(variance) == 0m ? "Conciliated" : "MatchedWithVariance";
        tx.UpdatedAtUtc = DateTime.UtcNow;
        tx.UpdatedBy = request.User.Trim();

        _dbContext.IaveTollReconciliationMatchRecords.Add(match);
        await _dbContext.SaveChangesAsync(ct);

        return Result<IaveTollReconciliationItemLegacyDto>.Success(MapIaveReconciliationDto(match));
    }

    public async Task<Result<IaveTollReconciliationItemLegacyDto>> ChargeIaveCrossingToOperatorLegacyAsync(
        ChargeIaveCrossingToOperatorRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var tx = await _dbContext.IaveTagTransactions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.IaveTagTransactionId && !x.IsDeleted, ct);
        if (tx == null)
            return Result<IaveTollReconciliationItemLegacyDto>.Failure("Cruce IAVE no encontrado.");

        var activeExists = await _dbContext.IaveTollReconciliationMatchRecords
            .AnyAsync(x => x.CompanyId == companyId && x.IaveTagTransactionId == tx.Id && !x.IsDeleted && x.Status != "CANCELADO", ct);
        if (activeExists)
            return Result<IaveTollReconciliationItemLegacyDto>.Failure("Desvincule la conciliación activa antes de aplicar cargo al operador.");

        var match = new IaveTollReconciliationMatchRecord
        {
            CompanyId = companyId,
            IaveTagTransactionId = tx.Id,
            TagNumber = tx.TagNumber,
            VehicleUnitNumber = tx.VehicleUnitNumber,
            TripAssignmentId = tx.TripAssignmentId,
            TripFolio = "CARGO_OPERADOR",
            OperatorName = request.OperatorName.Trim(),
            TollBoothName = tx.TollBoothName,
            CrossingDateTimeUtc = tx.CrossingDateTimeUtc,
            DebitedAmount = tx.DebitedAmount,
            ExpectedAmount = 0m,
            VarianceAmount = request.ChargeAmount,
            ConciliationMode = "CARGO_OPERADOR",
            ChargedToOperator = true,
            OperatorChargeAmount = request.ChargeAmount,
            Status = "CARGO_OPERADOR",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        tx.OperatorName = request.OperatorName.Trim();
        tx.ReconciliationStatus = "ChargedToOperator";
        tx.AuthorizationNotes = request.Notes.Trim();
        tx.UpdatedAtUtc = DateTime.UtcNow;
        tx.UpdatedBy = request.User.Trim();

        _dbContext.IaveTollReconciliationMatchRecords.Add(match);
        await _dbContext.SaveChangesAsync(ct);

        return Result<IaveTollReconciliationItemLegacyDto>.Success(MapIaveReconciliationDto(match));
    }

    public async Task<Result<IaveTollReconciliationItemLegacyDto>> UpdateIaveCrossingBoothOrAmountLegacyAsync(
        UpdateIaveCrossingBoothOrAmountRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var tx = await _dbContext.IaveTagTransactions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.IaveTagTransactionId && !x.IsDeleted, ct);
        if (tx == null)
            return Result<IaveTollReconciliationItemLegacyDto>.Failure("Cruce IAVE no encontrado.");

        if (request.NewDebitedAmount.HasValue)
            tx.DebitedAmount = request.NewDebitedAmount.Value;

        if (!string.IsNullOrWhiteSpace(request.NewTollBoothName))
            tx.TollBoothName = request.NewTollBoothName.Trim();

        tx.UpdatedAtUtc = DateTime.UtcNow;
        tx.UpdatedBy = request.User.Trim();

        var activeMatch = await _dbContext.IaveTollReconciliationMatchRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.IaveTagTransactionId == tx.Id && !x.IsDeleted && x.Status != "CANCELADO", ct);

        if (activeMatch != null)
        {
            activeMatch.DebitedAmount = tx.DebitedAmount;
            activeMatch.TollBoothName = tx.TollBoothName;
            activeMatch.VarianceAmount = tx.DebitedAmount - activeMatch.ExpectedAmount;
            activeMatch.UpdatedAtUtc = DateTime.UtcNow;
            activeMatch.UpdatedBy = request.User.Trim();
            await _dbContext.SaveChangesAsync(ct);
            return Result<IaveTollReconciliationItemLegacyDto>.Success(MapIaveReconciliationDto(activeMatch));
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<IaveTollReconciliationItemLegacyDto>.Success(new IaveTollReconciliationItemLegacyDto(
            0, tx.Id, tx.CompanyId, tx.TagNumber, tx.VehicleUnitNumber, tx.TripAssignmentId, string.Empty,
            tx.OperatorName ?? string.Empty, tx.TollBoothName, tx.CrossingDateTimeUtc, tx.DebitedAmount,
            0m, 0m, "PENDIENTE", false, 0m, tx.ReconciliationStatus));
    }

    public async Task<Result<bool>> CancelIaveCrossingReconciliationLegacyAsync(
        CancelIaveCrossingReconciliationRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var match = await _dbContext.IaveTollReconciliationMatchRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.MatchRecordId && !x.IsDeleted && x.Status != "CANCELADO", ct);

        if (match == null)
            return Result<bool>.Failure("Registro de conciliación IAVE no encontrado.");

        var tx = await _dbContext.IaveTagTransactions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == match.IaveTagTransactionId && !x.IsDeleted, ct);

        if (tx != null)
        {
            tx.ReconciliationStatus = "Pending";
            tx.TripAssignmentId = null;
            tx.UpdatedAtUtc = DateTime.UtcNow;
            tx.UpdatedBy = request.User.Trim();
        }

        match.Status = "CANCELADO";
        match.IsDeleted = true;
        match.DeletedAtUtc = DateTime.UtcNow;
        match.DeletedBy = request.User.Trim();
        match.UpdatedAtUtc = DateTime.UtcNow;
        match.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IaveAutoReconcileBatchSummaryDto>> AutoReconcileIaveCrossingsLegacyAsync(
        AutoReconcileIaveCrossingsRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var pendingQuery = _dbContext.IaveTagTransactions
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.ReconciliationStatus == "Pending");

        if (!string.IsNullOrWhiteSpace(request.TagNumber))
            pendingQuery = pendingQuery.Where(x => x.TagNumber == request.TagNumber.Trim());

        if (!string.IsNullOrWhiteSpace(request.VehicleUnitNumber))
            pendingQuery = pendingQuery.Where(x => x.VehicleUnitNumber == request.VehicleUnitNumber.Trim());

        var pendingCrossings = await pendingQuery.ToListAsync(ct);
        if (pendingCrossings.Count == 0)
            return Result<IaveAutoReconcileBatchSummaryDto>.Success(new IaveAutoReconcileBatchSummaryDto(0, 0, 0, new()));

        var units = await _dbContext.Units
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && !u.IsDeleted)
            .ToDictionaryAsync(u => u.EconomicNumber, u => u.Id, ct);

        var orders = await _dbContext.AssignmentOrders
            .AsNoTracking()
            .Include(o => o.Resources)
            .Include(o => o.Schedule)
            .Where(o => o.CompanyId == companyId && !o.IsDeleted && o.Resources != null && o.Schedule != null)
            .ToListAsync(ct);

        var booths = await _dbContext.TollBooths
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .ToListAsync(ct);

        var matches = new List<IaveTollReconciliationItemLegacyDto>();
        foreach (var tx in pendingCrossings)
        {
            if (!units.TryGetValue(tx.VehicleUnitNumber, out var unitId))
                continue;

            var matchedOrder = orders.FirstOrDefault(o =>
                o.Resources!.UnitId == unitId
                && tx.CrossingDateTimeUtc >= o.Schedule!.ScheduledDeparture.AddHours(-6)
                && tx.CrossingDateTimeUtc <= (o.Schedule!.ActualArrival ?? o.Schedule!.ScheduledArrival).AddHours(6));

            if (matchedOrder == null)
                continue;

            var booth = booths.FirstOrDefault(b => string.Equals(b.BoothName, tx.TollBoothName, StringComparison.OrdinalIgnoreCase));
            var expected = booth != null
                ? ResolveBoothTariffByAxles(booth, tx.AxlesDetected)
                : tx.DebitedAmount;

            var variance = tx.DebitedAmount - expected;
            if (Math.Abs(variance) > request.ToleranceAmount)
                continue;

            var match = new IaveTollReconciliationMatchRecord
            {
                CompanyId = companyId,
                IaveTagTransactionId = tx.Id,
                TagNumber = tx.TagNumber,
                VehicleUnitNumber = tx.VehicleUnitNumber,
                TripAssignmentId = matchedOrder.Id,
                TripFolio = matchedOrder.Folio,
                OperatorName = tx.OperatorName,
                TollBoothName = tx.TollBoothName,
                CrossingDateTimeUtc = tx.CrossingDateTimeUtc,
                DebitedAmount = tx.DebitedAmount,
                ExpectedAmount = expected,
                VarianceAmount = variance,
                ConciliationMode = "AUTO",
                ChargedToOperator = false,
                OperatorChargeAmount = 0m,
                Status = "CONCILIADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            tx.TripAssignmentId = matchedOrder.Id;
            tx.ReconciliationStatus = Math.Abs(variance) == 0m ? "Conciliated" : "MatchedWithVariance";
            tx.UpdatedAtUtc = DateTime.UtcNow;
            tx.UpdatedBy = request.User.Trim();

            _dbContext.IaveTollReconciliationMatchRecords.Add(match);
            matches.Add(MapIaveReconciliationDto(match));
        }

        if (matches.Count > 0)
            await _dbContext.SaveChangesAsync(ct);

        return Result<IaveAutoReconcileBatchSummaryDto>.Success(new IaveAutoReconcileBatchSummaryDto(
            pendingCrossings.Count,
            matches.Count,
            pendingCrossings.Count - matches.Count,
            matches));
    }

    private static decimal ResolveBoothTariffByAxles(TollBooth booth, int axles) => axles switch
    {
        <= 2 => booth.RateAxles2 > 0m ? booth.RateAxles2 : booth.RateAxles5,
        3 or 4 => booth.RateAxles3 > 0m ? booth.RateAxles3 : booth.RateAxles5,
        >= 6 => booth.RateAxles6 > 0m ? booth.RateAxles6 : booth.RateAxles5,
        _ => booth.RateAxles5
    };

    private static IaveTollReconciliationItemLegacyDto MapIaveReconciliationDto(IaveTollReconciliationMatchRecord x) => new(
        x.Id,
        x.IaveTagTransactionId,
        x.CompanyId,
        x.TagNumber,
        x.VehicleUnitNumber,
        x.TripAssignmentId,
        x.TripFolio,
        x.OperatorName ?? string.Empty,
        x.TollBoothName,
        x.CrossingDateTimeUtc,
        x.DebitedAmount,
        x.ExpectedAmount,
        x.VarianceAmount,
        x.ConciliationMode,
        x.ChargedToOperator,
        x.OperatorChargeAmount,
        x.Status);
}
