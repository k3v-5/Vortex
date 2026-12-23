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
    public async Task<Result<VendorTaxInvoiceDto>> GetInvoiceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .Include(i => i.Items)
            .Include(i => i.Addendas)
            .Include(i => i.CarrierComplements)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (invoice == null)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"Factura con ID {id} no encontrada.");
        }

        return Result<VendorTaxInvoiceDto>.Success(MapToDto(invoice));
    }

    public async Task<Result<VendorTaxInvoiceDto>> GetInvoiceByUuidAsync(string fiscalUuid, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .Include(i => i.Items)
            .Include(i => i.Addendas)
            .Include(i => i.CarrierComplements)
            .FirstOrDefaultAsync(i => i.FiscalUuid.ToLower() == fiscalUuid.ToLower(), cancellationToken);

        if (invoice == null)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"Factura con UUID {fiscalUuid} no encontrada.");
        }

        return Result<VendorTaxInvoiceDto>.Success(MapToDto(invoice));
    }

    public async Task<Result<List<VendorTaxInvoiceDto>>> GetInvoicesAsync(int? vendorId = null, VendorInvoiceApprovalStatus? status = null, VendorExpenseCategory? category = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.VendorTaxInvoices
            .Include(i => i.Items)
            .Include(i => i.Addendas)
            .Include(i => i.CarrierComplements)
            .AsNoTracking();

        if (vendorId.HasValue && vendorId.Value > 0)
        {
            query = query.Where(i => i.VendorId == vendorId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(i => i.ApprovalStatus == status.Value);
        }

        if (category.HasValue)
        {
            query = query.Where(i => i.ExpenseCategory == category.Value);
        }

        var list = await query
            .OrderByDescending(i => i.IssuedAtUtc)
            .ToListAsync(cancellationToken);

        return Result<List<VendorTaxInvoiceDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<VendorInvoiceSummaryKpiDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var invoices = await _dbContext.VendorTaxInvoices.AsNoTracking().ToListAsync(cancellationToken);

        var kpi = new VendorInvoiceSummaryKpiDto(
            TotalInvoicesCount: invoices.Count,
            PendingValidationCount: invoices.Count(i => i.SatStatus == VendorInvoiceSatStatus.PendienteValidacion),
            PendingApprovalCount: invoices.Count(i => i.ApprovalStatus == VendorInvoiceApprovalStatus.PendienteRevision || i.ApprovalStatus == VendorInvoiceApprovalStatus.EnAprobacion),
            ApprovedCount: invoices.Count(i => i.ApprovalStatus == VendorInvoiceApprovalStatus.Aprobada),
            PostedToAccountingCount: invoices.Count(i => i.ApprovalStatus == VendorInvoiceApprovalStatus.Contabilizada),
            TotalAccountsPayableBalance: invoices.Sum(i => i.OutstandingBalance),
            TotalApprovedToPayAmount: invoices.Where(i => i.ApprovalStatus == VendorInvoiceApprovalStatus.Aprobada).Sum(i => i.OutstandingBalance),
            TotalWithheldTaxesAmount: invoices.Sum(i => i.IvaWithholdingAmount + i.IsrWithholdingAmount),
            InvoicesWith69BAlertCount: invoices.Count(i => i.Blacklist69BStatus != VendorTaxBlacklistStatus.Limpio)
        );

        return Result<VendorInvoiceSummaryKpiDto>.Success(kpi);
    }

    private static VendorTaxInvoiceDto MapToDto(VendorTaxInvoice e)
    {
        return new VendorTaxInvoiceDto(
            e.Id,
            e.CompanyId,
            e.InternalFolio,
            e.Series,
            e.InvoiceFolio,
            e.FiscalUuid,
            e.IssuedAtUtc,
            e.StampedAtUtc,
            e.VendorId,
            e.VendorRfc,
            e.VendorLegalName,
            e.VendorTaxRegime,
            e.VendorPostalCode,
            e.ReceiverRfc,
            e.ReceiverLegalName,
            e.CfdiUse,
            e.SubtotalAmount,
            e.DiscountAmount,
            e.IvaAmount,
            e.IvaWithholdingAmount,
            e.IsrWithholdingAmount,
            e.OtherTaxesAmount,
            e.TotalAmount,
            e.OutstandingBalance,
            e.PaidAmount,
            e.CurrencyCode,
            e.ExchangeRate,
            e.PaymentMethod,
            e.PaymentFormCode,
            e.ExpenseCategory,
            e.SatStatus,
            e.SatValidationDateUtc,
            e.SatValidationMessage,
            e.Blacklist69BStatus,
            e.BlacklistCheckedAtUtc,
            e.ApprovalStatus,
            e.ApprovedByUsername,
            e.ApprovedAtUtc,
            e.ApprovalNotes,
            e.DigitalSealSha256,
            e.PurchaseOrderId,
            e.PurchaseOrderFolio,
            e.AccountingJournalEntryId,
            e.AccountingJournalEntryFolio,
            e.XmlStorageUri,
            e.PdfStorageUri,
            e.Notes,
            e.CreatedAtUtc,
            e.Items.Select(i => new VendorBillPurchaseItemDto(
                i.Id,
                i.ItemNumber,
                i.ProductServiceSatCode,
                i.UnitOfMeasureSatCode,
                i.InternalSku,
                i.Description,
                i.Quantity,
                i.UnitPrice,
                i.Subtotal,
                i.Discount,
                i.IvaRatePercentage,
                i.IvaAmount,
                i.Total,
                i.LinkedPurchaseOrderItemId,
                i.LinkedWorkOrderPartId,
                i.Notes
            )).ToList(),
            e.Addendas.Select(a => new VendorInvoiceAddendaDto(
                a.Id,
                a.AddendaFormat,
                a.FieldKey,
                a.FieldValue,
                a.DataType,
                a.IsMandatory,
                a.CreatedAtUtc
            )).ToList(),
            e.CarrierComplements.Select(c => new VendorCarrierComplementDto(
                c.Id,
                c.CarrierPermitNumberSct,
                c.VehicleTractorPlate,
                c.DriverLicenseNumber,
                c.DriverFullName,
                c.OriginLocationAddress,
                c.DestinationLocationAddress,
                c.TotalDistanceKm,
                c.TotalWeightTons,
                c.SecuritySealNumber,
                c.IsVerifiedByLogistics,
                c.VerifiedAtUtc,
                c.VerifiedByUsername
            )).ToList()
        );
    }
}
