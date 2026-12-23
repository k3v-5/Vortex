using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripCashAdvanceService
{
    public async Task<Result<VendorAdvanceAuthorizationReportResultLegacyDto>> QueryVendorAdvanceAuthorizationsReportLegacyAsync(
        int companyId,
        int? advanceId = null,
        string? vendorFilter = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<VendorAdvanceAuthorizationReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.VendorSubcontractorAdvances
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (advanceId is > 0)
            query = query.Where(a => a.Id == advanceId.Value);

        if (!string.IsNullOrWhiteSpace(vendorFilter))
        {
            var term = vendorFilter.Trim();
            query = query.Where(a => a.VendorBusinessName.Contains(term) || a.AdvanceNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var normStatus = status.Trim().ToUpperInvariant();
            query = query.Where(a => a.AuthorizationStatus == normStatus);
        }

        var rows = await query
            .OrderByDescending(a => a.CreatedAtUtc)
            .ThenByDescending(a => a.Id)
            .Select(a => new VendorAdvanceAuthorizationReportItemLegacyDto(
                a.Id,
                a.AdvanceNumber,
                a.VendorId,
                a.VendorBusinessName,
                a.AssignmentOrderId,
                a.TripFolio,
                a.BankName,
                a.Clabe,
                a.Amount,
                a.Currency,
                a.AuthorizationStatus,
                a.AuthorizedBy,
                a.AuthorizedAtUtc,
                a.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<VendorAdvanceAuthorizationReportResultLegacyDto>.Success(
            new VendorAdvanceAuthorizationReportResultLegacyDto(
                companyId,
                rows.Sum(r => r.Amount),
                rows.Count(r => r.AuthorizationStatus == "PENDIENTE"),
                rows.Count(r => r.AuthorizationStatus == "AUTORIZADO"),
                rows));
    }

    public async Task<Result<BatchAuthorizeVendorAdvancesResultLegacyDto>> BatchAuthorizeVendorAdvancesLegacyAsync(
        BatchAuthorizeVendorAdvancesLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new BatchAuthorizeVendorAdvancesLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<BatchAuthorizeVendorAdvancesResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "EMPTY_SELECTION");

        var ids = request.AdvanceIds.Where(id => id > 0).Distinct().ToList();
        if (ids.Count == 0)
            return Result<BatchAuthorizeVendorAdvancesResultLegacyDto>.Failure("No se seleccionó ningún registro.", "EMPTY_SELECTION");

        var advances = await _dbContext.VendorSubcontractorAdvances
            .Where(a => a.CompanyId == request.CompanyId && !a.IsDeleted && ids.Contains(a.Id))
            .ToListAsync(cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext?.CurrentUser ?? "SYSTEM") : request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var pending = advances.Where(a => a.AuthorizationStatus == "PENDIENTE").ToList();
        if (pending.Count == 0)
            return Result<BatchAuthorizeVendorAdvancesResultLegacyDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.",
                "UPDATE_FAILED");

        decimal totalAuthorized = 0m;
        foreach (var advance in pending)
        {
            advance.AuthorizationStatus = "AUTORIZADO";
            advance.AuthorizedBy = actor;
            advance.AuthorizedAtUtc = nowUtc;
            advance.UpdatedAtUtc = nowUtc;
            advance.UpdatedBy = actor;
            totalAuthorized += advance.Amount;

            _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
            {
                CompanyId = request.CompanyId,
                EntityName = nameof(VendorSubcontractorAdvance),
                EntityId = advance.Id,
                Action = "AUTORIZACION_MASIVA_ANTICIPO_PROVEEDOR",
                Details = $"Anticipo proveedor {advance.AdvanceNumber} autorizado masivamente por {actor}",
                PerformedBy = actor,
                PerformedAtUtc = nowUtc
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<BatchAuthorizeVendorAdvancesResultLegacyDto>.Success(
            new BatchAuthorizeVendorAdvancesResultLegacyDto(
                pending.Count,
                totalAuthorized,
                $"Registros actualizados correctamente ({pending.Count})."));
    }
}
