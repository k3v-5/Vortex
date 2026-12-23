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

public partial class CollectionsAndAgingService
{
    public async Task<Result<RetailInvoiceAddendaDto>> GetAddendaByInvoiceIdAsync(int invoiceId, CancellationToken ct = default)
    {
        var addenda = await _dbContext.RetailInvoiceAddendas
            .Include(a => a.Fields)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AccountsReceivableInvoiceId == invoiceId, ct);

        if (addenda == null)
            return Result<RetailInvoiceAddendaDto>.Failure($"Addenda para factura {invoiceId} no encontrada.");

        return Result<RetailInvoiceAddendaDto>.Success(MapToDto(addenda));
    }

    public async Task<Result<RetailInvoiceAddendaDto>> AttachRetailAddendaAsync(AttachRetailAddendaRequest request, CancellationToken ct = default)
    {
        var validator = new AttachRetailAddendaRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<RetailInvoiceAddendaDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        var inv = await _dbContext.AccountsReceivableInvoices.FirstOrDefaultAsync(i => i.Id == request.AccountsReceivableInvoiceId, ct);
        if (inv == null)
            return Result<RetailInvoiceAddendaDto>.Failure($"Factura {request.AccountsReceivableInvoiceId} no encontrada.");

        var addenda = new RetailInvoiceAddenda
        {
            CompanyId = inv.CompanyId,
            AccountsReceivableInvoiceId = inv.Id,
            InvoiceFolio = inv.InvoiceFolio,
            AddendaType = request.AddendaType,
            CustomerCode = inv.CustomerCode,
            CustomerName = inv.CustomerName,
            PurchaseOrderNumber = request.PurchaseOrderNumber,
            VendorGlnNumber = request.VendorGlnNumber,
            DeliveryStoreOrCedisCode = request.DeliveryStoreOrCedisCode,
            DockAppointmentNumber = request.DockAppointmentNumber,
            IsSchemaValid = false,
            IsInjectedToXml = false,
            InjectedXmlSnippet = request.InjectedXmlSnippet
        };

        if (request.CustomFields != null)
        {
            foreach (var kvp in request.CustomFields)
            {
                addenda.Fields.Add(new RetailInvoiceAddendaField
                {
                    CompanyId = inv.CompanyId,
                    FieldKey = kvp.Key,
                    FieldValue = kvp.Value,
                    DataType = "string",
                    IsMandatory = true,
                    FieldDescription = $"Campo dinámico retail: {kvp.Key}"
                });
            }
        }

        _dbContext.RetailInvoiceAddendas.Add(addenda);
        inv.HasRetailAddenda = true;
        await _dbContext.SaveChangesAsync(ct);

        return Result<RetailInvoiceAddendaDto>.Success(MapToDto(addenda));
    }

    public async Task<Result<RetailInvoiceAddendaDto>> ValidateAndInjectAddendaAsync(int addendaId, CancellationToken ct = default)
    {
        var addenda = await _dbContext.RetailInvoiceAddendas
            .Include(a => a.Fields)
            .Include(a => a.Invoice)
            .FirstOrDefaultAsync(a => a.Id == addendaId, ct);

        if (addenda == null)
            return Result<RetailInvoiceAddendaDto>.Failure($"Addenda {addendaId} no encontrada.");

        var policy = CurrentPolicy;
        var (isValid, errors) = policy.ValidateRetailAddenda(addenda);

        addenda.IsSchemaValid = isValid;
        addenda.ValidatedAtUtc = DateTime.UtcNow;

        if (!isValid)
        {
            addenda.ValidationNotes = string.Join(" | ", errors);
            await _dbContext.SaveChangesAsync(ct);
            return Result<RetailInvoiceAddendaDto>.Failure($"Validación fallida: {addenda.ValidationNotes}");
        }

        addenda.ValidationNotes = "Addenda validada y certificada contra esquema XSD retail vigente.";
        addenda.IsInjectedToXml = true;
        addenda.InjectedAtUtc = DateTime.UtcNow;

        if (string.IsNullOrWhiteSpace(addenda.InjectedXmlSnippet))
        {
            addenda.InjectedXmlSnippet = $"<cfdi:Addenda><requestForPayment type=\"SimpleInvoiceType\" contentVersion=\"1.3.1\" documentStatus=\"ORIGINAL\"><orderIdentification><referenceIdentification type=\"ON\">{addenda.PurchaseOrderNumber}</referenceIdentification></orderIdentification><seller><gln>{addenda.VendorGlnNumber}</gln></seller><shipTo><gln>{addenda.DeliveryStoreOrCedisCode}</gln></shipTo></requestForPayment></cfdi:Addenda>";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<RetailInvoiceAddendaDto>.Success(MapToDto(addenda));
    }

    public async Task<Result<BillingFrequencyRuleDto>> UpdateBillingFrequencyRuleAsync(SaveBillingFrequencyRuleRequest request, CancellationToken ct = default)
    {
        var validator = new SaveBillingFrequencyRuleRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BillingFrequencyRuleDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        var existing = await _dbContext.BillingFrequencyRules
            .FirstOrDefaultAsync(r => r.CustomerId == request.CustomerId && r.CompanyId == (request.CompanyId > 0 ? request.CompanyId : EffectiveCompanyId), ct);

        if (existing == null)
        {
            existing = new BillingFrequencyRule
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : EffectiveCompanyId,
                CustomerId = request.CustomerId,
                CustomerCode = request.CustomerCode,
                CustomerName = request.CustomerName,
                Frequency = request.Frequency,
                CutoffDayOfWeek = request.CutoffDayOfWeek,
                RequiresSignedPodBeforeBilling = request.RequiresSignedPodBeforeBilling,
                ConsolidateMultipleTripsInSingleInvoice = request.ConsolidateMultipleTripsInSingleInvoice,
                MaxConsolidatedAmountPerInvoice = request.MaxConsolidatedAmountPerInvoice,
                IsActive = true,
                Notes = request.Notes
            };
            _dbContext.BillingFrequencyRules.Add(existing);
        }
        else
        {
            existing.Frequency = request.Frequency;
            existing.CutoffDayOfWeek = request.CutoffDayOfWeek;
            existing.RequiresSignedPodBeforeBilling = request.RequiresSignedPodBeforeBilling;
            existing.ConsolidateMultipleTripsInSingleInvoice = request.ConsolidateMultipleTripsInSingleInvoice;
            existing.MaxConsolidatedAmountPerInvoice = request.MaxConsolidatedAmountPerInvoice;
            existing.Notes = request.Notes;
            existing.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<BillingFrequencyRuleDto>.Success(MapToDto(existing));
    }

    public async Task<Result<List<BillingFrequencyRuleDto>>> GetBillingFrequencyRulesAsync(CancellationToken ct = default)
    {
        var list = await _dbContext.BillingFrequencyRules.AsNoTracking().ToListAsync(ct);
        return Result<List<BillingFrequencyRuleDto>>.Success(list.Select(MapToDto).ToList());
    }

    private static AccountsReceivableInvoiceDto MapToDto(AccountsReceivableInvoice i) => new(
        i.Id,
        i.CompanyId,
        i.InvoiceFolio,
        i.FiscalUuid,
        i.CustomerId,
        i.CustomerCode,
        i.CustomerName,
        i.AssignmentOrderFolio,
        i.PodFolio,
        i.IssuedAtUtc,
        i.DueDateUtc,
        i.CreditDaysAllowed,
        i.TotalAmount,
        i.PaidAmount,
        i.OutstandingBalance,
        i.CurrencyCode,
        i.CurrentBucket,
        i.OverdueDays,
        i.IsCreditBlocked,
        i.HasRetailAddenda,
        i.Notes,
        i.CreatedAtUtc,
        i.Addendas.Select(MapToDto).ToList()
    );

    private static CashFlowCollectionForecastDto MapToDto(CashFlowCollectionForecast f) => new(
        f.Id,
        f.CompanyId,
        f.ForecastFolio,
        f.PeriodDescription,
        f.CutoffDateUtc,
        f.ProjectedPaymentDateUtc,
        f.TotalProjectedAmount,
        f.TotalCollectedAmount,
        f.VarianceAmount,
        f.ComplianceRatePercentage,
        f.IsClosed,
        f.ClosedAtUtc,
        f.ClosedByUsername,
        f.DigitalSealSha256,
        f.Notes,
        f.CreatedAtUtc,
        f.Details.Select(MapToDto).ToList()
    );

    private static CashFlowForecastDetailDto MapToDto(CashFlowForecastDetail d) => new(
        d.Id,
        d.CompanyId,
        d.CashFlowCollectionForecastId,
        d.AccountsReceivableInvoiceId,
        d.InvoiceFolio,
        d.CustomerId,
        d.CustomerName,
        d.ProjectedAmount,
        d.ActualCollectedAmount,
        d.Probability,
        d.ExpectedChannel,
        d.Status,
        d.BankReferenceTrackingKey,
        d.ReconciledAtUtc,
        d.ReconciledByUsername,
        d.Notes
    );

    private static RetailInvoiceAddendaDto MapToDto(RetailInvoiceAddenda a) => new(
        a.Id,
        a.CompanyId,
        a.AccountsReceivableInvoiceId,
        a.InvoiceFolio,
        a.AddendaType,
        a.CustomerCode,
        a.CustomerName,
        a.PurchaseOrderNumber,
        a.VendorGlnNumber,
        a.DeliveryStoreOrCedisCode,
        a.DockAppointmentNumber,
        a.IsSchemaValid,
        a.ValidatedAtUtc,
        a.ValidationNotes,
        a.IsInjectedToXml,
        a.InjectedAtUtc,
        a.InjectedXmlSnippet,
        a.Fields.Select(MapToDto).ToList()
    );

    private static RetailInvoiceAddendaFieldDto MapToDto(RetailInvoiceAddendaField f) => new(
        f.Id,
        f.CompanyId,
        f.RetailInvoiceAddendaId,
        f.FieldKey,
        f.FieldValue,
        f.DataType,
        f.IsMandatory,
        f.FieldDescription
    );

    private static BillingFrequencyRuleDto MapToDto(BillingFrequencyRule r) => new(
        r.Id,
        r.CompanyId,
        r.CustomerId,
        r.CustomerCode,
        r.CustomerName,
        r.Frequency,
        r.CutoffDayOfWeek,
        r.RequiresSignedPodBeforeBilling,
        r.ConsolidateMultipleTripsInSingleInvoice,
        r.MaxConsolidatedAmountPerInvoice,
        r.IsActive,
        r.Notes
    );
}
