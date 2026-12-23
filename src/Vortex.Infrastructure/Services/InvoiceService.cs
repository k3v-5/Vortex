using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.PacEmulator.Contracts;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService : IInvoiceService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IPacTimbradoService _pacService;

    public InvoiceService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IPacTimbradoService pacService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _pacService = pacService ?? throw new ArgumentNullException(nameof(pacService));
    }

    public async Task<Result<PagedResult<InvoiceSummaryDto>>> GetInvoicesAsync(InvoiceFilterDto filter, CancellationToken ct = default)
    {
        var query = _context.Invoices
            .AsNoTracking()
            .Include(i => i.Totals)
            .Include(i => i.CartaPorte)
            .Include(i => i.Timbre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            query = query.Where(i => i.Status == filter.Status);
        }

        if (!string.IsNullOrWhiteSpace(filter.ClientRfc))
        {
            query = query.Where(i => i.ClientRfc == filter.ClientRfc);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.Trim().ToLower();
            query = query.Where(i =>
                i.Folio.ToLower().Contains(s) ||
                i.ClientRfc.ToLower().Contains(s) ||
                i.ClientBusinessName.ToLower().Contains(s) ||
                (i.Timbre != null && i.Timbre.Uuid.ToLower().Contains(s)));
        }

        var totalItems = await query.CountAsync(ct);
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(i => i.IssueDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new InvoiceSummaryDto(
                i.Id,
                i.Folio,
                i.Serie,
                i.CompanyId,
                i.InvoiceType,
                i.Status,
                i.IssueDateUtc,
                i.ClientRfc,
                i.ClientBusinessName,
                i.Totals != null ? i.Totals.Subtotal : 0m,
                i.Totals != null ? i.Totals.TaxIvaAmount : 0m,
                i.Totals != null ? i.Totals.RetentionIvaAmount : 0m,
                i.Totals != null ? i.Totals.Total : 0m,
                i.Timbre != null ? i.Timbre.Uuid : null,
                i.CartaPorte != null
            ))
            .ToListAsync(ct);

        return Result<PagedResult<InvoiceSummaryDto>>.Success(new PagedResult<InvoiceSummaryDto>(items, totalItems, page, pageSize));
    }

    public async Task<Result<InvoiceDetailsDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Totals)
            .Include(i => i.Items)
            .Include(i => i.CartaPorte)
            .Include(i => i.Timbre)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

        if (invoice == null)
        {
            return Result<InvoiceDetailsDto>.Failure($"No se encontró la factura con ID {id}.", "INVOICE_NOT_FOUND");
        }

        return Result<InvoiceDetailsDto>.Success(MapToDetailsDto(invoice));
    }

    public async Task<Result<InvoiceDetailsDto>> CreateInvoiceAsync(CreateInvoiceDto dto, CancellationToken ct = default)
    {
        var exists = await _context.Invoices
            .AnyAsync(i => i.CompanyId == dto.CompanyId && i.Serie == dto.Serie && i.Folio == dto.Folio, ct);

        if (exists)
        {
            return Result<InvoiceDetailsDto>.Failure(
                $"Ya existe una factura registrada con Serie '{dto.Serie}' y Folio '{dto.Folio}' para esta empresa.",
                "DUPLICATE_FOLIO"
            );
        }

        var invoice = new Invoice(
            folio: dto.Folio,
            serie: dto.Serie,
            companyId: dto.CompanyId,
            clientId: dto.ClientId,
            clientRfc: dto.ClientRfc.Trim().ToUpperInvariant(),
            clientBusinessName: dto.ClientBusinessName.Trim(),
            clientTaxRegime: dto.ClientTaxRegime,
            clientPostalCode: dto.ClientPostalCode,
            cfdiUse: dto.CfdiUse,
            invoiceType: dto.InvoiceType,
            paymentForm: dto.PaymentForm,
            paymentMethod: dto.PaymentMethod,
            currency: dto.Currency,
            expeditionPlace: dto.ExpeditionPlace,
            assignmentOrderId: dto.AssignmentOrderId
        );

        if (dto.CartaPorte != null)
        {
            var cp = dto.CartaPorte;
            var cartaPorteEntity = new InvoiceCartaPorte(
                invoice: invoice,
                idCcp: cp.IdCcp ?? $"CCC{Guid.NewGuid().ToString("D").Substring(3).ToUpperInvariant()}",
                totalDistanceKm: cp.TotalDistanceKm,
                originLocation: cp.OriginLocation,
                originRfc: cp.OriginRfc,
                originPostalCode: cp.OriginPostalCode,
                departureDateUtc: cp.DepartureDateUtc,
                destinationLocation: cp.DestinationLocation,
                destinationRfc: cp.DestinationRfc,
                destinationPostalCode: cp.DestinationPostalCode,
                arrivalDateUtc: cp.ArrivalDateUtc,
                vehiclePlate: cp.VehiclePlate,
                vehicleConfig: cp.VehicleConfig,
                vehicleModelYear: cp.VehicleModelYear,
                sctPermitType: cp.SctPermitType,
                sctPermitNumber: cp.SctPermitNumber,
                insuranceCompany: cp.InsuranceCompany,
                insurancePolicy: cp.InsurancePolicy,
                operatorName: cp.OperatorName,
                operatorRfc: cp.OperatorRfc,
                operatorLicense: cp.OperatorLicense,
                goodsDescription: cp.GoodsDescription,
                weightInKg: cp.WeightInKg
            );
            invoice.AttachCartaPorte(cartaPorteEntity);
        }

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(ct);

        return Result<InvoiceDetailsDto>.Success(MapToDetailsDto(invoice));
    }

    public async Task<Result<InvoiceDetailsDto>> CreateItemAsync(int invoiceId, AddInvoiceItemDto dto, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Totals)
            .Include(i => i.Items)
            .Include(i => i.CartaPorte)
            .Include(i => i.Timbre)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, ct);

        if (invoice == null)
        {
            return Result<InvoiceDetailsDto>.Failure($"No se encontró la factura con ID {invoiceId}.", "INVOICE_NOT_FOUND");
        }

        if (invoice.Status != "BORRADOR")
        {
            return Result<InvoiceDetailsDto>.Failure($"No se pueden añadir conceptos a una factura con estatus {invoice.Status}.", "INVALID_STATUS");
        }

        invoice.AddItem(
            productServiceCode: dto.ProductServiceCode,
            description: dto.Description,
            unitCode: dto.UnitCode,
            unit: dto.Unit,
            quantity: dto.Quantity,
            unitPrice: dto.UnitPrice,
            taxRate: dto.TaxRate,
            retentionRate: dto.RetentionRate,
            itemCode: dto.ItemCode
        );

        await _context.SaveChangesAsync(ct);

        return Result<InvoiceDetailsDto>.Success(MapToDetailsDto(invoice));
    }

    public async Task<Result<string>> GetXmlAsync(int invoiceId, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Timbre)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, ct);

        if (invoice == null)
        {
            return Result<string>.Failure($"No se encontró la factura con ID {invoiceId}.", "INVOICE_NOT_FOUND");
        }

        if (invoice.Timbre == null || string.IsNullOrWhiteSpace(invoice.Timbre.XmlPayload))
        {
            return Result<string>.Failure("La factura aún no cuenta con XML timbrado.", "NO_XML_AVAILABLE");
        }

        return Result<string>.Success(invoice.Timbre.XmlPayload);
    }

    public async Task<Result<string>> GetCancellationAcuseAsync(int invoiceId, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Timbre)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, ct);

        if (invoice == null)
        {
            return Result<string>.Failure($"No se encontró la factura con ID {invoiceId}.", "INVOICE_NOT_FOUND");
        }

        if (invoice.Timbre == null || string.IsNullOrWhiteSpace(invoice.Timbre.CancellationAcuseXml))
        {
            return Result<string>.Failure("La factura no cuenta con acuse de cancelación SAT.", "NO_ACUSE_AVAILABLE");
        }

        return Result<string>.Success(invoice.Timbre.CancellationAcuseXml);
    }
}
