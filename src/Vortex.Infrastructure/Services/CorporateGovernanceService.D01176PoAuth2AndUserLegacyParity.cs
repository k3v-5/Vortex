using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<PurchaseOrderPartidaConsolidatedSummaryLegacyDto>> QueryPurchaseOrderPartidasForAuth2LegacyAsync(
        int companyId,
        string? orderFolio = null,
        string? supplierName = null,
        string? requesterName = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? userLogin = null,
        decimal? userMaxPurchaseLimit = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchaseOrderPartidaConsolidatedSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (startDateUtc.HasValue && endDateUtc.HasValue && startDateUtc.Value.Date > endDateUtc.Value.Date)
            return Result<PurchaseOrderPartidaConsolidatedSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _dbContext.PurchaseOrderPartidaMonitorLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(orderFolio))
            query = query.Where(x => x.OrderFolio.ToUpper().Contains(orderFolio.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(supplierName))
            query = query.Where(x => x.SupplierName.ToUpper().Contains(supplierName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(requesterName))
            query = query.Where(x => x.RequesterName.ToUpper().Contains(requesterName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());
        if (startDateUtc.HasValue)
            query = query.Where(x => x.OrderDateUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(x => x.OrderDateUtc <= endDateUtc.Value.Date);
        if (!string.IsNullOrWhiteSpace(userLogin))
            query = query.Where(x => x.AssignedUser.ToUpper() == userLogin.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.OrderFolio).ThenBy(x => x.LineNumber).ToListAsync(ct);

        // Legacy brwOrdenCompraAutorizar2.aspx.cs gvDatos_RowDataBound collapses duplicate OrderFolio rows.
        var maxLimit = userMaxPurchaseLimit ?? 0m;
        var distinctOrders = rows
            .GroupBy(r => r.OrderFolio, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var first = g.First();
                var orderSum = Math.Round(g.Sum(x => x.TotalAmount), 2, MidpointRounding.AwayFromZero);
                return MapPartidaDto(first, orderSum, maxLimit);
            })
            .ToList();

        return Result<PurchaseOrderPartidaConsolidatedSummaryLegacyDto>.Success(
            new PurchaseOrderPartidaConsolidatedSummaryLegacyDto(
                maxLimit,
                distinctOrders.Count,
                Math.Round(distinctOrders.Sum(o => o.TotalAmount), 2, MidpointRounding.AwayFromZero),
                distinctOrders));
    }

    public async Task<Result<PurchaseOrderPartidaMonitorLegacyDto>> SavePurchaseOrderPartidaMonitorLegacyAsync(
        SavePurchaseOrderPartidaMonitorLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePurchaseOrderPartidaMonitorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PurchaseOrderPartidaMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var folio = request.OrderFolio.Trim().ToUpperInvariant();

        var entity = await _dbContext.PurchaseOrderPartidaMonitorLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OrderFolio == folio && x.LineNumber == request.LineNumber, ct);

        if (entity == null)
        {
            entity = new PurchaseOrderPartidaMonitorLegacyRecord
            {
                CompanyId = request.CompanyId,
                PurchaseOrderId = request.PurchaseOrderId,
                OrderFolio = folio,
                LineNumber = request.LineNumber,
                ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
                ProductName = request.ProductName.Trim(),
                SupplierId = request.SupplierId,
                SupplierName = request.SupplierName.Trim(),
                SupplierEmail = request.SupplierEmail.Trim(),
                AdditionalEmail = request.AdditionalEmail?.Trim(),
                RequesterName = request.RequesterName.Trim(),
                AssignedUser = request.AssignedUser.Trim().ToUpperInvariant(),
                OrderDateUtc = request.OrderDateUtc.Date,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "REGISTRADA" : request.Status.Trim().ToUpperInvariant(),
                OrderedQuantity = request.OrderedQuantity,
                DeliveredQuantity = request.DeliveredQuantity,
                TotalAmount = request.TotalAmount,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PurchaseOrderPartidaMonitorLegacyRecords.Add(entity);
        }
        else
        {
            entity.OrderedQuantity = request.OrderedQuantity;
            entity.DeliveredQuantity = request.DeliveredQuantity;
            entity.TotalAmount = request.TotalAmount;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderPartidaMonitorLegacyDto>.Success(MapPartidaDto(entity, entity.TotalAmount, 0m));
    }

    public async Task<Result<bool>> DeletePurchaseOrderPartidaSafelyLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.PurchaseOrderPartidaMonitorLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<bool>.Failure("No se encontró la partida de orden de compra.", "NOT_FOUND");

        // Legacy stp_Productos_OrdenCompra_Delete_1 returns 0 -> "No se Puede Eliminar La Orden de Compra, ya se Entregaron Articulos".
        if (entity.DeliveredQuantity > 0m || entity.Status == "ENTREGADO")
            return Result<bool>.Failure("No se Puede Eliminar La Orden de Compra, ya se Entregaron Articulos", "ORDER_ITEMS_ALREADY_DELIVERED");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<BatchPurchaseOrderCommunicationResultLegacyDto>> ProcessBatchPurchaseOrderPrintOrEmailLegacyAsync(
        BatchPurchaseOrderCommunicationLegacyRequest request,
        CancellationToken ct = default)
    {
        var isEmail = string.Equals(request.ActionType?.Trim(), "EMAIL", StringComparison.OrdinalIgnoreCase);
        if (request.CompanyId <= 0 || request.OrderFolios == null || request.OrderFolios.Count == 0)
        {
            return isEmail
                ? Result<BatchPurchaseOrderCommunicationResultLegacyDto>.Failure("Debe seleccionar al menos una orden para enviar por correo", "EMPTY_EMAIL_SELECTION")
                : Result<BatchPurchaseOrderCommunicationResultLegacyDto>.Failure("Debe seleccionar al menos una poliza para mandar imprimir", "EMPTY_PRINT_SELECTION");
        }

        var folios = request.OrderFolios.Select(f => f.Trim().ToUpperInvariant()).Distinct().ToList();
        var rows = await _dbContext.PurchaseOrderPartidaMonitorLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && folios.Contains(x.OrderFolio))
            .ToListAsync(ct);

        if (rows.Count == 0)
            return Result<BatchPurchaseOrderCommunicationResultLegacyDto>.Failure("No se encontraron órdenes seleccionadas.", "NOT_FOUND");

        var distinctFolios = rows.Select(r => r.OrderFolio).Distinct().ToList();
        var emails = rows.Select(r => r.SupplierEmail)
            .Concat(rows.Where(r => !string.IsNullOrWhiteSpace(r.AdditionalEmail)).Select(r => r.AdditionalEmail!))
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var supplierIds = rows.Select(r => r.SupplierId.ToString()).Distinct().ToList();
        var pdfs = distinctFolios.Select(f => $"OrdenCompra{f}.pdf").ToList();

        return Result<BatchPurchaseOrderCommunicationResultLegacyDto>.Success(new BatchPurchaseOrderCommunicationResultLegacyDto(
            distinctFolios.Count,
            string.Join(", ", distinctFolios),
            string.Join(", ", emails),
            string.Join(", ", supplierIds),
            pdfs));
    }

    public async Task<Result<List<PurchaseOrderPartidaMonitorLegacyDto>>> QueryUserPurchaseOrderDetailsLegacyAsync(
        int companyId,
        string? productCode = null,
        string? productName = null,
        string? orderFolio = null,
        string? supplierName = null,
        string? requesterName = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PurchaseOrderPartidaMonitorLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PurchaseOrderPartidaMonitorLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode.ToUpper().Contains(productCode.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(productName))
            query = query.Where(x => x.ProductName.ToUpper().Contains(productName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(orderFolio))
            query = query.Where(x => x.OrderFolio.ToUpper().Contains(orderFolio.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(supplierName))
            query = query.Where(x => x.SupplierName.ToUpper().Contains(supplierName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(requesterName))
            query = query.Where(x => x.RequesterName.ToUpper().Contains(requesterName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.OrderFolio).ThenBy(x => x.LineNumber).ToListAsync(ct);
        return Result<List<PurchaseOrderPartidaMonitorLegacyDto>>.Success(
            rows.Select(r => MapPartidaDto(r, r.TotalAmount, 0m)).ToList());
    }

    public async Task<Result<PurchaseOrderPartidaMonitorLegacyDto>> AuthorizeUserPurchaseOrderLineLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.PurchaseOrderPartidaMonitorLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PurchaseOrderPartidaMonitorLegacyDto>.Failure("No se encontró el artículo de orden.", "NOT_FOUND");
        if (entity.Status == "CANCELADA")
            return Result<PurchaseOrderPartidaMonitorLegacyDto>.Failure("No se puede autorizar una partida cancelada.", "CANNOT_AUTHORIZE_CANCELLED");

        entity.Status = "AUTORIZADA";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderPartidaMonitorLegacyDto>.Success(MapPartidaDto(entity, entity.TotalAmount, 0m));
    }

    public async Task<Result<PurchaseOrderPartidaMonitorLegacyDto>> CancelUserPurchaseOrderLineLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.PurchaseOrderPartidaMonitorLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PurchaseOrderPartidaMonitorLegacyDto>.Failure("No se encontró el artículo de orden.", "NOT_FOUND");
        if (entity.DeliveredQuantity > 0m || entity.Status == "ENTREGADO")
            return Result<PurchaseOrderPartidaMonitorLegacyDto>.Failure("No se puede cancelar una partida ya entregada.", "ORDER_ITEMS_ALREADY_DELIVERED");

        entity.Status = "CANCELADA";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderPartidaMonitorLegacyDto>.Success(MapPartidaDto(entity, entity.TotalAmount, 0m));
    }

    private static PurchaseOrderPartidaMonitorLegacyDto MapPartidaDto(
        PurchaseOrderPartidaMonitorLegacyRecord e,
        decimal effectiveTotal,
        decimal userMaxLimit) =>
        new(
            e.Id, e.CompanyId, e.PurchaseOrderId, e.OrderFolio, e.LineNumber, e.ProductCode, e.ProductName,
            e.SupplierId, e.SupplierName, e.SupplierEmail, e.AdditionalEmail, e.RequesterName, e.AssignedUser,
            e.OrderDateUtc, e.Status, e.OrderedQuantity, e.DeliveredQuantity, effectiveTotal,
            userMaxLimit > 0m && effectiveTotal > userMaxLimit);
}
