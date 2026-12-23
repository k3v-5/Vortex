using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class PurchaseOrderService : IPurchaseOrderService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<PurchaseOrderService> _logger;

    public PurchaseOrderService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<PurchaseOrderService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<IReadOnlyList<PurchaseOrderSummaryDto>>> ListAsync(
        int companyId,
        string? status,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.PurchaseOrders
                .AsNoTracking()
                .Include(p => p.Totals)
                .Include(p => p.Items)
                .Where(p => p.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Status == status);
            }

            var list = await query
                .OrderByDescending(p => p.OrderDateUtc)
                .Select(p => new PurchaseOrderSummaryDto
                {
                    Id = p.Id,
                    CompanyId = p.CompanyId,
                    Folio = p.Folio,
                    OrderDateUtc = p.OrderDateUtc,
                    PromisedDeliveryDateUtc = p.PromisedDeliveryDateUtc,
                    Status = p.Status,
                    SupplierId = p.SupplierId,
                    SupplierName = p.SupplierName,
                    RequesterId = p.RequesterId,
                    RequesterName = p.RequesterName,
                    WarehouseId = p.WarehouseId,
                    WarehouseName = p.WarehouseName,
                    Destination = p.Destination,
                    Currency = p.Currency,
                    Subtotal = p.Totals != null ? p.Totals.Subtotal : 0,
                    Tax = p.Totals != null ? p.Totals.Tax : 0,
                    Total = p.Totals != null ? p.Totals.Total : 0,
                    RequiresApproval = p.Totals != null && p.Totals.RequiresApproval,
                    IsApproved = p.Totals != null && p.Totals.IsApproved,
                    ItemCount = p.Items.Count
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<PurchaseOrderSummaryDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar órdenes de compra para la empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<PurchaseOrderSummaryDto>>.Failure($"Error al listar órdenes de compra: {ex.Message}", "QUERY_FAILED");
        }
    }

    public async Task<Result<PurchaseOrderDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var p = await _dbContext.PurchaseOrders
                .AsNoTracking()
                .Include(o => o.Totals)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (p == null)
            {
                return Result<PurchaseOrderDetailsDto>.Failure($"La orden de compra con ID {id} no existe.", "NOT_FOUND");
            }

            var dto = new PurchaseOrderDetailsDto
            {
                Id = p.Id,
                CompanyId = p.CompanyId,
                Folio = p.Folio,
                OrderDateUtc = p.OrderDateUtc,
                PromisedDeliveryDateUtc = p.PromisedDeliveryDateUtc,
                Status = p.Status,
                SupplierId = p.SupplierId,
                SupplierName = p.SupplierName,
                RequesterId = p.RequesterId,
                RequesterName = p.RequesterName,
                WarehouseId = p.WarehouseId,
                WarehouseName = p.WarehouseName,
                Destination = p.Destination,
                Currency = p.Currency,
                ExchangeRate = p.ExchangeRate,
                Notes = p.Notes,
                Subtotal = p.Totals != null ? p.Totals.Subtotal : 0,
                Tax = p.Totals != null ? p.Totals.Tax : 0,
                Total = p.Totals != null ? p.Totals.Total : 0,
                RequiresApproval = p.Totals != null && p.Totals.RequiresApproval,
                IsApproved = p.Totals != null && p.Totals.IsApproved,
                ApprovedBy = p.Totals?.ApprovedBy,
                ApprovedAtUtc = p.Totals?.ApprovedAtUtc,
                ApprovalReason = p.Totals?.ApprovalReason,
                Items = p.Items.Select(i => new PurchaseOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductCode = i.ProductCode,
                    Description = i.Description,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TaxPercentage = i.TaxPercentage,
                    Subtotal = i.Subtotal,
                    Tax = i.Tax,
                    Total = i.Total,
                    Status = i.Status
                }).ToList(),
                CreatedAtUtc = p.CreatedAtUtc,
                CreatedBy = p.CreatedBy,
                UpdatedAtUtc = p.UpdatedAtUtc,
                UpdatedBy = p.UpdatedBy
            };

            return Result<PurchaseOrderDetailsDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la orden de compra con ID {Id}", id);
            return Result<PurchaseOrderDetailsDto>.Failure($"Error al obtener la orden de compra: {ex.Message}", "GET_BY_ID_FAILED");
        }
    }

    public async Task<Result<int>> CreateAsync(
        CreatePurchaseOrderRequest request,
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var exists = await _dbContext.PurchaseOrders
                .AnyAsync(o => o.CompanyId == request.CompanyId && o.Folio == request.Folio, cancellationToken);

            if (exists)
            {
                return Result<int>.Failure($"Ya existe una orden de compra con el folio '{request.Folio}' en la empresa {request.CompanyId}.", "DUPLICATE_FOLIO");
            }

            var order = new PurchaseOrder(
                request.CompanyId,
                request.Folio,
                request.SupplierId,
                request.SupplierName,
                request.RequesterId,
                request.RequesterName,
                request.WarehouseId,
                request.WarehouseName,
                request.Destination,
                request.Currency,
                request.Notes,
                currentUser,
                request.PromisedDeliveryDate);

            var policy = _policyProvider.GetPolicy<IPurchaseApprovalPolicy>(request.CompanyId);
            var eval = policy.Evaluate(order, request.CompanyId);
            order.SetApprovalStatus(eval.RequiresApproval, eval.IsApproved, null, eval.Reason, currentUser);

            _dbContext.PurchaseOrders.Add(order);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Orden de compra creada exitosamente con ID {Id} y Folio {Folio}", order.Id, order.Folio);
            return Result<int>.Success(order.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear orden de compra folio {Folio}", request.Folio);
            return Result<int>.Failure($"Error al crear orden de compra: {ex.Message}", "CREATE_FAILED");
        }
    }

    public async Task<Result<bool>> CreateItemAsync(
        int orderId,
        AddPurchaseOrderItemRequest request,
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var order = await _dbContext.PurchaseOrders
                .Include(o => o.Totals)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result<bool>.Failure($"La orden de compra con ID {orderId} no existe.", "NOT_FOUND");
            }

            order.AddItem(
                request.ProductId,
                request.ProductCode,
                request.Description,
                request.Quantity,
                request.UnitPrice,
                request.TaxPercentage,
                currentUser);

            var policy = _policyProvider.GetPolicy<IPurchaseApprovalPolicy>(order.CompanyId);
            var eval = policy.Evaluate(order, order.CompanyId);
            order.SetApprovalStatus(eval.RequiresApproval, eval.IsApproved, null, eval.Reason, currentUser);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar partida a la orden de compra {OrderId}", orderId);
            return Result<bool>.Failure($"Error al agregar partida: {ex.Message}", "ADD_ITEM_FAILED");
        }
    }

    public async Task<Result<bool>> AuthorizeAsync(int orderId, string approver, CancellationToken cancellationToken = default)
    {
        try
        {
            var order = await _dbContext.PurchaseOrders
                .Include(o => o.Totals)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result<bool>.Failure($"La orden de compra con ID {orderId} no existe.", "NOT_FOUND");
            }

            order.Authorize(approver);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Orden de compra {OrderId} autorizada por {Approver}", orderId, approver);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar orden de compra {OrderId}", orderId);
            return Result<bool>.Failure($"Error al autorizar orden de compra: {ex.Message}", "AUTHORIZE_FAILED");
        }
    }

    public async Task<Result<bool>> MarkReceivedAsync(int orderId, string currentUser, CancellationToken cancellationToken = default)
    {
        try
        {
            var order = await _dbContext.PurchaseOrders
                .Include(o => o.Totals)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result<bool>.Failure($"La orden de compra con ID {orderId} no existe.", "NOT_FOUND");
            }

            order.MarkReceived(currentUser);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Orden de compra {OrderId} marcada como recibida por {User}", orderId, currentUser);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al marcar como recibida la orden de compra {OrderId}", orderId);
            return Result<bool>.Failure($"Error al recibir mercancía: {ex.Message}", "RECEIVE_FAILED");
        }
    }

    public async Task<Result<bool>> CancelAsync(int orderId, string reason, string currentUser, CancellationToken cancellationToken = default)
    {
        try
        {
            var order = await _dbContext.PurchaseOrders
                .Include(o => o.Totals)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result<bool>.Failure($"La orden de compra con ID {orderId} no existe.", "NOT_FOUND");
            }

            order.Cancel(reason, currentUser);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Orden de compra {OrderId} cancelada por {User}. Motivo: {Reason}", orderId, currentUser, reason);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar orden de compra {OrderId}", orderId);
            return Result<bool>.Failure($"Error al cancelar orden de compra: {ex.Message}", "CANCEL_FAILED");
        }
    }

    public async Task<Result<bool>> UpdateStatusAsync(
        int orderId,
        UpdatePurchaseOrderStatusRequest request,
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var order = await _dbContext.PurchaseOrders
                .Include(o => o.Totals)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
            {
                return Result<bool>.Failure($"La orden de compra con ID {orderId} no existe.", "NOT_FOUND");
            }

            switch (request.NewStatus)
            {
                case "AUTORIZADA":
                    order.Authorize(currentUser);
                    break;
                case "RECIBIDA":
                    order.MarkReceived(currentUser);
                    break;
                case "CANCELADA":
                    order.Cancel(request.Reason ?? "Cancelación solicitada por usuario", currentUser);
                    break;
                default:
                    return Result<bool>.Failure($"Transición directa a estatus '{request.NewStatus}' no permitida.", "INVALID_TRANSITION");
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estatus de orden de compra {OrderId}", orderId);
            return Result<bool>.Failure($"Error al actualizar estatus: {ex.Message}", "UPDATE_STATUS_FAILED");
        }
    }
}
