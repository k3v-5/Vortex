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

public partial class InvoiceService
{
    public async Task<Result<List<VehicleTransitDamageLegacyDto>>> BrowseVehicleTransitDamagesLegacyAsync(
        int companyId,
        string? clientName = null,
        string? corridorName = null,
        string? vinCode = null,
        int? orderNumber = null,
        string? bitacoraNumber = null,
        string? damageOrigin = null,
        string? status = null,
        bool groupByVin = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<VehicleTransitDamageLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.VehicleTransitDamageRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName.Contains(clientName.Trim()));

        if (!string.IsNullOrWhiteSpace(corridorName))
            query = query.Where(x => x.CorridorName.Contains(corridorName.Trim()));

        if (!string.IsNullOrWhiteSpace(vinCode))
            query = query.Where(x => x.VinCode.Contains(vinCode.Trim()));

        if (orderNumber is > 0)
            query = query.Where(x => x.OrderNumber == orderNumber.Value);

        if (!string.IsNullOrWhiteSpace(bitacoraNumber))
            query = query.Where(x => x.BitacoraNumber.Contains(bitacoraNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(damageOrigin))
            query = query.Where(x => x.DamageOrigin == damageOrigin.Trim());

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);

        var vinCounts = rows
            .GroupBy(r => r.VinCode)
            .ToDictionary(g => g.Key, g => g.Count());

        if (groupByVin)
        {
            var grouped = rows
                .GroupBy(r => new { r.VinCode, r.BitacoraNumber })
                .Select(g =>
                {
                    var first = g.First();
                    return MapVehicleDamageDto(first, vinCounts[first.VinCode]);
                })
                .ToList();

            return Result<List<VehicleTransitDamageLegacyDto>>.Success(grouped);
        }

        return Result<List<VehicleTransitDamageLegacyDto>>.Success(
            rows.Select(r => MapVehicleDamageDto(r, vinCounts[r.VinCode])).ToList());
    }

    public async Task<Result<VehicleTransitDamageLegacyDto>> RegisterVehicleTransitDamageLegacyAsync(
        RegisterVehicleTransitDamageLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RegisterVehicleTransitDamageLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VehicleTransitDamageLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var vin = request.VinCode.Trim().ToUpperInvariant();
        var entity = new VehicleTransitDamageRecord
        {
            CompanyId = request.CompanyId,
            ClientName = request.ClientName.Trim(),
            CorridorName = request.CorridorName.Trim(),
            OrderNumber = request.OrderNumber,
            BitacoraNumber = request.BitacoraNumber.Trim().ToUpperInvariant(),
            CartaPorteFolio = string.IsNullOrWhiteSpace(request.CartaPorteFolio) ? null : request.CartaPorteFolio.Trim().ToUpperInvariant(),
            UnitNumber = request.UnitNumber.Trim().ToUpperInvariant(),
            DriverName = request.DriverName.Trim(),
            VinCode = vin,
            VehicleModel = request.VehicleModel.Trim(),
            DamageOrigin = request.DamageOrigin.Trim(),
            DamageArea = request.DamageArea.Trim(),
            DamageType = request.DamageType.Trim(),
            DamageSeverity = request.DamageSeverity.Trim(),
            DamageSide = request.DamageSide.Trim(),
            EvaluatedPart = request.EvaluatedPart.Trim(),
            CauseDescription = string.IsNullOrWhiteSpace(request.CauseDescription) ? null : request.CauseDescription.Trim(),
            DeductibleAmount = request.DeductibleAmount,
            Status = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _context.VehicleTransitDamageRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        var countForVin = await _context.VehicleTransitDamageRecords
            .CountAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VinCode == vin, ct);

        return Result<VehicleTransitDamageLegacyDto>.Success(MapVehicleDamageDto(entity, countForVin));
    }

    public async Task<Result<VehicleTransitDamageLegacyDto>> UpdateVehicleDamageCommentLegacyAsync(
        UpdateVehicleDamageCommentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateVehicleDamageCommentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VehicleTransitDamageLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        // Legacy parity (BrwDanos.aspx L283 hdnCapturaComentario == "1")
        if (!request.CanCaptureSupervisorComments)
            return Result<VehicleTransitDamageLegacyDto>.Failure("El usuario no cuenta con permiso de captura de comentarios de supervisor.", "COMMENT_CAPTURE_FORBIDDEN");

        var entity = await _context.VehicleTransitDamageRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.DamageId, ct);

        if (entity == null)
            return Result<VehicleTransitDamageLegacyDto>.Failure("Registro de daño no encontrado.", "NOT_FOUND");

        entity.SupervisorComments = request.SupervisorComments.Trim();
        if (!string.IsNullOrWhiteSpace(request.Status))
            entity.Status = request.Status.Trim().ToUpperInvariant();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);

        var countForVin = await _context.VehicleTransitDamageRecords
            .CountAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VinCode == entity.VinCode, ct);

        return Result<VehicleTransitDamageLegacyDto>.Success(MapVehicleDamageDto(entity, countForVin));
    }

    private static VehicleTransitDamageLegacyDto MapVehicleDamageDto(VehicleTransitDamageRecord x, int vinCount)
    {
        var colorHex = x.Status == "RESUELTO"
            ? "#16A34A"
            : x.DeductibleAmount > 0m ? "#DC2626" : "#F59E0B";

        return new VehicleTransitDamageLegacyDto(
            x.Id, x.CompanyId, x.ClientName, x.CorridorName, x.OrderNumber, x.BitacoraNumber, x.CartaPorteFolio,
            x.UnitNumber, x.DriverName, x.VinCode, x.VehicleModel, x.DamageOrigin, x.DamageArea,
            x.DamageType, x.DamageSeverity, x.DamageSide, x.EvaluatedPart, x.CauseDescription,
            x.DeductibleAmount, x.Status, x.SupervisorComments, vinCount, colorHex);
    }
}
