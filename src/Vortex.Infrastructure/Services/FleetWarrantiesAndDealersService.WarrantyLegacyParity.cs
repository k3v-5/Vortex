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

public partial class FleetWarrantiesAndDealersService
{
    public async Task<Result<IReadOnlyList<ProductWarrantyLegacyDto>>> GetProductWarrantiesLegacyAsync(
        int companyId,
        int? unitId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.WarrantyClaimLegacyExtensions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.ClaimKind == "PRODUCT");

        if (unitId is > 0)
            query = query.Where(x => x.UnitId == unitId.Value);

        var items = await query
            .OrderByDescending(x => x.Id)
            .Select(x => MapProductWarrantyDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ProductWarrantyLegacyDto>>.Success(items);
    }

    public async Task<Result<(string Message, ProductWarrantyLegacyDto Data)>> SaveProductWarrantyLegacyAsync(
        SaveProductWarrantyLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.ProductId <= 0 && string.IsNullOrWhiteSpace(request.ProductName))
            return Result<(string, ProductWarrantyLegacyDto)>.Failure("No se pudo guardar, por favor contacte a soporte");

        var performer = NormalizeUser(request.User);
        WarrantyClaimLegacyExtension entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.WarrantyClaimLegacyExtensions
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && x.ClaimKind == "PRODUCT", cancellationToken);

            if (existing == null)
                return Result<(string, ProductWarrantyLegacyDto)>.Failure("No se pudo guardar, por favor contacte a soporte");

            entity = existing;
            entity.UpdatedBy = performer;
        }
        else
        {
            entity = new WarrantyClaimLegacyExtension
            {
                CompanyId = request.CompanyId,
                ClaimKind = "PRODUCT",
                Status = "REGISTRADA",
                CreatedBy = performer
            };
            _dbContext.WarrantyClaimLegacyExtensions.Add(entity);
        }

        entity.ProductId = request.ProductId;
        entity.ProductName = (request.ProductName ?? string.Empty).Trim();
        entity.UnitId = request.UnitId;
        entity.UnitNumber = (request.UnitNumber ?? string.Empty).Trim();
        entity.AgencyDealerId = request.SupplierId;
        entity.MileageKm = request.MileageKm;
        entity.ClaimDateUtc = request.SendDateUtc ?? DateTime.UtcNow;
        entity.Diagnosis = (request.Diagnosis ?? string.Empty).Trim();
        entity.Resolution = (request.Resolution ?? string.Empty).Trim();
        entity.RecoveredAmountMxn = Math.Round(request.CostMxn, 2, MidpointRounding.AwayFromZero);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<(string, ProductWarrantyLegacyDto)>.Success(("Guardado Correctamente", MapProductWarrantyDto(entity)));
    }

    public async Task<Result<string>> DeleteProductWarrantyLegacyAsync(
        int companyId,
        int warrantyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.WarrantyClaimLegacyExtensions
            .FirstOrDefaultAsync(x => x.Id == warrantyId && x.CompanyId == companyId && x.ClaimKind == "PRODUCT", cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        existing.DeletedBy = NormalizeUser(user);
        _dbContext.WarrantyClaimLegacyExtensions.Remove(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<IReadOnlyList<MaintenanceWarrantyLegacyDto>>> GetMaintenanceWarrantiesLegacyAsync(
        int companyId,
        int? unitId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.WarrantyClaimLegacyExtensions
            .AsNoTracking()
            .Include(x => x.PartItems)
            .Where(x => x.CompanyId == companyId && x.ClaimKind == "MAINTENANCE");

        if (unitId is > 0)
            query = query.Where(x => x.UnitId == unitId.Value);

        var items = await query.OrderByDescending(x => x.Id).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<MaintenanceWarrantyLegacyDto>>.Success(items.Select(MapMaintenanceWarrantyDto).ToList());
    }

    public async Task<Result<MaintenanceWarrantyLegacyDto>> GetMaintenanceWarrantyByIdLegacyAsync(
        int companyId,
        int claimId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.WarrantyClaimLegacyExtensions
            .AsNoTracking()
            .Include(x => x.PartItems)
            .FirstOrDefaultAsync(x => x.Id == claimId && x.CompanyId == companyId && x.ClaimKind == "MAINTENANCE", cancellationToken);

        return existing == null
            ? Result<MaintenanceWarrantyLegacyDto>.Failure("No se encontró la garantía solicitada.")
            : Result<MaintenanceWarrantyLegacyDto>.Success(MapMaintenanceWarrantyDto(existing));
    }

    public async Task<Result<(string Message, MaintenanceWarrantyLegacyDto Data)>> SaveMaintenanceWarrantyLegacyAsync(
        SaveMaintenanceWarrantyLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        bool hasAgency = request.AgencyDealerId is > 0 || !string.IsNullOrWhiteSpace(request.AgencyDealerName);
        bool hasWarrantyVendor = request.WarrantyVendorId is > 0 || !string.IsNullOrWhiteSpace(request.WarrantyVendorName);
        if (!hasAgency && !hasWarrantyVendor)
            return Result<(string, MaintenanceWarrantyLegacyDto)>.Failure("Debe seleccionar una Agencia");

        var performer = NormalizeUser(request.User);
        WarrantyClaimLegacyExtension entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.WarrantyClaimLegacyExtensions
                .Include(x => x.PartItems)
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && x.ClaimKind == "MAINTENANCE", cancellationToken);

            if (existing == null)
                return Result<(string, MaintenanceWarrantyLegacyDto)>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            entity = existing;
            entity.UpdatedBy = performer;
        }
        else
        {
            entity = new WarrantyClaimLegacyExtension
            {
                CompanyId = request.CompanyId,
                ClaimKind = "MAINTENANCE",
                Status = "REGISTRADA",
                CreatedBy = performer
            };
            _dbContext.WarrantyClaimLegacyExtensions.Add(entity);
        }

        entity.UnitId = request.UnitId;
        entity.UnitNumber = (request.UnitNumber ?? string.Empty).Trim().ToUpperInvariant();
        entity.ServiceOrderId = request.ServiceOrderId;
        entity.ClaimDateUtc = request.ClaimDateUtc ?? DateTime.UtcNow;
        entity.AgencyDealerId = request.AgencyDealerId;
        entity.AgencyDealerName = (request.AgencyDealerName ?? string.Empty).Trim();
        entity.WarrantyVendorId = request.WarrantyVendorId;
        entity.WarrantyVendorName = (request.WarrantyVendorName ?? string.Empty).Trim();
        entity.FailureType = (request.FailureType ?? string.Empty).Trim().ToUpperInvariant();
        entity.WarrantyFamilyId = request.WarrantyFamilyId;
        entity.WarrantyFamilyName = (request.WarrantyFamilyName ?? string.Empty).Trim();
        entity.WarrantyTypeId = request.WarrantyTypeId;
        entity.WarrantyTypeName = (request.WarrantyTypeName ?? string.Empty).Trim();
        entity.RecoveredAmountMxn = Math.Round(request.RecoveredAmountMxn, 2, MidpointRounding.AwayFromZero);
        entity.Diagnosis = (request.FailureDescription ?? string.Empty).Trim();
        entity.MileageKm = request.MileageKm;
        entity.WarrantyMaxMileageKm = request.WarrantyMaxMileageKm;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<(string, MaintenanceWarrantyLegacyDto)>.Success(($"Garantia {entity.Id} Guardado.", MapMaintenanceWarrantyDto(entity)));
    }

    public async Task<Result<string>> DeleteMaintenanceWarrantyLegacyAsync(
        int companyId,
        int claimId,
        string user,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.WarrantyClaimLegacyExtensions
            .FirstOrDefaultAsync(x => x.Id == claimId && x.CompanyId == companyId && x.ClaimKind == "MAINTENANCE", cancellationToken);

        if (existing == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        existing.DeletedBy = NormalizeUser(user);
        _dbContext.WarrantyClaimLegacyExtensions.Remove(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Garantia {claimId} Eliminado.");
    }

    public async Task<Result<(string Message, MaintenanceWarrantyPartItemLegacyDto Data)>> SaveMaintenanceWarrantyPartLegacyAsync(
        SaveMaintenanceWarrantyPartLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.WarrantyClaimLegacyExtensions
            .FirstOrDefaultAsync(x => x.Id == request.WarrantyClaimId && x.CompanyId == request.CompanyId && x.ClaimKind == "MAINTENANCE", cancellationToken);

        if (parent == null)
            return Result<(string, MaintenanceWarrantyPartItemLegacyDto)>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var performer = NormalizeUser(request.User);
        WarrantyClaimLegacyPartItem item;

        if (request.DetailId > 0)
        {
            var existing = await _dbContext.WarrantyClaimLegacyPartItems
                .FirstOrDefaultAsync(x => x.Id == request.DetailId && x.WarrantyClaimLegacyExtensionId == request.WarrantyClaimId && x.CompanyId == request.CompanyId, cancellationToken);

            if (existing == null)
                return Result<(string, MaintenanceWarrantyPartItemLegacyDto)>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            item = existing;
            item.UpdatedBy = performer;
        }
        else
        {
            item = new WarrantyClaimLegacyPartItem
            {
                CompanyId = request.CompanyId,
                WarrantyClaimLegacyExtensionId = parent.Id,
                CreatedBy = performer
            };
            _dbContext.WarrantyClaimLegacyPartItems.Add(item);
        }

        item.ArticleId = request.ArticleId;
        item.ArticleDescription = (request.ArticleDescription ?? string.Empty).Trim().ToUpperInvariant();
        item.UnitId = request.UnitId ?? parent.UnitId;
        item.Quantity = request.Quantity;
        item.UnitPrice = Math.Round(request.UnitPrice, 2, MidpointRounding.AwayFromZero);
        item.LineTotal = Math.Round(request.Quantity * item.UnitPrice, 2, MidpointRounding.AwayFromZero);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<(string, MaintenanceWarrantyPartItemLegacyDto)>.Success(($"Articulo {item.Id} Guardada", MapPartDto(item)));
    }

    public async Task<Result<string>> DeleteMaintenanceWarrantyPartLegacyAsync(
        int companyId,
        int detailId,
        string user,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.WarrantyClaimLegacyPartItems
            .FirstOrDefaultAsync(x => x.Id == detailId && x.CompanyId == companyId, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        existing.DeletedBy = NormalizeUser(user);
        _dbContext.WarrantyClaimLegacyPartItems.Remove(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"El registro <b>{detailId}</b> fue Cancelado!.");
    }

    public async Task<Result<IReadOnlyList<UnitActiveWarrantyAlertDto>>> GetUnitActiveWarrantiesLegacyAsync(
        int companyId,
        int? unitId,
        string? unitNumber,
        int currentOdometerKm,
        CancellationToken cancellationToken = default)
    {
        var results = new List<UnitActiveWarrantyAlertDto>();
        var normalizedUnit = (unitNumber ?? string.Empty).Trim().ToUpperInvariant();

        var claims = await _dbContext.WarrantyClaimLegacyExtensions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.WarrantyMaxMileageKm != null &&
                        ((unitId.HasValue && unitId > 0 && x.UnitId == unitId) ||
                         (!string.IsNullOrEmpty(normalizedUnit) && x.UnitNumber == normalizedUnit)))
            .ToListAsync(cancellationToken);

        foreach (var c in claims)
        {
            int maxKm = c.WarrantyMaxMileageKm ?? 0;
            bool overLimit = maxKm > 0 && currentOdometerKm > maxKm;
            results.Add(new UnitActiveWarrantyAlertDto(
                c.Id,
                string.IsNullOrWhiteSpace(c.Diagnosis) ? c.ProductName : c.Diagnosis,
                currentOdometerKm,
                maxKm,
                overLimit,
                overLimit ? "RED" : "NONE"));
        }

        if (!string.IsNullOrEmpty(normalizedUnit))
        {
            var vinWarranties = await _dbContext.VehicleVinWarrantyAssignments
                .AsNoTracking()
                .Where(v => v.CompanyId == companyId && v.UnitNumber.ToUpper() == normalizedUnit)
                .ToListAsync(cancellationToken);

            foreach (var v in vinWarranties)
            {
                bool overLimit = v.InitialWarrantyKm > 0 && currentOdometerKm > v.InitialWarrantyKm;
                results.Add(new UnitActiveWarrantyAlertDto(
                    v.Id,
                    v.BrandModel,
                    currentOdometerKm,
                    v.InitialWarrantyKm,
                    overLimit,
                    overLimit ? "RED" : "NONE"));
            }
        }

        return Result<IReadOnlyList<UnitActiveWarrantyAlertDto>>.Success(results);
    }

    private static string NormalizeUser(string? user) =>
        string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

    private static ProductWarrantyLegacyDto MapProductWarrantyDto(WarrantyClaimLegacyExtension x) => new(
        x.Id, x.CompanyId, x.ProductId ?? 0, x.ProductName, x.UnitId, x.UnitNumber,
        x.AgencyDealerId, x.MileageKm, x.ClaimDateUtc, x.Diagnosis, x.Resolution, x.RecoveredAmountMxn, x.Status);

    private static MaintenanceWarrantyPartItemLegacyDto MapPartDto(WarrantyClaimLegacyPartItem p) => new(
        p.Id, p.WarrantyClaimLegacyExtensionId, p.ArticleId, p.ArticleDescription, p.UnitId, p.Quantity, p.UnitPrice, p.LineTotal);

    private static MaintenanceWarrantyLegacyDto MapMaintenanceWarrantyDto(WarrantyClaimLegacyExtension x) => new(
        x.Id, x.CompanyId, x.UnitId, x.UnitNumber, x.ServiceOrderId, x.ClaimDateUtc,
        x.AgencyDealerId, x.AgencyDealerName, x.WarrantyVendorId, x.WarrantyVendorName,
        x.FailureType, x.WarrantyFamilyId, x.WarrantyFamilyName, x.WarrantyTypeId, x.WarrantyTypeName,
        x.RecoveredAmountMxn, x.Diagnosis, x.MileageKm, x.WarrantyMaxMileageKm, x.Status,
        x.PartItems.Where(p => !p.IsDeleted).OrderBy(p => p.Id).Select(MapPartDto).ToList());
}
