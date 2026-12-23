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

public partial class PettyCashService
{
    public async Task<Result<IReadOnlyList<PettyCashMovementTypeLegacyDto>>> ListPettyCashMovementTypesLegacyAsync(
        int companyId,
        string? nombre = null,
        bool includeHidden = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PettyCashMovementTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.PettyCashMovementTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

        if (!includeHidden)
        {
            query = query.Where(x => !x.HideInLists);
        }

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var term = nombre.Trim().ToLowerInvariant();
            query = query.Where(x => x.Name.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => MapPettyCashMovementTypeDto(x, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PettyCashMovementTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<PettyCashMovementTypeLegacyDto>> GetPettyCashMovementTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PettyCashMovementTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.PettyCashMovementTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id && x.Status == "ACTIVO", ct);

        if (entity is null)
            return Result<PettyCashMovementTypeLegacyDto>.Failure("Tipo de movimiento no encontrado.", "NOT_FOUND");

        return Result<PettyCashMovementTypeLegacyDto>.Success(MapPettyCashMovementTypeDto(entity, string.Empty));
    }

    public async Task<Result<PettyCashMovementTypeLegacyDto>> SavePettyCashMovementTypeLegacyAsync(
        int companyId,
        SavePettyCashMovementTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PettyCashMovementTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<PettyCashMovementTypeLegacyDto>.Failure("El nombre es requerido.");
        if (request.ImportePorDefault < 0m)
            return Result<PettyCashMovementTypeLegacyDto>.Failure("El importe por default no puede ser negativo.");
        if (string.IsNullOrWhiteSpace(request.MonedaPorDefault))
            return Result<PettyCashMovementTypeLegacyDto>.Failure("Ingrese Tipo Moneda.");

        var normalizedCurrency = request.MonedaPorDefault.Trim().ToUpperInvariant();
        if (normalizedCurrency != "PESOS" && normalizedCurrency != "DOLARES")
            return Result<PettyCashMovementTypeLegacyDto>.Failure("Moneda invalida, seleccione PESOS o DOLARES.");

        var normalizedName = request.Nombre.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _context.PettyCashMovementTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO"
                && x.Name.ToUpper() == normalizedName.ToUpper()
                && (request.Id <= 0 || x.Id != request.Id), ct);

        if (duplicate)
            return Result<PettyCashMovementTypeLegacyDto>.Failure("Este nombre ya existe.", "CONFLICT");

        PettyCashMovementTypeCatalogRecord? entity = null;
        if (request.Id > 0)
        {
            entity = await _context.PettyCashMovementTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.Id, ct);

            if (entity is null)
                return Result<PettyCashMovementTypeLegacyDto>.Failure("Tipo de movimiento no encontrado.", "NOT_FOUND");
        }

        if (entity is null)
        {
            entity = new PettyCashMovementTypeCatalogRecord
            {
                CompanyId = companyId,
                Name = normalizedName,
                DefaultAmount = request.ImportePorDefault,
                DefaultCurrency = normalizedCurrency,
                HideInLists = request.NoMostrar,
                ShowInYardMovement = request.MostrarMovimientoPatio,
                ShowInTransferMovement = request.MostrarMovimientoTransfer,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.PettyCashMovementTypeCatalogRecords.Add(entity);
        }
        else
        {
            entity.Name = normalizedName;
            entity.DefaultAmount = request.ImportePorDefault;
            entity.DefaultCurrency = normalizedCurrency;
            entity.HideInLists = request.NoMostrar;
            entity.ShowInYardMovement = request.MostrarMovimientoPatio;
            entity.ShowInTransferMovement = request.MostrarMovimientoTransfer;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        return Result<PettyCashMovementTypeLegacyDto>.Success(
            MapPettyCashMovementTypeDto(entity, "El registro fue actualizado."));
    }

    public async Task<Result<string>> DeletePettyCashMovementTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.PettyCashMovementTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de movimiento no encontrado.", "NOT_FOUND");

        var inUseForeignMovements = await _context.ForeignTrailerInterchangeMovementRecords
            .IgnoreQueryFilters()
            .AnyAsync(m => !m.IsDeleted && m.CompanyId == companyId && m.TipoMovimientoCaja == id, ct);

        if (inUseForeignMovements)
            return Result<string>.Failure("No se puede eliminar: existen movimientos de caja extranjera vinculados.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("El Registro fue eliminado.");
    }

    private static PettyCashMovementTypeLegacyDto MapPettyCashMovementTypeDto(
        PettyCashMovementTypeCatalogRecord entity,
        string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.DefaultAmount,
            entity.DefaultCurrency,
            entity.HideInLists,
            entity.ShowInYardMovement,
            entity.ShowInTransferMovement,
            entity.Status,
            message);
}
