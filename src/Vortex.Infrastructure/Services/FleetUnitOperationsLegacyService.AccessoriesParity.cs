using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FleetUnitOperationsLegacyService : IFleetUnitOperationsLegacyService
{
    private readonly VortexDbContext _context;

    public FleetUnitOperationsLegacyService(VortexDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Result<IReadOnlyList<UnitAccessoryAssignmentHeaderDto>>> PickUnitAccessoryAssignmentsAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitAccessoryAssignmentHeaderDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var headers = await _context.UnitAccessoryAssignmentHeaders
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(h => h.CompanyId == companyId && !h.IsDeleted)
            .OrderByDescending(h => h.Id)
            .ToListAsync(ct);

        var unitIds = headers.Select(h => h.UnitId).Distinct().ToList();
        var unitEcos = unitIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.Units
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(u => u.CompanyId == companyId && unitIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.EconomicNumber, ct);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            headers = headers.Where(h =>
                h.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || h.LoanExitType.Contains(term, StringComparison.OrdinalIgnoreCase)
                || h.Status.Contains(term, StringComparison.OrdinalIgnoreCase)
                || (unitEcos.TryGetValue(h.UnitId, out var eco) && eco.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        var dtos = headers.Select(h => BuildHeaderDto(
            h,
            unitEcos.GetValueOrDefault(h.UnitId, string.Empty),
            Array.Empty<UnitAccessoryAssignmentItem>())).ToList();

        return Result<IReadOnlyList<UnitAccessoryAssignmentHeaderDto>>.Success(dtos);
    }

    public async Task<Result<UnitAccessoryAssignmentHeaderDto>> GetUnitAccessoryAssignmentByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var header = await _context.UnitAccessoryAssignmentHeaders
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(h => h.CompanyId == companyId && h.Id == id && !h.IsDeleted, ct);

        if (header is null)
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Asignación de accesorios de unidad no encontrada.", "NOT_FOUND");

        var unitEco = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(u => u.Id == header.UnitId)
            .Select(u => u.EconomicNumber)
            .FirstOrDefaultAsync(ct) ?? string.Empty;

        var items = await _context.UnitAccessoryAssignmentItems
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(i => i.CompanyId == companyId && i.HeaderId == header.Id && !i.IsDeleted)
            .OrderBy(i => i.Id)
            .ToListAsync(ct);

        return Result<UnitAccessoryAssignmentHeaderDto>.Success(BuildHeaderDto(header, unitEco, items));
    }

    public async Task<Result<UnitAccessoryAssignmentHeaderDto>> SaveUnitAccessoryAssignmentAsync(
        SaveUnitAccessoryAssignmentRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.LoanExitType))
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Por favor elija un Tipo Salida Prestamo", "VALIDATION_ERROR");

        bool flatbedsEqual = request.Flatbed1Id.GetValueOrDefault() > 0
            && request.Flatbed2Id.GetValueOrDefault() > 0
            && request.Flatbed1Id == request.Flatbed2Id;
        if (flatbedsEqual
            || request.Flatbed1Id.GetValueOrDefault() == request.UnitId
            || request.Flatbed2Id.GetValueOrDefault() == request.UnitId)
        {
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Plana 1 y 2 no pueden ser iguales", "VALIDATION_ERROR");
        }

        var unit = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        UnitAccessoryAssignmentHeader? header;

        if (request.Id > 0)
        {
            header = await _context.UnitAccessoryAssignmentHeaders
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(h => h.CompanyId == request.CompanyId && h.Id == request.Id && !h.IsDeleted, ct);
            if (header is null)
                return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Asignación de accesorios no encontrada.", "NOT_FOUND");
            if (header.Status != "ACTIVO")
                return Result<UnitAccessoryAssignmentHeaderDto>.Failure("estatus no valido", "CONFLICT");

            header.UpdatedAtUtc = now;
            header.UpdatedBy = actor;
        }
        else
        {
            header = new UnitAccessoryAssignmentHeader
            {
                CompanyId = request.CompanyId,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitAccessoryAssignmentHeaders.Add(header);
        }

        header.BitacoraId = request.BitacoraId is > 0 ? request.BitacoraId : null;
        header.UnitId = unit.Id;
        header.DollyId = request.DollyId is > 0 ? request.DollyId : null;
        header.ResponsibleId = request.ResponsibleId is > 0 ? request.ResponsibleId : null;
        header.OperatorId = header.BitacoraId.HasValue ? null : (request.OperatorId is > 0 ? request.OperatorId : null);
        header.DistributorDestinationId = request.DistributorDestinationId is > 0 ? request.DistributorDestinationId : null;
        header.SurveyDateUtc = request.SurveyDateUtc == default ? now : DateTime.SpecifyKind(request.SurveyDateUtc, DateTimeKind.Utc);
        header.LoanExitType = request.LoanExitType.Trim().ToUpperInvariant();
        header.Flatbed1Id = request.Flatbed1Id is > 0 ? request.Flatbed1Id : null;
        header.Flatbed2Id = request.Flatbed2Id is > 0 ? request.Flatbed2Id : null;

        await _context.SaveChangesAsync(ct);

        if (request.Items is { Count: > 0 })
            await SyncAssignmentItemsAsync(header, request.Items, actor, now, ct);

        return await GetUnitAccessoryAssignmentByIdAsync(request.CompanyId, header.Id, ct);
    }

    private async Task SyncAssignmentItemsAsync(
        UnitAccessoryAssignmentHeader header,
        IReadOnlyList<SaveUnitAccessoryItemInput> inputs,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        var existing = await _context.UnitAccessoryAssignmentItems
            .IgnoreQueryFilters()
            .Where(i => i.CompanyId == header.CompanyId && i.HeaderId == header.Id && !i.IsDeleted)
            .ToListAsync(ct);

        foreach (var input in inputs)
        {
            var item = existing.FirstOrDefault(x =>
                (input.Id > 0 && x.Id == input.Id) || x.ArticleId == input.ArticleId);
            if (item is null)
            {
                item = new UnitAccessoryAssignmentItem
                {
                    CompanyId = header.CompanyId,
                    HeaderId = header.Id,
                    UnitId = header.UnitId,
                    ArticleId = input.ArticleId,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _context.UnitAccessoryAssignmentItems.Add(item);
            }
            item.ArticleCode = input.ArticleCode.Trim();
            item.ArticleName = input.ArticleName.Trim();
            item.WarehouseId = input.WarehouseId;
            item.QtyEco = input.QtyEco;
            item.QtyFlatbed1 = input.QtyFlatbed1;
            item.QtyFlatbed2 = input.QtyFlatbed2;
            item.QtyExtraEquipment = input.QtyExtraEquipment;
            item.IsEco = input.QtyEco > 0;
            item.IsFlatbed1 = input.QtyFlatbed1 > 0;
            item.IsFlatbed2 = input.QtyFlatbed2 > 0;
            item.IsExtraEquipment = input.QtyExtraEquipment > 0;
            item.TotalProcessQty = input.QtyEco + input.QtyFlatbed1 + input.QtyFlatbed2 + input.QtyExtraEquipment;
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;
        }
        await _context.SaveChangesAsync(ct);
    }

    private static UnitAccessoryAssignmentHeaderDto BuildHeaderDto(
        UnitAccessoryAssignmentHeader h,
        string unitEco,
        IReadOnlyList<UnitAccessoryAssignmentItem> items) =>
        new(
            h.Id, h.CompanyId, h.BitacoraId, h.BitacoraId.HasValue, h.UnitId, unitEco,
            h.DollyId, h.ResponsibleId, h.OperatorId, h.DistributorDestinationId,
            h.SurveyDateUtc, h.LoanExitType, h.Flatbed1Id, h.Flatbed2Id, h.Status,
            h.Status == "ACTIVO",
            h.Status == "En Revision",
            h.Status is "En Revision" or "Devolucion Prestamo",
            h.Status is "En Revision" or "Devolucion Prestamo" or "Prestamo Cerrado",
            items.Select(i => new UnitAccessoryItemLineDto(
                i.Id, i.HeaderId, i.UnitId, i.ArticleId, i.ArticleCode, i.ArticleName, i.WarehouseId,
                i.IsEco, i.IsFlatbed1, i.IsFlatbed2, i.IsExtraEquipment,
                i.QtyEco, i.QtyFlatbed1, i.QtyFlatbed2, i.QtyExtraEquipment,
                i.OriginalRequestedEco, i.OriginalRequestedFlatbed1, i.OriginalRequestedFlatbed2,
                i.OriginalRequestedExtra, i.OriginalRequestedTotal, i.TotalProcessQty,
                i.ProcessStatus, i.ProcessToken)).ToList());

    private static string NormalizeActor(string? user) =>
        string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
}
