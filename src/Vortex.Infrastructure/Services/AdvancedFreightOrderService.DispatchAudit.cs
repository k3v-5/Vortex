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
    public async Task<Result<List<FreightOrderDispatchAuditItemDto>>> GetDispatchAuditItemsAsync(
        int? companyId = null,
        string? category = null,
        bool? isRegularized = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.FreightOrderDispatchAuditItems.AsNoTracking().Where(d => d.CompanyId == cid);

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(d => d.AuditCategory == category.Trim());

            if (isRegularized.HasValue)
                query = query.Where(d => d.IsRegularized == isRegularized.Value);

            var list = await query
                .OrderByDescending(d => d.DispatchTimestampUtc)
                .Select(d => new FreightOrderDispatchAuditItemDto(
                    d.Id,
                    d.CompanyId,
                    d.FreightOrderFolio,
                    d.AuditCategory,
                    d.CommercialAccountId,
                    d.CommercialAccountName,
                    d.DispatchTractorUnitNumber,
                    d.OperatorFullName,
                    d.FreightTotalAmount,
                    d.Currency,
                    d.DispatchTimestampUtc,
                    d.RiskLevel,
                    d.DetectionFindings,
                    d.IsRegularized,
                    d.RegularizationNotes,
                    d.RegularizedAtUtc,
                    d.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<FreightOrderDispatchAuditItemDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar auditorías de despacho para empresa {CompanyId}", companyId);
            return Result<List<FreightOrderDispatchAuditItemDto>>.Failure($"Error al consultar auditorías: {ex.Message}");
        }
    }

    public async Task<Result<FreightOrderDispatchAuditItemDto>> CreateDispatchAuditItemAsync(
        RegisterDispatchAuditItemRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IAdvancedFreightOrderPolicy>(companyId);

            policy.ValidateDispatchPurchaseOrder(null, request.FreightTotalAmount, out var rejectionWarning);

            var findings = request.DetectionFindings;
            if (!string.IsNullOrWhiteSpace(rejectionWarning))
            {
                findings += $" [Aviso Normativo: {rejectionWarning}]";
            }

            var item = new FreightOrderDispatchAuditItem
            {
                CompanyId = companyId,
                FreightOrderFolio = request.FreightOrderFolio.Trim(),
                AuditCategory = request.AuditCategory.Trim().ToUpperInvariant(),
                CommercialAccountId = request.CommercialAccountId,
                CommercialAccountName = request.CommercialAccountName.Trim(),
                DispatchTractorUnitNumber = request.DispatchTractorUnitNumber.Trim(),
                OperatorFullName = request.OperatorFullName.Trim(),
                FreightTotalAmount = request.FreightTotalAmount,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                DispatchTimestampUtc = request.DispatchTimestampUtc,
                RiskLevel = request.RiskLevel.Trim().ToUpperInvariant(),
                DetectionFindings = findings.Trim(),
                IsRegularized = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _context.FreightOrderDispatchAuditItems.Add(item);
            await _context.SaveChangesAsync(ct);

            var dto = new FreightOrderDispatchAuditItemDto(
                item.Id,
                item.CompanyId,
                item.FreightOrderFolio,
                item.AuditCategory,
                item.CommercialAccountId,
                item.CommercialAccountName,
                item.DispatchTractorUnitNumber,
                item.OperatorFullName,
                item.FreightTotalAmount,
                item.Currency,
                item.DispatchTimestampUtc,
                item.RiskLevel,
                item.DetectionFindings,
                item.IsRegularized,
                item.RegularizationNotes,
                item.RegularizedAtUtc,
                item.CreatedAtUtc
            );

            return Result<FreightOrderDispatchAuditItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar hallazgo de auditoría para empresa {CompanyId}", companyId);
            return Result<FreightOrderDispatchAuditItemDto>.Failure($"Error al registrar hallazgo: {ex.Message}");
        }
    }

    public async Task<Result<FreightOrderDispatchAuditItemDto>> RegularizeDispatchAuditItemAsync(
        int id,
        RegularizeDispatchAuditItemRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var item = await _context.FreightOrderDispatchAuditItems
                .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

            if (item == null)
                return Result<FreightOrderDispatchAuditItemDto>.Failure($"No se encontró la auditoría de despacho con ID {id}.");

            item.IsRegularized = true;
            item.RegularizationNotes = request.RegularizationNotes.Trim();
            item.RegularizedAtUtc = DateTime.UtcNow;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.RegularizedBy;

            await _context.SaveChangesAsync(ct);

            var dto = new FreightOrderDispatchAuditItemDto(
                item.Id,
                item.CompanyId,
                item.FreightOrderFolio,
                item.AuditCategory,
                item.CommercialAccountId,
                item.CommercialAccountName,
                item.DispatchTractorUnitNumber,
                item.OperatorFullName,
                item.FreightTotalAmount,
                item.Currency,
                item.DispatchTimestampUtc,
                item.RiskLevel,
                item.DetectionFindings,
                item.IsRegularized,
                item.RegularizationNotes,
                item.RegularizedAtUtc,
                item.CreatedAtUtc
            );

            return Result<FreightOrderDispatchAuditItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al regularizar hallazgo {ItemId} para empresa {CompanyId}", id, companyId);
            return Result<FreightOrderDispatchAuditItemDto>.Failure($"Error al regularizar hallazgo: {ex.Message}");
        }
    }
}
