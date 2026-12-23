using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<CarrierInvoiceTripAssociationReportLegacyDto>> QueryCarrierTripsForVendorInvoiceLegacyAsync(
        int companyId,
        int carrierId,
        int? invoiceId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || carrierId <= 0)
            return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Failure("CompanyId y CarrierId son obligatorios.", "VALIDATION_ERROR");

        var linked = new List<VendorPayableTripAssociation>();
        string invoiceStatus = "REGISTERED";
        if (invoiceId.HasValue && invoiceId.Value > 0)
        {
            var inv = await _dbContext.VendorPayableInvoices.AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == invoiceId.Value && i.CompanyId == companyId && !i.IsDeleted, ct);
            if (inv is not null)
                invoiceStatus = inv.Status;

            linked = await _dbContext.VendorPayableTripAssociations.AsNoTracking()
                .Where(a => a.CompanyId == companyId && a.VendorPayableInvoiceId == invoiceId.Value && !a.IsDeleted)
                .OrderBy(a => a.Id)
                .ToListAsync(ct);
        }

        var linkedTripIds = linked.Select(a => a.TripId).ToHashSet();
        var available = await _dbContext.SubcontractedTripAssignments.AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.ThirdPartyCarrierId == carrierId
                        && !t.IsDeleted && t.Status != "CANCELADO" && !linkedTripIds.Contains(t.Id))
            .OrderByDescending(t => t.Id)
            .Select(t => new CarrierTripInvoiceCandidateLegacyDto(
                t.Id, t.ThirdPartyCarrierId, t.AssignmentFolio, t.OriginCity, t.DestinationCity, t.AgreedFreightRate, t.Status))
            .ToListAsync(ct);

        var linkedDtos = linked.Select(a => new VendorPayableTripAssociationSummaryLegacyDto(
            a.Id, a.TripId, a.TripFolio, a.AllocatedAmount, a.Status)).ToList();

        return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Success(new CarrierInvoiceTripAssociationReportLegacyDto(
            invoiceId ?? 0,
            linkedDtos.Count,
            linkedDtos.Sum(a => a.AllocatedAmount),
            linkedDtos.Count > 0 && invoiceStatus != "EN_AUTORIZACION",
            invoiceStatus,
            available,
            linkedDtos));
    }

    public async Task<Result<CarrierInvoiceTripAssociationReportLegacyDto>> BatchLinkTripsToVendorInvoiceLegacyAsync(
        int companyId,
        BatchLinkCarrierTripsInvoiceLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.InvoiceId <= 0)
            return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Failure("Debe seleccionar primero un factura.", "MISSING_INVOICE");
        if (request.AssignmentIds is null || request.AssignmentIds.Count == 0)
            return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Failure("Debe seleccionar al menos un viaje.", "EMPTY_SELECTION");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (invoice is null)
            return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        var ids = request.AssignmentIds.Distinct().ToList();
        var assignments = await _dbContext.SubcontractedTripAssignments
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && ids.Contains(t.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        var now = DateTime.UtcNow;
        foreach (var t in assignments)
        {
            bool exists = await _dbContext.VendorPayableTripAssociations.AnyAsync(
                a => a.CompanyId == companyId && a.VendorPayableInvoiceId == invoice.Id && a.TripId == t.Id && !a.IsDeleted, ct);
            if (exists) continue;

            _dbContext.VendorPayableTripAssociations.Add(new VendorPayableTripAssociation
            {
                CompanyId = companyId,
                VendorPayableInvoiceId = invoice.Id,
                TripId = t.Id,
                TripFolio = t.AssignmentFolio,
                AllocatedAmount = t.AgreedFreightRate,
                Currency = t.Currency,
                AssociationType = "CARRIER_TRIP",
                Status = "LINKED",
                ValidatedBy = actor,
                ValidatedAtUtc = now,
                CreatedBy = actor,
                CreatedAtUtc = now
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        return await QueryCarrierTripsForVendorInvoiceLegacyAsync(companyId, request.CarrierId, invoice.Id, ct);
    }

    public async Task<Result<CarrierInvoiceTripAssociationReportLegacyDto>> BatchUnlinkTripsFromVendorInvoiceLegacyAsync(
        int companyId,
        BatchLinkCarrierTripsInvoiceLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.InvoiceId <= 0)
            return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Failure("Debe seleccionar primero una factura.", "MISSING_INVOICE");
        if (request.AssignmentIds is null || request.AssignmentIds.Count == 0)
            return Result<CarrierInvoiceTripAssociationReportLegacyDto>.Failure("Debe seleccionar al menos un viaje.", "EMPTY_SELECTION");

        var ids = request.AssignmentIds.Distinct().ToList();
        var existing = await _dbContext.VendorPayableTripAssociations
            .Where(a => a.CompanyId == companyId && a.VendorPayableInvoiceId == request.InvoiceId && !a.IsDeleted && ids.Contains(a.TripId))
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        foreach (var a in existing)
        {
            a.IsDeleted = true;
            a.DeletedAtUtc = now;
            a.DeletedBy = actor;
            a.Status = "UNLINKED";
        }

        if (existing.Count > 0)
            await _dbContext.SaveChangesAsync(ct);

        return await QueryCarrierTripsForVendorInvoiceLegacyAsync(companyId, request.CarrierId, request.InvoiceId, ct);
    }

    public async Task<Result<string>> SubmitExternalVendorInvoiceForCxpOrAuthLegacyAsync(
        int companyId,
        SubmitExternalVendorInvoiceLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.InvoiceId <= 0)
            return Result<string>.Failure("Favor de seleccionar una factura.", "MISSING_INVOICE");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (invoice is null)
            return Result<string>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        if (request.SendToAuthorization && invoice.Status == "EN_AUTORIZACION")
            return Result<string>.Failure("La factura ya se encuentra en proceso de autorización.", "ALREADY_IN_AUTH");

        var actor = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        invoice.Status = request.SendToAuthorization ? "EN_AUTORIZACION" : "CXP_GENERADA";
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success(request.SendToAuthorization
            ? "La factura se mandó a autorizar correctamente."
            : $"La CXP con el ID: {invoice.Id} fue actualizado correctamente.");
    }

    public async Task<Result<string>> CancelCarrierTripOrderLegacyAsync(
        int companyId,
        int assignmentId,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<string>.Failure("CompanyId y AssignmentId son obligatorios.", "VALIDATION_ERROR");

        var trip = await _dbContext.SubcontractedTripAssignments
            .FirstOrDefaultAsync(t => t.Id == assignmentId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (trip is null)
            return Result<string>.Failure("Pedido de transportista no encontrado.", "NOT_FOUND");

        trip.Status = "CANCELADO";
        trip.UpdatedAtUtc = DateTime.UtcNow;
        trip.UpdatedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Pedido cancelado.");
    }
}
