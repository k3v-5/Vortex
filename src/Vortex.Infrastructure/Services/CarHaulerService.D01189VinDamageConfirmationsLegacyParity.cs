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

public partial class CarHaulerService
{
    public async Task<Result<IReadOnlyList<VinDamageBrowseItemLegacyDto>>> QueryVinDamagesLegacyAsync(
        int companyId,
        int? bitacoraId = null,
        int? dispatchOrderId = null,
        string? vin = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VinDamageBrowseItemLegacyDto>>.Failure("La empresa es requerida.", "VALIDATION_ERROR");

        var query = _context.BitacoraVinDamageRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (bitacoraId.HasValue && bitacoraId.Value > 0)
            query = query.Where(d => d.BitacoraId == bitacoraId.Value);
        if (dispatchOrderId.HasValue && dispatchOrderId.Value > 0)
            query = query.Where(d => d.DispatchOrderId == dispatchOrderId.Value);
        if (!string.IsNullOrWhiteSpace(vin))
        {
            var v = vin.Trim().ToUpperInvariant();
            query = query.Where(d => d.Vin.ToUpper().Contains(v));
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(d => d.Vin.ToUpper().Contains(term)
                                     || d.DamageCode.ToUpper().Contains(term)
                                     || d.Declaration.ToUpper().Contains(term));
        }

        var rows = await query
            .OrderByDescending(d => d.Id)
            .Select(d => new VinDamageBrowseItemLegacyDto(
                d.Id, d.CompanyId, d.BitacoraId, d.DispatchOrderId, d.Vin, d.DamageCode,
                d.DamageOrigin, d.Declaration, d.RepairCost, d.ChargeAmount, d.Status, d.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VinDamageBrowseItemLegacyDto>>.Success(rows);
    }

    public async Task<Result<VinDamageBrowseItemLegacyDto>> ConfirmVinNoDamageLegacyAsync(
        ConfirmVinNoDamageLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.BitacoraId <= 0 || string.IsNullOrWhiteSpace(request.Vin))
            return Result<VinDamageBrowseItemLegacyDto>.Failure("CompanyId, BitacoraId y VIN son obligatorios.", "VALIDATION_ERROR");

        var originType = request.ConfirmationType?.Trim().ToUpperInvariant() ?? string.Empty;
        if (originType is not ("ORIGEN" or "DESTINO"))
            return Result<VinDamageBrowseItemLegacyDto>.Failure("El tipo de confirmación debe ser ORIGEN o DESTINO.", "INVALID_TYPE");

        var vin = request.Vin.Trim().ToUpperInvariant();
        var exists = await _context.BitacoraVinDamageRecords.AnyAsync(
            d => d.CompanyId == request.CompanyId
                 && d.BitacoraId == request.BitacoraId
                 && d.Vin == vin
                 && d.DamageCode == "SIN_DANO"
                 && d.DamageOrigin == originType
                 && !d.IsDeleted,
            ct);
        if (exists)
            return Result<VinDamageBrowseItemLegacyDto>.Failure($"El VIN {vin} ya tiene confirmación sin daño en {originType}.", "ALREADY_CONFIRMED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new BitacoraVinDamageRecord
        {
            CompanyId = request.CompanyId,
            BitacoraId = request.BitacoraId,
            DispatchOrderId = request.DispatchOrderId,
            VehicleVinMasterId = request.VehicleVinMasterId,
            Vin = vin,
            DamageCode = "SIN_DANO",
            DamageOrigin = originType,
            Declaration = $"Confirmación sin daño en {originType}",
            Status = "CONFIRMADO_SIN_DANO",
            CreatedBy = actor
        };

        _context.BitacoraVinDamageRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<VinDamageBrowseItemLegacyDto>.Success(new VinDamageBrowseItemLegacyDto(
            entity.Id, entity.CompanyId, entity.BitacoraId, entity.DispatchOrderId, entity.Vin,
            entity.DamageCode, entity.DamageOrigin, entity.Declaration, entity.RepairCost,
            entity.ChargeAmount, entity.Status, entity.CreatedAtUtc));
    }

    public async Task<Result<string>> DeleteVinNoDamageConfirmationLegacyAsync(
        int companyId,
        int damageId,
        string confirmationType,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || damageId <= 0)
            return Result<string>.Failure("CompanyId y DamageId son obligatorios.", "VALIDATION_ERROR");

        var originType = confirmationType?.Trim().ToUpperInvariant() ?? string.Empty;
        var entity = await _context.BitacoraVinDamageRecords.FirstOrDefaultAsync(
            d => d.Id == damageId
                 && d.CompanyId == companyId
                 && d.DamageCode == "SIN_DANO"
                 && (string.IsNullOrEmpty(originType) || d.DamageOrigin == originType)
                 && !d.IsDeleted,
            ct);

        if (entity is null)
            return Result<string>.Failure("Confirmación sin daño no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.Status = "ELIMINADO";
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Confirmación sin daño eliminada correctamente.");
    }
}
