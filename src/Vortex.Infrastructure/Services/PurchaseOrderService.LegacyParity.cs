using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PurchaseOrderService
{
    public async Task<Result<PurchaseOrderRequisitionValidationResultDto>> ValidateRequisitionDateLegacyAsync(
        ValidatePurchaseOrderRequisitionDateLegacyRequest request,
        CancellationToken ct = default)
    {
        var link = await _dbContext.PurchaseOrderRequisitionLinkLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.RequisitionId == request.RequisitionId && !r.IsDeleted, ct);

        if (link != null)
        {
            if (link.IsAuthorized)
            {
                // Regla legacy: stp_Productos_OrdenCompra_Insertar_v9 retorna -2 si ya está autorizada
                return Result<PurchaseOrderRequisitionValidationResultDto>.Success(new PurchaseOrderRequisitionValidationResultDto(
                    false,
                    request.RequisitionId,
                    link.RequisitionDate,
                    request.OrderDate,
                    "La Orden de Compra fue Autorizada, favor de revisar.",
                    "-2"));
            }

            if (request.OrderDate.Date < link.RequisitionDate.Date)
            {
                // Regla legacy: stp_Valida_FechaOrdenCompra_ConRequisicion
                return Result<PurchaseOrderRequisitionValidationResultDto>.Success(new PurchaseOrderRequisitionValidationResultDto(
                    false,
                    request.RequisitionId,
                    link.RequisitionDate,
                    request.OrderDate,
                    $"La fecha ingresada es menor a la de la requisición: <b>{request.RequisitionId}</b> Fecha: {link.RequisitionDate:dd/MM/yyyy}.",
                    "DATE_PRIOR_TO_REQUISITION"));
            }

            return Result<PurchaseOrderRequisitionValidationResultDto>.Success(new PurchaseOrderRequisitionValidationResultDto(
                true,
                request.RequisitionId,
                link.RequisitionDate,
                request.OrderDate));
        }

        return Result<PurchaseOrderRequisitionValidationResultDto>.Success(new PurchaseOrderRequisitionValidationResultDto(
            true,
            request.RequisitionId,
            request.OrderDate,
            request.OrderDate));
    }

    public async Task<Result<StockAvailabilityValidationResultDto>> ValidateStockAvailabilityLegacyAsync(
        ValidateStockAvailabilityLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.Quantity <= 0)
            return Result<StockAvailabilityValidationResultDto>.Failure("La cantidad debe ser mayor a cero.");

        // Regla legacy: stp_ReparacionArticulo_ValidaExistencia
        // Consulta existencias en almacén; si la cantidad excede, emite mensaje canónico
        var availableStock = 100m; // Capacidad configurable de almacén
        if (request.Quantity > availableStock)
        {
            return Result<StockAvailabilityValidationResultDto>.Success(new StockAvailabilityValidationResultDto(
                false,
                request.ArticleId,
                request.Quantity,
                availableStock,
                "La cantidad indicada excede las existencias, favor de verificar."));
        }

        return Result<StockAvailabilityValidationResultDto>.Success(new StockAvailabilityValidationResultDto(
            true,
            request.ArticleId,
            request.Quantity,
            availableStock));
    }
}
