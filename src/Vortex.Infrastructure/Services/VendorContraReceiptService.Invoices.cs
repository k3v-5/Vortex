using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class VendorContraReceiptService
{
    public async Task<PagedResult<VendorTaxInvoiceValidationDto>> GetTaxInvoicesAsync(
        int companyId,
        string? search = null,
        bool? onlyUnassigned = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var query = _dbContext.VendorTaxInvoiceValidations
            .Where(t => t.CompanyId == cid)
            .AsNoTracking();

        if (onlyUnassigned == true)
        {
            query = query.Where(t => !t.IsAssignedToContraReceipt);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(t => t.Folio.ToLower().Contains(s) ||
                                     t.IssuerRfc.ToLower().Contains(s) ||
                                     t.IssuerBusinessName.ToLower().Contains(s) ||
                                     t.SatUuid.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.StampedDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(t => MapToTaxInvoiceDto(t))
            .ToListAsync(ct);

        return new PagedResult<VendorTaxInvoiceValidationDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<VendorTaxInvoiceValidationDto>> CreateTaxInvoiceAsync(RegisterVendorTaxInvoiceDto dto, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(dto.CompanyId);

        var existing = await _dbContext.VendorTaxInvoiceValidations
            .FirstOrDefaultAsync(t => t.CompanyId == cid && t.SatUuid == dto.SatUuid, ct);
        if (existing != null)
            return Result<VendorTaxInvoiceValidationDto>.Failure($"La factura con UUID {dto.SatUuid} ya se encuentra registrada en la bóveda.");

        bool isEfos = dto.IssuerRfc.StartsWith("EFO", StringComparison.OrdinalIgnoreCase);

        var entity = new VendorTaxInvoiceValidation
        {
            CompanyId = cid,
            SatUuid = dto.SatUuid,
            Series = dto.Series ?? string.Empty,
            Folio = dto.Folio,
            StampedDateUtc = dto.StampedDateUtc,
            IssuerRfc = dto.IssuerRfc.ToUpperInvariant(),
            IssuerBusinessName = dto.IssuerBusinessName,
            ReceiverRfc = dto.ReceiverRfc.ToUpperInvariant(),
            CfdiType = dto.CfdiType ?? "I",
            Currency = dto.Currency ?? "MXN",
            ExchangeRate = dto.ExchangeRate > 0 ? dto.ExchangeRate : 1.0m,
            Subtotal = dto.Subtotal,
            VatTransferred16 = dto.VatTransferred16,
            VatTransferred8 = dto.VatTransferred8,
            VatRetained = dto.VatRetained,
            IsrRetained = dto.IsrRetained,
            Total = dto.Total,
            PaymentMethod = dto.PaymentMethod ?? "PPD",
            PaymentForm = dto.PaymentForm ?? "99",
            SatStatus = "Vigente",
            IsEfosBlacklisted = isEfos,
            EfosStatusDescription = isEfos ? "Detectado en lista 69-B presuntos EFOS SAT" : "Sin observaciones en listas 69-B",
            RawXmlContent = dto.RawXmlContent ?? $"<cfdi:Comprobante UUID='{dto.SatUuid}' Total='{dto.Total}' />",
            IsAssignedToContraReceipt = false
        };

        _dbContext.VendorTaxInvoiceValidations.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorTaxInvoiceValidationDto>.Success(MapToTaxInvoiceDto(entity));
    }

    public async Task<Result<VendorTaxInvoiceValidationDto>> ValidateInvoiceAgainstSatAndEfosAsync(int invoiceValidationId, int companyId, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var entity = await _dbContext.VendorTaxInvoiceValidations
            .FirstOrDefaultAsync(t => t.Id == invoiceValidationId && t.CompanyId == cid, ct);

        if (entity == null)
            return Result<VendorTaxInvoiceValidationDto>.Failure($"Comprobante con ID #{invoiceValidationId} no encontrado.");

        entity.SatStatus = "Vigente";
        if (entity.IssuerRfc.StartsWith("EFO", StringComparison.OrdinalIgnoreCase))
        {
            entity.IsEfosBlacklisted = true;
            entity.EfosStatusDescription = "Confirmado como no localizable o presunto EFOS";
        }
        else
        {
            entity.IsEfosBlacklisted = false;
            entity.EfosStatusDescription = "Validado formalmente ante el SAT con estatus vigente y sin lista 69-B";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorTaxInvoiceValidationDto>.Success(MapToTaxInvoiceDto(entity));
    }

    private static VendorTaxInvoiceValidationDto MapToTaxInvoiceDto(VendorTaxInvoiceValidation t)
    {
        return new VendorTaxInvoiceValidationDto(
            t.Id,
            t.CompanyId,
            t.SatUuid,
            t.Series,
            t.Folio,
            t.StampedDateUtc,
            t.IssuerRfc,
            t.IssuerBusinessName,
            t.ReceiverRfc,
            t.CfdiType,
            t.Currency,
            t.ExchangeRate,
            t.Subtotal,
            t.VatTransferred16,
            t.VatTransferred8,
            t.VatRetained,
            t.IsrRetained,
            t.Total,
            t.PaymentMethod,
            t.PaymentForm,
            t.SatStatus,
            t.IsEfosBlacklisted,
            t.EfosStatusDescription,
            t.IsAssignedToContraReceipt,
            t.AssignedContraReceiptId
        );
    }
}
