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

public partial class WarehousePartsRequisitionService
{
    public async Task<Result<IReadOnlyList<WarehouseSupplyRequestLegacyDto>>> ListSupplyRequestsLegacyAsync(
        int companyId,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WarehouseSupplyRequestLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.WarehouseSupplyRequestLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalized = status.Trim().ToUpperInvariant();
            query = query.Where(r => r.RequestStatus == normalized);
        }

        var headers = await query.OrderByDescending(r => r.Id).ToListAsync(ct);
        var headerIds = headers.Select(h => h.Id).ToList();

        var details = await _dbContext.WarehouseSupplyRequestDetailLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted && headerIds.Contains(d.SupplyRequestId))
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

        var partLookup = await BuildPartLookupAsync(companyId, details, ct);
        var detailsByHeader = details.GroupBy(d => d.SupplyRequestId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<WarehouseSupplyRequestDetailLegacyDto>)g.Select(d => MapDetailDto(d, partLookup)).ToList());

        var dtos = headers.Select(h => MapSupplyRequestDto(
            h,
            detailsByHeader.TryGetValue(h.Id, out var list) ? list : Array.Empty<WarehouseSupplyRequestDetailLegacyDto>())).ToList();

        return Result<IReadOnlyList<WarehouseSupplyRequestLegacyDto>>.Success(dtos);
    }

    public async Task<Result<WarehouseSupplyRequestLegacyDto>> GetSupplyRequestLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseSupplyRequestLegacyDto>.Failure("Empresa requerida.");

        var header = await _dbContext.WarehouseSupplyRequestLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == id && !r.IsDeleted, ct);

        if (header == null)
            return Result<WarehouseSupplyRequestLegacyDto>.Failure("Solicitud de almacén no encontrada.", "NOT_FOUND");

        var details = await _dbContext.WarehouseSupplyRequestDetailLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.SupplyRequestId == header.Id && !d.IsDeleted && d.DetailStatus != "CANCELADA")
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

        var partLookup = await BuildPartLookupAsync(companyId, details, ct);
        return Result<WarehouseSupplyRequestLegacyDto>.Success(
            MapSupplyRequestDto(header, details.Select(d => MapDetailDto(d, partLookup)).ToList()));
    }

    public async Task<Result<SaveWarehouseSupplyRequestLegacyResultDto>> SaveSupplyRequestLegacyAsync(
        SaveWarehouseSupplyRequestLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SaveWarehouseSupplyRequestLegacyResultDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Currency) || request.Currency.Trim() == "-1")
            return Result<SaveWarehouseSupplyRequestLegacyResultDto>.Failure("Favor de seleccionar una Moneda");

        if (request.RequesterId <= 0)
            return Result<SaveWarehouseSupplyRequestLegacyResultDto>.Failure("El solicitante es requerido.");

        var dateError = await ValidateSupplyRequestDatesAsync(request, ct);
        if (dateError != null)
            return Result<SaveWarehouseSupplyRequestLegacyResultDto>.Failure(dateError);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var destinationType = string.IsNullOrWhiteSpace(request.DestinationType) ? "TRABAJADOR" : request.DestinationType.Trim().ToUpperInvariant();
        var currency = request.Currency.Trim().ToUpperInvariant();
        var observations = (request.Observations ?? string.Empty).Trim().ToUpperInvariant();

        WarehouseSupplyRequestLegacyRecord entity;
        if (request.Id > 0)
        {
            var found = await _dbContext.WarehouseSupplyRequestLegacyRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.Id && !r.IsDeleted, ct);
            if (found == null)
                return Result<SaveWarehouseSupplyRequestLegacyResultDto>.Failure($"Solicitud {request.Id} no encontrada.", "NOT_FOUND");
            entity = found;

            entity.WarehouseRequisitionId = request.WarehouseRequisitionId;
            entity.MaintenanceOrderDetailId = request.MaintenanceOrderDetailId;
            entity.RequesterId = request.RequesterId;
            entity.DestinationType = destinationType;
            entity.DestinationId = request.DestinationId;
            entity.DestinationName = request.DestinationName?.Trim() ?? string.Empty;
            entity.RequestDateUtc = request.RequestDateUtc ?? entity.RequestDateUtc;
            entity.RequiredDateUtc = request.RequiredDateUtc ?? entity.RequiredDateUtc;
            entity.Currency = currency;
            entity.EmployeeId = request.EmployeeId;
            entity.AppointmentConfirmationId = request.AppointmentConfirmationId;
            entity.Observations = observations;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new WarehouseSupplyRequestLegacyRecord
            {
                CompanyId = request.CompanyId,
                WarehouseRequisitionId = request.WarehouseRequisitionId,
                MaintenanceOrderDetailId = request.MaintenanceOrderDetailId,
                RequesterId = request.RequesterId,
                DestinationType = destinationType,
                DestinationId = request.DestinationId,
                DestinationName = request.DestinationName?.Trim() ?? string.Empty,
                RequestDateUtc = request.RequestDateUtc ?? now,
                RequiredDateUtc = request.RequiredDateUtc ?? now,
                Currency = currency,
                EmployeeId = request.EmployeeId,
                AppointmentConfirmationId = request.AppointmentConfirmationId,
                RequestStatus = "REGISTRADA",
                Observations = observations,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            await _dbContext.WarehouseSupplyRequestLegacyRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var loaded = await GetSupplyRequestLegacyByIdAsync(request.CompanyId, entity.Id, ct);
        return Result<SaveWarehouseSupplyRequestLegacyResultDto>.Success(
            new SaveWarehouseSupplyRequestLegacyResultDto(
                entity.Id,
                $"Solicitud Almacen {entity.Id} Guardada",
                loaded.Value!));
    }

    public async Task<Result<AddWarehouseSupplyRequestDetailLegacyResultDto>> AddSupplyRequestDetailLegacyAsync(
        AddWarehouseSupplyRequestDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<AddWarehouseSupplyRequestDetailLegacyResultDto>.Failure("Empresa requerida.");

        if (request.Quantity <= 0m)
            return Result<AddWarehouseSupplyRequestDetailLegacyResultDto>.Failure("La cantidad solicitada debe ser mayor a cero.");

        var header = await _dbContext.WarehouseSupplyRequestLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.SupplyRequestId && !r.IsDeleted, ct);

        if (header == null || header.RequestStatus == "CANCELADA")
            return Result<AddWarehouseSupplyRequestDetailLegacyResultDto>.Failure("La solicitud de almacén no existe o está cancelada.");

        WarehousePartItem? part = null;
        var personalDescription = (request.PersonalDescription ?? string.Empty).Trim().ToUpperInvariant();
        if (request.IsWithoutArticle || request.PartItemId is not > 0)
        {
            if (string.IsNullOrWhiteSpace(personalDescription))
                return Result<AddWarehouseSupplyRequestDetailLegacyResultDto>.Failure("Debe capturar la descripción personalizada para partidas SIN ARTICULO.");
        }
        else
        {
            part = await _dbContext.WarehousePartItems
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.PartItemId.Value && !p.IsDeleted, ct);

            if (part == null)
                return Result<AddWarehouseSupplyRequestDetailLegacyResultDto>.Failure("El artículo de catálogo seleccionado no existe en la empresa.", "NOT_FOUND");
        }

        if (request.WarehouseId is > 0)
        {
            var warehouseExists = await _dbContext.WarehouseLocations
                .IgnoreQueryFilters()
                .AnyAsync(w => w.CompanyId == request.CompanyId && w.Id == request.WarehouseId.Value && !w.IsDeleted, ct);
            if (!warehouseExists)
                return Result<AddWarehouseSupplyRequestDetailLegacyResultDto>.Failure("El almacén indicado no pertenece a la empresa.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var detail = new WarehouseSupplyRequestDetailLegacyRecord
        {
            CompanyId = request.CompanyId,
            SupplyRequestId = header.Id,
            PartItemId = part?.Id,
            WarehouseId = request.WarehouseId,
            UnitOfMeasureId = request.UnitOfMeasureId,
            KitId = request.KitId,
            Quantity = request.Quantity,
            DispatchedQuantity = 0m,
            PersonalDescription = personalDescription,
            Comments = (request.Comments ?? string.Empty).Trim(),
            Observations = (request.Observations ?? string.Empty).Trim().ToUpperInvariant(),
            DetailStatus = part == null ? "SIN ARTICULO" : "REGISTRADA",
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.WarehouseSupplyRequestDetailLegacyRecords.AddAsync(detail, ct);
        await _dbContext.SaveChangesAsync(ct);

        var lookup = part != null
            ? new Dictionary<int, (string PartNumber, string Description)> { [part.Id] = (part.PartNumber, part.Description) }
            : new Dictionary<int, (string PartNumber, string Description)>();

        return Result<AddWarehouseSupplyRequestDetailLegacyResultDto>.Success(
            new AddWarehouseSupplyRequestDetailLegacyResultDto(
                detail.Id,
                $"Articulo {detail.Id} Guardada",
                MapDetailDto(detail, lookup)));
    }

    public async Task<Result<string>> CancelSupplyRequestDetailLegacyAsync(
        int companyId,
        int detailId,
        string? comments,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var detail = await _dbContext.WarehouseSupplyRequestDetailLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == detailId && !d.IsDeleted, ct);

        if (detail == null)
            return Result<string>.Failure("Partida no encontrada.", "NOT_FOUND");

        if (detail.DetailStatus != "REGISTRADA" && detail.DetailStatus != "SIN ARTICULO")
            return Result<string>.Failure("Imposible cancelar la partida porque ya se autorizó o ya se surtió.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        detail.DetailStatus = "CANCELADA";
        detail.CancellationComments = comments?.Trim() ?? string.Empty;
        detail.IsDeleted = true;
        detail.DeletedBy = actor;
        detail.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{detail.Id}</b> fue Cancelado!.");
    }

    public async Task<Result<string>> CancelSupplyRequestLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var header = await _dbContext.WarehouseSupplyRequestLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == id && !r.IsDeleted, ct);

        if (header == null)
            return Result<string>.Failure("Solicitud de almacén no encontrada.", "NOT_FOUND");

        var activeDetails = await _dbContext.WarehouseSupplyRequestDetailLegacyRecords
            .IgnoreQueryFilters()
            .Where(d => d.CompanyId == companyId && d.SupplyRequestId == header.Id && !d.IsDeleted && d.DetailStatus != "CANCELADA")
            .ToListAsync(ct);

        if (activeDetails.Any(d => d.DetailStatus != "REGISTRADA" && d.DetailStatus != "SIN ARTICULO"))
            return Result<string>.Failure("Imposible eliminar, alguna de las partidas ya se autorizó o ya se surtió.", "0");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        header.RequestStatus = "CANCELADA";
        header.IsDeleted = true;
        header.DeletedBy = actor;
        header.DeletedAtUtc = now;

        foreach (var d in activeDetails)
        {
            d.DetailStatus = "CANCELADA";
            d.IsDeleted = true;
            d.DeletedBy = actor;
            d.DeletedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("La Solicitud Almacen ha sido eliminada!.");
    }
}
