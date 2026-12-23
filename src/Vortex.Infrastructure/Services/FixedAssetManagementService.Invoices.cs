using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetManagementService
{
    public async Task<Result<IReadOnlyList<FixedAssetDisposalInvoiceDto>>> GetDisposalInvoicesAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.FixedAssetDisposalInvoiceRecords
            .Where(i => i.CompanyId == companyId)
            .OrderByDescending(i => i.Id)
            .Select(i => MapToDisposalDto(i))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FixedAssetDisposalInvoiceDto>>.Success(list);
    }

    public async Task<Result<FixedAssetDisposalInvoiceDto>> GetDisposalInvoiceByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var invoice = await _context.FixedAssetDisposalInvoiceRecords
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == id, ct);

        if (invoice == null)
            return Result<FixedAssetDisposalInvoiceDto>.Failure($"Factura de enajenación con ID {id} no encontrada.");

        return Result<FixedAssetDisposalInvoiceDto>.Success(MapToDisposalDto(invoice));
    }

    public async Task<Result<FixedAssetDisposalInvoiceDto>> CreateDisposalInvoiceAsync(int companyId, CreateFixedAssetDisposalInvoiceRequest request, string user, CancellationToken ct = default)
    {
        var policy = GetPolicy(companyId);

        if (policy.RequireSupervisorTokenForDisposalInvoice)
        {
            if (string.IsNullOrWhiteSpace(request.ApprovalToken) ||
                !policy.ValidateApprovalToken(companyId, request.AssetId, request.SalePrice, user, request.ApprovalToken))
            {
                return Result<FixedAssetDisposalInvoiceDto>.Failure("La política Control Interno de la empresa requiere token criptográfico válido de autorización de enajenación.");
            }
        }

        var concept = await _context.FixedAssetInvoiceConcepts
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.ConceptId, ct);
        var conceptName = concept?.Name ?? "Enajenación de Activo Fijo";

        var assetTelemetry = await _context.MobileAssetTelemetryPositions
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.AssetId == request.AssetId, ct);

        var assetIdentifier = assetTelemetry?.EconomicNumber ?? $"ACT-{request.AssetId}";
        var assetDescription = assetTelemetry != null ? $"{assetTelemetry.Brand} {assetTelemetry.Model} ({assetTelemetry.ModelYear})" : "Activo Fijo Operativo";

        decimal originalCost = 2100000m;
        decimal accumulatedDep = 1750000m;
        decimal netBookValue = Math.Max(0m, originalCost - accumulatedDep);
        decimal gainLoss = request.SalePrice - netBookValue;

        decimal subtotal = request.SalePrice;
        decimal taxAmount = Math.Round(subtotal * (request.TaxRatePercentage / 100m), 2);
        decimal total = subtotal + taxAmount;

        var countToday = await _context.FixedAssetDisposalInvoiceRecords.CountAsync(i => i.CompanyId == companyId, ct);
        var folio = $"FAC-ACT-{DateTime.UtcNow.Year}-{countToday + 1:D5}";

        var entity = new FixedAssetDisposalInvoiceRecord
        {
            CompanyId = companyId,
            InvoiceFolio = folio,
            Series = "ACT",
            AssetId = request.AssetId,
            AssetIdentifier = assetIdentifier,
            AssetDescription = assetDescription,
            ConceptId = request.ConceptId,
            ConceptName = conceptName,
            BuyerRfc = request.BuyerRfc.Trim().ToUpperInvariant(),
            BuyerName = request.BuyerName.Trim().ToUpperInvariant(),
            BuyerTaxRegime = request.BuyerTaxRegime,
            BuyerPostalCode = request.BuyerPostalCode,
            Currency = request.Currency,
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0000m,
            SalePrice = request.SalePrice,
            Subtotal = subtotal,
            TaxRatePercentage = request.TaxRatePercentage,
            TaxAmount = taxAmount,
            Total = total,
            OriginalCost = originalCost,
            AccumulatedDepreciation = accumulatedDep,
            NetBookValueAtSale = netBookValue,
            AccountingGainLoss = gainLoss,
            Status = "BORRADOR",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedBy = user
        };

        _context.FixedAssetDisposalInvoiceRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
        {
            CompanyId = companyId,
            AssetId = request.AssetId,
            ActionType = "DISPOSAL_INVOICE_CREATED",
            Details = $"Creación de factura de activo {folio} por ${total:N2} {request.Currency}",
            PerformedBy = user,
            CryptographicSignature = ComputeHash($"DISPOSAL_INVOICE-{companyId}-{folio}-{total}-{user}")
        });
        await _context.SaveChangesAsync(ct);

        return Result<FixedAssetDisposalInvoiceDto>.Success(MapToDisposalDto(entity));
    }

    public async Task<Result<FixedAssetDisposalInvoiceDto>> StampDisposalInvoiceAsync(int companyId, int invoiceId, string user, CancellationToken ct = default)
    {
        var invoice = await _context.FixedAssetDisposalInvoiceRecords
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId, ct);

        if (invoice == null)
            return Result<FixedAssetDisposalInvoiceDto>.Failure($"Factura de activo con ID {invoiceId} no encontrada.");

        if (invoice.Status != "BORRADOR")
            return Result<FixedAssetDisposalInvoiceDto>.Failure($"La factura no se encuentra en estatus 'BORRADOR' (Estatus actual: {invoice.Status}).");

        invoice.Status = "TIMBRADA";
        invoice.FiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant();
        invoice.StampedAtUtc = DateTime.UtcNow;
        invoice.AccountingPolicyId = 9200 + invoice.Id;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = user;

        if (invoice.AssetId.HasValue)
        {
            var asset = await _context.MobileAssetTelemetryPositions
                .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.AssetId == invoice.AssetId.Value, ct);
            if (asset != null)
            {
                asset.OperationalStatus = "BAJA_ENAJENADO";
                asset.UpdatedAtUtc = DateTime.UtcNow;
                asset.UpdatedBy = user;
            }
        }

        await _context.SaveChangesAsync(ct);

        _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
        {
            CompanyId = companyId,
            AssetId = invoice.AssetId,
            ActionType = "DISPOSAL_INVOICE_STAMPED",
            Details = $"Timbrado CFDI 4.0 exitoso para {invoice.InvoiceFolio} con UUID {invoice.FiscalUuid}",
            PerformedBy = user,
            CryptographicSignature = ComputeHash($"STAMP-{companyId}-{invoice.InvoiceFolio}-{invoice.FiscalUuid}-{user}")
        });
        await _context.SaveChangesAsync(ct);

        return Result<FixedAssetDisposalInvoiceDto>.Success(MapToDisposalDto(invoice));
    }

    public async Task<Result<bool>> CancelDisposalInvoiceAsync(int companyId, CancelFixedAssetDisposalInvoiceRequest request, string user, CancellationToken ct = default)
    {
        var invoice = await _context.FixedAssetDisposalInvoiceRecords
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == request.InvoiceId, ct);

        if (invoice == null)
            return Result<bool>.Failure($"Factura con ID {request.InvoiceId} no encontrada.");

        if (invoice.Status == "CANCELADA")
            return Result<bool>.Failure("La factura de activo ya fue cancelada con anterioridad.");

        var policy = GetPolicy(companyId);
        if (policy.RequireSupervisorTokenForDisposalInvoice)
        {
            if (string.IsNullOrWhiteSpace(request.ApprovalToken) ||
                !policy.ValidateApprovalToken(companyId, invoice.AssetId ?? 0, invoice.Total, user, request.ApprovalToken))
            {
                return Result<bool>.Failure("La cancelación requiere un token de supervisor válido por política de empresa.");
            }
        }

        invoice.Status = "CANCELADA";
        invoice.CancellationReason = request.CancellationReason.Trim();
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
        {
            CompanyId = companyId,
            AssetId = invoice.AssetId,
            ActionType = "DISPOSAL_INVOICE_CANCELED",
            Details = $"Cancelación de factura de activo {invoice.InvoiceFolio}. Motivo: {request.CancellationReason}",
            PerformedBy = user,
            CryptographicSignature = ComputeHash($"CANCEL_DISPOSAL-{companyId}-{invoice.InvoiceFolio}-{user}")
        });
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<FixedAssetAcquisitionInvoiceDto>>> GetAcquisitionInvoicesAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.FixedAssetAcquisitionInvoiceRecords
            .Where(a => a.CompanyId == companyId)
            .OrderByDescending(a => a.Id)
            .Select(a => new FixedAssetAcquisitionInvoiceDto(
                a.Id,
                a.CompanyId,
                a.ProviderInvoiceFolio,
                a.ProviderRfc,
                a.ProviderName,
                a.InvoiceDateUtc,
                a.TotalAmount,
                a.Currency,
                a.AssignedAssetId,
                a.AssignedAssetIdentifier,
                a.AssignedOrderId,
                a.OrderFolio,
                a.Status,
                a.Notes
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FixedAssetAcquisitionInvoiceDto>>.Success(list);
    }

    public async Task<Result<FixedAssetAcquisitionInvoiceDto>> CreateAcquisitionInvoiceAsync(int companyId, RegisterFixedAssetAcquisitionInvoiceRequest request, string user, CancellationToken ct = default)
    {
        var folio = request.ProviderInvoiceFolio.Trim();
        var rfc = request.ProviderRfc.Trim().ToUpperInvariant();

        if (await _context.FixedAssetAcquisitionInvoiceRecords.AnyAsync(a => a.CompanyId == companyId && a.ProviderInvoiceFolio == folio && a.ProviderRfc == rfc, ct))
        {
            return Result<FixedAssetAcquisitionInvoiceDto>.Failure($"La factura de proveedor '{folio}' de '{rfc}' ya se encuentra registrada.");
        }

        var assetIdentifier = request.AssignedAssetId.HasValue ? $"ACT-{request.AssignedAssetId.Value}" : string.Empty;
        var orderFolio = request.AssignedOrderId.HasValue ? $"PED-{request.AssignedOrderId.Value}" : string.Empty;

        var entity = new FixedAssetAcquisitionInvoiceRecord
        {
            CompanyId = companyId,
            ProviderInvoiceFolio = folio,
            ProviderRfc = rfc,
            ProviderName = request.ProviderName.Trim(),
            InvoiceDateUtc = request.InvoiceDateUtc,
            TotalAmount = request.TotalAmount,
            Currency = request.Currency,
            AssignedAssetId = request.AssignedAssetId,
            AssignedAssetIdentifier = assetIdentifier,
            AssignedOrderId = request.AssignedOrderId,
            OrderFolio = orderFolio,
            Status = request.AssignedAssetId.HasValue ? "CONCILIADA_ACTIVO" : "REGISTRADA",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedBy = user
        };

        _context.FixedAssetAcquisitionInvoiceRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<FixedAssetAcquisitionInvoiceDto>.Success(new FixedAssetAcquisitionInvoiceDto(
            entity.Id,
            entity.CompanyId,
            entity.ProviderInvoiceFolio,
            entity.ProviderRfc,
            entity.ProviderName,
            entity.InvoiceDateUtc,
            entity.TotalAmount,
            entity.Currency,
            entity.AssignedAssetId,
            entity.AssignedAssetIdentifier,
            entity.AssignedOrderId,
            entity.OrderFolio,
            entity.Status,
            entity.Notes
        ));
    }

    private static FixedAssetDisposalInvoiceDto MapToDisposalDto(FixedAssetDisposalInvoiceRecord i) => new(
        i.Id,
        i.CompanyId,
        i.InvoiceFolio,
        i.Series,
        i.AssetId,
        i.AssetIdentifier,
        i.AssetDescription,
        i.ConceptId,
        i.ConceptName,
        i.BuyerRfc,
        i.BuyerName,
        i.Currency,
        i.ExchangeRate,
        i.SalePrice,
        i.Subtotal,
        i.TaxRatePercentage,
        i.TaxAmount,
        i.RetentionAmount,
        i.Total,
        i.OriginalCost,
        i.AccumulatedDepreciation,
        i.NetBookValueAtSale,
        i.AccountingGainLoss,
        i.Status,
        i.FiscalUuid,
        i.StampedAtUtc,
        i.AccountingPolicyId,
        i.Notes,
        i.CancellationReason
    );
}
