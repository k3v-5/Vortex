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
    public async Task<Result<List<FreightOrderAdditionalChargeRequestDto>>> GetAdditionalChargeRequestsAsync(
        int? companyId = null,
        AdditionalChargeStatus? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.FreightOrderAdditionalChargeRequests.AsNoTracking().Where(c => c.CompanyId == cid);

            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            var list = await query
                .OrderByDescending(c => c.CreatedAtUtc)
                .Select(c => new FreightOrderAdditionalChargeRequestDto(
                    c.Id,
                    c.CompanyId,
                    c.Folio,
                    c.FreightOrderFolio,
                    c.CommercialAccountId,
                    c.CommercialAccountName,
                    c.ChargeConceptCode,
                    c.ChargeConceptName,
                    c.RequestedAmount,
                    c.Currency,
                    c.JustificationReason,
                    c.RequestedBy,
                    c.Status,
                    c.AuthorizedBy,
                    c.AuthorizedAtUtc,
                    c.ManagerComments,
                    c.GeneratedInvoiceFolio,
                    c.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<FreightOrderAdditionalChargeRequestDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar solicitudes de cargos adicionales para empresa {CompanyId}", companyId);
            return Result<List<FreightOrderAdditionalChargeRequestDto>>.Failure($"Error al consultar solicitudes: {ex.Message}");
        }
    }

    public async Task<Result<FreightOrderAdditionalChargeRequestDto>> CreateAdditionalChargeRequestAsync(
        CreateAdditionalChargeRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var nextSeq = await _context.FreightOrderAdditionalChargeRequests.CountAsync(c => c.CompanyId == companyId, ct) + 1;
            var folio = $"CHG-{DateTime.UtcNow:yyyyMMdd}-{nextSeq:D4}";

            var chargeReq = new FreightOrderAdditionalChargeRequest
            {
                CompanyId = companyId,
                Folio = folio,
                FreightOrderFolio = request.FreightOrderFolio.Trim(),
                CommercialAccountId = request.CommercialAccountId,
                CommercialAccountName = request.CommercialAccountName.Trim(),
                ChargeConceptCode = request.ChargeConceptCode.Trim().ToUpperInvariant(),
                ChargeConceptName = request.ChargeConceptName.Trim(),
                RequestedAmount = request.RequestedAmount,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                JustificationReason = request.JustificationReason.Trim(),
                RequestedBy = user,
                Status = AdditionalChargeStatus.Requested,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _context.FreightOrderAdditionalChargeRequests.Add(chargeReq);
            await _context.SaveChangesAsync(ct);

            var dto = new FreightOrderAdditionalChargeRequestDto(
                chargeReq.Id,
                chargeReq.CompanyId,
                chargeReq.Folio,
                chargeReq.FreightOrderFolio,
                chargeReq.CommercialAccountId,
                chargeReq.CommercialAccountName,
                chargeReq.ChargeConceptCode,
                chargeReq.ChargeConceptName,
                chargeReq.RequestedAmount,
                chargeReq.Currency,
                chargeReq.JustificationReason,
                chargeReq.RequestedBy,
                chargeReq.Status,
                chargeReq.AuthorizedBy,
                chargeReq.AuthorizedAtUtc,
                chargeReq.ManagerComments,
                chargeReq.GeneratedInvoiceFolio,
                chargeReq.CreatedAtUtc
            );

            return Result<FreightOrderAdditionalChargeRequestDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear solicitud de cargo adicional para empresa {CompanyId}", companyId);
            return Result<FreightOrderAdditionalChargeRequestDto>.Failure($"Error al crear solicitud: {ex.Message}");
        }
    }

    public async Task<Result<FreightOrderAdditionalChargeRequestDto>> EvaluateAdditionalChargeAsync(
        int id,
        EvaluateAdditionalChargeDecisionRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var charge = await _context.FreightOrderAdditionalChargeRequests
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, ct);

            if (charge == null)
                return Result<FreightOrderAdditionalChargeRequestDto>.Failure($"No se encontró la solicitud de cargo con ID {id}.");

            if (charge.Status != AdditionalChargeStatus.Requested)
                return Result<FreightOrderAdditionalChargeRequestDto>.Failure("Solo se pueden evaluar solicitudes en estado 'Requested'.");

            charge.Status = request.Approved ? AdditionalChargeStatus.Approved : AdditionalChargeStatus.Rejected;
            charge.AuthorizedBy = request.DecisionBy;
            charge.AuthorizedAtUtc = DateTime.UtcNow;
            charge.ManagerComments = request.Comments?.Trim();
            if (request.Approved && !string.IsNullOrWhiteSpace(request.GeneratedInvoiceFolio))
            {
                charge.GeneratedInvoiceFolio = request.GeneratedInvoiceFolio.Trim();
                charge.Status = AdditionalChargeStatus.Invoiced;
            }
            charge.UpdatedAtUtc = DateTime.UtcNow;
            charge.UpdatedBy = request.DecisionBy;

            await _context.SaveChangesAsync(ct);

            var dto = new FreightOrderAdditionalChargeRequestDto(
                charge.Id,
                charge.CompanyId,
                charge.Folio,
                charge.FreightOrderFolio,
                charge.CommercialAccountId,
                charge.CommercialAccountName,
                charge.ChargeConceptCode,
                charge.ChargeConceptName,
                charge.RequestedAmount,
                charge.Currency,
                charge.JustificationReason,
                charge.RequestedBy,
                charge.Status,
                charge.AuthorizedBy,
                charge.AuthorizedAtUtc,
                charge.ManagerComments,
                charge.GeneratedInvoiceFolio,
                charge.CreatedAtUtc
            );

            return Result<FreightOrderAdditionalChargeRequestDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al evaluar cargo adicional {ChargeId} para empresa {CompanyId}", id, companyId);
            return Result<FreightOrderAdditionalChargeRequestDto>.Failure($"Error al evaluar cargo adicional: {ex.Message}");
        }
    }
}
