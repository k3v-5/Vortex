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

public partial class MobileTelephonyService
{
    public async Task<Result<IReadOnlyList<MobileTelephonyAccessoryDto>>> GetAccessoriesLegacyAsync(
        int companyId,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MobileTelephonyAccessoryDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var query = _dbContext.MobileTelephonyAccessories.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var list = await query.OrderByDescending(x => x.Id)
            .Select(x => new MobileTelephonyAccessoryDto(
                x.Id, x.CompanyId, x.AccessoryType, x.Brand, x.SerialNumber, x.ConditionState,
                x.Description, x.CommercialValue, x.Supplier, x.PurchaseDateUtc, x.Status,
                x.CurrentAssignmentId, x.Notes, x.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MobileTelephonyAccessoryDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyAccessoryDto>> GetAccessoryByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<MobileTelephonyAccessoryDto>.Failure("Empresa e identificador de accesorio son obligatorios.");

        var x = await _dbContext.MobileTelephonyAccessories.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

        if (x is null)
            return Result<MobileTelephonyAccessoryDto>.Failure($"Accesorio {id} no encontrado.");

        return Result<MobileTelephonyAccessoryDto>.Success(MapToAccessoryDto(x));
    }

    public async Task<Result<MobileTelephonyAccessoryDto>> SaveAccessoryLegacyAsync(
        SaveMobileTelephonyAccessoryLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new SaveMobileTelephonyAccessoryLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<MobileTelephonyAccessoryDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var serialUpper = request.SerialNumber.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(serialUpper))
        {
            var duplicateSerial = await _dbContext.MobileTelephonyAccessories.AsNoTracking()
                .AnyAsync(a => a.CompanyId == request.CompanyId && !a.IsDeleted && a.Id != request.Id && a.SerialNumber == serialUpper, cancellationToken);
            if (duplicateSerial)
                return Result<MobileTelephonyAccessoryDto>.Failure($"El número de serie '{serialUpper}' ya existe en otro accesorio.");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        MobileTelephonyAccessory entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.MobileTelephonyAccessories
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == request.CompanyId && !a.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<MobileTelephonyAccessoryDto>.Failure($"Accesorio {request.Id} no encontrado.");

            entity = existing;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new MobileTelephonyAccessory
            {
                CompanyId = request.CompanyId,
                CreatedBy = actor,
                CreatedAtUtc = now,
                Status = request.CurrentAssignmentId.HasValue ? "ASIGNADO" : "DISPONIBLE"
            };
            _dbContext.MobileTelephonyAccessories.Add(entity);
        }

        entity.AccessoryType = request.AccessoryType.Trim().ToUpperInvariant();
        entity.Brand = request.Brand.Trim().ToUpperInvariant();
        entity.SerialNumber = serialUpper;
        entity.ConditionState = request.ConditionState.Trim().ToUpperInvariant();
        entity.Description = request.Description.Trim().ToUpperInvariant();
        entity.CommercialValue = request.CommercialValue;
        entity.Supplier = request.Supplier.Trim().ToUpperInvariant();
        entity.PurchaseDateUtc = request.PurchaseDateUtc == default ? now : request.PurchaseDateUtc;
        entity.CurrentAssignmentId = request.CurrentAssignmentId;
        entity.Notes = request.Notes?.Trim();
        if (!string.IsNullOrWhiteSpace(request.Status))
            entity.Status = request.Status.Trim().ToUpperInvariant();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<MobileTelephonyAccessoryDto>.Success(MapToAccessoryDto(entity));
    }

    public async Task<Result<string>> DeleteAccessoryLegacyAsync(
        int companyId,
        int id,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Empresa e identificador de accesorio son obligatorios.");

        var entity = await _dbContext.MobileTelephonyAccessories
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);
        if (entity is null)
            return Result<string>.Failure($"Accesorio {id} no encontrado.");

        var hasActiveLink = string.Equals(entity.Status, "ASIGNADO", StringComparison.OrdinalIgnoreCase) ||
            await _dbContext.MobileTelephonyAssignmentAccessories.AsNoTracking()
                .AnyAsync(l => l.CompanyId == companyId && l.AccessoryId == id && l.Status == "ACTIVO" && !l.IsDeleted, cancellationToken);
        if (hasActiveLink)
            return Result<string>.Failure("No es posible eliminar un accesorio que se encuentra asignado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Accesorio de telefonía eliminado correctamente.");
    }

    private static MobileTelephonyAccessoryDto MapToAccessoryDto(MobileTelephonyAccessory x) =>
        new(
            x.Id, x.CompanyId, x.AccessoryType, x.Brand, x.SerialNumber, x.ConditionState,
            x.Description, x.CommercialValue, x.Supplier, x.PurchaseDateUtc, x.Status,
            x.CurrentAssignmentId, x.Notes, x.CreatedAtUtc);
}
