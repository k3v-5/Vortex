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

public partial class EcmTelematicsAndGpsService
{
    public async Task<Result<EcmTelematicsDownloadLegacyDto>> SaveEcmTelematicsDownloadLegacyAsync(
        SaveEcmTelematicsDownloadLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<EcmTelematicsDownloadLegacyDto>.Failure("La empresa es requerida.");
        }

        if (request.UnitId <= 0)
        {
            return Result<EcmTelematicsDownloadLegacyDto>.Failure("La unidad es requerida.");
        }

        if (request.UserBaseId <= 0)
        {
            return Result<EcmTelematicsDownloadLegacyDto>.Failure("Base es necesario.");
        }

        string user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        EcmTelematicsDownloadRecord entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.EcmTelematicsDownloadRecords
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (existing == null)
            {
                return Result<EcmTelematicsDownloadLegacyDto>.Failure("Descarga ECM no encontrada.");
            }

            existing.UnitId = request.UnitId;
            existing.DriverId = request.DriverId;
            existing.SecondDriverId = request.SecondDriverId;
            existing.EcmDateTime = request.EcmDateTime == default ? DateTime.UtcNow : request.EcmDateTime;
            existing.TotalPercentage = request.TotalPercentage;
            existing.Tolerance = request.Tolerance;
            existing.ConsumptionLitersLow = request.ConsumptionLitersLow;
            existing.LitersToChargeLow = request.LitersToChargeLow;
            existing.TotalLow = request.TotalLow;
            existing.DieselTracking = request.DieselTracking;
            existing.DieselPump = request.DieselPump;
            existing.LitersToChargeContra = request.LitersToChargeContra;
            existing.TotalContra = request.TotalContra;
            existing.KmsTracking = request.KmsTracking;
            existing.DieselLiters = request.DieselLiters;
            existing.FuelEfficiency = request.FuelEfficiency;
            existing.DieselPrice = request.DieselPrice;
            existing.WithoutPreviousReset = request.WithoutPreviousReset;
            existing.TotalKms = request.TotalKms;
            existing.UreaLiters = request.UreaLiters;
            existing.UreaEfficiency = request.UreaEfficiency;
            existing.UserBaseId = request.UserBaseId;
            existing.FormulatedBonus = request.FormulatedBonus;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            entity = existing;
        }
        else
        {
            entity = new EcmTelematicsDownloadRecord
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                DriverId = request.DriverId,
                SecondDriverId = request.SecondDriverId,
                EcmDateTime = request.EcmDateTime == default ? DateTime.UtcNow : request.EcmDateTime,
                TotalPercentage = request.TotalPercentage,
                Tolerance = request.Tolerance,
                ConsumptionLitersLow = request.ConsumptionLitersLow,
                LitersToChargeLow = request.LitersToChargeLow,
                TotalLow = request.TotalLow,
                DieselTracking = request.DieselTracking,
                DieselPump = request.DieselPump,
                LitersToChargeContra = request.LitersToChargeContra,
                TotalContra = request.TotalContra,
                KmsTracking = request.KmsTracking,
                DieselLiters = request.DieselLiters,
                FuelEfficiency = request.FuelEfficiency,
                DieselPrice = request.DieselPrice,
                WithoutPreviousReset = request.WithoutPreviousReset,
                TotalKms = request.TotalKms,
                UreaLiters = request.UreaLiters,
                UreaEfficiency = request.UreaEfficiency,
                UserBaseId = request.UserBaseId,
                FormulatedBonus = request.FormulatedBonus,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.EcmTelematicsDownloadRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = MapEcmDownloadToDto(entity);
        return Result<EcmTelematicsDownloadLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteEcmTelematicsDownloadLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _dbContext.EcmTelematicsDownloadRecords
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("Descarga ECM no encontrada.");
        }

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Descarga ECM eliminada con éxito.");
    }

    public async Task<Result<EcmTelematicsDownloadLegacyDto?>> GetEcmTelematicsDownloadByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.EcmTelematicsDownloadRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<EcmTelematicsDownloadLegacyDto?>.Success(null);
        }

        return Result<EcmTelematicsDownloadLegacyDto?>.Success(MapEcmDownloadToDto(entity));
    }

    public async Task<Result<string>> LinkEcmDieselChargeLegacyAsync(
        LinkEcmDieselChargeLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.EcmDownloadId <= 0 || request.DieselChargeId <= 0)
        {
            return Result<string>.Failure("Datos requeridos inválidos.");
        }

        string user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var link = new EcmFuelChargeLinkRecord
        {
            CompanyId = request.CompanyId,
            DieselChargeId = request.DieselChargeId,
            EcmDownloadId = request.EcmDownloadId,
            UnitId = request.UnitId,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.EcmFuelChargeLinkRecords.Add(link);
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Relación de carga y descarga guardada correctamente.");
    }

    public async Task<Result<string>> UnlinkEcmDieselChargeLegacyAsync(
        int companyId,
        int linkId,
        string user,
        CancellationToken ct = default)
    {
        var link = await _dbContext.EcmFuelChargeLinkRecords
            .FirstOrDefaultAsync(l => l.Id == linkId && l.CompanyId == companyId && !l.IsDeleted, ct);

        if (link == null)
        {
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        link.IsDeleted = true;
        link.Status = "CANCELADO";
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{linkId}</b> fue eliminado de los asignados!.");
    }

    public async Task<Result<List<EcmDieselChargeLegacyItemDto>>> GetLinkedDieselChargesByDownloadIdLegacyAsync(
        int companyId,
        int downloadId,
        CancellationToken ct = default)
    {
        var links = await _dbContext.EcmFuelChargeLinkRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.EcmDownloadId == downloadId && !l.IsDeleted)
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        var chargeIds = links.Select(l => l.DieselChargeId).Distinct().ToList();
        var charges = await _dbContext.FuelCharges
            .AsNoTracking()
            .Where(c => chargeIds.Contains(c.Id) && c.CompanyId == companyId && !c.IsDeleted)
            .ToDictionaryAsync(c => c.Id, ct);

        var result = new List<EcmDieselChargeLegacyItemDto>();
        foreach (var link in links)
        {
            if (charges.TryGetValue(link.DieselChargeId, out var charge))
            {
                result.Add(new EcmDieselChargeLegacyItemDto(
                    link.Id,
                    link.DieselChargeId,
                    link.EcmDownloadId,
                    link.UnitId,
                    charge.LitersCharged,
                    charge.UnitPrice,
                    charge.TotalAmount,
                    charge.DispatchedAtUtc,
                    link.Status
                ));
            }
        }

        return Result<List<EcmDieselChargeLegacyItemDto>>.Success(result);
    }

    private static EcmTelematicsDownloadLegacyDto MapEcmDownloadToDto(EcmTelematicsDownloadRecord entity)
    {
        return new EcmTelematicsDownloadLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.UnitId,
            entity.DriverId,
            entity.SecondDriverId,
            entity.EcmDateTime,
            entity.TotalPercentage,
            entity.Tolerance,
            entity.ConsumptionLitersLow,
            entity.LitersToChargeLow,
            entity.TotalLow,
            entity.DieselTracking,
            entity.DieselPump,
            entity.LitersToChargeContra,
            entity.TotalContra,
            entity.KmsTracking,
            entity.DieselLiters,
            entity.FuelEfficiency,
            entity.DieselPrice,
            entity.WithoutPreviousReset,
            entity.TotalKms,
            entity.UreaLiters,
            entity.UreaEfficiency,
            entity.UserBaseId,
            entity.FormulatedBonus,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );
    }
}
