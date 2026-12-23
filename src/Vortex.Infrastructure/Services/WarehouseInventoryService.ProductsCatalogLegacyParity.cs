using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<ProductMasterLegacyResultDto>> SaveProductMasterLegacyAsync(
        SaveProductMasterLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0)
            return Result<ProductMasterLegacyResultDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<ProductMasterLegacyResultDto>.Failure("La descripción del producto es obligatoria.");

        if (request.FamilyId <= 0)
            return Result<ProductMasterLegacyResultDto>.Failure("Debe seleccionar una familia de producto.");

        if (request.IsAuthorized && string.IsNullOrWhiteSpace(request.AuthorizerName))
            return Result<ProductMasterLegacyResultDto>.Failure("Debe especificar la persona que autoriza el producto.");

        if (!string.IsNullOrWhiteSpace(request.ImageFileName))
        {
            var imgExt = Path.GetExtension(request.ImageFileName).ToLowerInvariant();
            if (imgExt != ".jpg" && imgExt != ".jpeg")
                return Result<ProductMasterLegacyResultDto>.Failure("Solo se permiten archivos de imagen .jpg");
        }

        if (!string.IsNullOrWhiteSpace(request.DocumentFileName))
        {
            var docExt = Path.GetExtension(request.DocumentFileName).ToLowerInvariant();
            if (docExt != ".pdf")
                return Result<ProductMasterLegacyResultDto>.Failure("Solo se permiten documentos en formato .pdf");
        }

        var autoCodeRule = await IsRuleActiveAsync(request.CompanyId, "CONFIGURACION_CODIGO_PRODUCTO_AUTOMATICO", ct);
        var requireBrandRule = request.RequireBrand || await IsRuleActiveAsync(request.CompanyId, "CONFIGURACION_PRODUCTOS_MARCA_OBLIGATORIA", ct);

        if (requireBrandRule && request.BrandId <= 0)
            return Result<ProductMasterLegacyResultDto>.Failure("Debe seleccionar una marca para el producto.");

        var code = (request.Code ?? string.Empty).Trim();
        if (!autoCodeRule && string.IsNullOrWhiteSpace(code))
            return Result<ProductMasterLegacyResultDto>.Failure("El código del producto es obligatorio.");

        var family = await _dbContext.ProductFamilies
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == request.FamilyId && f.CompanyId == request.CompanyId && !f.IsDeleted, ct);

        var isTire = request.IsTireFamily ||
                     (family != null && family.Name.Contains("LLANTAS", StringComparison.OrdinalIgnoreCase));

        if (isTire)
        {
            if (!request.TireTypeId.HasValue || request.TireTypeId.Value <= 0)
                return Result<ProductMasterLegacyResultDto>.Failure("Debe seleccionar un tipo de llanta.");

            var dupTire = await _dbContext.ProductMasterLegacyRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.CompanyId == request.CompanyId &&
                    !p.IsDeleted &&
                    p.TireTypeId == request.TireTypeId.Value &&
                    p.Id != request.Id, ct);

            if (dupTire != null)
            {
                return Result<ProductMasterLegacyResultDto>.Failure(
                    $"El producto {dupTire.Code} - {dupTire.Description} ya cuenta con el tipo de llanta seleccionado. Favor de Revisar");
            }
        }

        if (autoCodeRule && string.IsNullOrWhiteSpace(code))
        {
            var nextSeq = await _dbContext.ProductMasterLegacyRecords
                .IgnoreQueryFilters()
                .CountAsync(p => p.CompanyId == request.CompanyId, ct) + 1;
            code = $"PRD-{request.CompanyId:D2}-{nextSeq:D6}";
        }

        var existingSameCode = await _dbContext.ProductMasterLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p =>
                p.CompanyId == request.CompanyId &&
                p.Code == code &&
                p.Id != request.Id, ct);

        if (existingSameCode != null)
        {
            if (!existingSameCode.IsDeleted)
            {
                return Result<ProductMasterLegacyResultDto>.Success(
                    new ProductMasterLegacyResultDto(
                        -1,
                        $"Ya existe un producto registrado con el codigo {code}.",
                        existingSameCode.Id,
                        code,
                        existingSameCode.Description,
                        false));
            }

            return Result<ProductMasterLegacyResultDto>.Success(
                new ProductMasterLegacyResultDto(
                    -2,
                    $"El producto con codigo {code} se encuentra inactivo o eliminado y puede reactivarse.",
                    existingSameCode.Id,
                    code,
                    existingSameCode.Description,
                    true));
        }

        if (request.SerialNumbers != null && request.SerialNumbers.Count > 0)
        {
            var normalizedSerials = request.SerialNumbers
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .ToList();

            var hasBatchDup = normalizedSerials.Count != normalizedSerials.Distinct(StringComparer.OrdinalIgnoreCase).Count();
            var hasDbDup = await _dbContext.ProductSerialRecords
                .AnyAsync(s =>
                    s.CompanyId == request.CompanyId &&
                    !s.IsDeleted &&
                    normalizedSerials.Contains(s.SerialNumber) &&
                    s.ProductId != request.Id, ct);

            if (hasBatchDup || hasDbDup)
            {
                return Result<ProductMasterLegacyResultDto>.Success(
                    new ProductMasterLegacyResultDto(
                        -3,
                        "No fue posible registrar los números de serie ya que se encuentran duplicados.",
                        request.Id,
                        code,
                        request.Description.Trim(),
                        false));
            }
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        ProductMasterLegacyRecord? entity;
        var isUpdate = request.Id > 0;

        if (isUpdate)
        {
            entity = await _dbContext.ProductMasterLegacyRecords
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

            if (entity == null)
                return Result<ProductMasterLegacyResultDto>.Failure("Producto no encontrado.");

            if (entity.ControlBySerialNumber && !request.ControlBySerialNumber)
            {
                var hasSerialHistory = await _dbContext.ProductSerialRecords
                    .AnyAsync(s => s.CompanyId == request.CompanyId && s.ProductId == entity.Id && !s.IsDeleted, ct);
                if (hasSerialHistory)
                    return Result<ProductMasterLegacyResultDto>.Failure(
                        "No se puede desactivar control por número de serie porque existen series registradas para este producto.");
            }

            ApplyProductFields(entity, request, code, actor, now);
        }
        else
        {
            entity = new ProductMasterLegacyRecord
            {
                CompanyId = request.CompanyId,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            ApplyProductFields(entity, request, code, actor, now);
            _dbContext.ProductMasterLegacyRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        if (request.SerialNumbers != null && request.SerialNumbers.Count > 0)
        {
            foreach (var sn in request.SerialNumbers.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var alreadyAttached = await _dbContext.ProductSerialRecords
                    .AnyAsync(s => s.CompanyId == request.CompanyId && s.ProductId == entity.Id && s.SerialNumber == sn && !s.IsDeleted, ct);
                if (!alreadyAttached)
                {
                    _dbContext.ProductSerialRecords.Add(new ProductSerialRecord
                    {
                        CompanyId = request.CompanyId,
                        ProductId = entity.Id,
                        SerialNumber = sn,
                        Status = "ACTIVO",
                        CreatedAtUtc = now,
                        CreatedBy = actor
                    });
                }
            }
            await _dbContext.SaveChangesAsync(ct);
        }

        var message = isUpdate ? $"El registro {entity.Id} fue actualizado!." : $"El registro {entity.Id} fue guardado!.";
        return Result<ProductMasterLegacyResultDto>.Success(
            new ProductMasterLegacyResultDto(entity.Id, message, entity.Id, entity.Code, entity.Description, false));
    }

    public async Task<Result<ProductMasterLegacyResultDto>> ReactivateProductMasterLegacyAsync(
        int companyId,
        int productId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || productId <= 0)
            return Result<ProductMasterLegacyResultDto>.Failure("Empresa y producto requeridos.");

        var entity = await _dbContext.ProductMasterLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == productId && p.CompanyId == companyId && p.IsDeleted, ct);

        if (entity == null)
            return Result<ProductMasterLegacyResultDto>.Failure("Producto eliminado no encontrado.");

        entity.IsDeleted = false;
        entity.DeletedAtUtc = null;
        entity.DeletedBy = null;
        entity.IsActive = true;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<ProductMasterLegacyResultDto>.Success(
            new ProductMasterLegacyResultDto(
                entity.Id,
                $"El producto:{entity.Code} fue reactivado",
                entity.Id,
                entity.Code,
                entity.Description,
                false));
    }

    public async Task<Result<ProductMasterLegacyRecord>> GetProductMasterByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<ProductMasterLegacyRecord>.Failure("Empresa y producto requeridos.");

        var entity = await _dbContext.ProductMasterLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        return entity == null
            ? Result<ProductMasterLegacyRecord>.Failure("Producto no encontrado.")
            : Result<ProductMasterLegacyRecord>.Success(entity);
    }

    public async Task<Result<string>> DeleteProductMasterLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Empresa y producto requeridos.");

        var entity = await _dbContext.ProductMasterLegacyRecords
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Producto no encontrado.");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro {id} fue eliminado.");
    }

    private async Task<bool> IsRuleActiveAsync(int companyId, string ruleCode, CancellationToken ct) =>
        await _dbContext.WorkflowActiveValidationRules
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == companyId && r.ValidationRuleCode == ruleCode && r.IsActiveForCompany && !r.IsDeleted, ct);

    private static void ApplyProductFields(
        ProductMasterLegacyRecord entity,
        SaveProductMasterLegacyRequest request,
        string code,
        string actor,
        DateTime now)
    {
        entity.Code = code;
        entity.Description = request.Description.Trim();
        entity.FamilyId = request.FamilyId;
        entity.SubFamilyId = request.SubFamilyId;
        entity.BrandId = request.BrandId;
        entity.TireTypeId = request.TireTypeId;
        entity.UnitOfMeasure = string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PZA" : request.UnitOfMeasure.Trim();
        entity.CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant();
        entity.UnitPrice = request.UnitPrice;
        entity.IsAuthorized = request.IsAuthorized;
        entity.AuthorizerName = request.AuthorizerName?.Trim();
        entity.ControlBySerialNumber = request.ControlBySerialNumber;
        entity.UsefulLifeValue = request.UsefulLifeValue;
        entity.ImageExtension = string.IsNullOrWhiteSpace(request.ImageFileName) ? entity.ImageExtension : Path.GetExtension(request.ImageFileName).ToLowerInvariant();
        entity.DocumentExtension = string.IsNullOrWhiteSpace(request.DocumentFileName) ? entity.DocumentExtension : Path.GetExtension(request.DocumentFileName).ToLowerInvariant();
        entity.Specifications = request.Specifications?.Trim();
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
    }
}
