using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FuelDiesel.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<SelfConsumptionTanksBrowserWave04ResponseDto>> GetSelfConsumptionTanksBrowserWave04Async(
        int companyId, string? fuelType = null, string? status = null, CancellationToken ct = default)
    {
        var query = _context.FuelStorageTanks.AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);
        if (!string.IsNullOrWhiteSpace(fuelType))
            query = query.Where(t => t.FuelType.ToUpper() == fuelType.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status.ToUpper() == status.Trim().ToUpper());

        var rows = await query.OrderBy(t => t.TankCode).Take(300)
            .Select(t => new SelfConsumptionTankRowWave04Dto(
                t.Id, t.TankCode, t.TankName, t.YardLocationName, t.FuelType,
                t.TotalCapacityLiters, t.CurrentVolumeLiters, t.SafetyMinimumLiters, t.Status))
            .ToListAsync(ct);

        return Result<SelfConsumptionTanksBrowserWave04ResponseDto>.Success(
            new SelfConsumptionTanksBrowserWave04ResponseDto(rows.Count, rows.Sum(r => r.CurrentVolumeLiters), rows));
    }

    public async Task<Result<UreaWarehouseTransferResultWave04Dto>> TransferUreaWarehouseLitersWave04Async(
        int companyId, UreaWarehouseTransferWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.Liters <= 0m)
            return Result<UreaWarehouseTransferResultWave04Dto>.Failure("Debe seleccionar al menos un litro para poder hacer el traspaso entre almacenes");
        if (!request.TransferDateUtc.HasValue || request.TransferDateUtc.Value.Year < 2000)
            return Result<UreaWarehouseTransferResultWave04Dto>.Failure("Debe seleccionar una fecha valida para el traspaso");

        var source = await _context.FuelStorageTanks
            .FirstOrDefaultAsync(t => t.Id == request.SourceTankId && t.CompanyId == companyId && !t.IsDeleted, ct);
        var dest = await _context.FuelStorageTanks
            .FirstOrDefaultAsync(t => t.Id == request.DestinationTankId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (source is null || dest is null || source.Id == dest.Id)
            return Result<UreaWarehouseTransferResultWave04Dto>.Failure("Tanques de origen y destino inválidos.");

        if (request.Liters > source.CurrentVolumeLiters)
            return Result<UreaWarehouseTransferResultWave04Dto>.Failure("El traspaso de litros sobre pasa los litros en almacen por favor verifiquelo e intentelo de nuevo.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        source.CurrentVolumeLiters -= request.Liters;
        source.UpdatedAtUtc = now;
        source.UpdatedBy = actor;
        dest.CurrentVolumeLiters += request.Liters;
        dest.UpdatedAtUtc = now;
        dest.UpdatedBy = actor;

        var record = new SelfConsumptionFuelTransferRequestRecord
        {
            CompanyId = companyId,
            RequestFolio = $"UREA-{now:yyyyMMddHHmmssfff}",
            SourceWarehouseId = source.YardLocationId > 0 ? source.YardLocationId : source.Id,
            DestinationWarehouseId = dest.YardLocationId > 0 ? dest.YardLocationId : dest.Id,
            DestinationWarehouseName = dest.TankName,
            RequestedLiters = request.Liters,
            ConfirmedLiters = request.Liters,
            RequestDateUtc = request.TransferDateUtc.Value,
            ConfirmedDateUtc = now,
            Status = "CONFIRMADO",
            ProcessedBy = actor,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.SelfConsumptionFuelTransferRequestRecords.Add(record);
        await _dbSaveAsync(ct);

        return Result<UreaWarehouseTransferResultWave04Dto>.Success(new UreaWarehouseTransferResultWave04Dto(
            record.Id, record.RequestFolio, request.Liters, source.CurrentVolumeLiters, dest.CurrentVolumeLiters, "Traspaso de urea generado correctamente."));
    }

    private Task<int> _dbSaveAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

    public async Task<Result<IReadOnlyList<SelfConsumptionFuelTransferRowWave04Dto>>> GetSelfConsumptionTransfersWave04Async(
        int companyId, string? status = null, CancellationToken ct = default)
    {
        var query = _context.SelfConsumptionFuelTransferRequestRecords.AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status.ToUpper() == status.Trim().ToUpper());

        var rows = await query.OrderByDescending(r => r.Id).Take(300)
            .Select(r => new SelfConsumptionFuelTransferRowWave04Dto(
                r.Id, r.RequestFolio, r.SourceWarehouseId, r.DestinationWarehouseId,
                r.DestinationWarehouseName, r.RequestedLiters, r.ConfirmedLiters,
                r.RequestDateUtc, r.ConfirmedDateUtc, r.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SelfConsumptionFuelTransferRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<SelfConsumptionFuelTransferRowWave04Dto>> CreateSelfConsumptionTransferWave04Async(
        int companyId, CreateSelfConsumptionTransferWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.RequestedLiters <= 0m)
            return Result<SelfConsumptionFuelTransferRowWave04Dto>.Failure("Debe especificar litros positivos.");

        var now = DateTime.UtcNow;
        var entity = new SelfConsumptionFuelTransferRequestRecord
        {
            CompanyId = companyId,
            RequestFolio = $"STC-{now:yyyyMMddHHmmssfff}",
            SourceWarehouseId = request.SourceWarehouseId,
            DestinationWarehouseId = request.DestinationWarehouseId,
            DestinationWarehouseName = request.DestinationWarehouseName.Trim(),
            RequestedLiters = request.RequestedLiters,
            ConfirmedLiters = 0m,
            RequestDateUtc = request.RequestDateUtc ?? now,
            Status = "PENDIENTE",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };
        _context.SelfConsumptionFuelTransferRequestRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<SelfConsumptionFuelTransferRowWave04Dto>.Success(new SelfConsumptionFuelTransferRowWave04Dto(
            entity.Id, entity.RequestFolio, entity.SourceWarehouseId, entity.DestinationWarehouseId,
            entity.DestinationWarehouseName, entity.RequestedLiters, entity.ConfirmedLiters,
            entity.RequestDateUtc, entity.ConfirmedDateUtc, entity.Status));
    }

    public async Task<Result<SelfConsumptionFuelTransferRowWave04Dto>> ConfirmSelfConsumptionTransferWave04Async(
        int companyId, ConfirmSelfConsumptionTransferWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var entity = await _context.SelfConsumptionFuelTransferRequestRecords
            .FirstOrDefaultAsync(r => r.Id == request.TransferRequestId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (entity is null)
            return Result<SelfConsumptionFuelTransferRowWave04Dto>.Failure("Ocurrió un error al realizar la acción, por favor, contacte al soporte. [ERR_SET_REC]");

        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        entity.ConfirmedLiters = request.ConfirmedLiters;
        entity.ConfirmedDateUtc = DateTime.UtcNow;
        entity.Status = "CONFIRMADO";
        entity.ProcessedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<SelfConsumptionFuelTransferRowWave04Dto>.Success(new SelfConsumptionFuelTransferRowWave04Dto(
            entity.Id, entity.RequestFolio, entity.SourceWarehouseId, entity.DestinationWarehouseId,
            entity.DestinationWarehouseName, entity.RequestedLiters, entity.ConfirmedLiters,
            entity.RequestDateUtc, entity.ConfirmedDateUtc, entity.Status));
    }

    public async Task<Result<string>> DeleteSelfConsumptionTransferWave04Async(
        int companyId, int transferRequestId, string user = "system", CancellationToken ct = default)
    {
        var entity = await _context.SelfConsumptionFuelTransferRequestRecords
            .FirstOrDefaultAsync(r => r.Id == transferRequestId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Ocurrió un error al realizar la acción, por favor, contacte al soporte. [ERR_DEL_STC]");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Solicitud de traspaso eliminada.");
    }

    public async Task<Result<IReadOnlyList<DieselVoucherBitacoraRowWave04Dto>>> GetDieselVouchersBitacoraWave04Async(
        int companyId, int? unitId = null, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.DieselFuelVouchers.AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);
        if (unitId.HasValue)
            query = query.Where(v => v.UnitId == unitId.Value);
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<FuelVoucherStatus>(status.Trim(), true, out var st))
            query = query.Where(v => v.Status == st);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v => v.Folio.ToLower().Contains(term) || v.UnitCode.ToLower().Contains(term) || (v.TripFolio != null && v.TripFolio.ToLower().Contains(term)));
        }

        var rows = await query.OrderByDescending(v => v.Id).Take(300)
            .Select(v => new DieselVoucherBitacoraRowWave04Dto(
                v.Id, v.Folio, v.UnitId, v.UnitCode, v.DriverFullName, v.TripFolio,
                v.StationName, v.FuelType, v.AuthorizedLiters, v.EstimatedTotalAmount,
                v.Status.ToString(), v.CreatedAtUtc))
            .ToListAsync(ct);
        return Result<IReadOnlyList<DieselVoucherBitacoraRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<RouteFuelVoucherBrowserRowWave04Dto>>> GetRouteFuelVouchersBrowserWave04Async(
        int companyId, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.RouteFuelVouchers.AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(v => v.Status.ToUpper() == status.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v => v.VoucherFolio.ToLower().Contains(term) || v.EconomicNumber.ToLower().Contains(term) || v.TripAssignmentFolio.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(v => v.Id).Take(300)
            .Select(v => new RouteFuelVoucherBrowserRowWave04Dto(
                v.Id, v.VoucherFolio, v.TripAssignmentFolio, v.EconomicNumber, v.OperatorName,
                v.StationName, v.AuthorizedLiters, v.ConfirmedLiters, v.MaxAuthorizedAmount,
                v.ConfirmedTotalAmount, v.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<RouteFuelVoucherBrowserRowWave04Dto>>.Success(rows);
    }
}
