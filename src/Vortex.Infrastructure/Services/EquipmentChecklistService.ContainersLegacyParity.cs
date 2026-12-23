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

public partial class EquipmentChecklistService
{
    public async Task<Result<ContainerLegacyCatalogsDto>> GetContainerLegacyCatalogsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ContainerLegacyCatalogsDto>.Failure("Empresa requerida.");

        var existing = await _dbContext.ContainerLegacyCatalogEntries
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.CatalogType)
            .ThenBy(c => c.DisplayOrder)
            .ToListAsync(cancellationToken);

        if (existing.Count == 0)
        {
            var defaults = new[]
            {
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "SIZE", Code = "20_STD", Name = "20 pies Estándar", DisplayOrder = 1 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "SIZE", Code = "40_STD", Name = "40 pies Estándar", DisplayOrder = 2 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "SIZE", Code = "40_HC", Name = "40 pies High Cube", DisplayOrder = 3 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "TRIP_TYPE", Code = "IMPORTACION", Name = "Importación", DisplayOrder = 1 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "TRIP_TYPE", Code = "EXPORTACION", Name = "Exportación", DisplayOrder = 2 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "TRIP_TYPE", Code = "VACIO", Name = "Vacío / Reposicionamiento", DisplayOrder = 3 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "SUB_STATUS", Code = "EN_PATIO", Name = "En Patio", DisplayOrder = 1 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "SUB_STATUS", Code = "EN_MANIOBRA", Name = "En Maniobra", DisplayOrder = 2 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "SUB_STATUS", Code = "DESCARGADO", Name = "Descargado", DisplayOrder = 3 },
                new ContainerLegacyCatalogEntry { CompanyId = companyId, CatalogType = "SUB_STATUS", Code = "ENTREGADO", Name = "Entregado", DisplayOrder = 4 }
            };
            _dbContext.ContainerLegacyCatalogEntries.AddRange(defaults);
            await _dbContext.SaveChangesAsync(cancellationToken);
            existing = defaults.ToList();
        }

        static IReadOnlyList<ContainerLegacyCatalogItemDto> MapType(IEnumerable<ContainerLegacyCatalogEntry> items, string type) =>
            items.Where(i => i.CatalogType == type)
                .OrderBy(i => i.DisplayOrder)
                .Select(i => new ContainerLegacyCatalogItemDto(i.Id, i.CatalogType, i.Code, i.Name, i.DisplayOrder))
                .ToList();

        return Result<ContainerLegacyCatalogsDto>.Success(new ContainerLegacyCatalogsDto(
            MapType(existing, "SIZE"),
            MapType(existing, "TRIP_TYPE"),
            MapType(existing, "SUB_STATUS")));
    }

    public async Task<Result<IReadOnlyList<ContainerInventoryLegacyDetailDto>>> SearchContainersLegacyAsync(
        int companyId,
        SearchContainerInventoryLegacyRequest filter,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ContainerInventoryLegacyDetailDto>>.Failure("Empresa requerida.");

        var query = from c in _dbContext.YardContainerInventories.IgnoreQueryFilters()
                    join ext in _dbContext.ContainerInventoryLegacyExtensions.IgnoreQueryFilters()
                        on c.Id equals ext.YardContainerInventoryId into extGroup
                    from ext in extGroup.DefaultIfEmpty()
                    where c.CompanyId == companyId && !c.IsDeleted && (ext == null || !ext.IsDeleted)
                    select new { Container = c, Ext = ext };

        if (!string.IsNullOrWhiteSpace(filter.ContainerNumber))
        {
            var term = filter.ContainerNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.Container.ContainerNumber.ToUpper().Contains(term));
        }
        if (filter.UnitReceiveId is > 0)
            query = query.Where(x => x.Ext != null && x.Ext.UnitReceiveId == filter.UnitReceiveId);
        if (filter.DeliveryUnitId is > 0)
            query = query.Where(x => x.Ext != null && x.Ext.DeliveryUnitId == filter.DeliveryUnitId);
        if (filter.ClientId is > 0)
            query = query.Where(x => x.Ext != null && x.Ext.ClientId == filter.ClientId);
        if (filter.SubClientId is > 0)
            query = query.Where(x => x.Ext != null && x.Ext.SubClientId == filter.SubClientId);
        if (!string.IsNullOrWhiteSpace(filter.Observations))
        {
            var obs = filter.Observations.Trim().ToLower();
            query = query.Where(x => x.Ext != null && x.Ext.Observations.ToLower().Contains(obs));
        }
        if (!string.IsNullOrWhiteSpace(filter.CpFolio))
        {
            var cp = filter.CpFolio.Trim().ToUpperInvariant();
            query = query.Where(x => x.Ext != null && x.Ext.CpFolio.ToUpper().Contains(cp));
        }
        if (!string.IsNullOrWhiteSpace(filter.TripType))
            query = query.Where(x => x.Ext != null && x.Ext.TripType == filter.TripType.Trim());
        if (!string.IsNullOrWhiteSpace(filter.BookingReference))
        {
            var bk = filter.BookingReference.Trim().ToUpperInvariant();
            query = query.Where(x => x.Ext != null && x.Ext.BookingReference.ToUpper().Contains(bk));
        }
        if (!string.IsNullOrWhiteSpace(filter.SealCode))
        {
            var seal = filter.SealCode.Trim().ToUpperInvariant();
            query = query.Where(x => x.Ext != null && x.Ext.SealCode.ToUpper().Contains(seal));
        }
        if (!string.IsNullOrWhiteSpace(filter.OriginLocality))
        {
            var orig = filter.OriginLocality.Trim().ToLower();
            query = query.Where(x => x.Ext != null && x.Ext.OriginLocality.ToLower().Contains(orig));
        }
        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(x => x.Container.Status == filter.Status.Trim());
        if (!string.IsNullOrWhiteSpace(filter.SubStatus))
            query = query.Where(x => x.Ext != null && x.Ext.SubStatus == filter.SubStatus.Trim());
        if (!string.IsNullOrWhiteSpace(filter.YardBayLocation))
            query = query.Where(x => x.Container.YardBayLocation.ToUpper().Contains(filter.YardBayLocation.Trim().ToUpperInvariant()));
        if (filter.IsDelivery.HasValue)
            query = query.Where(x => x.Ext != null && x.Ext.IsDelivery == filter.IsDelivery.Value);
        if (!string.IsNullOrWhiteSpace(filter.ContainerSize))
            query = query.Where(x => x.Ext != null && x.Ext.ContainerSize == filter.ContainerSize.Trim());
        if (!string.IsNullOrWhiteSpace(filter.MeasureType))
            query = query.Where(x => x.Ext != null && x.Ext.MeasureType == filter.MeasureType.Trim());
        if (filter.ArrivalFromUtc.HasValue)
            query = query.Where(x => x.Ext != null && x.Ext.ArrivalDateUtc >= filter.ArrivalFromUtc.Value);
        if (filter.ArrivalToUtc.HasValue)
            query = query.Where(x => x.Ext != null && x.Ext.ArrivalDateUtc <= filter.ArrivalToUtc.Value);
        if (filter.DischargeFromUtc.HasValue)
            query = query.Where(x => x.Ext != null && x.Ext.DischargeDateUtc >= filter.DischargeFromUtc.Value);
        if (filter.DischargeToUtc.HasValue)
            query = query.Where(x => x.Ext != null && x.Ext.DischargeDateUtc <= filter.DischargeToUtc.Value);

        var rows = await query.OrderByDescending(x => x.Container.EntryDateUtc).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<ContainerInventoryLegacyDetailDto>>.Success(
            rows.Select(r => MapContainerLegacyDto(r.Container, r.Ext)).ToList());
    }

    public async Task<Result<SaveContainerInventoryLegacyResultDto>> SaveContainerLegacyAsync(
        int companyId,
        SaveContainerInventoryLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SaveContainerInventoryLegacyResultDto>.Failure("Empresa requerida.");

        var number = request.ContainerNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(number))
            return Result<SaveContainerInventoryLegacyResultDto>.Failure("El número de contenedor es requerido.");

        var editingId = request.Id ?? 0;
        var duplicate = await _dbContext.YardContainerInventories
            .IgnoreQueryFilters()
            .AnyAsync(c => c.CompanyId == companyId && c.ContainerNumber == number && !c.IsDeleted && c.Id != editingId, cancellationToken);
        if (duplicate)
            return Result<SaveContainerInventoryLegacyResultDto>.Failure(
                $"El contenedor con matrícula {number} ya se encuentra registrado en el patio.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        YardContainerInventory? container = editingId > 0
            ? await _dbContext.YardContainerInventories.IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == editingId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken)
            : null;

        if (container == null)
        {
            container = new YardContainerInventory { CompanyId = companyId, CreatedBy = actor };
            _dbContext.YardContainerInventories.Add(container);
        }

        container.ContainerNumber = number;
        container.ContainerType = !string.IsNullOrWhiteSpace(request.ContainerType) ? request.ContainerType.Trim() : (request.ContainerSize?.Trim() ?? "40_STD");
        container.ShippingLineOwner = request.ShippingLineOwner?.Trim() ?? string.Empty;
        container.EntryDateUtc = request.EntryDateUtc ?? (container.Id == 0 ? DateTime.UtcNow : container.EntryDateUtc);
        container.EntryCondition = !string.IsNullOrWhiteSpace(request.EntryCondition) ? request.EntryCondition.Trim() : "BUENO";
        container.HasStructuralDamage = request.HasStructuralDamage;
        container.DamageDescription = request.DamageDescription?.Trim() ?? string.Empty;
        container.YardBayLocation = request.YardBayLocation?.Trim().ToUpperInvariant() ?? string.Empty;
        container.Status = !string.IsNullOrWhiteSpace(request.Status) ? request.Status.Trim().ToUpperInvariant() : "AVAILABLE";
        container.InspectedBy = !string.IsNullOrWhiteSpace(request.InspectedBy) ? request.InspectedBy.Trim() : actor;
        container.UpdatedAtUtc = DateTime.UtcNow;
        container.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = await _dbContext.ContainerInventoryLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.YardContainerInventoryId == container.Id && x.CompanyId == companyId, cancellationToken);
        if (ext == null)
        {
            ext = new ContainerInventoryLegacyExtension
            {
                CompanyId = companyId,
                YardContainerInventoryId = container.Id,
                CreatedBy = actor
            };
            _dbContext.ContainerInventoryLegacyExtensions.Add(ext);
        }

        ext.UnitReceiveId = request.UnitReceiveId;
        ext.UnitReceiveNumber = request.UnitReceiveNumber?.Trim() ?? string.Empty;
        ext.DeliveryUnitId = request.DeliveryUnitId;
        ext.DeliveryUnitNumber = request.DeliveryUnitNumber?.Trim() ?? string.Empty;
        ext.ClientId = request.ClientId;
        ext.ClientName = request.ClientName?.Trim() ?? string.Empty;
        ext.SubClientId = request.SubClientId;
        ext.SubClientName = request.SubClientName?.Trim() ?? string.Empty;
        ext.CpFolio = request.CpFolio?.Trim() ?? string.Empty;
        ext.TripType = request.TripType?.Trim() ?? string.Empty;
        ext.BookingReference = request.BookingReference?.Trim() ?? string.Empty;
        ext.SealCode = request.SealCode?.Trim() ?? string.Empty;
        ext.OriginLocality = request.OriginLocality?.Trim() ?? string.Empty;
        ext.SubStatus = request.SubStatus?.Trim() ?? string.Empty;
        ext.IsDelivery = request.IsDelivery;
        ext.ContainerSize = request.ContainerSize?.Trim() ?? string.Empty;
        ext.MeasureType = request.MeasureType?.Trim() ?? string.Empty;
        ext.Observations = request.Observations?.Trim() ?? string.Empty;
        ext.ArrivalDateUtc = request.ArrivalDateUtc;
        ext.ManeuverRequestDateUtc = request.ManeuverRequestDateUtc;
        ext.ManeuverPerceptionDateUtc = request.ManeuverPerceptionDateUtc;
        ext.AppointmentTimeUtc = request.AppointmentTimeUtc;
        ext.DischargeDateUtc = request.DischargeDateUtc;
        ext.IsDeleted = false;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SaveContainerInventoryLegacyResultDto>.Success(
            new SaveContainerInventoryLegacyResultDto(
                container.Id,
                "Registro almacenado correctamente",
                MapContainerLegacyDto(container, ext)));
    }

    private static ContainerInventoryLegacyDetailDto MapContainerLegacyDto(
        YardContainerInventory c,
        ContainerInventoryLegacyExtension? ext) => new(
            c.Id, c.CompanyId, c.ContainerNumber, c.ContainerType, c.ShippingLineOwner,
            c.EntryDateUtc, c.EntryCondition, c.HasStructuralDamage, c.DamageDescription,
            c.YardBayLocation, c.Status, c.InspectedBy,
            ext?.UnitReceiveId, ext?.UnitReceiveNumber ?? string.Empty,
            ext?.DeliveryUnitId, ext?.DeliveryUnitNumber ?? string.Empty,
            ext?.ClientId, ext?.ClientName ?? string.Empty,
            ext?.SubClientId, ext?.SubClientName ?? string.Empty,
            ext?.CpFolio ?? string.Empty, ext?.TripType ?? string.Empty,
            ext?.BookingReference ?? string.Empty, ext?.SealCode ?? string.Empty,
            ext?.OriginLocality ?? string.Empty, ext?.SubStatus ?? string.Empty,
            ext?.IsDelivery ?? false, ext?.ContainerSize ?? string.Empty,
            ext?.MeasureType ?? string.Empty, ext?.Observations ?? string.Empty,
            ext?.ArrivalDateUtc, ext?.ManeuverRequestDateUtc, ext?.ManeuverPerceptionDateUtc,
            ext?.AppointmentTimeUtc, ext?.DischargeDateUtc);
}
