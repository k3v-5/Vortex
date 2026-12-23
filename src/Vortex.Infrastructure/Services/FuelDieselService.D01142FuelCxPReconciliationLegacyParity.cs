using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<List<FuelPeriodCxPReconciliationLegacyDto>>> BrowseFuelPeriodCxPReconciliationsLegacyAsync(
        FuelPeriodCxPReconciliationFilterRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var query = _context.FuelInvoiceReconciliationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (request.VendorId.HasValue && request.VendorId.Value > 0)
            query = query.Where(x => x.VendorId == request.VendorId.Value);

        if (!string.IsNullOrWhiteSpace(request.ReconciliationStatus) && request.ReconciliationStatus != "TODOS")
            query = query.Where(x => x.ReconciliationStatus == request.ReconciliationStatus);

        if (!string.IsNullOrWhiteSpace(request.VendorName))
        {
            var vName = request.VendorName.Trim();
            query = query.Where(x => x.VendorName.Contains(vName) || x.ReconciliationFolio.Contains(vName));
        }

        if (request.StartDateUtc.HasValue)
            query = query.Where(x => x.PeriodEndDateUtc >= request.StartDateUtc.Value);

        if (request.EndDateUtc.HasValue)
            query = query.Where(x => x.PeriodStartDateUtc <= request.EndDateUtc.Value);

        var list = await query
            .OrderByDescending(x => x.PeriodStartDateUtc)
            .ThenByDescending(x => x.Id)
            .Take(200)
            .Select(x => MapFuelPeriodCxPDto(x))
            .ToListAsync(ct);

        return Result<List<FuelPeriodCxPReconciliationLegacyDto>>.Success(list);
    }

    public async Task<Result<FuelPeriodCxPReconciliationLegacyDto>> ExecuteFuelPeriodCxPReconciliationLegacyAsync(
        ExecuteFuelPeriodCxPReconciliationRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var folio = request.ReconciliationFolio.Trim();

        var exists = await _context.FuelInvoiceReconciliationRecords
            .AnyAsync(x => x.CompanyId == companyId && x.ReconciliationFolio == folio && !x.IsDeleted, ct);
        if (exists)
            return Result<FuelPeriodCxPReconciliationLegacyDto>.Failure($"Ya existe una conciliación registrada con el folio {folio}.");

        var periodLoadings = await _context.FuelLoadingEvents
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId
                     && !l.IsDeleted
                     && l.FuelDateUtc >= request.PeriodStartDateUtc
                     && l.FuelDateUtc <= request.PeriodEndDateUtc)
            .ToListAsync(ct);

        var totalVouchersCount = periodLoadings.Count > 0 ? periodLoadings.Count : request.InvoicedVouchersCount;
        var voucherLiters = request.VoucherLitersOverride ?? (periodLoadings.Count > 0 ? periodLoadings.Sum(x => x.LitersLoaded) : 0m);
        var voucherAmount = request.VoucherAmountOverride ?? (periodLoadings.Count > 0 ? periodLoadings.Sum(x => x.TotalCost) : 0m);

        var policy = _policyProvider.GetPolicy<IFuelDieselPolicy>(companyId);
        var tolResult = policy.ValidateInvoiceTolerance(voucherAmount, request.TotalInvoicedAmount);
        var discrepancy = voucherAmount - request.TotalInvoicedAmount;

        var status = tolResult.IsValid
            ? (Math.Abs(discrepancy) == 0m ? "CONCILIADO_EXACTO" : "CONCILIADO_TOLERANCIA")
            : "DIFERENCIA_DETECTADA";

        var entity = new FuelInvoiceReconciliationRecord
        {
            CompanyId = companyId,
            ReconciliationFolio = folio,
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            PeriodStartDateUtc = request.PeriodStartDateUtc,
            PeriodEndDateUtc = request.PeriodEndDateUtc,
            TotalVouchersCount = totalVouchersCount,
            TotalInvoicedLiters = request.TotalInvoicedLiters,
            TotalVoucherLiters = voucherLiters,
            TotalInvoicedAmount = request.TotalInvoicedAmount,
            TotalVoucherAmount = voucherAmount,
            ReconciliationStatus = status,
            ResolutionNotes = string.IsNullOrWhiteSpace(request.ResolutionNotes) ? tolResult.Reason : request.ResolutionNotes.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _context.FuelInvoiceReconciliationRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<FuelPeriodCxPReconciliationLegacyDto>.Success(MapFuelPeriodCxPDto(entity));
    }

    public async Task<Result<FuelPeriodCxPReconciliationLegacyDto>> ApproveAndPassFuelPeriodToCxPLegacyAsync(
        ApproveFuelPeriodCxPReconciliationRequest request,
        CancellationToken ct = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var record = await _context.FuelInvoiceReconciliationRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.ReconciliationId && !x.IsDeleted, ct);

        if (record == null)
            return Result<FuelPeriodCxPReconciliationLegacyDto>.Failure("Registro de conciliación de combustible no encontrado.");

        if (record.ReconciliationStatus == "PASADO_CXP")
            return Result<FuelPeriodCxPReconciliationLegacyDto>.Failure("La conciliación de combustible ya fue enviada a Cuentas por Pagar.");

        if (record.ReconciliationStatus == "DIFERENCIA_DETECTADA"
            && (!request.OverrideDeviationWithNotes || string.IsNullOrWhiteSpace(request.ResolutionNotes)))
        {
            return Result<FuelPeriodCxPReconciliationLegacyDto>.Failure(
                "No se puede aprobar a CXP una conciliación con desviación sin autorización explícita y notas de aclaración.");
        }

        record.ReconciliationStatus = "PASADO_CXP";
        if (!string.IsNullOrWhiteSpace(request.ResolutionNotes))
            record.ResolutionNotes = request.ResolutionNotes.Trim();
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<FuelPeriodCxPReconciliationLegacyDto>.Success(MapFuelPeriodCxPDto(record));
    }

    private static FuelPeriodCxPReconciliationLegacyDto MapFuelPeriodCxPDto(FuelInvoiceReconciliationRecord x) => new(
        x.Id,
        x.CompanyId,
        x.ReconciliationFolio,
        x.VendorId,
        x.VendorName,
        x.PeriodStartDateUtc,
        x.PeriodEndDateUtc,
        x.TotalVouchersCount,
        x.TotalInvoicedLiters,
        x.TotalVoucherLiters,
        x.LitersDiscrepancy,
        x.TotalInvoicedAmount,
        x.TotalVoucherAmount,
        x.AmountDiscrepancy,
        x.ReconciliationStatus,
        x.ResolutionNotes,
        x.CreatedAtUtc);
}
