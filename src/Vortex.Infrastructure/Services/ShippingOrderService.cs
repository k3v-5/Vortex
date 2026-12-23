using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderService : IShippingOrderService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ShippingOrderService> _logger;

    private readonly IValidator<CreateShippingOrderRequest> _createOrderValidator;
    private readonly IValidator<UpdateShippingOrderRequest> _updateOrderValidator;
    private readonly IValidator<CreateCargoItemRequest> _createCargoValidator;
    private readonly IValidator<AssignVehicleRequest> _assignVehicleValidator;
    private readonly IValidator<IngestEdi204Request> _edi204Validator;
    private readonly IValidator<UploadDocumentAttachmentRequest> _uploadDocumentValidator;
    private readonly IValidator<UpsertMachinerySpecRequest> _machineryValidator;

    public ShippingOrderService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<ShippingOrderService> logger,
        IValidator<CreateShippingOrderRequest> createOrderValidator,
        IValidator<UpdateShippingOrderRequest> updateOrderValidator,
        IValidator<CreateCargoItemRequest> createCargoValidator,
        IValidator<AssignVehicleRequest> assignVehicleValidator,
        IValidator<IngestEdi204Request> edi204Validator,
        IValidator<UploadDocumentAttachmentRequest> uploadDocumentValidator,
        IValidator<UpsertMachinerySpecRequest> machineryValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _createOrderValidator = createOrderValidator;
        _updateOrderValidator = updateOrderValidator;
        _createCargoValidator = createCargoValidator;
        _assignVehicleValidator = assignVehicleValidator;
        _edi204Validator = edi204Validator;
        _uploadDocumentValidator = uploadDocumentValidator;
        _machineryValidator = machineryValidator;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;
    private IShippingOrderPolicy Policy => _policyProvider.GetPolicy<IShippingOrderPolicy>(CurrentCompanyId);

    public async Task<Result<PagedResult<ShippingOrderListDto>>> GetPagedOrdersAsync(
        int pageIndex = 1,
        int pageSize = 20,
        string? searchTerm = null,
        string? status = null,
        int? customerId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.CustomerShippingOrders
                .Include(o => o.VehicleAssignments)
                .Where(o => o.CompanyId == CurrentCompanyId && !o.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(o =>
                    o.Folio.ToLower().Contains(term) ||
                    o.CustomerName.ToLower().Contains(term) ||
                    o.BookingReference.ToLower().Contains(term) ||
                    o.ContainerNumber.ToLower().Contains(term) ||
                    o.PurchaseOrderNumber.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (customerId.HasValue && customerId.Value > 0)
            {
                query = query.Where(o => o.CustomerId == customerId.Value);
            }

            if (fromDate.HasValue)
            {
                var fDate = DateTime.SpecifyKind(fromDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(o => o.ScheduledLoadingDate >= fDate);
            }

            if (toDate.HasValue)
            {
                var tDate = DateTime.SpecifyKind(toDate.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
                query = query.Where(o => o.ScheduledLoadingDate <= tDate);
            }

            var totalCount = await query.CountAsync(ct);
            var safeIndex = Math.Max(1, pageIndex);
            var safePageSize = Math.Clamp(pageSize, 1, 100);

            var items = await query
                .OrderByDescending(o => o.CreatedAtUtc)
                .Skip((safeIndex - 1) * safePageSize)
                .Take(safePageSize)
                .ToListAsync(ct);

            var dtos = items.Select(MapToListDto).ToList();
            var pagedResult = new PagedResult<ShippingOrderListDto>(dtos, totalCount, safeIndex, safePageSize);

            return Result<PagedResult<ShippingOrderListDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al paginar órdenes de envío para Empresa {CompanyId}", CurrentCompanyId);
            return Result<PagedResult<ShippingOrderListDto>>.Failure($"Error al consultar pedidos: {ex.Message}");
        }
    }

    public async Task<Result<List<ShippingOrderListDto>>> GetPendingAssignmentOrdersAsync(CancellationToken ct = default)
    {
        try
        {
            var orders = await _context.CustomerShippingOrders
                .Include(o => o.VehicleAssignments)
                .Where(o => o.CompanyId == CurrentCompanyId && !o.IsDeleted && (o.Status == "PendingAssignment" || o.Status == "Draft"))
                .OrderBy(o => o.ScheduledLoadingDate)
                .ToListAsync(ct);

            var list = orders.Select(MapToListDto).ToList();
            return Result<List<ShippingOrderListDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar pedidos pendientes de asignar");
            return Result<List<ShippingOrderListDto>>.Failure($"Error al consultar pedidos pendientes: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> GetOrderByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido con ID {id} no encontrado en la empresa activa.");

            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener pedido ID {Id}", id);
            return Result<ShippingOrderDto>.Failure($"Error al obtener pedido: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> GetOrderByFolioAsync(string folio, CancellationToken ct = default)
    {
        try
        {
            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Folio == folio && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido con folio '{folio}' no encontrado.");

            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener pedido con folio {Folio}", folio);
            return Result<ShippingOrderDto>.Failure($"Error al obtener pedido: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderKpiSummaryDto>> GetKpiSummaryAsync(CancellationToken ct = default)
    {
        try
        {
            var orders = await _context.CustomerShippingOrders
                .Where(o => o.CompanyId == CurrentCompanyId && !o.IsDeleted)
                .ToListAsync(ct);

            var total = orders.Count;
            var pending = orders.Count(o => o.Status == "PendingAssignment" || o.Status == "Draft");
            var assigned = orders.Count(o => o.Status == "Assigned" || o.Status == "InTransit");
            var ediCount = orders.Count(o => o.IsExternalEdi);
            var usaInv = orders.Count(o => o.RequiresUsaCommercialInvoice || !string.IsNullOrWhiteSpace(o.UsaCommercialInvoiceFolio));
            var certified = orders.Count(o => !string.IsNullOrWhiteSpace(o.DispatchDigitalSealSha256));
            var revMxn = orders.Sum(o => o.FreightRateAmount);
            var revUsd = orders.Sum(o => o.FreightRateUsd);

            var kpi = new ShippingOrderKpiSummaryDto(
                total,
                pending,
                assigned,
                ediCount,
                usaInv,
                certified,
                revMxn,
                revUsd,
                CurrentCompanyId
            );

            return Result<ShippingOrderKpiSummaryDto>.Success(kpi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de pedidos para Empresa {CompanyId}", CurrentCompanyId);
            return Result<ShippingOrderKpiSummaryDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }
}
