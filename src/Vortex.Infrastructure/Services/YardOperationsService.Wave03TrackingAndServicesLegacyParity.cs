using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsService
{
    public async Task<Result<YardMovementsTrackingReportWave03Dto>> QueryYardMovementsTrackingWave03Async(
        int companyId,
        string? status = null,
        string? trailerSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardMovementsTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.InternalYardHostlerMovementRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status.Trim());

        if (!string.IsNullOrWhiteSpace(trailerSearch))
        {
            var term = trailerSearch.Trim();
            query = query.Where(r => r.TrailerOrContainerCode.Contains(term) || r.Folio.Contains(term));
        }

        var items = await query
            .OrderByDescending(r => r.RequestedAtUtc)
            .Select(r => new YardMovementTrackingItemWave03Dto(
                r.Id,
                r.Folio,
                r.YardName,
                r.TrailerOrContainerCode,
                r.OriginSpot,
                r.DestinationSpot,
                r.HostlerUnitCode,
                r.MovementType,
                r.RequestedAtUtc,
                r.Status))
            .ToListAsync(ct);

        return Result<YardMovementsTrackingReportWave03Dto>.Success(
            new YardMovementsTrackingReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<UpdateTrackingTrailerWave03Response>> UpdateYardMovementTrailerWave03Async(
        int companyId,
        int recordId,
        UpdateTrackingTrailerWave03Request request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.TrailerCode))
            return Result<UpdateTrackingTrailerWave03Response>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "VALIDATION_ERROR");

        var rec = await _context.InternalYardHostlerMovementRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == recordId, ct);

        if (rec is null)
            return Result<UpdateTrackingTrailerWave03Response>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "NOT_FOUND");

        rec.TrailerOrContainerCode = request.TrailerCode.Trim();
        rec.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        rec.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<UpdateTrackingTrailerWave03Response>.Success(
            new UpdateTrackingTrailerWave03Response(rec.Id, rec.TrailerOrContainerCode, "Se actualizó el remolque correctamente."));
    }

    public async Task<Result<TransferMovementsTrackingReportWave03Dto>> QueryTransferMovementsTrackingWave03Async(
        int companyId,
        string? status = null,
        string? trailerSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TransferMovementsTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.InternationalTransferMovementLegRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.SegmentStatus == status.Trim());

        if (!string.IsNullOrWhiteSpace(trailerSearch))
        {
            var term = trailerSearch.Trim();
            query = query.Where(r => r.Trailer1Code.Contains(term) || r.Trailer2Code.Contains(term));
        }

        var items = await query
            .OrderByDescending(r => r.AssignedAtUtc)
            .Select(r => new TransferMovementTrackingItemWave03Dto(
                r.Id,
                r.OrderId,
                r.Trailer1Code,
                r.Trailer2Code,
                r.OriginLocalityName,
                r.DestinationLocalityName,
                r.SegmentDescription,
                r.SegmentStatus,
                r.AssignedAtUtc))
            .ToListAsync(ct);

        return Result<TransferMovementsTrackingReportWave03Dto>.Success(
            new TransferMovementsTrackingReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<UpdateTrackingTrailerWave03Response>> UpdateTransferMovementTrailerWave03Async(
        int companyId,
        int recordId,
        UpdateTrackingTrailerWave03Request request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.TrailerCode))
            return Result<UpdateTrackingTrailerWave03Response>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "VALIDATION_ERROR");

        var rec = await _context.InternationalTransferMovementLegRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);

        if (rec is null)
            return Result<UpdateTrackingTrailerWave03Response>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "NOT_FOUND");

        rec.Trailer1Code = request.TrailerCode.Trim();
        if (!string.IsNullOrWhiteSpace(request.SecondaryTrailerCode))
            rec.Trailer2Code = request.SecondaryTrailerCode.Trim();
        rec.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<UpdateTrackingTrailerWave03Response>.Success(
            new UpdateTrackingTrailerWave03Response(rec.Id, rec.Trailer1Code, "Se actualizó el remolque correctamente."));
    }

    public async Task<Result<ServiceRequestsTrackingReportWave03Dto>> QueryServiceRequestsTrackingWave03Async(
        int companyId,
        string? unitSearch = null,
        string? alertLevel = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ServiceRequestsTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.YardServiceMonitorLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitSearch))
        {
            var term = unitSearch.Trim();
            query = query.Where(r => r.UnitEconomicNumber.Contains(term) || r.ServiceCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(alertLevel))
            query = query.Where(r => r.AlertLevel == alertLevel.Trim());

        var items = await query
            .OrderByDescending(r => r.ExecutionDateUtc)
            .Select(r => new ServiceRequestTrackingItemWave03Dto(
                r.Id,
                r.YardName,
                r.UnitEconomicNumber,
                r.ServiceCode,
                r.ServiceTypeName,
                r.OperatorName,
                r.TotalCost,
                r.AlertLevel,
                r.ExecutionDateUtc))
            .ToListAsync(ct);

        return Result<ServiceRequestsTrackingReportWave03Dto>.Success(
            new ServiceRequestsTrackingReportWave03Dto(companyId, items.Count, items.Sum(i => i.TotalCost), items));
    }

    public async Task<Result<UpdateTrackingTrailerWave03Response>> UpdateServiceRequestTrailerWave03Async(
        int companyId,
        int recordId,
        UpdateTrackingTrailerWave03Request request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.TrailerCode))
            return Result<UpdateTrackingTrailerWave03Response>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "VALIDATION_ERROR");

        var rec = await _context.YardServiceMonitorLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);

        if (rec is null)
            return Result<UpdateTrackingTrailerWave03Response>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "NOT_FOUND");

        rec.UnitEconomicNumber = request.TrailerCode.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<UpdateTrackingTrailerWave03Response>.Success(
            new UpdateTrackingTrailerWave03Response(rec.Id, rec.UnitEconomicNumber, "Se actualizó el remolque correctamente."));
    }
}
