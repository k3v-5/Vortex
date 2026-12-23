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

public partial class VendorInvoicingService
{
    public async Task<Result<BatchPostResultDto>> ProcessPostToAccountingAsync(BatchPostVendorInvoicesRequest request, CancellationToken cancellationToken = default)
    {
        var invoices = await _dbContext.VendorTaxInvoices
            .Where(i => request.InvoiceIds.Contains(i.Id) && i.CompanyId == request.CompanyId)
            .ToListAsync(cancellationToken);

        var successFolios = new List<string>();
        var errorMessages = new List<string>();

        foreach (var inv in invoices)
        {
            if (inv.ApprovalStatus != VendorInvoiceApprovalStatus.Aprobada)
            {
                errorMessages.Add($"La factura {inv.InvoiceFolio} no puede contabilizarse porque su estatus es {inv.ApprovalStatus} (se requiere Aprobada).");
                continue;
            }

            var journalFolio = $"POL-CXP-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
            inv.ApprovalStatus = VendorInvoiceApprovalStatus.Contabilizada;
            inv.AccountingJournalEntryFolio = journalFolio;
            inv.AccountingJournalEntryId = 88000 + inv.Id;
            inv.UpdatedAtUtc = DateTime.UtcNow;
            inv.UpdatedBy = request.PostedByUsername;

            successFolios.Add(inv.InvoiceFolio);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var result = new BatchPostResultDto(
            TotalProcessed: invoices.Count,
            TotalSucceeded: successFolios.Count,
            TotalFailed: errorMessages.Count,
            SuccessFolios: successFolios,
            ErrorMessages: errorMessages
        );

        return Result<BatchPostResultDto>.Success(result);
    }

    public async Task<Result<VendorCarrierComplementDto>> AttachCarrierComplementAsync(AttachVendorCarrierComplementRequest request, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .Include(i => i.CarrierComplements)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<VendorCarrierComplementDto>.Failure($"No se encontró la factura con ID {request.InvoiceId}.");
        }

        var complement = new VendorCarrierComplement
        {
            VendorTaxInvoiceId = invoice.Id,
            CarrierPermitNumberSct = request.CarrierPermitNumberSct,
            VehicleTractorPlate = request.VehicleTractorPlate.ToUpperInvariant(),
            DriverLicenseNumber = request.DriverLicenseNumber,
            DriverFullName = request.DriverFullName,
            OriginLocationAddress = request.OriginLocationAddress,
            DestinationLocationAddress = request.DestinationLocationAddress,
            TotalDistanceKm = request.TotalDistanceKm,
            TotalWeightTons = request.TotalWeightTons,
            SecuritySealNumber = request.SecuritySealNumber,
            IsVerifiedByLogistics = true,
            VerifiedAtUtc = DateTime.UtcNow,
            VerifiedByUsername = request.VerifiedByUsername
        };

        invoice.CarrierComplements.Add(complement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<VendorCarrierComplementDto>.Success(new VendorCarrierComplementDto(
            complement.Id,
            complement.CarrierPermitNumberSct,
            complement.VehicleTractorPlate,
            complement.DriverLicenseNumber,
            complement.DriverFullName,
            complement.OriginLocationAddress,
            complement.DestinationLocationAddress,
            complement.TotalDistanceKm,
            complement.TotalWeightTons,
            complement.SecuritySealNumber,
            complement.IsVerifiedByLogistics,
            complement.VerifiedAtUtc,
            complement.VerifiedByUsername
        ));
    }

    public async Task<Result<VendorTaxInvoiceDto>> CreateCancellationAsync(RecordVendorInvoiceCancellationRequest request, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .Include(i => i.Items)
            .Include(i => i.Addendas)
            .Include(i => i.CarrierComplements)
            .Include(i => i.CancellationLogs)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"No se encontró la factura con ID {request.InvoiceId}.");
        }

        invoice.SatStatus = VendorInvoiceSatStatus.Cancelado;
        invoice.ApprovalStatus = VendorInvoiceApprovalStatus.Rechazada;

        invoice.CancellationLogs.Add(new VendorInvoiceCancellationLog
        {
            VendorTaxInvoiceId = invoice.Id,
            SatCancellationReasonCode = request.SatCancellationReasonCode,
            ReplacementFiscalUuid = request.ReplacementFiscalUuid,
            RequestedAtUtc = DateTime.UtcNow,
            RequestedByUsername = request.RequestedByUsername,
            CancellationReceiptXmlSnippet = request.CancellationReceiptXmlSnippet,
            CancellationNotes = request.CancellationNotes
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<VendorTaxInvoiceDto>.Success(MapToDto(invoice));
    }
}
