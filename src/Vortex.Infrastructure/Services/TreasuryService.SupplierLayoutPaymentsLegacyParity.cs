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

public partial class TreasuryService
{
    public async Task<Result<IReadOnlyList<SupplierPaymentLayoutRefLegacyDto>>> GetSupplierPaymentReferencesLegacyAsync(
        int companyId,
        int? supplierId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SupplierPaymentLayoutRefLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.SupplierPaymentLayoutRefLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (supplierId.HasValue && supplierId.Value > 0)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        var items = await query
            .OrderByDescending(x => x.DepositDateUtc)
            .Select(x => MapSupplierLayoutDto(x, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SupplierPaymentLayoutRefLegacyDto>>.Success(items);
    }

    public async Task<Result<SupplierPaymentLayoutRefLegacyDto>> GetSupplierPaymentReferenceByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.SupplierPaymentLayoutRefLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("Referencia de pago a proveedor no encontrada.");

        return Result<SupplierPaymentLayoutRefLegacyDto>.Success(MapSupplierLayoutDto(entity, string.Empty));
    }

    public async Task<Result<SupplierPaymentLayoutRefLegacyDto>> SaveSupplierPaymentReferenceLegacyAsync(
        SaveSupplierPaymentReferenceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("Empresa requerida.");

        if (!request.HasBeneficiaryBankAccount || string.IsNullOrWhiteSpace(request.SupplierBankAccount))
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("Falta capturar cuenta Banco en Beneficiarios, apartado Cuentas banco.");

        var ownCurr = string.IsNullOrWhiteSpace(request.OwnAccountCurrency) ? "MXN" : request.OwnAccountCurrency.Trim().ToUpperInvariant();
        var cxpCurr = string.IsNullOrWhiteSpace(request.PayableCurrency) ? "MXN" : request.PayableCurrency.Trim().ToUpperInvariant();
        var requiresFx = ownCurr is "DOLARES" or "USD" || cxpCurr is "USD" or "DOLARES";
        if (requiresFx && request.ExchangeRate <= 0m)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("El tipo de cambio es requerido.");

        if (request.PreventPriorDepositDates && request.DepositDateUtc.Date < request.BankMovementDateUtc.Date)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("La fecha del depósito no puede ser menor a la fecha del movimiento bancario");

        if (request.EnforceExactDateMatch
            && request.AdvanceOrInvoiceDateUtc.HasValue
            && request.DepositDateUtc.Date != request.AdvanceOrInvoiceDateUtc.Value.Date)
        {
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("¡No es posible registrar Referencia, ya que la fecha del depósito no concuerda con la del Anticipo o Factura!");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var effectiveRate = requiresFx ? request.ExchangeRate : (request.ExchangeRate > 0m ? request.ExchangeRate : 1m);
        SupplierPaymentLayoutRefLegacyRecord? entity;

        if (request.Id > 0)
        {
            entity = await _context.SupplierPaymentLayoutRefLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("Referencia de pago a proveedor no encontrada.");

            entity.BankAccountId = request.BankAccountId;
            entity.OwnAccountCurrency = ownCurr;
            entity.SupplierId = request.SupplierId;
            entity.SupplierBankAccount = request.SupplierBankAccount.Trim();
            entity.PayableCurrency = cxpCurr;
            entity.ExchangeRate = effectiveRate;
            entity.DepositDateUtc = request.DepositDateUtc;
            entity.BankMovementDateUtc = request.BankMovementDateUtc;
            entity.AdvanceOrInvoiceDateUtc = request.AdvanceOrInvoiceDateUtc;
            entity.PaymentReference = string.IsNullOrWhiteSpace(request.PaymentReference) ? entity.PaymentReference : request.PaymentReference.Trim();
            entity.PolicyNumber = request.PolicyNumber?.Trim() ?? string.Empty;
            entity.DepositAmount = request.DepositAmount;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new SupplierPaymentLayoutRefLegacyRecord
            {
                CompanyId = request.CompanyId,
                BankAccountId = request.BankAccountId,
                OwnAccountCurrency = ownCurr,
                SupplierId = request.SupplierId,
                SupplierBankAccount = request.SupplierBankAccount.Trim(),
                PayableCurrency = cxpCurr,
                ExchangeRate = effectiveRate,
                DepositDateUtc = request.DepositDateUtc,
                BankMovementDateUtc = request.BankMovementDateUtc,
                AdvanceOrInvoiceDateUtc = request.AdvanceOrInvoiceDateUtc,
                PaymentReference = string.IsNullOrWhiteSpace(request.PaymentReference)
                    ? $"REF-{request.CompanyId}-{DateTime.UtcNow:yyyyMMddHHmmss}"
                    : request.PaymentReference.Trim(),
                PolicyNumber = request.PolicyNumber?.Trim() ?? string.Empty,
                DepositAmount = request.DepositAmount,
                Status = "REFERENCIADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.SupplierPaymentLayoutRefLegacyRecords.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        return Result<SupplierPaymentLayoutRefLegacyDto>.Success(
            MapSupplierLayoutDto(entity, "Referencia Generada"));
    }

    public async Task<Result<string>> DeleteSupplierPaymentReferenceLegacyAsync(
        DeleteSupplierPaymentReferenceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.SupplierPaymentLayoutRefLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

        if (request.IsAccountingPeriodClosed || (entity?.IsAccountingPeriodClosed ?? false))
            return Result<string>.Failure("No se puede rliminar la referencia debido a que la póliza esta en periodo cerrado.");

        if (entity == null)
            return Result<string>.Failure("Referencia de pago a proveedor no encontrada.");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Referencia eliminada correctamente.");
    }

    public async Task<Result<SupplierPaymentLayoutRefLegacyDto>> ApplySupplierAdvanceReferenceLegacyAsync(
        ApplySupplierAdvanceReferenceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.SupplierPaymentLayoutRefLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("Referencia de pago a proveedor no encontrada.");

        var diff = Math.Abs(request.DepositAmount - request.AdvanceAmount);
        if (request.EnforceMargin && diff > request.AllowedMargin)
            return Result<SupplierPaymentLayoutRefLegacyDto>.Failure("La diferencia es mayor al margen configurado", "-1");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.DepositAmount = request.DepositAmount;
        entity.AdvanceAmount = request.AdvanceAmount;
        entity.AllowedMargin = request.AllowedMargin;
        entity.IsAdvanceApplied = true;
        entity.Status = "ANTICIPO_APLICADO";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<SupplierPaymentLayoutRefLegacyDto>.Success(
            MapSupplierLayoutDto(entity, "Anticipo aplicado correctamente."));
    }

    private static SupplierPaymentLayoutRefLegacyDto MapSupplierLayoutDto(SupplierPaymentLayoutRefLegacyRecord x, string message) =>
        new(
            x.Id,
            x.CompanyId,
            x.BankAccountId,
            x.OwnAccountCurrency,
            x.SupplierId,
            x.SupplierBankAccount,
            x.PayableCurrency,
            x.ExchangeRate,
            x.DepositDateUtc,
            x.BankMovementDateUtc,
            x.AdvanceOrInvoiceDateUtc,
            x.PaymentReference,
            x.PolicyNumber,
            x.DepositAmount,
            x.AdvanceAmount,
            x.AllowedMargin,
            x.IsAdvanceApplied,
            x.IsAccountingPeriodClosed,
            x.Status,
            message);
}
