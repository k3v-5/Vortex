using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TollAudit;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TollAuditService
{
    #region Crossing Events & Reconciliation

    public async Task<Result<List<TollCrossingEventDto>>> ImportCrossingsAsync(ImportTollCrossingsCommand command, CancellationToken ct = default)
    {
        if (command == null || command.Crossings == null || command.Crossings.Count == 0)
            return Result<List<TollCrossingEventDto>>.Failure("No hay cruces para importar.");

        var policy = _policyProvider.GetPolicy<ITollAuditPolicy>(CurrentCompanyId);
        var importedEvents = new List<TollCrossingEvent>();
        var discrepancyAudits = new List<TollDiscrepancyAudit>();

        var booths = await _dbContext.ElectronicTollBooths
            .Where(b => b.IsActive)
            .ToListAsync(ct);

        var boothByCode = booths.ToDictionary(b => b.Code.ToUpperInvariant(), b => b);

        int counter = await _dbContext.TollCrossingEvents.CountAsync(ct) + 1;

        foreach (var item in command.Crossings)
        {
            string folio = $"CRU-{DateTime.UtcNow:yyyyMMdd}-{counter:D4}";
            counter++;

            ElectronicTollBooth? matchedBooth = null;
            if (!string.IsNullOrWhiteSpace(item.BoothCode) && boothByCode.TryGetValue(item.BoothCode.Trim().ToUpperInvariant(), out var b))
            {
                matchedBooth = b;
            }
            else if (!string.IsNullOrWhiteSpace(item.BoothName))
            {
                matchedBooth = booths.FirstOrDefault(x => x.Name.Contains(item.BoothName, StringComparison.OrdinalIgnoreCase));
            }

            int authorizedAxles = 5; 
            if (!string.IsNullOrWhiteSpace(item.BilledAxleClass) && int.TryParse(item.BilledAxleClass.Replace("C", "").Trim(), out int parsedAxles) && parsedAxles > 0)
            {
                authorizedAxles = 5; 
            }

            var crossing = new TollCrossingEvent
            {
                CompanyId = CurrentCompanyId,
                CrossingFolio = folio,
                TagNumber = item.TagNumber.Trim(),
                EconomicNumber = item.EconomicNumber.Trim(),
                CrossingDateTimeUtc = item.CrossingDateTimeUtc,
                BoothId = matchedBooth?.Id,
                BoothCode = matchedBooth?.Code ?? item.BoothCode ?? string.Empty,
                BoothName = matchedBooth?.Name ?? item.BoothName ?? string.Empty,
                LaneNumber = item.LaneNumber?.Trim() ?? string.Empty,
                BilledAxleClass = item.BilledAxleClass?.Trim() ?? "C5",
                AuthorizedAxleClass = "C5",
                ChargedAmount = item.ChargedAmount,
                Status = TollCrossingStatus.Pending,
                VerificationSource = command.VerificationSource,
                GpsVerificationStatus = GpsVerificationStatus.Matched
            };

            var valRes = policy.ValidateCrossing(crossing, matchedBooth, authorizedAxles);
            if (!valRes.IsSuccess)
            {
                crossing.Status = TollCrossingStatus.InClarification;
                crossing.Comments = valRes.Error;
            }

            var auditRes = policy.AuditCrossingDiscrepancy(crossing, matchedBooth, authorizedAxles);
            if (auditRes.IsSuccess && auditRes.Value != null)
            {
                var audit = auditRes.Value;
                if (audit.DiscrepancyType == TollDiscrepancyType.AxleMismatch)
                    crossing.Status = TollCrossingStatus.DiscrepancyAxles;
                else if (audit.DiscrepancyType == TollDiscrepancyType.UnauthorizedBooth)
                    crossing.Status = TollCrossingStatus.UnauthorizedCrossing;

                discrepancyAudits.Add(audit);
            }

            crossing.AuditSignatureSha256 = ComputeSha256($"{crossing.CrossingFolio}|{crossing.TagNumber}|{crossing.ChargedAmount}|{crossing.CrossingDateTimeUtc:O}");
            importedEvents.Add(crossing);
        }

        _dbContext.TollCrossingEvents.AddRange(importedEvents);
        if (discrepancyAudits.Count > 0)
        {
            _dbContext.TollDiscrepancyAudits.AddRange(discrepancyAudits);
        }

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Importados {Count} cruces de casetas de peaje con {Discrepancies} discrepancias detectadas.", importedEvents.Count, discrepancyAudits.Count);

        var dtos = importedEvents.Select(MapToCrossingDto).ToList();
        return Result<List<TollCrossingEventDto>>.Success(dtos);
    }

    public async Task<Result<List<TollCrossingEventDto>>> GetCrossingsAsync(TollCrossingStatus? status = null, string? economicNumber = null, CancellationToken ct = default)
    {
        var query = _dbContext.TollCrossingEvents.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(economicNumber))
            query = query.Where(c => c.EconomicNumber.Contains(economicNumber.Trim()));

        var list = await query
            .OrderByDescending(c => c.CrossingDateTimeUtc)
            .Take(200)
            .ToListAsync(ct);

        return Result<List<TollCrossingEventDto>>.Success(list.Select(MapToCrossingDto).ToList());
    }

    public async Task<Result<TollCrossingEventDto>> ReconcileCrossingAsync(ReconcileTollCrossingCommand command, CancellationToken ct = default)
    {
        if (command == null)
            return Result<TollCrossingEventDto>.Failure("El comando de conciliación no puede ser nulo.");

        var crossing = await _dbContext.TollCrossingEvents.FirstOrDefaultAsync(c => c.Id == command.CrossingId, ct);
        if (crossing == null)
            return Result<TollCrossingEventDto>.Failure($"No se encontró el cruce con ID {command.CrossingId}.");

        crossing.TripAssignmentId = command.TripAssignmentId;
        crossing.TripFolio = command.TripFolio.Trim();
        crossing.DriverId = command.DriverId;
        crossing.DriverName = command.DriverName.Trim();
        crossing.AuthorizedAxleClass = command.AuthorizedAxleClass?.Trim() ?? "C5";
        crossing.GpsVerificationStatus = command.GpsStatus;
        crossing.ReconciliationDateUtc = DateTime.UtcNow;
        crossing.ReconciledBy = "USER_SESSION";
        crossing.Status = TollCrossingStatus.Reconciled;
        crossing.Comments = command.Notes?.Trim() ?? string.Empty;

        var booth = crossing.BoothId.HasValue ? await _dbContext.ElectronicTollBooths.FindAsync(new object[] { crossing.BoothId.Value }, ct) : null;
        var policy = _policyProvider.GetPolicy<ITollAuditPolicy>(CurrentCompanyId);
        int authorizedAxles = 5;
        if (int.TryParse(crossing.AuthorizedAxleClass.Replace("C", ""), out int ax))
            authorizedAxles = ax;

        var auditRes = policy.AuditCrossingDiscrepancy(crossing, booth, authorizedAxles);
        if (auditRes.IsSuccess && auditRes.Value != null)
        {
            var audit = auditRes.Value;
            audit.CrossingEventId = crossing.Id;
            _dbContext.TollDiscrepancyAudits.Add(audit);

            if (audit.Resolution == TollDiscrepancyResolution.OperatorDeduction)
                crossing.Status = TollCrossingStatus.DeductedFromDriver;
        }

        crossing.AuditSignatureSha256 = ComputeSha256($"{crossing.CrossingFolio}|{crossing.TagNumber}|{crossing.ChargedAmount}|{crossing.Status}|{DateTime.UtcNow:O}");

        await _dbContext.SaveChangesAsync(ct);
        return Result<TollCrossingEventDto>.Success(MapToCrossingDto(crossing));
    }

    #endregion

    #region Discrepancies & Audit

    public async Task<Result<List<TollDiscrepancyAuditDto>>> GetDiscrepanciesAsync(TollDiscrepancyResolution? resolution = null, CancellationToken ct = default)
    {
        var query = _dbContext.TollDiscrepancyAudits.AsNoTracking().AsQueryable();

        if (resolution.HasValue)
            query = query.Where(d => d.Resolution == resolution.Value);

        var list = await query
            .OrderByDescending(d => d.CreatedAtUtc)
            .ToListAsync(ct);

        var dtos = list.Select(d => new TollDiscrepancyAuditDto(
            d.Id,
            d.CompanyId,
            d.CrossingEventId,
            d.CrossingFolio,
            d.DiscrepancyType,
            d.ExpectedValue,
            d.BilledValue,
            d.FinancialImpact,
            d.OperatorId,
            d.OperatorName,
            d.SubcontractorCarrierId,
            d.CarrierName,
            d.Resolution,
            d.ResolvedBy,
            d.ResolvedAtUtc,
            d.SettlementFolio,
            d.Notes
        )).ToList();

        return Result<List<TollDiscrepancyAuditDto>>.Success(dtos);
    }

    public async Task<Result<TollDiscrepancyAuditDto>> ResolveDiscrepancyAsync(ResolveDiscrepancyCommand command, CancellationToken ct = default)
    {
        if (command == null)
            return Result<TollDiscrepancyAuditDto>.Failure("El comando de resolución no puede ser nulo.");

        var discrepancy = await _dbContext.TollDiscrepancyAudits.FirstOrDefaultAsync(d => d.Id == command.DiscrepancyId, ct);
        if (discrepancy == null)
            return Result<TollDiscrepancyAuditDto>.Failure($"No se encontró la discrepancia con ID {command.DiscrepancyId}.");

        discrepancy.Resolution = command.Resolution;
        discrepancy.ResolvedBy = "USER_SESSION";
        discrepancy.ResolvedAtUtc = DateTime.UtcNow;
        discrepancy.SettlementFolio = command.SettlementFolio?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(command.Notes))
            discrepancy.Notes += $" | Resuelto: {command.Notes.Trim()}";

        var crossing = await _dbContext.TollCrossingEvents.FirstOrDefaultAsync(c => c.Id == discrepancy.CrossingEventId, ct);
        if (crossing != null)
        {
            if (command.Resolution == TollDiscrepancyResolution.OperatorDeduction)
                crossing.Status = TollCrossingStatus.DeductedFromDriver;
            else if (command.Resolution == TollDiscrepancyResolution.CarrierDeduction)
                crossing.Status = TollCrossingStatus.DeductedFromSubcontractor;
            else if (command.Resolution == TollDiscrepancyResolution.CompanyAbsorbed)
                crossing.Status = TollCrossingStatus.Reconciled;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<TollDiscrepancyAuditDto>.Success(new TollDiscrepancyAuditDto(
            discrepancy.Id,
            discrepancy.CompanyId,
            discrepancy.CrossingEventId,
            discrepancy.CrossingFolio,
            discrepancy.DiscrepancyType,
            discrepancy.ExpectedValue,
            discrepancy.BilledValue,
            discrepancy.FinancialImpact,
            discrepancy.OperatorId,
            discrepancy.OperatorName,
            discrepancy.SubcontractorCarrierId,
            discrepancy.CarrierName,
            discrepancy.Resolution,
            discrepancy.ResolvedBy,
            discrepancy.ResolvedAtUtc,
            discrepancy.SettlementFolio,
            discrepancy.Notes
        ));
    }

    #endregion
}
