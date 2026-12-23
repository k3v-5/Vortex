using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ItAssets.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ItAssetsService
{
    public async Task<Result<IReadOnlyList<ComputerAssetDto>>> GetComputerAssetsAsync(int companyId, string? filter = null, string? status = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.ComputerAssets.Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(c => c.SerialNumber.ToLower().Contains(f)
                                  || c.Hostname.ToLower().Contains(f)
                                  || c.Brand.ToLower().Contains(f)
                                  || c.Model.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var types = await _dbContext.ComputerTypes.Where(t => t.CompanyId == companyId && !t.IsDeleted).ToDictionaryAsync(t => t.Id, t => t.Description, ct);

        var list = await query.OrderByDescending(c => c.CreatedAtUtc).ToListAsync(ct);

        var dtos = list.Select(c => new ComputerAssetDto(
            c.Id,
            c.CompanyId,
            c.SerialNumber,
            c.Brand,
            c.Model,
            c.Processor,
            c.RamGb,
            c.CommercialValue,
            c.Vendor,
            c.PurchaseDate,
            c.Status,
            c.Hostname,
            c.OperatingSystem,
            c.WarrantyExpirationDate,
            c.ComputerTypeId,
            types.TryGetValue(c.ComputerTypeId, out var desc) ? desc : "Estándar",
            c.CreatedAtUtc
        )).ToList();

        return Result<IReadOnlyList<ComputerAssetDto>>.Success(dtos);
    }

    public async Task<Result<ComputerAssetDto>> GetComputerAssetByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var c = await _dbContext.ComputerAssets.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (c == null)
            return Result<ComputerAssetDto>.Failure($"No se encontró el activo de cómputo con ID {id}.");

        var type = await _dbContext.ComputerTypes.FirstOrDefaultAsync(t => t.Id == c.ComputerTypeId && t.CompanyId == companyId && !t.IsDeleted, ct);

        var dto = new ComputerAssetDto(
            c.Id,
            c.CompanyId,
            c.SerialNumber,
            c.Brand,
            c.Model,
            c.Processor,
            c.RamGb,
            c.CommercialValue,
            c.Vendor,
            c.PurchaseDate,
            c.Status,
            c.Hostname,
            c.OperatingSystem,
            c.WarrantyExpirationDate,
            c.ComputerTypeId,
            type?.Description ?? "Estándar",
            c.CreatedAtUtc
        );

        return Result<ComputerAssetDto>.Success(dto);
    }

    public async Task<Result<ComputerAssetDto>> CreateComputerAssetAsync(CreateComputerAssetRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAssetDto>.Failure("La solicitud de alta de equipo de cómputo es nula.");

        var exists = await _dbContext.ComputerAssets.AnyAsync(c => c.CompanyId == companyId && c.SerialNumber == request.SerialNumber && !c.IsDeleted, ct);
        if (exists)
            return Result<ComputerAssetDto>.Failure($"El número de serie '{request.SerialNumber}' ya está registrado en la empresa.");

        var asset = new ComputerAsset
        {
            CompanyId = companyId,
            SerialNumber = request.SerialNumber.Trim().ToUpperInvariant(),
            Brand = request.Brand.Trim(),
            Model = request.Model.Trim(),
            Processor = request.Processor?.Trim() ?? string.Empty,
            RamGb = request.RamGb,
            CommercialValue = request.CommercialValue,
            Vendor = request.Vendor?.Trim() ?? string.Empty,
            PurchaseDate = request.PurchaseDate,
            Status = "ACTIVO",
            Hostname = request.Hostname?.Trim() ?? string.Empty,
            OperatingSystem = request.OperatingSystem?.Trim() ?? "Windows 11 Pro",
            WarrantyExpirationDate = request.WarrantyExpirationDate,
            ComputerTypeId = request.ComputerTypeId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "IT_ADMIN"
        };

        _dbContext.ComputerAssets.Add(asset);
        await _dbContext.SaveChangesAsync(ct);

        return await GetComputerAssetByIdAsync(asset.Id, companyId, ct);
    }

    public async Task<Result<ComputerAssetDto>> UpdateComputerAssetAsync(int id, UpdateComputerAssetRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAssetDto>.Failure("La solicitud de actualización de equipo de cómputo es nula.");

        var asset = await _dbContext.ComputerAssets.FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (asset == null)
            return Result<ComputerAssetDto>.Failure($"No se encontró el activo de cómputo con ID {id}.");

        asset.Brand = request.Brand.Trim();
        asset.Model = request.Model.Trim();
        asset.Processor = request.Processor?.Trim() ?? string.Empty;
        asset.RamGb = request.RamGb;
        asset.CommercialValue = request.CommercialValue;
        asset.Vendor = request.Vendor?.Trim() ?? string.Empty;
        asset.Hostname = request.Hostname?.Trim() ?? string.Empty;
        asset.OperatingSystem = request.OperatingSystem?.Trim() ?? "Windows 11 Pro";
        asset.WarrantyExpirationDate = request.WarrantyExpirationDate;
        asset.ComputerTypeId = request.ComputerTypeId;
        asset.Status = request.Status;
        asset.UpdatedAtUtc = DateTime.UtcNow;
        asset.UpdatedBy = "IT_ADMIN";

        await _dbContext.SaveChangesAsync(ct);

        return await GetComputerAssetByIdAsync(asset.Id, companyId, ct);
    }

    public async Task<Result<IReadOnlyList<ComputerTypeDto>>> GetComputerTypesAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var types = await _dbContext.ComputerTypes
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.Description)
            .ToListAsync(ct);

        var dtos = types.Select(t => new ComputerTypeDto(
            t.Id,
            t.CompanyId,
            t.Code,
            t.Description,
            t.IsActive,
            t.CreatedAtUtc
        )).ToList();

        return Result<IReadOnlyList<ComputerTypeDto>>.Success(dtos);
    }

    public async Task<Result<ComputerTypeDto>> CreateComputerTypeAsync(CreateComputerTypeRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerTypeDto>.Failure("La solicitud de tipo de equipo es nula.");

        var exists = await _dbContext.ComputerTypes.AnyAsync(t => t.CompanyId == companyId && t.Code == request.Code && !t.IsDeleted, ct);
        if (exists)
            return Result<ComputerTypeDto>.Failure($"Ya existe un tipo de equipo con la clave '{request.Code}'.");

        var type = new ComputerType
        {
            CompanyId = companyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "IT_ADMIN"
        };

        _dbContext.ComputerTypes.Add(type);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new ComputerTypeDto(type.Id, type.CompanyId, type.Code, type.Description, type.IsActive, type.CreatedAtUtc);
        return Result<ComputerTypeDto>.Success(dto);
    }
}
