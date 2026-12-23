using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService : IFreightOrderService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public FreightOrderService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<FreightOrderSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var orders = await _dbContext.CustomerFreightOrders
            .Where(o => o.CompanyId == companyId)
            .ToListAsync(ct);

        int totalOrders = orders.Count;
        int draftOrders = orders.Count(o => o.Status == FreightOrderStatus.Borrador);
        int pendingAssignmentOrders = orders.Count(o => o.Status == FreightOrderStatus.ConfirmadoPendienteAsignar);
        int assignedInDispatchOrders = orders.Count(o => o.Status == FreightOrderStatus.AsignadoEnDespacho);
        int inTransitOrders = orders.Count(o => o.Status == FreightOrderStatus.EnTransito);
        int deliveredPendingInvoicingOrders = orders.Count(o => o.Status == FreightOrderStatus.EntregadoPendienteFacturar);
        int invoicedOrders = orders.Count(o => o.Status == FreightOrderStatus.Facturado);

        decimal totalWeightInTransitKg = orders
            .Where(o => o.Status == FreightOrderStatus.EnTransito || o.Status == FreightOrderStatus.AsignadoEnDespacho)
            .Sum(o => o.TotalWeightKg);

        decimal totalPendingInvoicingAmountMxn = orders
            .Where(o => o.Status == FreightOrderStatus.EntregadoPendienteFacturar)
            .Sum(o => o.TotalAmount);

        var dto = new FreightOrderSummaryDto(
            totalOrders,
            draftOrders,
            pendingAssignmentOrders,
            assignedInDispatchOrders,
            inTransitOrders,
            deliveredPendingInvoicingOrders,
            invoicedOrders,
            totalWeightInTransitKg,
            totalPendingInvoicingAmountMxn
        );

        return Result<FreightOrderSummaryDto>.Success(dto);
    }

    public async Task<Result<List<CustomerFreightOrderDto>>> GetOrdersAsync(int companyId, string? filter = null, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .Where(o => o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var lower = filter.ToLower();
            query = query.Where(o => o.Folio.ToLower().Contains(lower) ||
                                     o.CustomerName.ToLower().Contains(lower) ||
                                     o.BookingReference.ToLower().Contains(lower) ||
                                     o.CustomerPurchaseOrder.ToLower().Contains(lower) ||
                                     o.OriginLocationName.ToLower().Contains(lower) ||
                                     o.DestinationLocationName.ToLower().Contains(lower));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<FreightOrderStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(o => o.Status == parsedStatus);
        }

        var orders = await query.OrderByDescending(o => o.Id).ToListAsync(ct);
        var dtos = orders.Select(MapToDto).ToList();
        return Result<List<CustomerFreightOrderDto>>.Success(dtos);
    }

    public async Task<Result<CustomerFreightOrderDto>> GetOrderByIdAsync(int id, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        if (order == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido con ID {id}.");

        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<List<CustomerFreightOrderDto>>> GetPendingAssignmentOrdersAsync(int companyId, CancellationToken ct = default)
    {
        var orders = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .Where(o => o.CompanyId == companyId && o.Status == FreightOrderStatus.ConfirmadoPendienteAsignar)
            .OrderBy(o => o.ScheduledLoadingDateUtc)
            .ToListAsync(ct);

        return Result<List<CustomerFreightOrderDto>>.Success(orders.Select(MapToDto).ToList());
    }

    public async Task<Result<List<CustomerFreightOrderDto>>> GetPendingDispatchOrdersAsync(int companyId, CancellationToken ct = default)
    {
        var orders = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .Where(o => o.CompanyId == companyId && o.Status == FreightOrderStatus.AsignadoEnDespacho)
            .OrderBy(o => o.ScheduledLoadingDateUtc)
            .ToListAsync(ct);

        return Result<List<CustomerFreightOrderDto>>.Success(orders.Select(MapToDto).ToList());
    }

    public async Task<Result<List<CustomerFreightOrderDto>>> GetPendingInvoicingOrdersAsync(int companyId, CancellationToken ct = default)
    {
        var orders = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .Where(o => o.CompanyId == companyId && o.Status == FreightOrderStatus.EntregadoPendienteFacturar)
            .OrderByDescending(o => o.ActualDeliveryDateUtc)
            .ToListAsync(ct);

        return Result<List<CustomerFreightOrderDto>>.Success(orders.Select(MapToDto).ToList());
    }

    public async Task<Result<CustomerFreightOrderDto>> CreateOrderAsync(CreateFreightOrderDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IFreightOrderPolicy>(dto.CompanyId);

        int year = DateTime.UtcNow.Year;
        int countForYear = await _dbContext.CustomerFreightOrders.CountAsync(o => o.CompanyId == dto.CompanyId && o.Folio.StartsWith($"PED-{year}-"), ct);
        string folio = $"PED-{year}-{(countForYear + 1):D5}";

        string currency = string.IsNullOrWhiteSpace(dto.Currency) ? "MXN" : dto.Currency.ToUpperInvariant();
        policy.CalculateTaxes(dto.FreightRateAmount, currency, out decimal vat, out decimal ret, out decimal total);

        var order = new CustomerFreightOrder
        {
            CompanyId = dto.CompanyId,
            Folio = folio,
            BookingReference = dto.BookingReference ?? string.Empty,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            CustomerPurchaseOrder = dto.CustomerPurchaseOrder ?? string.Empty,
            CommercialAgreementCode = dto.CommercialAgreementCode ?? string.Empty,
            CommercialAgreementName = dto.CommercialAgreementName ?? string.Empty,
            Status = FreightOrderStatus.Borrador,
            CargoType = dto.CargoType,
            OrderDateUtc = DateTime.UtcNow,
            ScheduledLoadingDateUtc = dto.ScheduledLoadingDateUtc,
            EstimatedDeliveryDateUtc = dto.EstimatedDeliveryDateUtc,
            OriginLocationName = dto.OriginLocationName,
            OriginAddress = dto.OriginAddress ?? string.Empty,
            DestinationLocationName = dto.DestinationLocationName,
            DestinationAddress = dto.DestinationAddress ?? string.Empty,
            TotalWeightKg = dto.TotalWeightKg,
            TotalPieces = dto.TotalPieces,
            EstimatedKm = dto.EstimatedKm,
            IsFullTrip = dto.IsFullTrip,
            ContainerNumber = dto.ContainerNumber ?? string.Empty,
            ContainerType = dto.ContainerType ?? string.Empty,
            FreightRateAmount = dto.FreightRateAmount,
            VatPercentage = policy.DefaultVatPercentage,
            VatAmount = vat,
            VatRetentionPercentage = policy.DefaultVatRetentionPercentage,
            VatRetentionAmount = ret,
            TotalAmount = total,
            Currency = currency,
            Notes = dto.Notes ?? string.Empty
        };

        var baseCharge = new FreightOrderCommercialCharge
        {
            ConceptCode = "FLETE_BASE",
            ConceptDescription = "Servicio Principal de Flete Terrestre",
            Subtotal = dto.FreightRateAmount,
            VatPercentage = policy.DefaultVatPercentage,
            VatAmount = vat,
            VatRetentionPercentage = policy.DefaultVatRetentionPercentage,
            VatRetentionAmount = ret,
            TotalAmount = total,
            Currency = currency,
            BillableToCustomer = true
        };
        order.Charges.Add(baseCharge);

        _dbContext.CustomerFreightOrders.Add(order);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<CustomerFreightOrderDto>> ConfirmOrderAsync(int id, string confirmedByUser, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        if (order == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido con ID {id}.");

        if (order.Status != FreightOrderStatus.Borrador)
            return Result<CustomerFreightOrderDto>.Failure($"Solo los pedidos en estatus Borrador pueden ser confirmados. Estatus actual: {order.Status}.");

        var policy = _policyProvider.GetPolicy<IFreightOrderPolicy>(order.CompanyId);
        if (!policy.ValidateFreightOrderForConfirmation(order, out string policyError))
        {
            return Result<CustomerFreightOrderDto>.Failure(policyError);
        }

        order.Status = FreightOrderStatus.ConfirmadoPendienteAsignar;

        string rawSignature = $"{order.Folio}|{order.CompanyId}|{order.CustomerId}|{order.ScheduledLoadingDateUtc:O}|{order.TotalAmount}|{confirmedByUser}|{DateTime.UtcNow:O}";
                order.ConfirmationDigitalSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSignature);

        await _dbContext.SaveChangesAsync(ct);
        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<CustomerFreightOrderDto>> UpdateOrderStatusAsync(UpdateFreightOrderStatusDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .FirstOrDefaultAsync(o => o.Id == dto.Id, ct);

        if (order == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido con ID {dto.Id}.");

        order.Status = dto.NewStatus;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            order.Notes = string.IsNullOrWhiteSpace(order.Notes)
                ? dto.Notes
                : $"{order.Notes} | [{DateTime.UtcNow:yyyy-MM-dd HH:mm}] {dto.Notes}";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<CustomerFreightOrderDto>> AssignToDispatchAsync(AssignFreightOrderToDispatchDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .FirstOrDefaultAsync(o => o.Id == dto.Id, ct);

        if (order == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido con ID {dto.Id}.");

        if (order.Status != FreightOrderStatus.ConfirmadoPendienteAsignar && order.Status != FreightOrderStatus.Borrador)
            return Result<CustomerFreightOrderDto>.Failure($"El pedido no está en estatus pendiente de asignación. Estatus actual: {order.Status}.");

        order.AssignmentOrderId = dto.AssignmentOrderId;
        order.AssignmentOrderFolio = dto.AssignmentOrderFolio;
        order.AssignedTractorCode = dto.AssignedTractorCode;
        order.AssignedTrailerCode = dto.AssignedTrailerCode ?? string.Empty;
        order.AssignedDriverFullName = dto.AssignedDriverFullName;
        order.Status = FreightOrderStatus.AsignadoEnDespacho;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<CustomerFreightOrderDto>> MarkDeliveredAsync(MarkFreightOrderDeliveredDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .FirstOrDefaultAsync(o => o.Id == dto.Id, ct);

        if (order == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido con ID {dto.Id}.");

        order.Status = FreightOrderStatus.EntregadoPendienteFacturar;
        order.ActualDeliveryDateUtc = dto.DeliveryDateUtc;
        order.Notes = $"{order.Notes} | Entregado a: {dto.ReceivedByPerson} el {dto.DeliveryDateUtc:yyyy-MM-dd HH:mm}. {dto.Notes}";

        await _dbContext.SaveChangesAsync(ct);
        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<CustomerFreightOrderDto>> InvoiceOrderAsync(InvoiceFreightOrderDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .FirstOrDefaultAsync(o => o.Id == dto.Id, ct);

        if (order == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido con ID {dto.Id}.");

        if (order.Status != FreightOrderStatus.EntregadoPendienteFacturar)
            return Result<CustomerFreightOrderDto>.Failure($"El pedido debe estar en estatus 'EntregadoPendienteFacturar' para ser facturado. Estatus actual: {order.Status}.");

        order.Status = FreightOrderStatus.Facturado;
        order.InvoiceUuid = dto.InvoiceUuid;
        order.InvoiceFolio = dto.InvoiceFolio;
        order.InvoiceDateUtc = dto.InvoiceDateUtc;

        foreach (var c in order.Charges)
        {
            if (c.BillableToCustomer)
            {
                c.IsInvoiced = true;
                c.InvoiceUuid = dto.InvoiceUuid;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<CustomerFreightOrderDto>> CancelOrderAsync(int id, string cancelReason, string cancelledByUser, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .Include(o => o.Attachments)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        if (order == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido con ID {id}.");

        if (order.Status == FreightOrderStatus.Facturado)
            return Result<CustomerFreightOrderDto>.Failure("No se puede cancelar un pedido que ya ha sido facturado con CFDI 4.0.");

        order.Status = FreightOrderStatus.Cancelado;
        order.Notes = $"{order.Notes} | [CANCELADO por {cancelledByUser}]: {cancelReason}";

        await _dbContext.SaveChangesAsync(ct);
        return Result<CustomerFreightOrderDto>.Success(MapToDto(order));
    }
}
