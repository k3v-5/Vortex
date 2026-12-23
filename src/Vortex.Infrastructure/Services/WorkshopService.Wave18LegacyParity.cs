using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> AddWorkshopKioskTaskOrKitWave18Async(
        WorkshopKioskTaskKitWave18Request request,
        CancellationToken cancellationToken = default)
    {
        if (!request.Quantity.HasValue || request.Quantity.Value <= 0m)
            return Result<int>.Failure("La cantidad no debe estar vacia.");

        if (request.Quantity.Value > request.AvailableStock)
            return Result<int>.Failure("La cantidad debe ser menor o igual a la existencia.");

        var orderExists = await _dbContext.WorkOrders
            .AsNoTracking()
            .AnyAsync(w => w.CompanyId == request.CompanyId && w.Id == request.WorkOrderId && !w.IsDeleted, cancellationToken);
        if (!orderExists)
            return Result<int>.Failure($"Orden de servicio {request.WorkOrderId} no encontrada.");

        var task = new WorkOrderTask(
            request.WorkOrderId,
            request.TaskId,
            request.Description.Trim(),
            mechanicId: null,
            mechanicName: null,
            estimatedHours: Math.Max(0.5m, request.Quantity.Value));

        _dbContext.WorkOrderTasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(task.Id);
    }

    public async Task<Result<string>> ReconcileWorkshopInvoiceOrCxpWave18Async(
        WorkshopInvoiceCxpReconcileWave18Request request,
        CancellationToken cancellationToken = default)
    {
        if (!request.SelectedInvoiceOrCxpId.HasValue || request.SelectedInvoiceOrCxpId.Value <= 0)
        {
            var message = request.Unlink
                ? "Debe Seleccionar un registro a eliminar!."
                : "Debe seleccionar primero un factura.";
            return Result<string>.Failure(message);
        }

        var order = await _dbContext.WorkOrders
            .FirstOrDefaultAsync(w => w.CompanyId == request.CompanyId && w.Id == request.WorkOrderId && !w.IsDeleted, cancellationToken);
        if (order is null)
            return Result<string>.Failure($"Orden de servicio {request.WorkOrderId} no encontrada.");

        var note = request.Unlink
            ? $"[UNLINK-CXP-FAC:{request.SelectedInvoiceOrCxpId.Value}]"
            : $"[LINK-CXP-FAC:{request.SelectedInvoiceOrCxpId.Value}]";

        _dbContext.WorkOrderInvoiceLinks.Add(new WorkOrderInvoiceLink
        {
            CompanyId = request.CompanyId,
            WorkOrderId = request.WorkOrderId,
            WorkOrderFolio = order.Folio,
            InvoiceOrCxpId = request.SelectedInvoiceOrCxpId.Value,
            LinkAction = request.Unlink ? "UNLINK" : "LINK",
            Status = "PROCESADO",
            Notes = note,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(note);
    }

    public async Task<Result<string>> RegisterWorkshopPurchaseOrderDispatchWave18Async(
        int companyId,
        int purchaseOrderId,
        string actionKind,
        string recipientEmail,
        CancellationToken cancellationToken = default)
    {
        var po = await _dbContext.PurchaseOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == purchaseOrderId && !p.IsDeleted, cancellationToken);
        if (po is null)
            return Result<string>.Failure($"Orden de compra {purchaseOrderId} no encontrada.");

        var dispatchCode = string.IsNullOrWhiteSpace(actionKind) ? "QR_PRINT" : actionKind.Trim().ToUpperInvariant();
        _dbContext.PurchaseOrderDispatchLogs.Add(new PurchaseOrderDispatchLog
        {
            CompanyId = companyId,
            PurchaseOrderId = purchaseOrderId,
            PurchaseOrderFolio = po.Folio,
            DispatchCode = dispatchCode,
            RecipientEmail = string.IsNullOrWhiteSpace(recipientEmail) ? "IMPRESION_QR" : recipientEmail.Trim(),
            Status = "ENVIADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Registro {dispatchCode} generado para OC {po.Folio}.");
    }
}
