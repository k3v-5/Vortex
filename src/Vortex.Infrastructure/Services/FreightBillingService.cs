using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Features.FreightBilling.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService : IFreightBillingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<FreightBillingService> _logger;
    private readonly IPacTimbradoService _pacService;

    public FreightBillingService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<FreightBillingService> logger,
        IPacTimbradoService? pacService = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _pacService = pacService ?? new PacTimbradoEmulatorService();
    }

    public async Task<PagedResult<FreightInvoiceSummaryDto>> GetInvoicesPagedAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        FreightInvoiceStatus? status,
        CancellationToken ct = default)
    {
        var query = _context.FreightInvoices
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Folio.ToLower().Contains(term) ||
                                     x.CustomerName.ToLower().Contains(term) ||
                                     x.CustomerRfc.ToLower().Contains(term) ||
                                     (x.FiscalUuid != null && x.FiscalUuid.ToLower().Contains(term)));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new FreightInvoiceSummaryDto(
                x.Id,
                x.CompanyId,
                x.Folio,
                x.Serie,
                x.CustomerId,
                x.CustomerName,
                x.CustomerRfc,
                x.CustomerTaxRegime,
                x.CustomerZipCode,
                x.CfdiUse,
                x.PaymentMethod,
                x.PaymentForm,
                x.Subtotal,
                x.VatAmount,
                x.RetentionVatAmount,
                x.TotalAmount,
                x.Status,
                x.FiscalUuid,
                x.TimbradoAtUtc,
                x.PacProvider,
                x.HasAddenda,
                x.AddendaType,
                x.HasCartaPorteComplement,
                x.IdCcp,
                x.SecurityHashSha256,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return new PagedResult<FreightInvoiceSummaryDto>(items, total, page, pageSize);
    }

    public async Task<Result<FreightInvoiceDetailDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.AddendaPayloads)
            .Include(x => x.CancellationLogs)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (invoice == null)
        {
            return Result<FreightInvoiceDetailDto>.Failure($"No se encontró la factura de flete con Id {id}.");
        }

        var summary = new FreightInvoiceSummaryDto(
            invoice.Id,
            invoice.CompanyId,
            invoice.Folio,
            invoice.Serie,
            invoice.CustomerId,
            invoice.CustomerName,
            invoice.CustomerRfc,
            invoice.CustomerTaxRegime,
            invoice.CustomerZipCode,
            invoice.CfdiUse,
            invoice.PaymentMethod,
            invoice.PaymentForm,
            invoice.Subtotal,
            invoice.VatAmount,
            invoice.RetentionVatAmount,
            invoice.TotalAmount,
            invoice.Status,
            invoice.FiscalUuid,
            invoice.TimbradoAtUtc,
            invoice.PacProvider,
            invoice.HasAddenda,
            invoice.AddendaType,
            invoice.HasCartaPorteComplement,
            invoice.IdCcp,
            invoice.SecurityHashSha256,
            invoice.CreatedAtUtc
        );

        var itemsDto = invoice.Items.Select(i => new FreightInvoiceItemDto(
            i.Id,
            i.FreightInvoiceId,
            i.TripAssignmentId,
            i.TripFolio,
            i.SatProductCode,
            i.SatUnitCode,
            i.Description,
            i.Quantity,
            i.UnitPrice,
            i.Subtotal,
            i.VatAmount,
            i.RetentionVatAmount,
            i.TotalAmount,
            i.StretchOrigin,
            i.StretchDestination,
            i.DistanceKm
        )).ToList();

        var addendasDto = invoice.AddendaPayloads.Select(a => new FreightInvoiceAddendaPayloadDto(
            a.Id,
            a.FreightInvoiceId,
            a.CustomerAddendaDefinitionId,
            a.PurchaseOrderNumber,
            a.DeliveryNoteNumber,
            a.CedisStoreCode,
            a.PayloadXml,
            a.GeneratedAtUtc,
            a.Status,
            a.ValidationErrorMessage
        )).ToList();

        var cancelLogsDto = invoice.CancellationLogs.Select(c => new FreightInvoiceCancellationLogDto(
            c.Id,
            c.FreightInvoiceId,
            c.FiscalUuid,
            c.ReasonCode,
            c.ReasonDescription,
            c.SubstituteUuid,
            c.AcuseXmlSha256,
            c.RequestedByUser,
            c.AuthorizedByUser,
            c.SatResponseCode,
            c.SatResponseMessage,
            c.Status
        )).ToList();

        return Result<FreightInvoiceDetailDto>.Success(new FreightInvoiceDetailDto(summary, itemsDto, addendasDto, cancelLogsDto));
    }

    public async Task<IReadOnlyList<PendingTripToBillDto>> GetPendingTripsToBillAsync(int companyId, CancellationToken ct = default)
    {
        var billedTripIds = await _context.FreightInvoiceItems
            .AsNoTracking()
            .Where(x => x.TripAssignmentId.HasValue)
            .Select(x => x.TripAssignmentId!.Value)
            .Distinct()
            .ToListAsync(ct);

        var pendingTrips = new List<PendingTripToBillDto>
        {
            new(101, "VIAJE-2026-0891", 1, "WALMART DE MEXICO S DE RL DE CV", "Monterrey, N.L.", "Guadalajara, JAL.", 780.0m, 32500.00m, "TRK-104", "Juan Pérez Morales", DateTime.UtcNow.AddDays(-2)),
            new(102, "VIAJE-2026-0892", 2, "NISSAN MEXICANA SA DE CV", "Aguascalientes, AGS.", "Silao, GTO.", 145.0m, 14800.00m, "TRK-108", "Roberto Carlos Luna", DateTime.UtcNow.AddDays(-1)),
            new(103, "VIAJE-2026-0893", 1, "WALMART DE MEXICO S DE RL DE CV", "San Luis Potosí, SLP.", "Querétaro, QRO.", 210.0m, 19200.00m, "TRK-112", "Alejandro Garza", DateTime.UtcNow.AddHours(-18)),
            new(104, "VIAJE-2026-0894", 3, "GENERAL MOTORS DE MEXICO S DE RL", "Ramos Arizpe, COAH.", "Nuevo Laredo, TAMPS.", 290.0m, 24500.00m, "TRK-115", "Martín Estrada", DateTime.UtcNow.AddHours(-12)),
            new(105, "VIAJE-2026-0895", 4, "TETRA PAK MEXICO SA DE CV", "Querétaro, QRO.", "Toluca, MEX.", 230.0m, 18600.00m, "TRK-120", "Fernando Castillo", DateTime.UtcNow.AddHours(-6))
        };

        return pendingTrips.Where(t => !billedTripIds.Contains(t.TripAssignmentId)).ToList();
    }

    private static string ComputeSha256(string raw)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
