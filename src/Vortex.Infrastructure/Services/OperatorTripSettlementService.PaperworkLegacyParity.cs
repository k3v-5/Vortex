using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OperatorTripSettlementService
{
    public async Task<Result<PendingPaperworkBoardLegacyDto>> ListPendingPaperworkLegacyAsync(
        int companyId,
        string? operador = null,
        string? unidad = null,
        bool soloPendientes = false,
        DateTime? referenceDate = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<PendingPaperworkBoardLegacyDto>.Failure("Empresa requerida.");

        var refDate = referenceDate ?? DateTime.UtcNow;
        var boardWeek = GetIso8601WeekNumber(refDate);

        var query = _dbContext.OperatorTripSettlementDocumentHolds
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(h => h.OperatorTripSettlement!)
                .ThenInclude(s => s.Lines)
            .Where(h =>
                h.CompanyId == companyId &&
                !h.IsDeleted &&
                h.OperatorTripSettlement != null &&
                !h.OperatorTripSettlement.IsDeleted);

        if (!string.IsNullOrWhiteSpace(operador))
        {
            var opTerm = operador.Trim().ToUpperInvariant();
            query = query.Where(h => h.OperatorTripSettlement!.OperatorName.ToUpper().Contains(opTerm));
        }

        if (!string.IsNullOrWhiteSpace(unidad))
        {
            var unitTerm = unidad.Trim().ToUpperInvariant();
            query = query.Where(h => h.OperatorTripSettlement!.TractorEconomicNumber.ToUpper().Contains(unitTerm));
        }

        if (soloPendientes)
            query = query.Where(h => !h.IsReleased);

        var holds = await query
            .OrderBy(h => h.OperatorTripSettlement!.OperatorName)
            .ThenBy(h => h.OperatorTripSettlement!.TractorEconomicNumber)
            .ThenBy(h => h.TripFolio)
            .ToListAsync(cancellationToken);

        var groups = holds
            .GroupBy(h => new
            {
                Operador = h.OperatorTripSettlement!.OperatorName,
                Unidad = h.OperatorTripSettlement!.TractorEconomicNumber
            })
            .OrderBy(g => g.Key.Operador)
            .ThenBy(g => g.Key.Unidad)
            .Select(g =>
            {
                var rows = g.Select(h =>
                {
                    var s = h.OperatorTripSettlement!;
                    var line = s.Lines.FirstOrDefault(l => !l.IsDeleted && l.TripFolio == h.TripFolio)
                        ?? s.Lines.FirstOrDefault(l => !l.IsDeleted);

                    return new PendingPaperworkTripLegacyDto(
                        h.Id,
                        h.CompanyId,
                        h.OperatorTripSettlementId,
                        s.SettlementFolio,
                        h.TripFolio,
                        line?.OriginLocation ?? "N/D",
                        line?.DestinationLocation ?? "N/D",
                        h.RetentionAmount,
                        h.IsReleased ? "SI" : "NO",
                        h.DocumentType,
                        h.DocumentDescription,
                        GetIso8601WeekNumber(s.SettlementDateUtc),
                        s.SettlementDateUtc);
                }).ToList();

                return new PendingPaperworkGroupLegacyDto(
                    g.Key.Operador,
                    g.Key.Unidad,
                    rows.Sum(r => r.Subtotal),
                    rows.Count,
                    rows);
            })
            .ToList();

        return Result<PendingPaperworkBoardLegacyDto>.Success(new PendingPaperworkBoardLegacyDto(
            companyId,
            boardWeek,
            groups.Sum(g => g.Importe),
            groups.Sum(g => g.Total),
            groups));
    }

    public async Task<Result<PendingPaperworkTripLegacyDto>> SavePendingPaperworkHoldLegacyAsync(
        SavePendingPaperworkHoldLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<PendingPaperworkTripLegacyDto>.Failure("Empresa requerida.");

        if (request.WithheldAmount < 0)
            return Result<PendingPaperworkTripLegacyDto>.Failure("El importe retenido no puede ser negativo.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        OperatorTripSettlementDocumentHold hold;
        OperatorTripSettlement settlement;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.OperatorTripSettlementDocumentHolds
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(
                    h => h.CompanyId == request.CompanyId && h.Id == request.Id.Value && !h.IsDeleted,
                    cancellationToken);

            if (existing == null)
                return Result<PendingPaperworkTripLegacyDto>.Failure("No se encontró la retención de papelería solicitada.");

            settlement = (await _dbContext.OperatorTripSettlements
                .IgnoreQueryFilters()
                .Include(s => s.Lines)
                .FirstOrDefaultAsync(
                    s => s.CompanyId == request.CompanyId && s.Id == existing.OperatorTripSettlementId && !s.IsDeleted,
                    cancellationToken))!;

            if (!string.IsNullOrWhiteSpace(request.TripFolio))
                existing.TripFolio = request.TripFolio.Trim();
            if (!string.IsNullOrWhiteSpace(request.MissingDocumentCode))
                existing.DocumentType = request.MissingDocumentCode.Trim();
            if (!string.IsNullOrWhiteSpace(request.HoldReason))
                existing.DocumentDescription = request.HoldReason.Trim();

            existing.RetentionAmount = request.WithheldAmount;
            existing.ReasonOrNotes = request.ReleaseNotes?.Trim() ?? existing.ReasonOrNotes;
            ApplyPaperworkReleaseState(existing, request.Liberado, actor, now);
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;
            hold = existing;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.TripFolio))
                return Result<PendingPaperworkTripLegacyDto>.Failure("El folio de viaje es requerido.");

            var resolved = await ResolveSettlementForPaperworkAsync(request, cancellationToken);
            if (resolved == null)
                return Result<PendingPaperworkTripLegacyDto>.Failure(
                    "No existe liquidación de operador activa para asociar la retención de papelería.");

            settlement = resolved;
            var tripFolio = request.TripFolio.Trim();
            var matchedLine = settlement.Lines.FirstOrDefault(l => !l.IsDeleted && l.TripFolio == tripFolio);

            hold = new OperatorTripSettlementDocumentHold
            {
                CompanyId = request.CompanyId,
                OperatorTripSettlementId = settlement.Id,
                TripAssignmentOrderId = matchedLine?.TripAssignmentOrderId ?? 0,
                TripFolio = tripFolio,
                DocumentType = string.IsNullOrWhiteSpace(request.MissingDocumentCode)
                    ? "POD_FIRMADO"
                    : request.MissingDocumentCode.Trim(),
                DocumentDescription = string.IsNullOrWhiteSpace(request.HoldReason)
                    ? "Papelería pendiente de entrega"
                    : request.HoldReason.Trim(),
                RetentionAmount = request.WithheldAmount,
                ReasonOrNotes = request.ReleaseNotes?.Trim(),
                CreatedBy = actor,
                CreatedAtUtc = now
            };

            ApplyPaperworkReleaseState(hold, request.Liberado, actor, now);
            await _dbContext.OperatorTripSettlementDocumentHolds.AddAsync(hold, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await SyncSettlementHoldCountersAsync(settlement, actor, cancellationToken);

        var line = settlement.Lines.FirstOrDefault(l => !l.IsDeleted && l.TripFolio == hold.TripFolio)
            ?? settlement.Lines.FirstOrDefault(l => !l.IsDeleted);

        return Result<PendingPaperworkTripLegacyDto>.Success(new PendingPaperworkTripLegacyDto(
            hold.Id,
            hold.CompanyId,
            hold.OperatorTripSettlementId,
            settlement.SettlementFolio,
            hold.TripFolio,
            line?.OriginLocation ?? "N/D",
            line?.DestinationLocation ?? "N/D",
            hold.RetentionAmount,
            hold.IsReleased ? "SI" : "NO",
            hold.DocumentType,
            hold.DocumentDescription,
            GetIso8601WeekNumber(settlement.SettlementDateUtc),
            settlement.SettlementDateUtc));
    }

    public async Task<Result<string>> DeletePendingPaperworkHoldLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var hold = await _dbContext.OperatorTripSettlementDocumentHolds
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(h => h.CompanyId == companyId && h.Id == id && !h.IsDeleted, cancellationToken);

        if (hold == null)
            return Result<string>.Failure("No se encontró la retención de papelería a eliminar.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        hold.IsDeleted = true;
        hold.DeletedBy = actor;
        hold.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var settlement = await _dbContext.OperatorTripSettlements
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == hold.OperatorTripSettlementId && !s.IsDeleted, cancellationToken);

        if (settlement != null)
            await SyncSettlementHoldCountersAsync(settlement, actor, cancellationToken);

        return Result<string>.Success("Retención de papelería eliminada correctamente.");
    }

    private async Task<OperatorTripSettlement?> ResolveSettlementForPaperworkAsync(
        SavePendingPaperworkHoldLegacyRequest request,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.OperatorTripSettlements
            .IgnoreQueryFilters()
            .Include(s => s.Lines)
            .Where(s => s.CompanyId == request.CompanyId && !s.IsDeleted);

        if (request.OperatorTripSettlementId is > 0)
            return await query.FirstOrDefaultAsync(s => s.Id == request.OperatorTripSettlementId.Value, cancellationToken);

        if (!string.IsNullOrWhiteSpace(request.SettlementFolio))
        {
            var folio = request.SettlementFolio.Trim();
            return await query.FirstOrDefaultAsync(s => s.SettlementFolio == folio, cancellationToken);
        }

        var tripFolio = request.TripFolio.Trim();
        return await query.FirstOrDefaultAsync(s => s.Lines.Any(l => !l.IsDeleted && l.TripFolio == tripFolio), cancellationToken);
    }

    private static void ApplyPaperworkReleaseState(
        OperatorTripSettlementDocumentHold hold,
        bool liberado,
        string actor,
        DateTime now)
    {
        hold.IsReleased = liberado;
        hold.IsDelivered = liberado;
        if (liberado)
        {
            hold.ReleasedBy ??= actor;
            hold.ReleaseDateUtc ??= now;
            hold.ReceivedBy ??= actor;
            hold.DeliveredDateUtc ??= now;
        }
        else
        {
            hold.ReleasedBy = null;
            hold.ReleaseDateUtc = null;
        }
    }

    private async Task SyncSettlementHoldCountersAsync(
        OperatorTripSettlement settlement,
        string actor,
        CancellationToken cancellationToken)
    {
        var pendingCount = await _dbContext.OperatorTripSettlementDocumentHolds
            .IgnoreQueryFilters()
            .CountAsync(
                h => h.CompanyId == settlement.CompanyId &&
                     h.OperatorTripSettlementId == settlement.Id &&
                     !h.IsDeleted &&
                     !h.IsReleased,
                cancellationToken);

        settlement.PendingDocumentHoldCount = pendingCount;
        settlement.HasDocumentHold = pendingCount > 0;
        settlement.UpdatedBy = actor;
        settlement.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static int GetIso8601WeekNumber(DateTime date) =>
        CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(
            date,
            CalendarWeekRule.FirstFourDayWeek,
            DayOfWeek.Monday);
}
