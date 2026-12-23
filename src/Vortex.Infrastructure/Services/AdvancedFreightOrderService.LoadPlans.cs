using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;
using Vortex.Application.Features.AdvancedFreightOrders.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedFreightOrderService
{
    public async Task<Result<List<FreightOrderPlanHeaderDto>>> GetFreightOrderPlansAsync(
        int? companyId = null,
        FreightOrderPlanStatus? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.FreightOrderPlanHeaders
                .Include(p => p.Items)
                .AsNoTracking()
                .Where(p => p.CompanyId == cid);

            if (status.HasValue)
                query = query.Where(p => p.Status == status.Value);

            var plans = await query
                .OrderByDescending(p => p.ProgrammedStartDateUtc)
                .ToListAsync(ct);

            var dtoList = plans.Select(p => new FreightOrderPlanHeaderDto(
                p.Id,
                p.CompanyId,
                p.PlanFolio,
                p.PlanName,
                p.CommercialAccountId,
                p.CommercialAccountName,
                p.OriginHubName,
                p.DestinationHubName,
                p.ProgrammedStartDateUtc,
                p.ProgrammedEndDateUtc,
                p.TotalTargetShipments,
                p.GeneratedOrdersCount,
                p.EstimatedTotalWeightTons,
                p.EstimatedTotalFreightRevenue,
                p.Status,
                p.SpecialOperatingInstructions,
                p.CreatedAtUtc,
                p.Items.Select(i => new FreightOrderPlanItemDto(
                    i.Id,
                    i.CompanyId,
                    i.PlanHeaderId,
                    i.SequenceOrder,
                    i.ProductDescription,
                    i.ProductSkuCode,
                    i.CargoWeightKg,
                    i.PackageCount,
                    i.PackagingType,
                    i.RequiredDeliveryAppointmentUtc,
                    i.CustomerPurchaseOrderNumber,
                    i.GeneratedFreightOrderFolio,
                    i.IsOrderGenerated,
                    i.CreatedAtUtc
                )).ToList()
            )).ToList();

            return Result<List<FreightOrderPlanHeaderDto>>.Success(dtoList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar planes de carga para empresa {CompanyId}", companyId);
            return Result<List<FreightOrderPlanHeaderDto>>.Failure($"Error al consultar planes de carga: {ex.Message}");
        }
    }

    public async Task<Result<FreightOrderPlanHeaderDto>> CreateFreightOrderPlanAsync(
        CreateFreightOrderPlanRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var nextSeq = await _context.FreightOrderPlanHeaders.CountAsync(p => p.CompanyId == companyId, ct) + 1;
            var planFolio = $"PLAN-{DateTime.UtcNow:yyyyMMdd}-{nextSeq:D4}";

            var totalWeightKg = request.Items.Sum(i => i.CargoWeightKg);
            var totalWeightTons = Math.Round(totalWeightKg / 1000m, 4);
            var estimatedRevenue = Math.Round(totalWeightTons * 1250m, 2);

            var plan = new FreightOrderPlanHeader
            {
                CompanyId = companyId,
                PlanFolio = planFolio,
                PlanName = request.PlanName.Trim(),
                CommercialAccountId = request.CommercialAccountId,
                CommercialAccountName = request.CommercialAccountName.Trim(),
                OriginHubName = request.OriginHubName.Trim(),
                DestinationHubName = request.DestinationHubName.Trim(),
                ProgrammedStartDateUtc = request.ProgrammedStartDateUtc,
                ProgrammedEndDateUtc = request.ProgrammedEndDateUtc,
                TotalTargetShipments = request.Items.Count,
                GeneratedOrdersCount = 0,
                EstimatedTotalWeightTons = totalWeightTons,
                EstimatedTotalFreightRevenue = estimatedRevenue,
                Status = FreightOrderPlanStatus.Draft,
                SpecialOperatingInstructions = request.SpecialOperatingInstructions?.Trim(),
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            int seq = 1;
            foreach (var itemReq in request.Items)
            {
                plan.Items.Add(new FreightOrderPlanItem
                {
                    CompanyId = companyId,
                    SequenceOrder = itemReq.SequenceOrder > 0 ? itemReq.SequenceOrder : seq++,
                    ProductDescription = itemReq.ProductDescription.Trim(),
                    ProductSkuCode = itemReq.ProductSkuCode.Trim(),
                    CargoWeightKg = itemReq.CargoWeightKg,
                    PackageCount = itemReq.PackageCount,
                    PackagingType = string.IsNullOrWhiteSpace(itemReq.PackagingType) ? "TARIMA" : itemReq.PackagingType.Trim().ToUpperInvariant(),
                    RequiredDeliveryAppointmentUtc = itemReq.RequiredDeliveryAppointmentUtc,
                    CustomerPurchaseOrderNumber = itemReq.CustomerPurchaseOrderNumber?.Trim() ?? string.Empty,
                    IsOrderGenerated = false,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }

            _context.FreightOrderPlanHeaders.Add(plan);
            await _context.SaveChangesAsync(ct);

            var itemsDto = plan.Items.Select(i => new FreightOrderPlanItemDto(
                i.Id,
                i.CompanyId,
                i.PlanHeaderId,
                i.SequenceOrder,
                i.ProductDescription,
                i.ProductSkuCode,
                i.CargoWeightKg,
                i.PackageCount,
                i.PackagingType,
                i.RequiredDeliveryAppointmentUtc,
                i.CustomerPurchaseOrderNumber,
                i.GeneratedFreightOrderFolio,
                i.IsOrderGenerated,
                i.CreatedAtUtc
            )).ToList();

            var dto = new FreightOrderPlanHeaderDto(
                plan.Id,
                plan.CompanyId,
                plan.PlanFolio,
                plan.PlanName,
                plan.CommercialAccountId,
                plan.CommercialAccountName,
                plan.OriginHubName,
                plan.DestinationHubName,
                plan.ProgrammedStartDateUtc,
                plan.ProgrammedEndDateUtc,
                plan.TotalTargetShipments,
                plan.GeneratedOrdersCount,
                plan.EstimatedTotalWeightTons,
                plan.EstimatedTotalFreightRevenue,
                plan.Status,
                plan.SpecialOperatingInstructions,
                plan.CreatedAtUtc,
                itemsDto
            );

            return Result<FreightOrderPlanHeaderDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear plan de carga para empresa {CompanyId}", companyId);
            return Result<FreightOrderPlanHeaderDto>.Failure($"Error al crear plan de carga: {ex.Message}");
        }
    }

    public async Task<Result<FreightOrderPlanHeaderDto>> ProcessFreightOrderPlanAsync(
        ExecuteFreightOrderPlanRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var plan = await _context.FreightOrderPlanHeaders
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == request.PlanHeaderId && p.CompanyId == companyId, ct);

            if (plan == null)
                return Result<FreightOrderPlanHeaderDto>.Failure($"No se encontró el plan de carga con identificador {request.PlanHeaderId}.");

            if (plan.Status == FreightOrderPlanStatus.Cancelled)
                return Result<FreightOrderPlanHeaderDto>.Failure("No se puede ejecutar un plan de carga cancelado.");

            if (plan.Status == FreightOrderPlanStatus.Completed)
                return Result<FreightOrderPlanHeaderDto>.Failure("El plan de carga ya ha generado la totalidad de sus pedidos de flete.");

            int newlyGenerated = 0;
            foreach (var item in plan.Items.Where(i => !i.IsOrderGenerated))
            {
                var orderFolio = $"PED-{plan.PlanFolio}-{item.SequenceOrder:D3}";
                item.GeneratedFreightOrderFolio = orderFolio;
                item.IsOrderGenerated = true;
                item.UpdatedAtUtc = DateTime.UtcNow;
                item.UpdatedBy = request.ExecutedBy;
                newlyGenerated++;
            }

            plan.GeneratedOrdersCount += newlyGenerated;
            plan.Status = plan.GeneratedOrdersCount >= plan.TotalTargetShipments
                ? FreightOrderPlanStatus.Completed
                : FreightOrderPlanStatus.InExecution;
            plan.UpdatedAtUtc = DateTime.UtcNow;
            plan.UpdatedBy = request.ExecutedBy;

            await _context.SaveChangesAsync(ct);

            var itemsDto = plan.Items.Select(i => new FreightOrderPlanItemDto(
                i.Id,
                i.CompanyId,
                i.PlanHeaderId,
                i.SequenceOrder,
                i.ProductDescription,
                i.ProductSkuCode,
                i.CargoWeightKg,
                i.PackageCount,
                i.PackagingType,
                i.RequiredDeliveryAppointmentUtc,
                i.CustomerPurchaseOrderNumber,
                i.GeneratedFreightOrderFolio,
                i.IsOrderGenerated,
                i.CreatedAtUtc
            )).ToList();

            var dto = new FreightOrderPlanHeaderDto(
                plan.Id,
                plan.CompanyId,
                plan.PlanFolio,
                plan.PlanName,
                plan.CommercialAccountId,
                plan.CommercialAccountName,
                plan.OriginHubName,
                plan.DestinationHubName,
                plan.ProgrammedStartDateUtc,
                plan.ProgrammedEndDateUtc,
                plan.TotalTargetShipments,
                plan.GeneratedOrdersCount,
                plan.EstimatedTotalWeightTons,
                plan.EstimatedTotalFreightRevenue,
                plan.Status,
                plan.SpecialOperatingInstructions,
                plan.CreatedAtUtc,
                itemsDto
            );

            return Result<FreightOrderPlanHeaderDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ejecutar plan de carga {PlanId} para empresa {CompanyId}", request.PlanHeaderId, companyId);
            return Result<FreightOrderPlanHeaderDto>.Failure($"Error al ejecutar plan de carga: {ex.Message}");
        }
    }
}
