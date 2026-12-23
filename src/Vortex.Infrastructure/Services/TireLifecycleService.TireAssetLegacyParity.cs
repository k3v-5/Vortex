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

public partial class TireLifecycleService
{
    public async Task<Result<ValidateTireUniqueFolioResponse>> ValidateTireUniqueFolioLegacyAsync(
        int companyId,
        int folio,
        int? currentId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<ValidateTireUniqueFolioResponse>.Failure("Empresa inválida.");
        }

        var isUsed = await _dbContext.TireAssetCatalogRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == companyId &&
                           x.ConsecutiveNumber == folio &&
                           (!currentId.HasValue || x.Id != currentId.Value), ct);

        var message = isUsed
            ? "El Folio que ha elegido ya existe en la base de datos<br>Porfavor inténtelo con un nuevo Folio."
            : "Folio disponible";

        return Result<ValidateTireUniqueFolioResponse>.Success(new ValidateTireUniqueFolioResponse(isUsed, message));
    }

    public async Task<Result<GetTireLastConsecutiveResponse>> GetTireLastConsecutiveLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<GetTireLastConsecutiveResponse>.Failure("Empresa inválida.");
        }

        var maxConsecutive = await _dbContext.TireAssetCatalogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .MaxAsync(x => (int?)x.ConsecutiveNumber, ct) ?? 0;

        var nextConsecutive = maxConsecutive + 1;
        var projectPrefix = $"LL-{companyId:D2}-";

        return Result<GetTireLastConsecutiveResponse>.Success(
            new GetTireLastConsecutiveResponse(nextConsecutive, projectPrefix));
    }

    public async Task<Result<TireAssetLegacyDto>> GetTireAssetLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireAssetLegacyDto>.Failure("Empresa inválida.");
        }

        var entity = await _dbContext.TireAssetCatalogRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (entity is null)
        {
            return Result<TireAssetLegacyDto>.Failure("No se pudo cargar la información, por favor inténtelo de nuevo o llame a soporte.");
        }

        return Result<TireAssetLegacyDto>.Success(MapToTireAssetDto(entity));
    }

    public async Task<Result<IReadOnlyList<TireAssetLegacyDto>>> ListTireAssetsLegacyAsync(
        int companyId,
        string? search = null,
        int? warehouseId = null,
        int? statusId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<TireAssetLegacyDto>>.Failure("Empresa inválida.");
        }

        var query = _dbContext.TireAssetCatalogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => x.TireCode.ToLower().Contains(term) ||
                                     x.TireSeries.ToLower().Contains(term) ||
                                     (x.SupplierName != null && x.SupplierName.ToLower().Contains(term)));
        }

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(x => x.WarehouseId == warehouseId.Value);
        }

        if (statusId.HasValue && statusId.Value > 0)
        {
            query = query.Where(x => x.StatusId == statusId.Value);
        }

        var list = await query
            .OrderByDescending(x => x.ConsecutiveNumber)
            .Take(200)
            .Select(x => MapToTireAssetDto(x))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireAssetLegacyDto>>.Success(list);
    }

    public async Task<Result<TireAssetLegacyDto>> SaveTireAssetLegacyAsync(
        int companyId,
        SaveTireAssetLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireAssetLegacyDto>.Failure("Empresa requerida.");
        }

        if (request.Consecutivo <= 0)
        {
            return Result<TireAssetLegacyDto>.Failure("El consecutivo debe ser mayor a cero.");
        }

        var folioCheck = await ValidateTireUniqueFolioLegacyAsync(companyId, request.Consecutivo, request.Id, ct);
        if (folioCheck.IsSuccess && folioCheck.Value.IsFolioUsed)
        {
            return Result<TireAssetLegacyDto>.Failure("El Folio que ha elegido ya existe en la base de datos<br>Porfavor inténtelo con un nuevo Folio.");
        }

        var code = string.IsNullOrWhiteSpace(request.Codigo)
            ? $"LL-{request.Consecutivo}"
            : request.Codigo.Trim();

        var duplicateCode = await _dbContext.TireAssetCatalogRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == companyId &&
                           x.TireCode == code &&
                           (!request.Id.HasValue || x.Id != request.Id.Value), ct);

        if (duplicateCode)
        {
            return Result<TireAssetLegacyDto>.Failure("El codigo que ha elegido ya existe en la base de datos<br>Porfavor inténtelo con un nuevo codigo.");
        }

        TireAssetCatalogRecord entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.TireAssetCatalogRecords
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.Id.Value, ct)
                ?? throw new InvalidOperationException("Llanta no encontrada para actualizar.");

            entity.ConsecutiveNumber = request.Consecutivo;
            entity.TireCode = code;
            entity.TireSeries = request.Serie ?? entity.TireSeries;
            entity.Month = request.Mes ?? entity.Month;
            entity.Year = request.Anio ?? entity.Year;
            entity.PurchaseDate = request.FechaCompra ?? entity.PurchaseDate;
            entity.RegistrationDate = request.FechaAlta ?? entity.RegistrationDate;
            entity.TireTypeId = request.IdTipoLlanta ?? entity.TireTypeId;
            entity.TireTypeName = request.TipoNombre ?? entity.TireTypeName;
            entity.InvoiceId = request.IdFactura ?? entity.InvoiceId;
            entity.SupplierId = request.IdProveedor ?? entity.SupplierId;
            entity.SupplierName = request.NombreProveedor ?? entity.SupplierName;
            entity.DrawingTypeId = request.IdTipoDibujo ?? entity.DrawingTypeId;
            entity.UsageTypeId = request.IdTipoUso ?? entity.UsageTypeId;
            entity.UnitCost = request.Costo;
            entity.InitialDepth32nds = request.Profundidad;
            entity.StatusId = request.IdEstatus;
            entity.ConditionId = request.IdCondicion;
            entity.WarehouseId = request.IdAlmacen ?? entity.WarehouseId;
            entity.AssignedUnitId = request.IdUnidadAsignada ?? entity.AssignedUnitId;
            entity.AssignedUnitName = request.UnidadNombre ?? entity.AssignedUnitName;
            entity.AssignedUnitType = request.UnidadTipo ?? entity.AssignedUnitType;
            entity.Position = request.Posicion ?? entity.Position;
            entity.CurrentKm = request.Kms ?? entity.CurrentKm;
            entity.LifeKm = request.KmsVida ?? entity.LifeKm;
            entity.DotCode = request.Dot ?? entity.DotCode;
            entity.Observations = request.Observaciones ?? entity.Observations;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;
        }
        else
        {
            entity = new TireAssetCatalogRecord
            {
                CompanyId = companyId,
                ConsecutiveNumber = request.Consecutivo,
                TireCode = code,
                TireSeries = request.Serie ?? string.Empty,
                Month = request.Mes ?? DateTime.UtcNow.Month.ToString(),
                Year = request.Anio ?? DateTime.UtcNow.ToString("yy"),
                PurchaseDate = request.FechaCompra ?? DateTime.UtcNow,
                RegistrationDate = request.FechaAlta ?? DateTime.UtcNow,
                TireTypeId = request.IdTipoLlanta,
                TireTypeName = request.TipoNombre,
                InvoiceId = request.IdFactura,
                SupplierId = request.IdProveedor,
                SupplierName = request.NombreProveedor,
                DrawingTypeId = request.IdTipoDibujo,
                UsageTypeId = request.IdTipoUso,
                UnitCost = request.Costo,
                InitialDepth32nds = request.Profundidad,
                StatusId = request.IdEstatus,
                ConditionId = request.IdCondicion,
                WarehouseId = request.IdAlmacen,
                AssignedUnitId = request.IdUnidadAsignada,
                AssignedUnitName = request.UnidadNombre,
                AssignedUnitType = request.UnidadTipo,
                Position = request.Posicion,
                CurrentKm = request.Kms ?? 0m,
                LifeKm = request.KmsVida ?? 0m,
                DotCode = request.Dot,
                Observations = request.Observaciones,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            await _dbContext.TireAssetCatalogRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireAssetLegacyDto>.Success(MapToTireAssetDto(entity));
    }

    public async Task<Result<string>> DeleteTireAssetLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa inválida.");
        }

        var entity = await _dbContext.TireAssetCatalogRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (entity is null)
        {
            return Result<string>.Failure("La llanta no fue eliminada, contacte a soporte");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó la llanta");
    }

    public async Task<Result<BulkUploadTiresLegacyResult>> BulkUploadTiresLegacyAsync(
        int companyId,
        BulkUploadTiresLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<BulkUploadTiresLegacyResult>.Failure("Empresa requerida.");
        }

        if (request.Items == null || request.Items.Count == 0)
        {
            return Result<BulkUploadTiresLegacyResult>.Failure("Seleccione un archivo");
        }

        var errors = new List<string>();
        var inserted = 0;

        foreach (var item in request.Items)
        {
            var saveResult = await SaveTireAssetLegacyAsync(companyId, item, user, ct);
            if (saveResult.IsSuccess)
            {
                inserted++;
            }
            else
            {
                errors.Add($"Folio {item.Consecutivo}: {saveResult.Error}");
                if (!request.UploadValidOnly)
                {
                    return Result<BulkUploadTiresLegacyResult>.Failure(
                        $"Error al procesar llanta folio {item.Consecutivo}: {saveResult.Error}");
                }
            }
        }

        return Result<BulkUploadTiresLegacyResult>.Success(
            new BulkUploadTiresLegacyResult(request.Items.Count, inserted, errors));
    }

    private static TireAssetLegacyDto MapToTireAssetDto(TireAssetCatalogRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.ConsecutiveNumber,
            x.TireCode,
            x.TireSeries,
            x.Month,
            x.Year,
            x.PurchaseDate,
            x.RegistrationDate,
            x.TireTypeId,
            x.TireTypeName,
            x.InvoiceId,
            x.SupplierId,
            x.SupplierName,
            x.DrawingTypeId,
            x.UsageTypeId,
            x.UnitCost,
            x.InitialDepth32nds,
            x.StatusId,
            x.ConditionId,
            x.WarehouseId,
            x.AssignedUnitId,
            x.AssignedUnitName,
            x.AssignedUnitType,
            x.Position,
            x.CurrentKm,
            x.LifeKm,
            x.DotCode,
            x.Observations
        );
}
