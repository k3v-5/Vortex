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

public partial class AdvancedFreightOrderService
{
    public async Task<Result<ImportFreightPreOrdersLegacyResult>> ImportFreightPreOrdersLayoutLegacyAsync(
        int companyId,
        ImportFreightPreOrdersLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ImportFreightPreOrdersLegacyResult>.Failure("Empresa requerida.");

        if (request.Rows == null || request.Rows.Count == 0)
            return Result<ImportFreightPreOrdersLegacyResult>.Failure("No se cargo ningun registro por favor contacte a soporte.");

        var batchToken = string.IsNullOrWhiteSpace(request.Token)
            ? Guid.NewGuid().ToString("N")
            : request.Token.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var entities = request.Rows.Select(r => new FreightPreOrderImportItem
        {
            CompanyId = companyId,
            UploadToken = batchToken,
            OperationCode = r.ClaveOperacion?.Trim() ?? string.Empty,
            AgreementCode = r.ClaveConvenio?.Trim() ?? string.Empty,
            OracleCode = r.Oracle?.Trim() ?? string.Empty,
            OriginName = r.Origen?.Trim() ?? string.Empty,
            DestinationName = r.Destino?.Trim() ?? string.Empty,
            Folio = r.Folio?.Trim() ?? string.Empty,
            SupplierName = r.Proveedor?.Trim() ?? string.Empty,
            PalletsCount = r.Tarimas,
            BoxesCount = r.Cajas,
            LoadDateTimeUtc = r.FechaHoraCarga,
            DeliveryDateTimeUtc = r.FechaHoraEntrega,
            DeliveryFolio = r.FolioEntrega?.Trim() ?? string.Empty,
            PurchaseOrderRef = r.OrdenCompra?.Trim() ?? string.Empty,
            CreatedAtUtc = now,
            CreatedBy = actor
        }).ToList();

        _context.FreightPreOrderImportItems.AddRange(entities);
        await _context.SaveChangesAsync(ct);

        var items = entities.Select(MapFreightPreOrderDto).ToList();
        return Result<ImportFreightPreOrdersLegacyResult>.Success(
            new ImportFreightPreOrdersLegacyResult(batchToken, items.Count, "Preordenes actualizadas de forma correcta.", items));
    }

    public async Task<Result<IReadOnlyList<FreightPreOrderLegacyDto>>> ListFreightPreOrdersLegacyAsync(
        int companyId,
        SearchFreightPreOrdersLegacyRequest filter,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<FreightPreOrderLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.FreightPreOrderImportItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter.Token))
        {
            var token = filter.Token.Trim();
            query = query.Where(x => x.UploadToken == token);
        }

        if (!string.IsNullOrWhiteSpace(filter.ClaveOperacion))
        {
            var op = filter.ClaveOperacion.Trim();
            query = query.Where(x => x.OperationCode.Contains(op));
        }

        if (!string.IsNullOrWhiteSpace(filter.ClaveConvenio))
        {
            var conv = filter.ClaveConvenio.Trim();
            query = query.Where(x => x.AgreementCode.Contains(conv));
        }

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            var folio = filter.Folio.Trim();
            query = query.Where(x => x.Folio.Contains(folio));
        }

        if (!string.IsNullOrWhiteSpace(filter.FolioEntrega))
        {
            var del = filter.FolioEntrega.Trim();
            query = query.Where(x => x.DeliveryFolio.Contains(del));
        }

        if (filter.FechaIni.HasValue)
        {
            var start = filter.FechaIni.Value.Date;
            query = query.Where(x => x.LoadDateTimeUtc >= start);
        }

        if (filter.FechaFin.HasValue)
        {
            var end = filter.FechaFin.Value.Date.AddDays(1);
            query = query.Where(x => x.LoadDateTimeUtc < end);
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<IReadOnlyList<FreightPreOrderLegacyDto>>.Success(rows.Select(MapFreightPreOrderDto).ToList());
    }

    public async Task<Result<FreightPreOrderLegacyDto>> UpdateFreightPreOrderLegacyAsync(
        int companyId,
        int id,
        UpdateFreightPreOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FreightPreOrderLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.FreightPreOrderImportItems
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<FreightPreOrderLegacyDto>.Failure("No se pudo actualizar la preorden.");

        entity.OperationCode = request.ClaveOperacion?.Trim() ?? string.Empty;
        entity.AgreementCode = request.ClaveConvenio?.Trim() ?? string.Empty;
        entity.OracleCode = request.Oracle?.Trim() ?? string.Empty;
        entity.OriginName = request.Origen?.Trim() ?? string.Empty;
        entity.DestinationName = request.Destino?.Trim() ?? string.Empty;
        entity.Folio = request.Folio?.Trim() ?? string.Empty;
        entity.SupplierName = request.Proveedor?.Trim() ?? string.Empty;
        entity.PalletsCount = request.Tarimas;
        entity.BoxesCount = request.Cajas;
        entity.LoadDateTimeUtc = request.FechaHoraCarga;
        entity.DeliveryDateTimeUtc = request.FechaHoraEntrega;
        entity.DeliveryFolio = request.FolioEntrega?.Trim() ?? string.Empty;
        entity.PurchaseOrderRef = request.OrdenCompra?.Trim() ?? string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<FreightPreOrderLegacyDto>.Success(MapFreightPreOrderDto(entity));
    }

    public async Task<Result<string>> DeleteFreightPreOrderLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.FreightPreOrderImportItems
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar la preorden.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Preorden eliminada");
    }

    private static FreightPreOrderLegacyDto MapFreightPreOrderDto(FreightPreOrderImportItem x) =>
        new(
            x.Id,
            x.CompanyId,
            x.UploadToken,
            x.OperationCode,
            x.AgreementCode,
            x.OracleCode,
            x.OriginName,
            x.DestinationName,
            x.Folio,
            x.SupplierName,
            x.PalletsCount,
            x.BoxesCount,
            x.LoadDateTimeUtc,
            x.DeliveryDateTimeUtc,
            x.DeliveryFolio,
            x.PurchaseOrderRef);
}
