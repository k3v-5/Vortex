using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<CustomerContraReceiptLegacyDto>> GetCustomerContraReceiptLegacyAsync(
        int companyId,
        int id,
        int? customerId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CustomerContraReceiptLegacyDto>.Failure("Debe especificar una empresa válida.");

        CustomerContraReceipt? receipt = null;
        if (id > 0)
        {
            receipt = await _context.CustomerContraReceipts
                .AsNoTracking()
                .Include(r => r.Invoices.Where(i => !i.IsDeleted))
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == id && !r.IsDeleted, ct);

            if (receipt == null)
                return Result<CustomerContraReceiptLegacyDto>.Failure($"Contra-recibo de facturación #{id} no encontrado.");
        }

        int resolvedCustomerId = receipt?.CustomerId ?? (customerId ?? 0);
        var linkedInvoiceIds = await _context.CustomerContraReceiptInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted)
            .Select(i => i.FreightInvoiceId)
            .ToListAsync(ct);

        var available = resolvedCustomerId > 0
            ? await _context.FreightInvoices
                .AsNoTracking()
                .Where(f => f.CompanyId == companyId &&
                            f.CustomerId == resolvedCustomerId &&
                            f.Status != FreightInvoiceStatus.Cancelled &&
                            !f.IsDeleted &&
                            !linkedInvoiceIds.Contains(f.Id))
                .OrderByDescending(f => f.CreatedAtUtc)
                .Select(f => new CustomerContraReceiptInvoiceItemDto(
                    0,
                    f.Id,
                    f.Serie,
                    f.Folio,
                    f.Subtotal,
                    f.VatAmount,
                    f.RetentionVatAmount,
                    f.TotalAmount))
                .ToListAsync(ct)
            : new List<CustomerContraReceiptInvoiceItemDto>();

        if (receipt == null)
        {
            return Result<CustomerContraReceiptLegacyDto>.Success(new CustomerContraReceiptLegacyDto(
                0,
                companyId,
                string.Empty,
                DateTime.UtcNow,
                null,
                null,
                string.Empty,
                resolvedCustomerId,
                string.Empty,
                string.Empty,
                "BORRADOR",
                0m,
                Array.Empty<CustomerContraReceiptInvoiceItemDto>(),
                available));
        }

        return Result<CustomerContraReceiptLegacyDto>.Success(MapToCustomerContraReceiptDto(receipt, available));
    }

    public async Task<Result<CustomerContraReceiptOperationResultDto>> SaveCustomerContraReceiptLegacyAsync(
        SaveCustomerContraReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<CustomerContraReceiptOperationResultDto>.Failure("Debe especificar una empresa válida.");
        if (request.CustomerId <= 0)
            return Result<CustomerContraReceiptOperationResultDto>.Failure("El cliente es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.ReceivedByName))
            return Result<CustomerContraReceiptOperationResultDto>.Failure("El nombre de quien recibe el contra-recibo es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        CustomerContraReceipt entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var found = await _context.CustomerContraReceipts
                .Include(r => r.Invoices.Where(i => !i.IsDeleted))
                .FirstOrDefaultAsync(r => r.Id == request.Id.Value && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);
            if (found == null)
                return Result<CustomerContraReceiptOperationResultDto>.Failure($"Contra-recibo #{request.Id.Value} no encontrado.");
            entity = found;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            int seq = await _context.CustomerContraReceipts.CountAsync(r => r.CompanyId == request.CompanyId, ct) + 1;
            entity = new CustomerContraReceipt
            {
                CompanyId = request.CompanyId,
                ContraReceiptFolio = $"CRF-{DateTime.UtcNow:yyyyMM}-{seq:D5}",
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.CustomerContraReceipts.Add(entity);
        }

        entity.ReceiptDateUtc = request.ReceiptDateUtc;
        entity.SentDateUtc = request.SentDateUtc;
        entity.ExpectedPaymentDateUtc = request.ExpectedPaymentDateUtc;
        entity.ReceivedByName = request.ReceivedByName.Trim();
        entity.CustomerId = request.CustomerId;
        entity.CustomerName = request.CustomerName?.Trim() ?? string.Empty;
        entity.Comments = request.Comments?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync(ct);

        if (request.FreightInvoiceIds is { Count: > 0 })
        {
            var distinctIds = request.FreightInvoiceIds.Distinct().ToList();
            var conflicting = await _context.CustomerContraReceiptInvoices
                .AnyAsync(i => i.CompanyId == request.CompanyId &&
                               i.CustomerContraReceiptId != entity.Id &&
                               !i.IsDeleted &&
                               distinctIds.Contains(i.FreightInvoiceId), ct);
            if (conflicting)
                return Result<CustomerContraReceiptOperationResultDto>.Failure("Una o más facturas ya están relacionadas a otro contra-recibo.");

            var invoices = await _context.FreightInvoices
                .Where(f => f.CompanyId == request.CompanyId &&
                            f.CustomerId == request.CustomerId &&
                            !f.IsDeleted &&
                            distinctIds.Contains(f.Id))
                .ToListAsync(ct);

            var existingSet = entity.Invoices.Select(i => i.FreightInvoiceId).ToHashSet();
            foreach (var inv in invoices.Where(f => !existingSet.Contains(f.Id)))
            {
                _context.CustomerContraReceiptInvoices.Add(new CustomerContraReceiptInvoice
                {
                    CompanyId = request.CompanyId,
                    CustomerContraReceiptId = entity.Id,
                    FreightInvoiceId = inv.Id,
                    InvoiceSeries = inv.Serie,
                    InvoiceFolio = inv.Folio,
                    Subtotal = inv.Subtotal,
                    VatAmount = inv.VatAmount,
                    RetentionVatAmount = inv.RetentionVatAmount,
                    TotalAmount = inv.TotalAmount,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                });
            }

            await _context.SaveChangesAsync(ct);
        }

        var refreshed = await GetCustomerContraReceiptLegacyAsync(request.CompanyId, entity.Id, entity.CustomerId, ct);
        return Result<CustomerContraReceiptOperationResultDto>.Success(
            new CustomerContraReceiptOperationResultDto(refreshed.Value, $"El contra recibo  <b>{entity.Id}</b> fue Agregado!."));
    }

    public async Task<Result<CustomerContraReceiptOperationResultDto>> UnlinkCustomerContraReceiptInvoiceLegacyAsync(
        int companyId,
        int linkId,
        string? user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || linkId <= 0)
            return Result<CustomerContraReceiptOperationResultDto>.Failure("Identificador de relación inválido.");

        var link = await _context.CustomerContraReceiptInvoices
            .FirstOrDefaultAsync(i => i.Id == linkId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (link == null)
            return Result<CustomerContraReceiptOperationResultDto>.Failure($"Relación #{linkId} no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        link.IsDeleted = true;
        link.Status = "CANCELADO";
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);

        var refreshed = await GetCustomerContraReceiptLegacyAsync(companyId, link.CustomerContraReceiptId, null, ct);
        return Result<CustomerContraReceiptOperationResultDto>.Success(
            new CustomerContraReceiptOperationResultDto(refreshed.Value, "Factura Desligada."));
    }

    public async Task<Result<string>> DeleteCustomerContraReceiptLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Seleccione Contra Recibo para eliminar!! ");
        if (companyId <= 0)
            return Result<string>.Failure("Debe especificar una empresa válida.");

        var entity = await _context.CustomerContraReceipts
            .Include(r => r.Invoices.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure($"Contra-recibo #{id} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        foreach (var child in entity.Invoices)
        {
            child.IsDeleted = true;
            child.Status = "CANCELADO";
            child.DeletedAtUtc = DateTime.UtcNow;
            child.DeletedBy = actor;
        }

        entity.IsDeleted = true;
        entity.Status = "CANCELADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Contra Recibo Eliminado! ");
    }

    private static CustomerContraReceiptLegacyDto MapToCustomerContraReceiptDto(
        CustomerContraReceipt r,
        IReadOnlyList<CustomerContraReceiptInvoiceItemDto> available)
    {
        var linked = r.Invoices
            .Where(i => !i.IsDeleted)
            .Select(i => new CustomerContraReceiptInvoiceItemDto(
                i.Id, i.FreightInvoiceId, i.InvoiceSeries, i.InvoiceFolio,
                i.Subtotal, i.VatAmount, i.RetentionVatAmount, i.TotalAmount))
            .ToList();

        return new CustomerContraReceiptLegacyDto(
            r.Id, r.CompanyId, r.ContraReceiptFolio, r.ReceiptDateUtc,
            r.SentDateUtc, r.ExpectedPaymentDateUtc, r.ReceivedByName,
            r.CustomerId, r.CustomerName, r.Comments, r.Status,
            linked.Sum(x => x.TotalAmount), linked, available);
    }
}
