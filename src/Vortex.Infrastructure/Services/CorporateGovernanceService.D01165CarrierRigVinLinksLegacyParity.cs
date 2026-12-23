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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<CarrierRigVinBitacoraLinkLegacyDto>>> QueryCarrierRigVinLinksLegacyAsync(
        int companyId,
        string? vinCode = null,
        string? referenceCode = null,
        int? customerId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CarrierRigVinBitacoraLinkLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.CarrierRigVinBitacoraLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO");

        if (!string.IsNullOrWhiteSpace(vinCode))
            query = query.Where(x => x.VinCode.Contains(vinCode.Trim()));

        if (!string.IsNullOrWhiteSpace(referenceCode))
            query = query.Where(x => x.ReferenceCode.Contains(referenceCode.Trim()));

        if (customerId is > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<CarrierRigVinBitacoraLinkLegacyDto>>.Success(rows.Select(MapCarrierVinDto).ToList());
    }

    public async Task<Result<CarrierRigVinBitacoraLinkLegacyDto>> UpsertCarrierRigVinLegacyAsync(
        UpsertCarrierRigVinLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCarrierRigVinLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CarrierRigVinBitacoraLinkLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        CarrierRigVinBitacoraLinkRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.CarrierRigVinBitacoraLinkRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<CarrierRigVinBitacoraLinkLegacyDto>.Failure($"Registro de VIN #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new CarrierRigVinBitacoraLinkRecord
            {
                CompanyId = request.CompanyId,
                Status = "PENDIENTE",
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.CarrierRigVinBitacoraLinkRecords.Add(entity);
        }

        entity.CustomerId = request.CustomerId;
        entity.CustomerName = request.CustomerName.Trim();
        entity.VinCode = request.VinCode.Trim().ToUpperInvariant();
        entity.ReferenceCode = request.ReferenceCode.Trim().ToUpperInvariant();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<CarrierRigVinBitacoraLinkLegacyDto>.Success(MapCarrierVinDto(entity));
    }

    public async Task<Result<CarrierRigVinBitacoraLinkLegacyDto>> LinkCarrierRigVinToBitacoraLegacyAsync(
        LinkVinToBitacoraLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.VinRecordId <= 0 || request.BitacoraId <= 0)
            return Result<CarrierRigVinBitacoraLinkLegacyDto>.Failure("CompanyId, VinRecordId y BitacoraId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.CarrierRigVinBitacoraLinkRecords
            .FirstOrDefaultAsync(x => x.Id == request.VinRecordId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<CarrierRigVinBitacoraLinkLegacyDto>.Failure($"VIN #{request.VinRecordId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.BitacoraId = request.BitacoraId;
        entity.IsLinked = true;
        entity.LinkReason = request.LinkReason.Trim();
        entity.Status = "LIGADO";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CarrierRigVinBitacoraLinkLegacyDto>.Success(MapCarrierVinDto(entity));
    }

    public async Task<Result<CarrierRigVinBitacoraLinkLegacyDto>> CancelCarrierRigVinLegacyAsync(
        int companyId,
        int vinRecordId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vinRecordId <= 0)
            return Result<CarrierRigVinBitacoraLinkLegacyDto>.Failure("CompanyId y VinRecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.CarrierRigVinBitacoraLinkRecords
            .FirstOrDefaultAsync(x => x.Id == vinRecordId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<CarrierRigVinBitacoraLinkLegacyDto>.Failure($"VIN #{vinRecordId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";
        entity.CanceledBy = actor;
        entity.LinkReason = "CANCELACION DESDE LIGAR VINES A BITACORA";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CarrierRigVinBitacoraLinkLegacyDto>.Success(MapCarrierVinDto(entity));
    }

    private static CarrierRigVinBitacoraLinkLegacyDto MapCarrierVinDto(CarrierRigVinBitacoraLinkRecord x) => new(
        x.Id, x.CompanyId, x.CustomerId, x.CustomerName, x.VinCode, x.ReferenceCode,
        x.BitacoraId, x.IsLinked, x.LinkReason, x.Status);
}
