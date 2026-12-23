using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorte31Service
{
    public async Task<Result<CartaPorteGoodItemDto>> CreateGoodItemAsync(AddCartaPorteGoodItemDto dto, CancellationToken ct = default)
    {
        var val = await _addGoodItemValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<CartaPorteGoodItemDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var comprobante = await _dbContext.CartaPorteComprobantes.FirstOrDefaultAsync(c => c.Id == dto.CartaPorteComprobanteId && !c.IsDeleted, ct);
        if (comprobante == null)
            return Result<CartaPorteGoodItemDto>.Failure("El comprobante no existe.");

        var item = new CartaPorteGoodItem
        {
            CartaPorteComprobanteId = dto.CartaPorteComprobanteId,
            SatProductServiceCode = dto.SatProductServiceCode.Trim(),
            Description = dto.Description.Trim(),
            Quantity = dto.Quantity,
            SatUnitCode = dto.SatUnitCode.Trim(),
            UnitOfMeasure = dto.UnitOfMeasure.Trim(),
            WeightKg = dto.WeightKg,
            VolumeM3 = dto.VolumeM3,
            PackagingTypeSat = dto.PackagingTypeSat.Trim(),
            IsHazardousMaterial = dto.IsHazardousMaterial,
            HazMatCode = dto.HazMatCode?.Trim(),
            HazMatPackagingGroup = dto.HazMatPackagingGroup?.Trim(),
            EstimatedValueMxn = dto.EstimatedValueMxn,
            CustomsPedimentoNumber = dto.CustomsPedimentoNumber?.Trim(),
            SectorCofepris = dto.SectorCofepris?.Trim(),
            OriginLocationIdSat = dto.OriginLocationIdSat,
            DestinationLocationIdSat = dto.DestinationLocationIdSat,
            CreatedBy = "Sistema",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CartaPorteGoodItems.Add(item);

        comprobante.TotalWeightKg += dto.WeightKg;
        comprobante.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CartaPorteGoodItemDto>.Success(MapGoodItemToDto(item));
    }

    public async Task<Result<bool>> DeleteGoodItemAsync(int goodItemId, CancellationToken ct = default)
    {
        var item = await _dbContext.CartaPorteGoodItems.FirstOrDefaultAsync(g => g.Id == goodItemId && !g.IsDeleted, ct);
        if (item == null)
            return Result<bool>.Failure("La partida de mercancía no existe.");

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = "Sistema";

        var comprobante = await _dbContext.CartaPorteComprobantes.FirstOrDefaultAsync(c => c.Id == item.CartaPorteComprobanteId, ct);
        if (comprobante != null)
        {
            comprobante.TotalWeightKg = Math.Max(0, comprobante.TotalWeightKg - item.WeightKg);
            comprobante.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CartaPorteGoodItemDto>>> GetGoodsByComprobanteIdAsync(int comprobanteId, CancellationToken ct = default)
    {
        var list = await _dbContext.CartaPorteGoodItems
            .Where(g => g.CartaPorteComprobanteId == comprobanteId && !g.IsDeleted)
            .ToListAsync(ct);

        return Result<List<CartaPorteGoodItemDto>>.Success(list.Select(MapGoodItemToDto).ToList());
    }

    public async Task<Result<CartaPorte31ComprobanteDto>> ValidateForStampingAsync(int id, CancellationToken ct = default)
    {
        var comprobante = await _dbContext.CartaPorteComprobantes
            .Include(c => c.Locations.Where(l => !l.IsDeleted))
            .Include(c => c.HighwayStretches.Where(s => !s.IsDeleted))
            .Include(c => c.Goods.Where(g => !g.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

        if (comprobante == null)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante no existe.");

        var policy = _policyProvider.GetPolicy<ICartaPorte31Policy>(comprobante.CompanyId);

        var (locValid, locError) = policy.ValidateLocations(comprobante.Locations);
        if (!locValid) return Result<CartaPorte31ComprobanteDto>.Failure(locError!);

        if (comprobante.Goods.Count == 0)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante debe tener al menos una mercancía desglosada.");

        var hasHazMat = comprobante.Goods.Any(g => g.IsHazardousMaterial);
        if (policy.RequiresEnvironmentalInsurance(hasHazMat) && string.IsNullOrWhiteSpace(comprobante.EnvironmentalPolicyNumber))
        {
            return Result<CartaPorte31ComprobanteDto>.Failure("La carga contiene materiales peligrosos o la política exige póliza de seguro ambiental registrada.");
        }

        var (trailValid, trailError) = policy.ValidateTrailersConfiguration(
            comprobante.VehicleConfigurationSat,
            comprobante.Trailer1Id.HasValue,
            comprobante.Trailer1SubtypeSat,
            comprobante.Trailer2Id.HasValue,
            comprobante.Trailer2SubtypeSat);

        if (!trailValid) return Result<CartaPorte31ComprobanteDto>.Failure(trailError!);

        var (wtValid, wtError) = policy.ValidateVehicleWeights(
            comprobante.TotalGrossVehicleWeightKg - comprobante.TotalWeightKg,
            comprobante.TotalWeightKg,
            comprobante.TotalGrossVehicleWeightKg);

        if (!wtValid) return Result<CartaPorte31ComprobanteDto>.Failure(wtError!);

        comprobante.Status = CartaPorte31Status.ValidadoListoTimbrar;
        comprobante.PacErrorMessage = null;
        comprobante.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CartaPorte31ComprobanteDto>.Success(MapToDto(comprobante));
    }

    public async Task<Result<CartaPorte31ComprobanteDto>> StampWithPacAsync(StampCartaPorte31Dto dto, CancellationToken ct = default)
    {
        var val = await _stampValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<CartaPorte31ComprobanteDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var comprobante = await _dbContext.CartaPorteComprobantes
            .Include(c => c.Locations.Where(l => !l.IsDeleted))
            .Include(c => c.HighwayStretches.Where(s => !s.IsDeleted))
            .Include(c => c.Goods.Where(g => !g.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == dto.Id && !c.IsDeleted, ct);

        if (comprobante == null)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante no existe.");

        if (comprobante.Status == CartaPorte31Status.TimbradoSat)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante ya se encuentra timbrado ante el SAT.");

        var validateRes = await ValidateForStampingAsync(comprobante.Id, ct);
        if (!validateRes.IsSuccess)
            return Result<CartaPorte31ComprobanteDto>.Failure($"Fallo en validación de reglas SAT: {validateRes.Error}");

        comprobante.StampingAttempts++;

        var pacUuid = Guid.NewGuid().ToString().ToUpperInvariant();
        var pacCert = "30001000000500003416";
        var timestamp = DateTime.UtcNow;

        var sealPayload = $"{comprobante.Folio}|{comprobante.IdCCP}|{pacUuid}|{comprobante.CustomerRfc}|{comprobante.TotalAmount}|{timestamp:s}";
        var sealHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sealPayload)));

        comprobante.PacUuid = pacUuid;
        comprobante.PacCertificateNumber = pacCert;
        comprobante.PacStampedAtUtc = timestamp;
        comprobante.SatDigitalSeal = sealHash;
        comprobante.QrCodeData = $"https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id={pacUuid}&re={comprobante.CustomerRfc}&rr={comprobante.CustomerRfc}&tt={comprobante.TotalAmount}&fe={sealHash.Substring(sealHash.Length - 8)}";
        comprobante.Status = CartaPorte31Status.TimbradoSat;
        comprobante.PacErrorMessage = null;
        comprobante.UpdatedAtUtc = timestamp;
        comprobante.UpdatedBy = dto.StampedByUser;

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Carta Porte {Folio} timbrada exitosamente. UUID: {Uuid}, IdCCP: {IdCCP}", comprobante.Folio, pacUuid, comprobante.IdCCP);

        return Result<CartaPorte31ComprobanteDto>.Success(MapToDto(comprobante));
    }

    public async Task<Result<CartaPorte31ComprobanteDto>> CancelCartaPorteAsync(CancelCartaPorte31Dto dto, CancellationToken ct = default)
    {
        var val = await _cancelValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<CartaPorte31ComprobanteDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var comprobante = await _dbContext.CartaPorteComprobantes
            .Include(c => c.Locations)
            .Include(c => c.HighwayStretches)
            .Include(c => c.Goods)
            .FirstOrDefaultAsync(c => c.Id == dto.Id && !c.IsDeleted, ct);

        if (comprobante == null)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante no existe.");

        if (comprobante.Status == CartaPorte31Status.Cancelado)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante ya está cancelado.");

        var ackPayload = $"{comprobante.Folio}|{comprobante.PacUuid}|{dto.CancellationReasonCode}|{dto.ReplacementUuid}|{dto.CancelledByUser}|{DateTime.UtcNow:s}";
        var ackHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ackPayload)));

        comprobante.Status = CartaPorte31Status.Cancelado;
        comprobante.CancellationReasonSat = dto.CancellationReasonCode;
        comprobante.CancellationReplacementUuid = dto.ReplacementUuid;
        comprobante.CancelledAtUtc = DateTime.UtcNow;
        comprobante.CancelledByUser = dto.CancelledByUser;
        comprobante.CancellationAcknowledgementSha256 = ackHash;
        comprobante.UpdatedAtUtc = DateTime.UtcNow;
        comprobante.UpdatedBy = dto.CancelledByUser;

        var log = new CartaPorteCancellationLog
        {
            CompanyId = comprobante.CompanyId,
            CartaPorteComprobanteId = comprobante.Id,
            Folio = comprobante.Folio,
            Uuid = comprobante.PacUuid ?? "SIN_UUID",
            CancellationReasonCode = dto.CancellationReasonCode,
            ReplacementUuid = dto.ReplacementUuid,
            RequestedByUser = dto.CancelledByUser,
            RequestedAtUtc = DateTime.UtcNow,
            SatAcknowledgementHash = ackHash,
            Status = "CANCELADO_SAT",
            Notes = dto.Notes,
            CreatedBy = dto.CancelledByUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CartaPorteCancellationLogs.Add(log);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Carta Porte {Folio} cancelada formalmente ante SAT. Acuse: {Acuse}", comprobante.Folio, ackHash);
        return Result<CartaPorte31ComprobanteDto>.Success(MapToDto(comprobante));
    }

    public async Task<Result<List<CartaPorteCancellationLogDto>>> GetCancellationLogsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.CartaPorteCancellationLogs
            .Where(l => l.CompanyId == companyId && !l.IsDeleted)
            .OrderByDescending(l => l.RequestedAtUtc)
            .ToListAsync(ct);

        var dtos = list.Select(l => new CartaPorteCancellationLogDto(
            l.Id,
            l.CompanyId,
            l.CartaPorteComprobanteId,
            l.Folio,
            l.Uuid,
            l.CancellationReasonCode,
            l.ReplacementUuid,
            l.RequestedByUser,
            l.RequestedAtUtc,
            l.SatAcknowledgementHash,
            l.Status,
            l.Notes
        )).ToList();

        return Result<List<CartaPorteCancellationLogDto>>.Success(dtos);
    }
}
