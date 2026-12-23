using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<InjectAddendaResultDto>> InjectAddendaAsync(
        InjectAddendaCommand cmd,
        CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .FirstOrDefaultAsync(x => x.Id == cmd.InvoiceId, ct);

        if (invoice == null)
        {
            return Result<InjectAddendaResultDto>.Failure($"No se encontró la factura {cmd.InvoiceId}.");
        }

        CustomerAddendaDefinition? def = null;
        if (cmd.AddendaDefinitionId.HasValue)
        {
            def = await _context.CustomerAddendaDefinitions
                .FirstOrDefaultAsync(x => x.Id == cmd.AddendaDefinitionId.Value, ct);
        }
        else
        {
            def = await _context.CustomerAddendaDefinitions
                .FirstOrDefaultAsync(x => x.CompanyId == invoice.CompanyId && x.CustomerId == invoice.CustomerId && x.IsActive, ct);
        }

        if (def == null)
        {
            def = new CustomerAddendaDefinition
            {
                CompanyId = invoice.CompanyId,
                CustomerId = invoice.CustomerId,
                CustomerName = invoice.CustomerName,
                AddendaType = CustomerAddendaType.Walmart,
                VendorCode = "VEND-009182",
                CustomerGln = "7504000107903",
                StoreCedisCode = cmd.CedisStoreCode ?? "CEDIS-MEX-01",
                IsActive = true
            };
            _context.CustomerAddendaDefinitions.Add(def);
            await _context.SaveChangesAsync(ct);
        }

        var policy = _policyProvider.GetPolicy<IFreightBillingPolicy>(invoice.CompanyId);
        var genResult = policy.GenerateCommercialAddenda(def, invoice, cmd.PurchaseOrderNumber, cmd.DeliveryNoteNumber, cmd.CedisStoreCode);

        if (!genResult.Success)
        {
            return Result<InjectAddendaResultDto>.Failure(genResult.ErrorMessage ?? "Error al generar Addenda.");
        }

        var payload = new FreightInvoiceAddendaPayload
        {
            FreightInvoiceId = invoice.Id,
            CustomerAddendaDefinitionId = def.Id,
            PurchaseOrderNumber = cmd.PurchaseOrderNumber.Trim(),
            DeliveryNoteNumber = cmd.DeliveryNoteNumber.Trim(),
            CedisStoreCode = cmd.CedisStoreCode ?? def.StoreCedisCode ?? "CEDIS-01",
            PayloadXml = genResult.XmlPayload,
            GeneratedAtUtc = DateTime.UtcNow,
            Status = "Transmitted",
            CreatedBy = "SISTEMA"
        };

        invoice.HasAddenda = true;
        invoice.AddendaType = def.AddendaType;

        _context.FreightInvoiceAddendaPayloads.Add(payload);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Addenda comercial {Type} inyectada a factura {Folio}", def.AddendaType, invoice.Folio);

        return Result<InjectAddendaResultDto>.Success(new InjectAddendaResultDto(
            invoice.Id,
            payload.Id,
            def.AddendaType,
            payload.PurchaseOrderNumber,
            payload.PayloadXml,
            payload.Status
        ));
    }

    public async Task<IReadOnlyList<CustomerAddendaDefinitionDto>> GetAddendaDefinitionsAsync(int companyId, CancellationToken ct = default)
    {
        return await _context.CustomerAddendaDefinitions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.CustomerName)
            .Select(x => new CustomerAddendaDefinitionDto(
                x.Id,
                x.CompanyId,
                x.CustomerId,
                x.CustomerName,
                x.AddendaType,
                x.VendorCode,
                x.CustomerGln,
                x.StoreCedisCode,
                x.RequiresPurchaseOrder,
                x.RequiresDeliveryNote,
                x.XmlSchemaTemplate,
                x.IsActive
            ))
            .ToListAsync(ct);
    }

    public async Task<FreightBillingConfigDto> GetBillingConfigAsync(int companyId, CancellationToken ct = default)
    {
        var config = await _context.FreightBillingConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId, ct);

        var policy = _policyProvider.GetPolicy<IFreightBillingPolicy>(companyId);

        if (config == null)
        {
            return new FreightBillingConfigDto(
                companyId,
                "F",
                1001,
                BillingPacProvider.Edicom,
                "https://pac1.edicomnet.com/cfdi/ws",
                BillingPacProvider.Diverza,
                "https://pac2.diverza.com/cfdi/ws",
                true,
                5,
                "30001000000500003416",
                DateTime.UtcNow.AddYears(2),
                "PPD",
                "99",
                policy.RequiresAddendaStrictValidation,
                policy.EnforceNoCancelWithReceiptRule
            );
        }

        return new FreightBillingConfigDto(
            config.CompanyId,
            config.DefaultSeries,
            config.NextFolio,
            config.PrimaryPacProvider,
            config.PrimaryPacUrl,
            config.SecondaryPacProvider,
            config.SecondaryPacUrl,
            config.EnableAutomaticFailover,
            config.PacTimeoutSeconds,
            config.CertificateNumber,
            config.CertificateValidToUtc,
            config.DefaultPaymentMethod,
            config.DefaultPaymentForm,
            config.RequiresAddendaStrictValidation,
            config.EnforceNoCancelWithReceiptRule
        );
    }

    public async Task<Result<FreightBillingConfigDto>> UpdateBillingConfigAsync(
        UpdateFreightBillingConfigCommand cmd,
        CancellationToken ct = default)
    {
        var config = await _context.FreightBillingConfigurations
            .FirstOrDefaultAsync(x => x.CompanyId == cmd.CompanyId, ct);

        if (config == null)
        {
            config = new FreightBillingConfiguration
            {
                CompanyId = cmd.CompanyId,
                DefaultSeries = cmd.DefaultSeries,
                NextFolio = 1001
            };
            _context.FreightBillingConfigurations.Add(config);
        }

        config.DefaultSeries = cmd.DefaultSeries.Trim().ToUpperInvariant();
        config.PrimaryPacProvider = cmd.PrimaryPacProvider;
        config.PrimaryPacUrl = cmd.PrimaryPacUrl.Trim();
        config.SecondaryPacProvider = cmd.SecondaryPacProvider;
        config.SecondaryPacUrl = cmd.SecondaryPacUrl.Trim();
        config.EnableAutomaticFailover = cmd.EnableAutomaticFailover;
        config.PacTimeoutSeconds = cmd.PacTimeoutSeconds;
        config.DefaultPaymentMethod = cmd.DefaultPaymentMethod;
        config.DefaultPaymentForm = cmd.DefaultPaymentForm;
        config.RequiresAddendaStrictValidation = cmd.RequiresAddendaStrictValidation;
        config.EnforceNoCancelWithReceiptRule = cmd.EnforceNoCancelWithReceiptRule;

        await _context.SaveChangesAsync(ct);

        return Result<FreightBillingConfigDto>.Success(new FreightBillingConfigDto(
            config.CompanyId,
            config.DefaultSeries,
            config.NextFolio,
            config.PrimaryPacProvider,
            config.PrimaryPacUrl,
            config.SecondaryPacProvider,
            config.SecondaryPacUrl,
            config.EnableAutomaticFailover,
            config.PacTimeoutSeconds,
            config.CertificateNumber,
            config.CertificateValidToUtc,
            config.DefaultPaymentMethod,
            config.DefaultPaymentForm,
            config.RequiresAddendaStrictValidation,
            config.EnforceNoCancelWithReceiptRule
        ));
    }

    public async Task<FreightBillingStatsDto> GetStatsAsync(int companyId, CancellationToken ct = default)
    {
        var invoices = await _context.FreightInvoices
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IFreightBillingPolicy>(companyId);

        int totalCount = invoices.Count;
        int stamped = invoices.Count(x => x.Status == FreightInvoiceStatus.Stamped);
        int pendingPac = invoices.Count(x => x.Status == FreightInvoiceStatus.Draft || x.Status == FreightInvoiceStatus.PendingPac);
        int cancelled = invoices.Count(x => x.Status == FreightInvoiceStatus.Cancelled);
        int addendas = invoices.Count(x => x.HasAddenda);
        decimal totalBilled = invoices.Where(x => x.Status == FreightInvoiceStatus.Stamped).Sum(x => x.TotalAmount);
        decimal totalVatRetained = invoices.Where(x => x.Status == FreightInvoiceStatus.Stamped).Sum(x => x.RetentionVatAmount);

        return new FreightBillingStatsDto(
            companyId,
            totalCount,
            stamped,
            pendingPac,
            cancelled,
            addendas,
            totalBilled,
            totalVatRetained,
            AveragePacResponseMs: policy.DefaultAveragePacResponseMs
        );
    }
}
