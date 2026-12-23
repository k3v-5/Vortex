using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<VinBitacoraLinkRowWave04Dto>>> GetVinBitacoraLinksWave04Async(
        int companyId, int? bitacoraId = null, bool? onlyLinked = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.CarrierRigVinBitacoraLinkRecords.AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);
        if (bitacoraId.HasValue)
            query = query.Where(v => v.BitacoraId == bitacoraId.Value);
        if (onlyLinked.HasValue)
            query = query.Where(v => v.IsLinked == onlyLinked.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v => v.VinCode.ToLower().Contains(term) || v.ReferenceCode.ToLower().Contains(term) || v.CustomerName.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(v => v.Id).Take(300)
            .Select(v => new VinBitacoraLinkRowWave04Dto(
                v.Id, v.CustomerName, v.VinCode, v.ReferenceCode, v.BitacoraId, v.IsLinked, v.Status, v.CanceledBy))
            .ToListAsync(ct);
        return Result<IReadOnlyList<VinBitacoraLinkRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<VinBitacoraLinkRowWave04Dto>> ToggleVinBitacoraLinkWave04Async(
        int companyId, ToggleVinBitacoraLinkWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var entity = await _context.CarrierRigVinBitacoraLinkRecords
            .FirstOrDefaultAsync(v => v.Id == request.LinkRecordId && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (entity is null)
            return Result<VinBitacoraLinkRowWave04Dto>.Failure("Registro VIN-Bitácora no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var now = DateTime.UtcNow;
        if (request.Relink)
        {
            if (!request.TargetBitacoraId.HasValue || request.TargetBitacoraId.Value <= 0)
                return Result<VinBitacoraLinkRowWave04Dto>.Failure("Debe indicar la bitácora destino para religar el VIN.");
            entity.BitacoraId = request.TargetBitacoraId.Value;
            entity.IsLinked = true;
            entity.Status = "LIGADO";
            entity.CanceledBy = null;
        }
        else
        {
            entity.IsLinked = false;
            entity.Status = "DESLIGADO";
            entity.CanceledBy = actor;
        }

        if (!string.IsNullOrWhiteSpace(request.Reason))
            entity.LinkReason = request.Reason.Trim();
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<VinBitacoraLinkRowWave04Dto>.Success(new VinBitacoraLinkRowWave04Dto(
            entity.Id, entity.CustomerName, entity.VinCode, entity.ReferenceCode,
            entity.BitacoraId, entity.IsLinked, entity.Status, entity.CanceledBy));
    }

    public async Task<Result<IReadOnlyList<PreBitacoraVinRowWave04Dto>>> GetPreBitacoraVinsWave04Async(
        int companyId, int? preManifestId = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.VehicleVinMasters.AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);
        if (preManifestId.HasValue)
            query = query.Where(v => v.CurrentPreManifestId == preManifestId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v => v.Vin.ToLower().Contains(term) || v.VehicleModel.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(v => v.Id).Take(300)
            .Select(v => new PreBitacoraVinRowWave04Dto(
                v.Id, v.Vin, v.OemManufacturer, v.VehicleModel, v.ModelYear,
                v.WeightKg, v.CurrentStatus, v.IsBilled, v.CurrentPreManifestId))
            .ToListAsync(ct);
        return Result<IReadOnlyList<PreBitacoraVinRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<PreBitacoraVinRowWave04Dto>> UpdatePreBitacoraVinWave04Async(
        int companyId, UpdatePreBitacoraVinWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var entity = await _context.VehicleVinMasters
            .FirstOrDefaultAsync(v => v.Id == request.VinMasterId && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (entity is null)
            return Result<PreBitacoraVinRowWave04Dto>.Failure("VIN no encontrado en pre-bitácora.");

        if (request.MarkDeleted)
        {
            if (entity.IsBilled)
                return Result<PreBitacoraVinRowWave04Dto>.Failure("El VIN ya se encuentra facturado y no puede ser eliminado.");
            entity.CurrentStatus = "ELIMINADO";
        }
        if (request.WeightKg.HasValue && request.WeightKg.Value >= 0m)
            entity.WeightKg = request.WeightKg.Value;
        if (request.TargetPreManifestId.HasValue)
            entity.CurrentPreManifestId = request.TargetPreManifestId.Value;

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<PreBitacoraVinRowWave04Dto>.Success(new PreBitacoraVinRowWave04Dto(
            entity.Id, entity.Vin, entity.OemManufacturer, entity.VehicleModel, entity.ModelYear,
            entity.WeightKg, entity.CurrentStatus, entity.IsBilled, entity.CurrentPreManifestId));
    }

    public async Task<Result<IReadOnlyList<VinDistributorAddressRowWave04Dto>>> GetVinDistributorAddressesWave04Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _context.VehicleVinMasters.AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v =>
                v.Vin.ToLower().Contains(term) ||
                v.DestinationDealershipName.ToLower().Contains(term) ||
                v.DestinationCity.ToLower().Contains(term));
        }

        var rows = await query.OrderBy(v => v.Vin).Take(300)
            .Select(v => new VinDistributorAddressRowWave04Dto(
                v.Id, v.Vin, v.DestinationDealershipCode, v.DestinationDealershipName,
                v.DestinationAddress, v.DestinationCity, v.DestinationState))
            .ToListAsync(ct);
        return Result<IReadOnlyList<VinDistributorAddressRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<PendingVinBillingSummaryWave04Dto>> GetPendingVinBillingCountersWave04Async(
        int companyId, bool? onlyWithoutTariff = null, string? search = null, CancellationToken ct = default)
    {
        var allPending = await _context.PendingVinBillingQueueRecords.AsNoTracking()
            .Where(q => q.CompanyId == companyId && !q.IsDeleted && q.PreInvoiceFolio == null)
            .OrderByDescending(q => q.FechaOrdenUtc)
            .Take(500)
            .ToListAsync(ct);

        int pendingBillingCount = allPending.Count;
        int pendingTariffCount = allPending.Count(q => q.Importe <= 0m);
        IEnumerable<Domain.Entities.PendingVinBillingQueueRecord> filtered = allPending;
        if (onlyWithoutTariff == true)
            filtered = filtered.Where(q => q.Importe <= 0m);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            filtered = filtered.Where(q =>
                q.Vin.ToLowerInvariant().Contains(term) ||
                q.ClienteFactura.ToLowerInvariant().Contains(term) ||
                q.FolioBitacora.ToLowerInvariant().Contains(term));
        }

        var rows = filtered.Select(q => new PendingVinBillingCounterRowWave04Dto(
            q.Id, q.ClienteFactura, q.FolioBitacora, q.Vin,
            q.LocalidadOrigen, q.LocalidadDestino, q.Importe, q.Moneda)).ToList();

        return Result<PendingVinBillingSummaryWave04Dto>.Success(new PendingVinBillingSummaryWave04Dto(
            pendingBillingCount, pendingTariffCount, rows.Sum(r => r.Importe), rows));
    }
}
