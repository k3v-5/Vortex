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
    #region Actas de Devolución e Inspección

    public async Task<Result<IReadOnlyList<UniformReturnRecordDto>>> GetReturnRecordsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var records = await _context.UniformReturnRecords
                .Where(x => x.CompanyId == companyId)
                .OrderByDescending(x => x.ReturnDate)
                .ToListAsync(cancellationToken);

            var dtos = records.Select(MapToReturnDto).ToList();
            return Result<IReadOnlyList<UniformReturnRecordDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar actas de devolución para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<UniformReturnRecordDto>>.Failure("No fue posible consultar las actas de devolución.");
        }
    }

    public async Task<Result<UniformReturnRecordDto>> CreateReturnRecordAsync(CreateUniformReturnRecordRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createReturnValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<UniformReturnRecordDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<IUniformPolicy>(request.CompanyId);

            int returnCount = await _context.UniformReturnRecords
                .CountAsync(x => x.CompanyId == request.CompanyId, cancellationToken);

            string folio = $"DEV-2026-{(returnCount + 1):D4}";

            decimal penalty = policy.CalculateMissingItemsPenalty(request.MissingItemsCost);

            var entity = new UniformReturnRecord
            {
                Folio = folio,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                ReturnDate = DateTime.UtcNow,
                Reason = request.Reason,
                TotalItemsExpected = request.TotalItemsExpected,
                TotalItemsReturned = request.TotalItemsReturned,
                TotalItemsMissingOrDamaged = request.TotalItemsMissingOrDamaged,
                PenaltyDeductionAmount = penalty,
                IsPayrollDeductionAuthorized = request.IsPayrollDeductionAuthorized,
                InspectorUserId = request.InspectorUserId.Trim(),
                SecurityDisposition = request.SecurityDisposition,
                Remarks = request.Remarks?.Trim(),
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.InspectorUserId.Trim()
            };

            _context.UniformReturnRecords.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Acta de devolución {Folio} registrada para empleado {EmpNum}. Penalización nómina: {Penalty:C}",
                entity.Folio, entity.EmployeeNumber, entity.PenaltyDeductionAmount);

            return Result<UniformReturnRecordDto>.Success(MapToReturnDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar acta de devolución para empleado {EmployeeId}", request.EmployeeId);
            return Result<UniformReturnRecordDto>.Failure("Error al registrar el acta de devolución de prendas.");
        }
    }

    #endregion

    #region Consultas Especializadas, Inventarios y Reportes

    public async Task<Result<IReadOnlyList<UniformInventoryItemDto>>> GetYardInventoryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _context.UniformPpeItems
                .Where(x => x.CompanyId == companyId)
                .OrderBy(x => x.StockQuantity <= x.ReorderPoint ? 0 : 1)
                .ThenBy(x => x.Name)
                .ToListAsync(cancellationToken);

            var dtos = items.Select(x => new UniformInventoryItemDto(
                x.Id,
                x.ItemCode,
                x.Name,
                x.Category,
                x.StandardNorm,
                x.StockQuantity,
                x.ReorderPoint,
                x.YardLocation,
                x.StockQuantity <= x.ReorderPoint,
                x.UnitCost,
                Math.Round(x.StockQuantity * x.UnitCost, 2)
            )).ToList();

            return Result<IReadOnlyList<UniformInventoryItemDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar inventario de patio para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<UniformInventoryItemDto>>.Failure("No fue posible obtener el inventario de patio.");
        }
    }

    public async Task<Result<IReadOnlyList<UniformPayrollChargeReportDto>>> GetPayrollChargesReportAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var records = await _context.UniformReturnRecords
                .Where(x => x.CompanyId == companyId && x.PenaltyDeductionAmount > 0)
                .OrderByDescending(x => x.ReturnDate)
                .ToListAsync(cancellationToken);

            var report = records.Select(x => new UniformPayrollChargeReportDto(
                x.Id,
                x.Folio,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeName,
                x.ReturnDate,
                x.TotalItemsMissingOrDamaged,
                x.PenaltyDeductionAmount,
                x.IsPayrollDeductionAuthorized,
                x.InspectorUserId,
                x.Remarks ?? string.Empty
            )).ToList();

            return Result<IReadOnlyList<UniformPayrollChargeReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener reporte de cobros de uniformes a nómina para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<UniformPayrollChargeReportDto>>.Failure("No fue posible generar el reporte de cargos a nómina.");
        }
    }

    public async Task<Result<UniformMetricsSummaryDto>> GetMetricsSummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            int totalCatalogItems = await _context.UniformPpeItems
                .CountAsync(x => x.CompanyId == companyId, cancellationToken);

            int totalActiveProfiles = await _context.EmployeeUniformProfiles
                .CountAsync(x => x.CompanyId == companyId && x.IsActive, cancellationToken);

            int totalIssuancesThisMonth = await _context.UniformIssuanceOrders
                .CountAsync(x => x.CompanyId == companyId && x.IssuanceDate >= startOfMonth, cancellationToken);

            int totalPiecesDelivered = await _context.UniformIssuanceOrders
                .Where(x => x.CompanyId == companyId)
                .SumAsync(x => x.TotalPieces, cancellationToken);

            int lowStockAlertCount = await _context.UniformPpeItems
                .CountAsync(x => x.CompanyId == companyId && x.StockQuantity <= x.ReorderPoint, cancellationToken);

            decimal totalPayrollDeductionPending = await _context.UniformReturnRecords
                .Where(x => x.CompanyId == companyId && !x.IsPayrollDeductionAuthorized)
                .SumAsync(x => x.PenaltyDeductionAmount, cancellationToken);

            var summary = new UniformMetricsSummaryDto(
                totalCatalogItems,
                totalActiveProfiles,
                totalIssuancesThisMonth,
                totalPiecesDelivered,
                lowStockAlertCount,
                totalPayrollDeductionPending
            );

            return Result<UniformMetricsSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de uniformes para CompanyId {CompanyId}", companyId);
            return Result<UniformMetricsSummaryDto>.Failure("No fue posible calcular las métricas resumen.");
        }
    }

    #endregion

    #region Mappings

    private static UniformPpeItemDto MapToItemDto(UniformPpeItemCatalog item)
    {
        return new UniformPpeItemDto(
            item.Id,
            item.ItemCode,
            item.Name,
            item.Category,
            item.StandardNorm,
            item.UnitCost,
            item.ReplacementCycleMonths,
            item.IsMandatoryReturnOnSeparation,
            item.StockQuantity,
            item.ReorderPoint,
            item.YardLocation,
            item.IsActive,
            item.CompanyId
        );
    }

    private static EmployeeUniformProfileDto MapToProfileDto(EmployeeUniformProfile profile)
    {
        return new EmployeeUniformProfileDto(
            profile.Id,
            profile.EmployeeId,
            profile.EmployeeNumber,
            profile.EmployeeName,
            profile.Department,
            profile.ShirtSize,
            profile.PantsSize,
            profile.ShoeSize,
            profile.ReflectiveVestSize,
            profile.JacketSize,
            profile.LastIssuanceDate,
            profile.NextScheduledIssuanceDate,
            profile.Remarks,
            profile.IsActive,
            profile.CompanyId
        );
    }

    private static UniformIssuanceOrderDto MapToOrderDto(UniformIssuanceOrder order)
    {
        var itemDtos = order.Items.Select(i => new UniformIssuanceItemDto(
            i.Id,
            i.IssuanceOrderId,
            i.UniformPpeItemId,
            i.ItemCode,
            i.ItemName,
            i.Category,
            i.StandardNorm,
            i.Size,
            i.Quantity,
            i.UnitCost,
            i.TotalCost,
            i.SerialOrLotNumber,
            i.LifecycleExpiryDate,
            i.IsReturned,
            i.Status
        )).ToList();

        return new UniformIssuanceOrderDto(
            order.Id,
            order.Folio,
            order.EmployeeId,
            order.EmployeeNumber,
            order.EmployeeName,
            order.IssuanceDate,
            order.IssuanceType,
            order.DeliveryYard,
            order.Status,
            order.TotalPieces,
            order.TotalValue,
            order.EmployeeSignatureAcuse,
            order.DeliveredByUserId,
            order.Remarks,
            itemDtos,
            order.CompanyId
        );
    }

    private static UniformReturnRecordDto MapToReturnDto(UniformReturnRecord record)
    {
        return new UniformReturnRecordDto(
            record.Id,
            record.Folio,
            record.EmployeeId,
            record.EmployeeNumber,
            record.EmployeeName,
            record.ReturnDate,
            record.Reason,
            record.TotalItemsExpected,
            record.TotalItemsReturned,
            record.TotalItemsMissingOrDamaged,
            record.PenaltyDeductionAmount,
            record.IsPayrollDeductionAuthorized,
            record.InspectorUserId,
            record.SecurityDisposition,
            record.Remarks,
            record.CompanyId
        );
    }

    #endregion
}
