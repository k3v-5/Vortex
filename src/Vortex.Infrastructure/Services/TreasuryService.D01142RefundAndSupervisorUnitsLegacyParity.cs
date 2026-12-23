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
    private async Task<bool> IsApplicationDateInClosedPeriodAsync(
        int companyId,
        DateTime targetDateUtc,
        CancellationToken ct)
    {
        var periodClosed = await _context.AccountingPeriods
            .AsNoTracking()
            .AnyAsync(p => p.CompanyId == companyId
                        && p.StartDateUtc <= targetDateUtc
                        && p.EndDateUtc >= targetDateUtc
                        && p.Status == "CERRADO", ct);
        if (periodClosed)
            return true;

        return await _context.AccountingPeriodControls
            .AsNoTracking()
            .AnyAsync(c => c.CompanyId == companyId
                        && !c.IsDeleted
                        && c.FiscalYear == targetDateUtc.Year
                        && c.FiscalMonth == targetDateUtc.Month
                        && c.Status == "Cerrado", ct);
    }

    public async Task<Result<List<CreditNotePayableApplicationLegacyDto>>> BrowseCreditNotePayableApplicationsLegacyAsync(
        CreditNotePayableFilterRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var query = _context.CreditNotePayableApplicationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (request.CreditNoteId.HasValue && request.CreditNoteId.Value > 0)
            query = query.Where(x => x.CreditNoteId == request.CreditNoteId.Value);

        if (request.SupplierId.HasValue && request.SupplierId.Value > 0)
            query = query.Where(x => x.SupplierId == request.SupplierId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status) && request.Status != "TODOS")
            query = query.Where(x => x.Status == request.Status);

        var items = await query
            .OrderByDescending(x => x.ApplicationDateUtc)
            .ThenByDescending(x => x.Id)
            .Take(200)
            .Select(x => MapCreditNoteApplicationDto(x))
            .ToListAsync(ct);

        return Result<List<CreditNotePayableApplicationLegacyDto>>.Success(items);
    }

    public async Task<Result<CreditNotePayableAgingSummaryDto>> GetCreditNotePayableAgingSummaryLegacyAsync(
        int companyId,
        int creditNoteId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveD01142CompanyId(companyId);
        var creditNote = await _context.VendorCreditNoteLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == resolvedCompanyId && x.Id == creditNoteId && !x.IsDeleted, ct);

        if (creditNote == null)
            return Result<CreditNotePayableAgingSummaryDto>.Failure("Nota de crédito de proveedor no encontrada.");

        var usedAmount = await _context.CreditNotePayableApplicationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == resolvedCompanyId && x.CreditNoteId == creditNoteId && !x.IsDeleted && x.Status == "APLICADO")
            .SumAsync(x => x.AppliedAmount, ct);

        var openInvoices = await _context.VendorInvoices
            .AsNoTracking()
            .Where(x => x.CompanyId == resolvedCompanyId && x.VendorId == creditNote.SupplierId && !x.IsDeleted && x.CurrentBalance > 0m)
            .Select(x => new { x.DueDateUtc, x.CurrentBalance })
            .ToListAsync(ct);

        var today = DateTime.UtcNow.Date;
        var vigentes = openInvoices.Where(i => i.DueDateUtc.Date >= today).ToList();
        var vencidas = openInvoices.Where(i => i.DueDateUtc.Date < today).ToList();

        return Result<CreditNotePayableAgingSummaryDto>.Success(new CreditNotePayableAgingSummaryDto(
            vigentes.Count,
            vigentes.Sum(i => i.CurrentBalance),
            vencidas.Count,
            vencidas.Sum(i => i.CurrentBalance),
            Math.Max(0m, creditNote.TotalAmount - usedAmount)));
    }

    public async Task<Result<CreditNotePayableApplicationLegacyDto>> ApplyCreditNoteToPayableInvoiceLegacyAsync(
        ApplyCreditNoteToPayableInvoiceRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        if (await IsApplicationDateInClosedPeriodAsync(companyId, request.ApplicationDateUtc, ct))
            return Result<CreditNotePayableApplicationLegacyDto>.Failure("El periodo de Fecha de Aplicación está cerrado, no es posible registrar Aplicación.");

        var creditNote = await _context.VendorCreditNoteLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.CreditNoteId && !x.IsDeleted, ct);
        if (creditNote == null)
            return Result<CreditNotePayableApplicationLegacyDto>.Failure("Nota de crédito no encontrada.");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.PayableInvoiceId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<CreditNotePayableApplicationLegacyDto>.Failure("Factura de proveedor (CxP) no encontrada.");

        var usedCreditAmount = await _context.CreditNotePayableApplicationRecords
            .Where(x => x.CompanyId == companyId && x.CreditNoteId == creditNote.Id && !x.IsDeleted && x.Status == "APLICADO")
            .SumAsync(x => x.AppliedAmount, ct);

        var ncAvailable = creditNote.TotalAmount - usedCreditAmount;
        if (request.AppliedAmount > ncAvailable)
            return Result<CreditNotePayableApplicationLegacyDto>.Failure("El pago supera el saldo disponible de la nota de crédito.");

        if (request.AppliedAmount > invoice.CurrentBalance)
            return Result<CreditNotePayableApplicationLegacyDto>.Failure("El pago es mayor al saldo");

        var agingBucket = invoice.DueDateUtc.Date < request.ApplicationDateUtc.Date ? "VENCIDA" : "VIGENTE";
        var ncBalanceAfter = ncAvailable - request.AppliedAmount;
        var invBalanceBefore = invoice.CurrentBalance;
        var invBalanceAfter = invBalanceBefore - request.AppliedAmount;

        var record = new CreditNotePayableApplicationRecord
        {
            CompanyId = companyId,
            CreditNoteId = creditNote.Id,
            CreditNoteFolio = string.IsNullOrWhiteSpace(request.CreditNoteFolio) ? creditNote.Folio : request.CreditNoteFolio.Trim(),
            SupplierId = request.SupplierId,
            SupplierName = request.SupplierName.Trim(),
            PayableInvoiceId = invoice.Id,
            PayableInvoiceFolio = string.IsNullOrWhiteSpace(request.PayableInvoiceFolio) ? invoice.Folio : request.PayableInvoiceFolio.Trim(),
            InvoiceDueDateUtc = invoice.DueDateUtc,
            ApplicationDateUtc = request.ApplicationDateUtc,
            AppliedAmount = request.AppliedAmount,
            CreditNoteBalanceBefore = ncAvailable,
            CreditNoteBalanceAfter = ncBalanceAfter,
            InvoiceBalanceBefore = invBalanceBefore,
            InvoiceBalanceAfter = invBalanceAfter,
            AgingBucket = agingBucket,
            SpeiTrackingReference = string.IsNullOrWhiteSpace(request.SpeiTrackingReference) ? null : request.SpeiTrackingReference.Trim(),
            Status = "APLICADO",
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        invoice.CurrentBalance = invBalanceAfter;
        invoice.Status = invBalanceAfter == 0m ? "PAGADA_TOTAL" : "PAGADA_PARCIAL";
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = request.User.Trim();

        _context.CreditNotePayableApplicationRecords.Add(record);
        await _context.SaveChangesAsync(ct);

        return Result<CreditNotePayableApplicationLegacyDto>.Success(MapCreditNoteApplicationDto(record));
    }

    public async Task<Result<bool>> DeleteCreditNotePayableApplicationLegacyAsync(
        DeleteCreditNotePayableApplicationRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        if (await IsApplicationDateInClosedPeriodAsync(companyId, request.ReversalDateUtc, ct))
            return Result<bool>.Failure("El periodo de reversión está cerrado, no es posible eliminar Aplicación.");

        var record = await _context.CreditNotePayableApplicationRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.ApplicationId && !x.IsDeleted && x.Status == "APLICADO", ct);

        if (record == null)
            return Result<bool>.Failure("Aplicación de nota de crédito no encontrada.");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == record.PayableInvoiceId && !x.IsDeleted, ct);
        if (invoice != null)
        {
            invoice.CurrentBalance += record.AppliedAmount;
            invoice.Status = invoice.CurrentBalance >= invoice.TotalAmount ? "RECIBIDA" : "PAGADA_PARCIAL";
            invoice.UpdatedAtUtc = DateTime.UtcNow;
            invoice.UpdatedBy = request.User.Trim();
        }

        record.Status = "ELIMINADO";
        record.IsDeleted = true;
        record.DeletedAtUtc = DateTime.UtcNow;
        record.DeletedBy = request.User.Trim();
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<SupervisorUniverseTractorDto>>> GetSupervisorUnassignedTractorsLegacyAsync(
        SupervisorUnitsUniverseFilterRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var assignedUnitIds = await _context.SupervisorUnitCellAssignmentRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.SupervisorId == request.SupervisorId && !x.IsDeleted && x.Status == "ASIGNADA")
            .Select(x => x.UnitId)
            .ToListAsync(ct);

        var query = _context.Units
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && !u.IsDeleted && !assignedUnitIds.Contains(u.Id));

        if (!string.IsNullOrWhiteSpace(request.EconomicNumber))
        {
            var eco = request.EconomicNumber.Trim();
            query = query.Where(u => u.EconomicNumber.Contains(eco));
        }

        if (!string.IsNullOrWhiteSpace(request.Plate))
        {
            var plate = request.Plate.Trim();
            query = query.Where(u => u.Plate.Contains(plate));
        }

        if (!string.IsNullOrWhiteSpace(request.UnitType))
            query = query.Where(u => u.UnitType == request.UnitType);

        var items = await query
            .OrderBy(u => u.EconomicNumber)
            .Take(200)
            .Select(u => new SupervisorUniverseTractorDto(u.Id, u.CompanyId, u.EconomicNumber, u.Plate, u.UnitType, u.Status))
            .ToListAsync(ct);

        return Result<List<SupervisorUniverseTractorDto>>.Success(items);
    }

    public async Task<Result<List<SupervisorCellTractorLegacyDto>>> GetSupervisorAssignedTractorsLegacyAsync(
        int companyId,
        int supervisorId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveD01142CompanyId(companyId);
        var items = await _context.SupervisorUnitCellAssignmentRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == resolvedCompanyId && x.SupervisorId == supervisorId && !x.IsDeleted && x.Status == "ASIGNADA")
            .OrderBy(x => x.EconomicNumber)
            .Select(x => MapSupervisorTractorDto(x))
            .ToListAsync(ct);

        return Result<List<SupervisorCellTractorLegacyDto>>.Success(items);
    }

    public async Task<Result<SupervisorCellTractorLegacyDto>> AssignTractorToSupervisorCellLegacyAsync(
        AssignSupervisorTractorCellRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var exists = await _context.SupervisorUnitCellAssignmentRecords
            .AnyAsync(x => x.CompanyId == companyId
                        && x.SupervisorId == request.SupervisorId
                        && x.UnitId == request.UnitId
                        && !x.IsDeleted
                        && x.Status == "ASIGNADA", ct);

        if (exists)
            return Result<SupervisorCellTractorLegacyDto>.Failure("Esta Unidad ya forma parte de este Supervisor.");

        var entity = new SupervisorUnitCellAssignmentRecord
        {
            CompanyId = companyId,
            SupervisorId = request.SupervisorId,
            SupervisorName = request.SupervisorName.Trim(),
            CellCode = request.CellCode.Trim(),
            UnitId = request.UnitId,
            EconomicNumber = request.EconomicNumber.Trim(),
            TractorPlate = request.TractorPlate.Trim(),
            FleetSegment = string.IsNullOrWhiteSpace(request.FleetSegment) ? "TRACTOCAMION" : request.FleetSegment.Trim(),
            AssignmentDateUtc = DateTime.UtcNow,
            Status = "ASIGNADA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _context.SupervisorUnitCellAssignmentRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<SupervisorCellTractorLegacyDto>.Success(MapSupervisorTractorDto(entity));
    }

    public async Task<Result<bool>> RemoveTractorFromSupervisorCellLegacyAsync(
        RemoveSupervisorTractorCellRequest request,
        CancellationToken ct = default)
    {
        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var record = await _context.SupervisorUnitCellAssignmentRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.AssignmentId && !x.IsDeleted && x.Status == "ASIGNADA", ct);

        if (record == null)
            return Result<bool>.Failure("Asignación de unidad a supervisor no encontrada.");

        record.Status = "RETIRADA";
        record.IsDeleted = true;
        record.DeletedAtUtc = DateTime.UtcNow;
        record.DeletedBy = request.User.Trim();
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static CreditNotePayableApplicationLegacyDto MapCreditNoteApplicationDto(CreditNotePayableApplicationRecord x) => new(
        x.Id,
        x.CompanyId,
        x.CreditNoteId,
        x.CreditNoteFolio,
        x.SupplierId,
        x.SupplierName,
        x.PayableInvoiceId,
        x.PayableInvoiceFolio,
        x.InvoiceDueDateUtc,
        x.ApplicationDateUtc,
        x.AppliedAmount,
        x.CreditNoteBalanceBefore,
        x.CreditNoteBalanceAfter,
        x.InvoiceBalanceBefore,
        x.InvoiceBalanceAfter,
        x.AgingBucket,
        x.SpeiTrackingReference ?? string.Empty,
        x.Status,
        x.Notes ?? string.Empty);

    private static SupervisorCellTractorLegacyDto MapSupervisorTractorDto(SupervisorUnitCellAssignmentRecord x) => new(
        x.Id,
        x.CompanyId,
        x.SupervisorId,
        x.SupervisorName,
        x.CellCode,
        x.UnitId,
        x.EconomicNumber,
        x.TractorPlate,
        x.FleetSegment,
        x.AssignmentDateUtc,
        x.Status);
}
