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

public partial class ExecutiveBiService
{
    public async Task<Result<VolumetricControlConfigLegacyDto>> GetVolumetricControlConfigLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VolumetricControlConfigLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var header = await _dbContext.VolumetricControlParameterRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId, ct);

        if (header is null)
        {
            return Result<VolumetricControlConfigLegacyDto>.Success(
                new VolumetricControlConfigLegacyDto(0, companyId, 0m, string.Empty, new List<VolumetricControlSatProductLegacyDto>()));
        }

        var products = await _dbContext.VolumetricControlSatProductRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.ParameterId == header.Id)
            .OrderBy(p => p.SatProductCode)
            .ToListAsync(ct);

        return Result<VolumetricControlConfigLegacyDto>.Success(new VolumetricControlConfigLegacyDto(
            header.Id,
            header.CompanyId,
            header.AverageUnitFreightCostPerKm,
            header.ContemplatedDestinationValue,
            products.Select(MapVolumetricProductToDto).ToList()));
    }

    public async Task<Result<VolumetricControlConfigLegacyDto>> SaveVolumetricControlHeaderLegacyAsync(
        SaveVolumetricControlHeaderLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveVolumetricControlHeaderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VolumetricControlConfigLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var header = await _dbContext.VolumetricControlParameterRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId, ct);

        if (header is null)
        {
            header = new VolumetricControlParameterRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.VolumetricControlParameterRecords.Add(header);
        }

        header.AverageUnitFreightCostPerKm = request.AverageUnitFreightCostPerKm;
        header.ContemplatedDestinationValue = request.ContemplatedDestinationValue.Trim();
        header.UpdatedByUser = actor;
        header.UpdatedBy = actor;
        header.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return await GetVolumetricControlConfigLegacyAsync(request.CompanyId, ct);
    }

    public async Task<Result<VolumetricControlSatProductLegacyDto>> AddVolumetricControlSatProductLegacyAsync(
        AddVolumetricControlSatProductLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new AddVolumetricControlSatProductLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VolumetricControlSatProductLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var headerExists = await _dbContext.VolumetricControlParameterRecords
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == request.CompanyId && r.Id == request.ParameterId, ct);
        if (!headerExists)
            return Result<VolumetricControlSatProductLegacyDto>.Failure("Parametro volumetrico no encontrado.", "PARAMETER_NOT_FOUND");

        var normalizedCode = request.SatProductCode.Trim().ToUpperInvariant();
        var duplicate = await _dbContext.VolumetricControlSatProductRecords
            .AsNoTracking()
            .AnyAsync(p => p.CompanyId == request.CompanyId
                && p.ParameterId == request.ParameterId
                && p.SatProductCode == normalizedCode, ct);

        if (duplicate)
            return Result<VolumetricControlSatProductLegacyDto>.Failure(
                "Este producto ya esta Registrado. Favor de revisar.",
                "DUPLICATE_SAT_PRODUCT");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new VolumetricControlSatProductRecord
        {
            CompanyId = request.CompanyId,
            ParameterId = request.ParameterId,
            SatProductCode = normalizedCode,
            ProductDescription = request.ProductDescription.Trim(),
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _dbContext.VolumetricControlSatProductRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<VolumetricControlSatProductLegacyDto>.Success(MapVolumetricProductToDto(entity));
    }

    public async Task<Result<bool>> DeleteVolumetricControlSatProductLegacyAsync(
        int companyId,
        int productId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || productId <= 0)
            return Result<bool>.Failure("CompanyId y ProductId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.VolumetricControlSatProductRecords
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == productId, ct);

        if (entity is null)
            return Result<bool>.Failure("Producto volumetrico no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<RemoteEngineCutLogSummaryLegacyDto>> QueryRemoteEngineCutLogsLegacyAsync(
        int companyId,
        int? protocolId = null,
        string? imei = null,
        string? actionType = null,
        string? dispatchStatus = null,
        string? search = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RemoteEngineCutLogSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.RemoteEngineCutDispatchLogs
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (protocolId.HasValue && protocolId.Value > 0)
            query = query.Where(r => r.ProtocolId == protocolId.Value);

        if (!string.IsNullOrWhiteSpace(imei))
        {
            var im = imei.Trim().ToUpperInvariant();
            query = query.Where(r => r.Imei != null && r.Imei.ToUpper().Contains(im));
        }

        if (!string.IsNullOrWhiteSpace(actionType))
        {
            var act = actionType.Trim().ToUpperInvariant();
            if (act != "TODOS" && act != "ALL")
                query = query.Where(r => r.ActionType != null && r.ActionType.ToUpper() == act);
        }

        if (!string.IsNullOrWhiteSpace(dispatchStatus))
        {
            var st = dispatchStatus.Trim().ToUpperInvariant();
            if (st != "TODOS" && st != "ALL")
                query = query.Where(r => r.DispatchStatus != null && r.DispatchStatus.ToUpper() == st);
        }

        if (startDateUtc.HasValue)
        {
            var s = startDateUtc.Value.Date;
            query = query.Where(r => r.PositionTimestampUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var eExclusive = endDateUtc.Value.Date.AddDays(1);
            query = query.Where(r => r.PositionTimestampUtc < eExclusive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(r =>
                (r.Imei != null && r.Imei.ToUpper().Contains(term))
                || (r.DeviceModel != null && r.DeviceModel.ToUpper().Contains(term))
                || (r.AuthorizedBy != null && r.AuthorizedBy.ToUpper().Contains(term))
                || (r.CommandText != null && r.CommandText.ToUpper().Contains(term))
                || (r.Notes != null && r.Notes.ToUpper().Contains(term)));
        }

        var rows = await query
            .OrderByDescending(r => r.PositionTimestampUtc)
            .ThenByDescending(r => r.Id)
            .ToListAsync(ct);

        var items = rows.Select(MapEngineCutLogToDto).ToList();
        var activateCount = items.Count(x => string.Equals(x.ActionType, "Activar", StringComparison.OrdinalIgnoreCase));
        var restoreCount = items.Count(x => string.Equals(x.ActionType, "Desactivar", StringComparison.OrdinalIgnoreCase));
        var maxSpeed = items.Count > 0 ? items.Max(x => x.SpeedKmH) : 0;

        return Result<RemoteEngineCutLogSummaryLegacyDto>.Success(
            new RemoteEngineCutLogSummaryLegacyDto(items.Count, activateCount, restoreCount, maxSpeed, items));
    }

    public async Task<Result<RemoteEngineCutLogItemLegacyDto>> GetRemoteEngineCutLogByIdLegacyAsync(
        int companyId,
        int recordId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<RemoteEngineCutLogItemLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _dbContext.RemoteEngineCutDispatchLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);

        return row is null
            ? Result<RemoteEngineCutLogItemLegacyDto>.Failure("Registro de bitacora de paro de motor no encontrado.", "NOT_FOUND")
            : Result<RemoteEngineCutLogItemLegacyDto>.Success(MapEngineCutLogToDto(row));
    }

    private static VolumetricControlSatProductLegacyDto MapVolumetricProductToDto(VolumetricControlSatProductRecord r) => new(
        r.Id, r.CompanyId, r.ParameterId, r.SatProductCode, r.ProductDescription);

    private static RemoteEngineCutLogItemLegacyDto MapEngineCutLogToDto(RemoteEngineCutDispatchLog r) => new(
        r.Id, r.CompanyId, r.ProtocolId, r.Imei, r.DeviceModel, r.DevicePhone, r.ActionType,
        r.CommandText, r.Voltage, r.GpsSignal, r.SpeedKmH, r.Latitude, r.Longitude,
        r.PositionTimestampUtc, r.AuthorizedBy, r.DispatchStatus, r.Notes, r.CreatedAtUtc);
}
