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

public partial class BillingAndSatPaymentService
{
    public async Task<Result<CreditNoteAutomaticConceptLegacyDto>> GetCreditNoteAutomaticConceptLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var concept = await _dbContext.CreditNoteAutomaticConceptLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.IsActive && !c.IsDeleted, cancellationToken);

        if (concept != null)
        {
            return Result<CreditNoteAutomaticConceptLegacyDto>.Success(new CreditNoteAutomaticConceptLegacyDto(
                concept.Id,
                concept.CompanyId,
                concept.SatProductServiceCode,
                concept.ConceptCode,
                concept.ConceptName,
                concept.SatUnitCode,
                concept.DefaultVatRate));
        }

        // Default SAT standard for Credit Notes (Devolución, descuento o bonificación)
        return Result<CreditNoteAutomaticConceptLegacyDto>.Success(new CreditNoteAutomaticConceptLegacyDto(
            1,
            companyId,
            "84111506",
            "NC-AUTO",
            "DEVOLUCIÓN, DESCUENTO O BONIFICACIÓN",
            "ACT",
            0.16m));
    }

    public async Task<Result<IReadOnlyList<VendorCreditNoteLegacyDto>>> ListVendorCreditNotesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.VendorCreditNoteLegacyRecords
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted)
            .OrderByDescending(v => v.Id)
            .Select(v => new VendorCreditNoteLegacyDto(
                v.Id,
                v.CompanyId,
                v.SupplierId,
                v.SupplierName,
                v.BusinessUnitId,
                v.Folio,
                v.InvoiceFolio,
                v.InvoiceUuid,
                v.Currency,
                v.ExchangeRate,
                v.Subtotal,
                v.VatAmount,
                v.VatRetentionAmount,
                v.IsrRetentionAmount,
                v.TotalAmount,
                v.Status,
                v.Notes,
                null))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<VendorCreditNoteLegacyDto>>.Success(list);
    }

    public async Task<Result<VendorCreditNoteLegacyDto>> GetVendorCreditNoteByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var v = await _dbContext.VendorCreditNoteLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, cancellationToken);

        if (v == null)
            return Result<VendorCreditNoteLegacyDto>.Failure("Registro no encontrado.");

        return Result<VendorCreditNoteLegacyDto>.Success(new VendorCreditNoteLegacyDto(
            v.Id,
            v.CompanyId,
            v.SupplierId,
            v.SupplierName,
            v.BusinessUnitId,
            v.Folio,
            v.InvoiceFolio,
            v.InvoiceUuid,
            v.Currency,
            v.ExchangeRate,
            v.Subtotal,
            v.VatAmount,
            v.VatRetentionAmount,
            v.IsrRetentionAmount,
            v.TotalAmount,
            v.Status,
            v.Notes,
            null));
    }

    public async Task<Result<VendorCreditNoteLegacyDto>> SaveVendorCreditNoteLegacyAsync(
        SaveVendorCreditNoteLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        // Regla legacy: stp_ComprobanteFiscalProveedores_Insert_NotaCredito valida Unidad de Negocio (-40)
        if (request.BusinessUnitId <= 0)
            return Result<VendorCreditNoteLegacyDto>.Failure("Favor de seleccionar la Unidad de negocio", "-40");

        if (request.SupplierId <= 0)
            return Result<VendorCreditNoteLegacyDto>.Failure("Favor de seleccionar un proveedor.", "INVALID_SUPPLIER");

        if (request.TotalAmount <= 0)
            return Result<VendorCreditNoteLegacyDto>.Failure("El importe total debe ser mayor a cero.", "INVALID_AMOUNT");

        if (request.Id <= 0)
        {
            var count = await _dbContext.VendorCreditNoteLegacyRecords
                .CountAsync(x => x.CompanyId == request.CompanyId, cancellationToken);

            var folio = string.IsNullOrWhiteSpace(request.Folio)
                ? $"NCP-{DateTime.UtcNow.Year}-{(count + 1):D5}"
                : request.Folio.Trim();

            var entity = new VendorCreditNoteLegacyRecord
            {
                CompanyId = request.CompanyId,
                SupplierId = request.SupplierId,
                SupplierName = request.SupplierName.Trim(),
                BusinessUnitId = request.BusinessUnitId,
                Folio = folio,
                InvoiceFolio = request.InvoiceFolio.Trim(),
                InvoiceUuid = request.InvoiceUuid?.Trim(),
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                ExchangeRate = request.ExchangeRate <= 0 ? 1.0m : request.ExchangeRate,
                Subtotal = request.Subtotal,
                VatAmount = request.VatAmount,
                VatRetentionAmount = request.VatRetentionAmount,
                IsrRetentionAmount = request.IsrRetentionAmount,
                TotalAmount = request.TotalAmount,
                Status = "Borrador",
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };

            await _dbContext.VendorCreditNoteLegacyRecords.AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<VendorCreditNoteLegacyDto>.Success(new VendorCreditNoteLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.SupplierId,
                entity.SupplierName,
                entity.BusinessUnitId,
                entity.Folio,
                entity.InvoiceFolio,
                entity.InvoiceUuid,
                entity.Currency,
                entity.ExchangeRate,
                entity.Subtotal,
                entity.VatAmount,
                entity.VatRetentionAmount,
                entity.IsrRetentionAmount,
                entity.TotalAmount,
                entity.Status,
                entity.Notes,
                "Se ha guardado la nota de crédito de proveedor."));
        }
        else
        {
            var entity = await _dbContext.VendorCreditNoteLegacyRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<VendorCreditNoteLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            entity.SupplierId = request.SupplierId;
            entity.SupplierName = request.SupplierName.Trim();
            entity.BusinessUnitId = request.BusinessUnitId;
            entity.InvoiceFolio = request.InvoiceFolio.Trim();
            entity.InvoiceUuid = request.InvoiceUuid?.Trim();
            entity.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
            entity.ExchangeRate = request.ExchangeRate <= 0 ? 1.0m : request.ExchangeRate;
            entity.Subtotal = request.Subtotal;
            entity.VatAmount = request.VatAmount;
            entity.VatRetentionAmount = request.VatRetentionAmount;
            entity.IsrRetentionAmount = request.IsrRetentionAmount;
            entity.TotalAmount = request.TotalAmount;
            entity.Notes = request.Notes?.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<VendorCreditNoteLegacyDto>.Success(new VendorCreditNoteLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.SupplierId,
                entity.SupplierName,
                entity.BusinessUnitId,
                entity.Folio,
                entity.InvoiceFolio,
                entity.InvoiceUuid,
                entity.Currency,
                entity.ExchangeRate,
                entity.Subtotal,
                entity.VatAmount,
                entity.VatRetentionAmount,
                entity.IsrRetentionAmount,
                entity.TotalAmount,
                entity.Status,
                entity.Notes,
                "El registro fue actualizado!."));
        }
    }

    public async Task<Result<string>> DeleteVendorCreditNoteLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.VendorCreditNoteLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Registro no encontrado.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El registro fue Eliminado!.");
    }
}
