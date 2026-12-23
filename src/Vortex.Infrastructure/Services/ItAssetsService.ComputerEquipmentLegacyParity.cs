using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ItAssetsService
{
    public async Task<Result<ComputerAssetLegacyDto>> SaveComputerAssetLegacyAsync(
        SaveComputerAssetLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAssetLegacyDto>.Failure("La solicitud de equipo de cómputo no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<ComputerAssetLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(request.SerialNumber))
            return Result<ComputerAssetLegacyDto>.Failure("El número de serie del equipo es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Brand) || string.IsNullOrWhiteSpace(request.Model))
            return Result<ComputerAssetLegacyDto>.Failure("La marca y modelo del equipo son obligatorios.");

        ComputerAsset? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.ComputerAssets
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<ComputerAssetLegacyDto>.Failure($"No se encontró el equipo de cómputo con ID {request.Id.Value}.");

            entity.SerialNumber = request.SerialNumber.Trim();
            entity.Brand = request.Brand.Trim();
            entity.Model = request.Model.Trim();
            entity.Processor = request.Processor?.Trim() ?? string.Empty;
            entity.RamGb = request.RamGb > 0 ? request.RamGb : 8;
            entity.CommercialValue = request.CommercialValue;
            entity.Vendor = request.Vendor?.Trim() ?? string.Empty;
            entity.PurchaseDate = request.PurchaseDate;
            entity.Hostname = request.Hostname?.Trim() ?? string.Empty;
            entity.OperatingSystem = string.IsNullOrWhiteSpace(request.OperatingSystem) ? "Windows 11 Pro" : request.OperatingSystem.Trim();
            entity.WarrantyExpirationDate = request.WarrantyExpirationDate;
            entity.ComputerTypeId = request.ComputerTypeId > 0 ? request.ComputerTypeId : 1;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new ComputerAsset
            {
                CompanyId = request.CompanyId,
                SerialNumber = request.SerialNumber.Trim(),
                Brand = request.Brand.Trim(),
                Model = request.Model.Trim(),
                Processor = request.Processor?.Trim() ?? string.Empty,
                RamGb = request.RamGb > 0 ? request.RamGb : 8,
                CommercialValue = request.CommercialValue,
                Vendor = request.Vendor?.Trim() ?? string.Empty,
                PurchaseDate = request.PurchaseDate,
                Hostname = request.Hostname?.Trim() ?? string.Empty,
                OperatingSystem = string.IsNullOrWhiteSpace(request.OperatingSystem) ? "Windows 11 Pro" : request.OperatingSystem.Trim(),
                WarrantyExpirationDate = request.WarrantyExpirationDate,
                ComputerTypeId = request.ComputerTypeId > 0 ? request.ComputerTypeId : 1,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _dbContext.ComputerAssets.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new ComputerAssetLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.SerialNumber,
            entity.Brand,
            entity.Model,
            entity.Processor,
            entity.RamGb,
            entity.CommercialValue,
            entity.Vendor,
            entity.PurchaseDate,
            entity.Hostname,
            entity.OperatingSystem,
            entity.WarrantyExpirationDate,
            entity.ComputerTypeId,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<ComputerAssetLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteComputerAssetLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _dbContext.ComputerAssets
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró el equipo de cómputo con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Equipo de cómputo con ID {id} eliminado exitosamente.");
    }

    public async Task<Result<ComputerAccessoryLegacyDto>> SaveComputerAccessoryLegacyAsync(
        SaveComputerAccessoryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAccessoryLegacyDto>.Failure("La solicitud de accesorio de cómputo no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<ComputerAccessoryLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(request.AccessoryType))
            return Result<ComputerAccessoryLegacyDto>.Failure("El tipo de accesorio es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Brand))
            return Result<ComputerAccessoryLegacyDto>.Failure("La marca del accesorio es obligatoria.");

        ComputerAccessory? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.ComputerAccessories
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<ComputerAccessoryLegacyDto>.Failure($"No se encontró el accesorio de cómputo con ID {request.Id.Value}.");

            entity.AccessoryType = request.AccessoryType.Trim();
            entity.Brand = request.Brand.Trim();
            entity.Model = request.Model?.Trim() ?? string.Empty;
            entity.SerialNumber = request.SerialNumber?.Trim() ?? string.Empty;
            entity.CommercialValue = request.CommercialValue;
            entity.PurchaseDate = request.PurchaseDate;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new ComputerAccessory
            {
                CompanyId = request.CompanyId,
                AccessoryType = request.AccessoryType.Trim(),
                Brand = request.Brand.Trim(),
                Model = request.Model?.Trim() ?? string.Empty,
                SerialNumber = request.SerialNumber?.Trim() ?? string.Empty,
                CommercialValue = request.CommercialValue,
                PurchaseDate = request.PurchaseDate,
                Status = "DISPONIBLE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _dbContext.ComputerAccessories.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new ComputerAccessoryLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.AccessoryType,
            entity.Brand,
            entity.Model,
            entity.SerialNumber,
            entity.CommercialValue,
            request.Vendor ?? string.Empty,
            entity.PurchaseDate,
            request.Description ?? string.Empty,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<ComputerAccessoryLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteComputerAccessoryLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _dbContext.ComputerAccessories
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró el accesorio de cómputo con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Accesorio de cómputo con ID {id} eliminado exitosamente.");
    }
}
