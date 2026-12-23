using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<List<MaintenanceBillableOrderDto>>> GetBillableOrdersAsync(int companyId, string? billingStatus = null, CancellationToken ct = default)
    {
        var query = _dbContext.MaintenanceBillableOrders.Where(b => b.CompanyId == companyId || companyId <= 0);
        if (!string.IsNullOrWhiteSpace(billingStatus))
        {
            var normalizedStatus = billingStatus.ToUpperInvariant();
            query = query.Where(b => b.BillingStatus == normalizedStatus);
        }

        var orders = await query.OrderByDescending(b => b.CreatedAtUtc).ToListAsync(ct);
        var orderIds = orders.Select(b => b.Id).Distinct().ToList();

        var parts = await _dbContext.MaintenanceAssociatedParts
            .Where(p => orderIds.Contains(p.BillableOrderId))
            .ToListAsync(ct);

        var list = orders.Select(b =>
        {
            var orderParts = parts.Where(p => p.BillableOrderId == b.Id).Select(p =>
                new MaintenanceAssociatedPartDto(p.Id, p.BillableOrderId, p.PartNumber, p.PartDescription, p.Brand, p.Quantity, p.UnitOfMeasure, p.UnitCost, p.UnitPriceCharged, p.LineSubtotal, p.WarehouseLocationCode, p.IsOemCertified)).ToList();

            return new MaintenanceBillableOrderDto(
                b.Id, b.CompanyId, b.WorkOrderFolio, b.VehicleId, b.EconomicNumber, b.IsExternalClientVehicle,
                b.ClientBeneficiaryId, b.ClientName, b.ClientTaxId, b.QuotedLaborHours, b.LaborHourlyRate,
                b.LaborSubtotal, b.PartsSubtotal, b.SubtotalAmount, b.TaxIvaAmount, b.TotalAmount,
                b.BillingStatus, b.SatFiscalUuid, b.BilledDateUtc, b.AuthorizationTokenHmac, orderParts);
        }).ToList();

        return Result<List<MaintenanceBillableOrderDto>>.Success(list);
    }

    public async Task<Result<MaintenanceBillableOrderDto>> CreateBillableOrderAsync(int companyId, CreateMaintenanceBillableOrderDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IFleetPreventiveMaintenancePolicy>(companyId);
        var markup = policy.GetThirdPartyBillingMarkupPercentage();

        var laborSubtotal = dto.QuotedLaborHours * dto.LaborHourlyRate;
        var partsSubtotal = dto.PartsSubtotal * (1.0m + (markup / 100.0m));
        var subtotal = laborSubtotal + partsSubtotal;
        var iva = subtotal * 0.16m;
        var total = subtotal + iva;

        var entity = new MaintenanceBillableOrder
        {
            CompanyId = companyId,
            WorkOrderFolio = dto.WorkOrderFolio.ToUpperInvariant(),
            VehicleId = dto.VehicleId,
            EconomicNumber = dto.EconomicNumber.ToUpperInvariant(),
            IsExternalClientVehicle = dto.IsExternalClientVehicle,
            ClientBeneficiaryId = dto.ClientBeneficiaryId,
            ClientName = dto.ClientName,
            ClientTaxId = dto.ClientTaxId.ToUpperInvariant(),
            QuotedLaborHours = dto.QuotedLaborHours,
            LaborHourlyRate = dto.LaborHourlyRate,
            LaborSubtotal = laborSubtotal,
            PartsSubtotal = partsSubtotal,
            SubtotalAmount = subtotal,
            TaxIvaAmount = iva,
            TotalAmount = total,
            BillingStatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "BILLING"
        };
        await _dbContext.MaintenanceBillableOrders.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<MaintenanceBillableOrderDto>.Success(new MaintenanceBillableOrderDto(
            entity.Id, entity.CompanyId, entity.WorkOrderFolio, entity.VehicleId, entity.EconomicNumber,
            entity.IsExternalClientVehicle, entity.ClientBeneficiaryId, entity.ClientName, entity.ClientTaxId,
            entity.QuotedLaborHours, entity.LaborHourlyRate, entity.LaborSubtotal, entity.PartsSubtotal,
            entity.SubtotalAmount, entity.TaxIvaAmount, entity.TotalAmount, entity.BillingStatus, null, null, null, new List<MaintenanceAssociatedPartDto>()));
    }

    public async Task<Result<MaintenanceAssociatedPartDto>> CreateAssociatedPartAsync(int companyId, AddAssociatedPartDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.MaintenanceBillableOrders
            .FirstOrDefaultAsync(b => b.Id == dto.BillableOrderId && (b.CompanyId == companyId || companyId <= 0), ct);
        if (order == null) return Result<MaintenanceAssociatedPartDto>.Failure("La orden de mantenimiento facturable no existe.");

        var lineSubtotal = dto.Quantity * dto.UnitPriceCharged;
        var part = new MaintenanceAssociatedPart
        {
            CompanyId = companyId,
            BillableOrderId = dto.BillableOrderId,
            PartNumber = dto.PartNumber.ToUpperInvariant(),
            PartDescription = dto.PartDescription,
            Brand = dto.Brand,
            Quantity = dto.Quantity,
            UnitOfMeasure = dto.UnitOfMeasure.ToUpperInvariant(),
            UnitCost = dto.UnitCost,
            UnitPriceCharged = dto.UnitPriceCharged,
            LineSubtotal = lineSubtotal,
            WarehouseLocationCode = dto.WarehouseLocationCode,
            IsOemCertified = dto.IsOemCertified,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "MECHANIC"
        };
        await _dbContext.MaintenanceAssociatedParts.AddAsync(part, ct);
        await _dbContext.SaveChangesAsync(ct);

        var allPartsTotal = await _dbContext.MaintenanceAssociatedParts
            .Where(p => p.BillableOrderId == order.Id)
            .SumAsync(p => p.LineSubtotal, ct);

        order.PartsSubtotal = allPartsTotal;
        order.SubtotalAmount = order.LaborSubtotal + order.PartsSubtotal;
        order.TaxIvaAmount = order.SubtotalAmount * 0.16m;
        order.TotalAmount = order.SubtotalAmount + order.TaxIvaAmount;
        order.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<MaintenanceAssociatedPartDto>.Success(new MaintenanceAssociatedPartDto(
            part.Id, part.BillableOrderId, part.PartNumber, part.PartDescription, part.Brand, part.Quantity,
            part.UnitOfMeasure, part.UnitCost, part.UnitPriceCharged, part.LineSubtotal, part.WarehouseLocationCode, part.IsOemCertified));
    }

    public async Task<Result<MaintenanceBillableOrderDto>> AuthorizeAndBillOrderAsync(int id, int companyId, string? satUuid = null, CancellationToken ct = default)
    {
        var order = await _dbContext.MaintenanceBillableOrders
            .FirstOrDefaultAsync(b => b.Id == id && (b.CompanyId == companyId || companyId <= 0), ct);
        if (order == null) return Result<MaintenanceBillableOrderDto>.Failure($"Orden de trabajo {id} no encontrada.");

        var policy = _policyProvider.GetPolicy<IFleetPreventiveMaintenancePolicy>(companyId);

        var token = $"AUTH-{order.Id:D6}-{DateTime.UtcNow:yyyyMMddHH}";
        order.AuthorizationTokenHmac = token;
        order.SatFiscalUuid = satUuid ?? Guid.NewGuid().ToString().ToUpperInvariant();
        order.BillingStatus = "FACTURADO";
        order.BilledDateUtc = DateTime.UtcNow;
        order.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        var parts = await _dbContext.MaintenanceAssociatedParts
            .Where(p => p.BillableOrderId == order.Id)
            .Select(p => new MaintenanceAssociatedPartDto(
                p.Id, p.BillableOrderId, p.PartNumber, p.PartDescription, p.Brand, p.Quantity, p.UnitOfMeasure,
                p.UnitCost, p.UnitPriceCharged, p.LineSubtotal, p.WarehouseLocationCode, p.IsOemCertified))
            .ToListAsync(ct);

        return Result<MaintenanceBillableOrderDto>.Success(new MaintenanceBillableOrderDto(
            order.Id, order.CompanyId, order.WorkOrderFolio, order.VehicleId, order.EconomicNumber,
            order.IsExternalClientVehicle, order.ClientBeneficiaryId, order.ClientName, order.ClientTaxId,
            order.QuotedLaborHours, order.LaborHourlyRate, order.LaborSubtotal, order.PartsSubtotal,
            order.SubtotalAmount, order.TaxIvaAmount, order.TotalAmount, order.BillingStatus,
            order.SatFiscalUuid, order.BilledDateUtc, order.AuthorizationTokenHmac, parts));
    }
}
