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
    private static readonly List<string> CanonicalDamageOrigins = new()
    {
        "Origen",
        "Operativo",
        "Vandalismo",
        "Robo de vin",
        "Mala compra",
        "Condiciones de patio",
        "Por Mantenimiento",
        "Por desvío de ruta",
        "Estrés",
        "Ambiental /Condiciones climatológicas",
        "Daños por Terceros (Choque)",
        "Otros"
    };

    public Task<List<string>> GetBitacoraVinDamageOriginsAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new List<string>(CanonicalDamageOrigins));
    }

    public async Task<Result<BitacoraVinDamageSummaryDto>> AddBitacoraVinDamagesAsync(
        AddBitacoraVinDamagesRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<BitacoraVinDamageSummaryDto>.Failure("La empresa es requerida.");
        }

        if (request.BitacoraId <= 0)
        {
            return Result<BitacoraVinDamageSummaryDto>.Failure("La bitácora es requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Vin))
        {
            return Result<BitacoraVinDamageSummaryDto>.Failure("El VIN es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.DamageCodes))
        {
            return Result<BitacoraVinDamageSummaryDto>.Failure("Favor de especificar los códigos de daño.");
        }

        if (request.IsFloorRepair && request.RepairCost <= 0)
        {
            return Result<BitacoraVinDamageSummaryDto>.Failure("¡Es necesario especificar el Costo de reparación!");
        }

        if ((request.IsDriverCharge || request.IsAgreementCharge) && request.ChargeAmount <= 0)
        {
            return Result<BitacoraVinDamageSummaryDto>.Failure("¡Es necesario especificar el Importe de Cargo!");
        }

        if (request.IsDriverCharge && request.IsAgreementCharge)
        {
            return Result<BitacoraVinDamageSummaryDto>.Failure("¡Favor de Especificar si es Con Cargo a Operador o es Cobro Vía Convenio!");
        }

        var rawCodes = request.DamageCodes.Replace(" ", "").Split(',', StringSplitOptions.RemoveEmptyEntries);
        int send = 0;
        int error = 0;
        var addedItems = new List<BitacoraVinDamageItemDto>();
        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        foreach (var rawCode in rawCodes)
        {
            string code = rawCode.Trim();
            if (code.Length != 5 && code.Length != 6)
            {
                error++;
                continue;
            }

            int existingCount = await _context.BitacoraVinDamageRecords
                .CountAsync(d => d.CompanyId == request.CompanyId
                              && d.BitacoraId == request.BitacoraId
                              && d.Vin == request.Vin
                              && d.DamageCode == code
                              && !d.IsDeleted, ct);

            if (existingCount > 0)
            {
                return Result<BitacoraVinDamageSummaryDto>.Failure(
                    $"El daño ya se encuentra {existingCount} veces, Codigo {code} favor de validar");
            }

            string pe = code.Substring(0, 2);
            string td = code.Substring(2, 2);
            string sd = code.Substring(4, 1);
            string ld = code.Length == 6 ? code.Substring(5, 1) : "0";

            var entity = new BitacoraVinDamageRecord
            {
                CompanyId = request.CompanyId,
                BitacoraId = request.BitacoraId,
                DispatchOrderId = request.DispatchOrderId,
                Vin = request.Vin.Trim(),
                VehicleVinMasterId = request.VehicleVinMasterId,
                DamageCode = code,
                PartCode = pe,
                DamageTypeCode = td,
                SeverityCode = sd,
                SideCode = ld,
                InsurancePolicy = request.InsurancePolicy ?? string.Empty,
                Declaration = request.Declaration ?? string.Empty,
                DeductibleAmount = request.DeductibleAmount,
                DamageOrigin = request.DamageOrigin ?? string.Empty,
                DriverEmployeeId = request.DriverEmployeeId,
                DriverDeclared = request.DriverDeclared,
                IsFloorRepair = request.IsFloorRepair,
                RepairCost = request.RepairCost,
                IsDriverCharge = request.IsDriverCharge,
                IsAgreementCharge = request.IsAgreementCharge,
                ChargeAmount = request.ChargeAmount,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            _context.BitacoraVinDamageRecords.Add(entity);
            send++;
        }

        if (send > 0)
        {
            await _context.SaveChangesAsync(ct);

            var createdEntities = await _context.BitacoraVinDamageRecords
                .AsNoTracking()
                .Where(d => d.CompanyId == request.CompanyId
                         && d.BitacoraId == request.BitacoraId
                         && d.Vin == request.Vin
                         && !d.IsDeleted)
                .OrderByDescending(d => d.Id)
                .Take(send)
                .ToListAsync(ct);

            addedItems = createdEntities.Select(MapDamageRecordToDto).ToList();
        }

        string msg = $"Daños Correctos. ({send}). Daños Erróneos.({error})";
        return Result<BitacoraVinDamageSummaryDto>.Success(
            new BitacoraVinDamageSummaryDto(send, error, msg, addedItems));
    }

    public async Task<Result<List<BitacoraVinDamageItemDto>>> GetBitacoraVinDamagesAsync(
        int bitacoraId,
        string? vin,
        int companyId,
        CancellationToken ct = default)
    {
        var query = _context.BitacoraVinDamageRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.BitacoraId == bitacoraId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(vin))
        {
            query = query.Where(d => d.Vin == vin.Trim());
        }

        var list = await query
            .OrderBy(d => d.Id)
            .Select(d => MapDamageRecordToDto(d))
            .ToListAsync(ct);

        return Result<List<BitacoraVinDamageItemDto>>.Success(list);
    }

    public async Task<Result<string>> DeleteBitacoraVinDamageAsync(
        int damageId,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.BitacoraVinDamageRecords
            .FirstOrDefaultAsync(d => d.Id == damageId && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("El registro no fue actualizado! Revise .");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue eliminado correctamente!.");
    }

    public async Task<Result<string>> DeleteBitacoraVinDamageAttachmentAsync(
        int attachmentId,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.BitacoraVinDamageAttachments
            .FirstOrDefaultAsync(a => a.Id == attachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se Puede Eliminar el archivo, intente mas tarde o llame a soporte por favor.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {attachmentId} fue eliminado!.");
    }

    public async Task<PagedResult<BitacoraVinDamageItemDto>> PickBitacoraVinDamagesAsync(
        string? filter,
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.BitacoraVinDamageRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(d => d.Vin.Contains(term) || d.DamageCode.Contains(term) || d.PartCode.Contains(term));
        }

        int totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(d => d.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => MapDamageRecordToDto(d))
            .ToListAsync(ct);

        return new PagedResult<BitacoraVinDamageItemDto>(items, totalCount, pageNumber, pageSize);
    }

    private static BitacoraVinDamageItemDto MapDamageRecordToDto(BitacoraVinDamageRecord d)
    {
        return new BitacoraVinDamageItemDto(
            d.Id,
            d.CompanyId,
            d.BitacoraId,
            d.DispatchOrderId,
            d.Vin,
            d.DamageCode,
            d.PartCode,
            d.DamageTypeCode,
            d.SeverityCode,
            d.SideCode,
            d.InsurancePolicy,
            d.Declaration,
            d.DeductibleAmount,
            d.DamageOrigin,
            d.DriverEmployeeId,
            d.DriverDeclared,
            d.IsFloorRepair,
            d.RepairCost,
            d.IsDriverCharge,
            d.IsAgreementCharge,
            d.ChargeAmount,
            d.Status,
            d.CreatedAtUtc,
            d.CreatedBy
        );
    }
}
