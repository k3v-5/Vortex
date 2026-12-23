using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<VendorTripAssociationRowWave11Dto>> AssociateVendorInvoiceToTripWave11Async(
        int companyId, AssociateVendorInvoiceTripWave11Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.RequireBothXmlAndPdf && (!request.HasXmlDocument || !request.HasPdfDocument))
        {
            return Result<VendorTripAssociationRowWave11Dto>.Failure(
                "Error: Debe subir al menos un archivo XML y su correspondiente PDF.",
                "XML_AND_PDF_REQUIRED");
        }

        var inv = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(v => v.Id == request.VendorPayableInvoiceId && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (inv == null)
            return Result<VendorTripAssociationRowWave11Dto>.Failure("No se Encontro, la Factura.", "INVOICE_NOT_FOUND");

        var now = DateTime.UtcNow;
        var assoc = new VendorPayableTripAssociation
        {
            CompanyId = companyId,
            VendorPayableInvoiceId = inv.Id,
            TripId = request.TripId,
            TripFolio = request.TripFolio.Trim(),
            AllocatedAmount = request.AllocatedAmount,
            AssociationType = string.IsNullOrWhiteSpace(request.AssociationType) ? "FREIGHT" : request.AssociationType.Trim().ToUpperInvariant(),
            Status = "LINKED",
            ValidatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user,
            ValidatedAtUtc = now,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.VendorPayableTripAssociations.Add(assoc);
        if (!string.IsNullOrWhiteSpace(request.TargetSubStatus))
        {
            inv.Status = request.TargetSubStatus.Trim().ToUpperInvariant();
            inv.UpdatedAtUtc = now;
            inv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorTripAssociationRowWave11Dto>.Success(new VendorTripAssociationRowWave11Dto(
            assoc.Id, assoc.VendorPayableInvoiceId, assoc.TripId, assoc.TripFolio, assoc.AssociationType, assoc.AllocatedAmount, assoc.Status));
    }

    public async Task<Result<string>> UnlinkVendorInvoiceTripWave11Async(
        int companyId, UnlinkVendorInvoiceTripWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var assoc = await _dbContext.VendorPayableTripAssociations
            .FirstOrDefaultAsync(a => a.Id == request.AssociationId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (assoc == null)
            return Result<string>.Failure("Relacion factura-viaje no encontrada.", "ASSOCIATION_NOT_FOUND");

        assoc.IsDeleted = true;
        assoc.Status = "UNLINKED";
        assoc.UpdatedAtUtc = DateTime.UtcNow;
        assoc.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Relacion {assoc.TripFolio} eliminada correctamente.");
    }
}
