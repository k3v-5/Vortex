using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<IReadOnlyList<CarrierTripAuthorizationCandidateLegacyDto>>> QueryTripsForInvoiceAuthorizationLegacyAsync(
        int companyId,
        int carrierId,
        int filterMode = 0,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || carrierId <= 0)
            return Result<IReadOnlyList<CarrierTripAuthorizationCandidateLegacyDto>>.Failure(
                "CompanyId y CarrierId son obligatorios.", "VALIDATION_ERROR");

        var trips = await _dbContext.SubcontractedTripAssignments
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.ThirdPartyCarrierId == carrierId
                        && !t.IsDeleted && t.Status != "CANCELADO")
            .OrderByDescending(t => t.Id)
            .ToListAsync(ct);

        var tripIds = trips.Select(t => t.Id).ToList();
        var assocCounts = await _dbContext.VendorPayableTripAssociations
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && tripIds.Contains(a.TripId))
            .GroupBy(a => a.TripId)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), ct);

        IEnumerable<Domain.Entities.SubcontractedTripAssignment> filtered = trips;
        filtered = filterMode == 0
            ? filtered.Where(t => t.Status != "EN_AUTORIZACION")
            : filtered.Where(t => t.Status == "EN_AUTORIZACION");

        var rows = filtered.Select(t => new CarrierTripAuthorizationCandidateLegacyDto(
            t.Id,
            t.ThirdPartyCarrierId,
            t.AssignmentFolio,
            t.OriginCity,
            t.DestinationCity,
            t.AgreedFreightRate,
            assocCounts.TryGetValue(t.Id, out var c) ? c : 0,
            t.Status)).ToList();

        return Result<IReadOnlyList<CarrierTripAuthorizationCandidateLegacyDto>>.Success(rows);
    }

    public async Task<Result<int>> SendTripsForEvidenceValidationLegacyAsync(
        int companyId,
        BatchTripIdsLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<int>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.AssignmentIds is null || request.AssignmentIds.Count == 0)
            return Result<int>.Failure("No se ha seleccionado ningún viaje.", "EMPTY_SELECTION");

        var ids = request.AssignmentIds.Distinct().ToList();
        var trips = await _dbContext.SubcontractedTripAssignments
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && ids.Contains(t.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        var now = DateTime.UtcNow;
        foreach (var t in trips)
        {
            t.Status = "VALIDANDO_EVIDENCIAS";
            t.UpdatedAtUtc = now;
            t.UpdatedBy = actor;
        }

        if (trips.Count > 0)
            await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(trips.Count);
    }

    public async Task<Result<BatchTripAuthorizationResultLegacyDto>> BatchAuthorizeCarrierTripInvoicesLegacyAsync(
        int companyId,
        BatchTripIdsLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BatchTripAuthorizationResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.AssignmentIds is null || request.AssignmentIds.Count == 0)
            return Result<BatchTripAuthorizationResultLegacyDto>.Failure(
                "Debe seleccionar al menos un viaje para enviar la autorización.",
                "EMPTY_SELECTION");

        var ids = request.AssignmentIds.Distinct().ToList();
        var assocs = await _dbContext.VendorPayableTripAssociations
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && ids.Contains(a.TripId))
            .ToListAsync(ct);
        if (assocs.Count == 0)
            return Result<BatchTripAuthorizationResultLegacyDto>.Failure(
                "No se encontraron facturas relacionadas a los viajes seleccionados.",
                "NO_LINKED_INVOICES");

        var invoiceIds = assocs.Select(a => a.VendorPayableInvoiceId).Distinct().ToList();
        var invoices = await _dbContext.VendorPayableInvoices
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && invoiceIds.Contains(i.Id))
            .ToListAsync(ct);

        var trips = await _dbContext.SubcontractedTripAssignments
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && ids.Contains(t.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        var now = DateTime.UtcNow;
        foreach (var inv in invoices)
        {
            inv.Status = "EN_AUTORIZACION";
            inv.AuthorizedBy = actor;
            inv.ApprovalDate = now;
            inv.UpdatedAtUtc = now;
            inv.UpdatedBy = actor;
        }
        foreach (var t in trips)
        {
            t.Status = "EN_AUTORIZACION";
            t.UpdatedAtUtc = now;
            t.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<BatchTripAuthorizationResultLegacyDto>.Success(
            new BatchTripAuthorizationResultLegacyDto(
                trips.Count,
                invoices.Count,
                "Se han enviado las autorizaciones de pago correctamente."));
    }
}
