using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeUniformService
{
    #region Órdenes de Dotación y Asignación

    public async Task<Result<IReadOnlyList<UniformIssuanceOrderDto>>> GetIssuanceOrdersAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var orders = await _context.UniformIssuanceOrders
                .Include(x => x.Items)
                .Where(x => x.CompanyId == companyId)
                .OrderByDescending(x => x.IssuanceDate)
                .ToListAsync(cancellationToken);

            var dtos = orders.Select(MapToOrderDto).ToList();
            return Result<IReadOnlyList<UniformIssuanceOrderDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar órdenes de dotación para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<UniformIssuanceOrderDto>>.Failure("No fue posible consultar las órdenes de dotación.");
        }
    }

    public async Task<Result<UniformIssuanceOrderDto>> GetIssuanceOrderByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var order = await _context.UniformIssuanceOrders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);

            if (order == null)
                return Result<UniformIssuanceOrderDto>.Failure($"No se encontró la orden de dotación con ID {id}.");

            return Result<UniformIssuanceOrderDto>.Success(MapToOrderDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar orden de dotación {Id}", id);
            return Result<UniformIssuanceOrderDto>.Failure("Error al consultar la orden de dotación.");
        }
    }

    public async Task<Result<UniformIssuanceOrderDto>> CreateIssuanceOrderAsync(CreateUniformIssuanceOrderRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createOrderValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<UniformIssuanceOrderDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<IUniformPolicy>(request.CompanyId);

            int orderCount = await _context.UniformIssuanceOrders
                .CountAsync(x => x.CompanyId == request.CompanyId, cancellationToken);

            string folio = $"DOT-2026-{(orderCount + 1):D4}";
            string signatureToken = $"ACUSE-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

            var order = new UniformIssuanceOrder
            {
                Folio = folio,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                IssuanceDate = DateTime.UtcNow,
                IssuanceType = request.IssuanceType,
                DeliveryYard = request.DeliveryYard.Trim(),
                Status = UniformOrderStatus.Entregado,
                EmployeeSignatureAcuse = signatureToken,
                DeliveredByUserId = request.DeliveredByUserId.Trim(),
                Remarks = request.Remarks?.Trim(),
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.DeliveredByUserId.Trim()
            };

            int totalPieces = 0;
            decimal totalValue = 0m;

            foreach (var itemReq in request.Items)
            {
                var catalogItem = await _context.UniformPpeItems
                    .FirstOrDefaultAsync(x => x.Id == itemReq.UniformPpeItemId && x.CompanyId == request.CompanyId, cancellationToken);

                if (catalogItem == null)
                    return Result<UniformIssuanceOrderDto>.Failure($"No se encontró la prenda con ID {itemReq.UniformPpeItemId} en el catálogo.");

                if (catalogItem.StockQuantity < itemReq.Quantity)
                {
                    _logger.LogWarning("Inventario bajo o negativo al dotar prenda {ItemCode}. Stock actual: {Stock}, Solicitado: {Qty}",
                        catalogItem.ItemCode, catalogItem.StockQuantity, itemReq.Quantity);
                }
                catalogItem.StockQuantity = Math.Max(0, catalogItem.StockQuantity - itemReq.Quantity);
                catalogItem.UpdatedAtUtc = DateTime.UtcNow;

                decimal itemTotal = Math.Round(catalogItem.UnitCost * itemReq.Quantity, 2);
                int cycleMonths = catalogItem.ReplacementCycleMonths > 0 ? catalogItem.ReplacementCycleMonths : policy.DefaultIssuanceCycleMonths;
                DateTime expiryDate = DateTime.UtcNow.AddMonths(cycleMonths);

                var issuanceItem = new UniformIssuanceItem
                {
                    UniformPpeItemId = catalogItem.Id,
                    ItemCode = catalogItem.ItemCode,
                    ItemName = catalogItem.Name,
                    Category = catalogItem.Category,
                    StandardNorm = catalogItem.StandardNorm,
                    Size = itemReq.Size.Trim(),
                    Quantity = itemReq.Quantity,
                    UnitCost = catalogItem.UnitCost,
                    TotalCost = itemTotal,
                    SerialOrLotNumber = itemReq.SerialOrLotNumber?.Trim() ?? (policy.RequiresAntiCounterfeitPatch ? $"Seguridad-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}" : null),
                    LifecycleExpiryDate = expiryDate,
                    IsReturned = false,
                    Status = UniformItemStatus.Entregado,
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = request.DeliveredByUserId.Trim()
                };

                order.Items.Add(issuanceItem);
                totalPieces += itemReq.Quantity;
                totalValue += itemTotal;
            }

            order.TotalPieces = totalPieces;
            order.TotalValue = totalValue;

            _context.UniformIssuanceOrders.Add(order);

            var profile = await _context.EmployeeUniformProfiles
                .FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId && x.CompanyId == request.CompanyId, cancellationToken);

            if (profile != null)
            {
                profile.LastIssuanceDate = DateTime.UtcNow;
                profile.NextScheduledIssuanceDate = DateTime.UtcNow.AddMonths(policy.DefaultIssuanceCycleMonths);
                profile.UpdatedAtUtc = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Orden de dotación {Folio} creada exitosamente con {Pieces} prendas y valor {Value:C}",
                order.Folio, totalPieces, totalValue);

            return Result<UniformIssuanceOrderDto>.Success(MapToOrderDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar orden de dotación para empleado {EmployeeId}", request.EmployeeId);
            return Result<UniformIssuanceOrderDto>.Failure("Error interno al procesar la dotación de uniformes.");
        }
    }

    #endregion
}
