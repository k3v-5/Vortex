using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Procurement;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementService
{
    public async Task<Result<VendorQuotationDto>> CreateQuotationAsync(CreateVendorQuotationRequest request, CancellationToken ct = default)
    {
        var validation = await _quotationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VendorQuotationDto>.Failure(validation.Errors.First().ErrorMessage);

        var companyId = ResolveCompanyId(request.CompanyId);
        var requisition = await _dbContext.PurchaseRequisitions.FirstOrDefaultAsync(r => r.Id == request.PurchaseRequisitionId, ct);
        if (requisition == null)
            return Result<VendorQuotationDto>.Failure($"Requisición con ID {request.PurchaseRequisitionId} no existe.");

        var year = DateTime.UtcNow.Year;
        var count = await _dbContext.VendorQuotations
            .IgnoreQueryFilters()
            .CountAsync(q => q.CompanyId == companyId && q.Folio.StartsWith($"COT-{year}-"), ct);

        var folio = $"COT-{year}-{(count + 1):D6}";

        var quotation = new VendorQuotation
        {
            CompanyId = companyId,
            PurchaseRequisitionId = request.PurchaseRequisitionId,
            Folio = folio,
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            VendorRfc = request.VendorRfc?.Trim() ?? string.Empty,
            QuotationDateUtc = DateTime.UtcNow,
            ExpirationDateUtc = request.ExpirationDateUtc,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
            CreditDays = request.CreditDays,
            DeliveryDays = request.DeliveryDays,
            PaymentTerms = request.PaymentTerms?.Trim() ?? "Contado",
            Status = VendorQuotationStatus.EnRevision,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        decimal subtotal = 0m;
        decimal tax = 0m;

        foreach (var item in request.Items)
        {
            var lineSubtotal = Math.Round(item.Quantity * item.UnitPrice * (1.0m - (item.DiscountPercent / 100.0m)), 2);
            var lineTax = Math.Round(lineSubtotal * (item.TaxPercent / 100.0m), 2);
            var lineTotal = lineSubtotal + lineTax;

            subtotal += lineSubtotal;
            tax += lineTax;

            quotation.Items.Add(new VendorQuotationItem
            {
                CompanyId = companyId,
                RequisitionItemId = item.RequisitionItemId,
                ItemCode = item.ItemCode.Trim(),
                Description = item.Description.Trim(),
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                DiscountPercent = item.DiscountPercent,
                TaxPercent = item.TaxPercent,
                Subtotal = lineSubtotal,
                TotalAmount = lineTotal,
                IsAvailable = item.IsAvailable,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });
        }

        quotation.Subtotal = subtotal;
        quotation.TaxAmount = tax;
        quotation.TotalAmount = subtotal + tax;

        _dbContext.VendorQuotations.Add(quotation);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorQuotationDto>.Success(MapQuotationToDto(quotation));
    }

    public async Task<Result<List<VendorQuotationDto>>> GetQuotationsByRequisitionAsync(int requisitionId, CancellationToken ct = default)
    {
        var list = await _dbContext.VendorQuotations
            .Include(q => q.Items)
            .Where(q => q.PurchaseRequisitionId == requisitionId)
            .OrderBy(q => q.TotalAmount)
            .ToListAsync(ct);

        return Result<List<VendorQuotationDto>>.Success(list.Select(MapQuotationToDto).ToList());
    }

    public async Task<Result<VendorQuotationDto>> SelectQuotationAsync(SelectVendorQuotationRequest request, CancellationToken ct = default)
    {
        var quotation = await _dbContext.VendorQuotations
            .Include(q => q.Items)
            .FirstOrDefaultAsync(q => q.Id == request.QuotationId, ct);

        if (quotation == null)
            return Result<VendorQuotationDto>.Failure($"Cotización con ID {request.QuotationId} no encontrada.");

        var otherQuotations = await _dbContext.VendorQuotations
            .Where(q => q.PurchaseRequisitionId == quotation.PurchaseRequisitionId && q.Id != quotation.Id)
            .ToListAsync(ct);

        foreach (var other in otherQuotations)
        {
            other.Status = VendorQuotationStatus.Rechazada;
            other.UpdatedAtUtc = DateTime.UtcNow;
            other.UpdatedBy = request.SelectedByUser;
        }

        quotation.Status = VendorQuotationStatus.Seleccionada;
        quotation.SelectedByUser = request.SelectedByUser;
        quotation.SelectedAtUtc = DateTime.UtcNow;
        quotation.SelectionNotes = request.SelectionNotes?.Trim() ?? string.Empty;
        quotation.UpdatedAtUtc = DateTime.UtcNow;
        quotation.UpdatedBy = request.SelectedByUser;

        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorQuotationDto>.Success(MapQuotationToDto(quotation));
    }
}
