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

public partial class FleetMasterService
{
    public async Task<Result<List<MyScaniaInfoFetchQueueRowLegacyDto>>> QueryMyScaniaInfoFetchQueueLegacyAsync(
        int companyId,
        string? scaniaUnitId = null,
        string? unitEconomicNumber = null,
        string? vin = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<MyScaniaInfoFetchQueueRowLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwObtencionInformacionMyScania.aspx.cs strips commas from ID, Unidad, and VIN filters.
        var cleanId = scaniaUnitId?.Replace(",", string.Empty).Trim().ToUpperInvariant();
        var cleanUnit = unitEconomicNumber?.Replace(",", string.Empty).Trim().ToUpperInvariant();
        var cleanVin = vin?.Replace(",", string.Empty).Trim().ToUpperInvariant();

        var query = _context.MyScaniaInfoFetchQueueRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrEmpty(cleanId))
            query = query.Where(x => x.ScaniaUnitId.ToUpper().Contains(cleanId));
        if (!string.IsNullOrEmpty(cleanUnit))
            query = query.Where(x => x.UnitEconomicNumber.ToUpper().Contains(cleanUnit));
        if (!string.IsNullOrEmpty(cleanVin))
            query = query.Where(x => x.Vin.ToUpper().Contains(cleanVin));

        var rows = await query.OrderBy(x => x.UnitEconomicNumber).ToListAsync(ct);
        return Result<List<MyScaniaInfoFetchQueueRowLegacyDto>>.Success(rows.Select(MapScaniaQueueDto).ToList());
    }

    public async Task<Result<MyScaniaInfoFetchQueueRowLegacyDto>> SaveMyScaniaUnitQueueLegacyAsync(
        SaveMyScaniaUnitQueueLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveMyScaniaUnitQueueLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<MyScaniaInfoFetchQueueRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var vinNorm = request.Vin.Trim().ToUpperInvariant();

        var entity = await _context.MyScaniaInfoFetchQueueRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Vin == vinNorm, ct);

        if (entity == null)
        {
            entity = new MyScaniaInfoFetchQueueRecord
            {
                CompanyId = request.CompanyId,
                ScaniaUnitId = request.ScaniaUnitId.Trim(),
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                Vin = vinNorm,
                QueueStatus = "DISPONIBLE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.MyScaniaInfoFetchQueueRecords.Add(entity);
        }
        else
        {
            entity.ScaniaUnitId = request.ScaniaUnitId.Trim();
            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<MyScaniaInfoFetchQueueRowLegacyDto>.Success(MapScaniaQueueDto(entity));
    }

    public async Task<Result<SubmitMyScaniaFetchResultLegacyDto>> SubmitMyScaniaInfoFetchLegacyAsync(
        SubmitMyScaniaFetchLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SubmitMyScaniaFetchResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (!request.StartDateUtc.HasValue || !request.EndDateUtc.HasValue)
            return Result<SubmitMyScaniaFetchResultLegacyDto>.Failure("Es necesario capturar el rango de Fechas", "MISSING_DATE_RANGE");

        var start = request.StartDateUtc.Value.Date;
        var end = request.EndDateUtc.Value.Date;
        if (start > end)
            return Result<SubmitMyScaniaFetchResultLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        if (request.RecordIds == null || request.RecordIds.Count == 0)
            return Result<SubmitMyScaniaFetchResultLegacyDto>.Failure("Debes seleccionar al menos una unidad", "EMPTY_VIN_SELECTION");

        var distinctIds = request.RecordIds.Distinct().ToList();
        var targets = await _context.MyScaniaInfoFetchQueueRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (targets.Count == 0)
            return Result<SubmitMyScaniaFetchResultLegacyDto>.Failure("No se encontraron unidades seleccionadas.", "NOT_FOUND");

        var token = $"SCANIA-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var insertedVins = new List<string>();
        var rejectedVins = new List<string>();

        foreach (var item in targets)
        {
            if (item.QueueStatus == "SOLICITADO" && item.StartDateUtc == start && item.EndDateUtc == end)
            {
                item.RejectionReason = "Solicitud duplicada para la misma ventana de fechas.";
                rejectedVins.Add(item.Vin);
                continue;
            }

            item.StartDateUtc = start;
            item.EndDateUtc = end;
            item.QueueStatus = "SOLICITADO";
            item.RequestedByUser = actor;
            item.RequestedAtUtc = DateTime.UtcNow;
            item.BatchToken = token;
            item.RejectionReason = null;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
            insertedVins.Add(item.Vin);
        }

        await _context.SaveChangesAsync(ct);

        return Result<SubmitMyScaniaFetchResultLegacyDto>.Success(new SubmitMyScaniaFetchResultLegacyDto(
            insertedVins.Count,
            rejectedVins.Count,
            string.Join(",", insertedVins),
            string.Join(",", rejectedVins),
            token,
            targets.Select(MapScaniaQueueDto).ToList()));
    }

    private static MyScaniaInfoFetchQueueRowLegacyDto MapScaniaQueueDto(MyScaniaInfoFetchQueueRecord e) =>
        new(e.Id, e.CompanyId, e.ScaniaUnitId, e.UnitEconomicNumber, e.Vin, e.StartDateUtc, e.EndDateUtc,
            e.QueueStatus, e.RequestedByUser, e.RequestedAtUtc, e.BatchToken, e.TotalRecordsFetched, e.RejectionReason);
}
