using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<PettyCashVoucherSummaryLegacyDto>> QueryPettyCashVouchersLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? pettyCashBoxName = null,
        string? userFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PettyCashVoucherSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var win = ResolvePettyCashWindow(startDateUtc, endDateUtc);
        if (!win.IsSuccess)
            return Result<PettyCashVoucherSummaryLegacyDto>.Failure(win.Error!, win.ErrorCode);

        var query = _context.PettyCashVoucherClearanceRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.MovementDateUtc.Date >= win.Value.Start && x.MovementDateUtc.Date <= win.Value.End);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(pettyCashBoxName))
            query = query.Where(x => x.PettyCashBoxName.Contains(pettyCashBoxName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(userFilter))
            query = query.Where(x => x.ApplicantName.Contains(userFilter.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.MovementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var dtos = rows.Select(MapVoucherDto).ToList();

        // Legacy brwMovimientoCajaChicaComprobante.aspx.cs gvDatos_RowDataBound aggregates TotVale, TotComprobado, TotSaldo, TotReposicion.
        var totalReq = dtos.Sum(d => d.RequestedAmount);
        var totalVer = dtos.Sum(d => d.VerifiedAmount);
        var totalBal = dtos.Sum(d => d.PendingBalance);
        var totalVales = dtos.Where(d => d.DeliveryDateUtc.HasValue).Sum(d => d.RequestedAmount);
        var totalRep = dtos.Where(d => d.ReplenishmentDateUtc.HasValue).Sum(d => d.RequestedAmount);

        return Result<PettyCashVoucherSummaryLegacyDto>.Success(
            new PettyCashVoucherSummaryLegacyDto(
                win.Value.Start, win.Value.End, totalReq, totalVer, totalBal, totalVales, totalRep, dtos));
    }

    public async Task<Result<PettyCashVoucherClearanceLegacyDto>> SavePettyCashVoucherClearanceLegacyAsync(
        SavePettyCashVoucherClearanceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePettyCashVoucherClearanceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashVoucherClearanceLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.MovementFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var movDate = (request.MovementDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _context.PettyCashVoucherClearanceRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.MovementFolio == folio, ct);

        if (entity == null)
        {
            entity = new PettyCashVoucherClearanceRecord
            {
                CompanyId = request.CompanyId,
                MovementFolio = folio,
                PettyCashBoxId = request.PettyCashBoxId,
                PettyCashBoxName = request.PettyCashBoxName.Trim(),
                ApplicantName = request.ApplicantName.Trim(),
                ConceptName = request.ConceptName.Trim(),
                RequestedAmount = request.RequestedAmount,
                VerifiedAmount = request.VerifiedAmount,
                MovementDateUtc = movDate,
                DeliveryDateUtc = request.DeliveryDateUtc,
                ReplenishmentDateUtc = request.ReplenishmentDateUtc,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "AUTORIZADO" : request.Status.Trim().ToUpperInvariant(),
                PolicyNumber = request.PolicyNumber.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashVoucherClearanceRecords.Add(entity);
        }
        else
        {
            entity.PettyCashBoxId = request.PettyCashBoxId;
            entity.PettyCashBoxName = request.PettyCashBoxName.Trim();
            entity.ApplicantName = request.ApplicantName.Trim();
            entity.ConceptName = request.ConceptName.Trim();
            entity.RequestedAmount = request.RequestedAmount;
            entity.VerifiedAmount = request.VerifiedAmount;
            entity.MovementDateUtc = movDate;
            entity.DeliveryDateUtc = request.DeliveryDateUtc;
            entity.ReplenishmentDateUtc = request.ReplenishmentDateUtc;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim().ToUpperInvariant();
            entity.PolicyNumber = request.PolicyNumber.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashVoucherClearanceLegacyDto>.Success(MapVoucherDto(entity));
    }

    public async Task<Result<PettyCashVoucherClearanceLegacyDto>> ExecutePettyCashClearanceActionLegacyAsync(
        ExecutePettyCashClearanceActionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ExecutePettyCashClearanceActionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashVoucherClearanceLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _context.PettyCashVoucherClearanceRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RecordId, ct);
        if (entity == null)
            return Result<PettyCashVoucherClearanceLegacyDto>.Failure("No se encontró el comprobante de caja chica.", "NOT_FOUND");

        var action = request.ActionName.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        switch (action)
        {
            case "ENTREGAR":
                entity.DeliveryDateUtc ??= now;
                entity.Status = "ENTREGADO";
                entity.ClearanceActionNote = "Saldo entregado";
                break;
            case "TERMINAR":
                entity.Status = "COMPROBADO";
                entity.ClearanceActionNote = "Comprobación terminada";
                break;
            case "DEVOLUCION":
                entity.Status = "DEVUELTO";
                entity.ClearanceActionNote = "Devolución de vale azul registrada";
                break;
            case "DESCONTAR":
                // Legacy brwMovimientoCajaChicaComprobante.aspx.cs CajaChicaAjuste_saldoComprobacion.
                var netBalance = entity.RequestedAmount - entity.VerifiedAmount;
                entity.PayrollAdjustmentType = netBalance > 0m ? "DESCUENTO VIA NOMINA" : "DEPOSITO VIA NOMINA";
                entity.Status = "COMPROBADO";
                entity.ClearanceActionNote = entity.PayrollAdjustmentType;
                break;
            case "DESHACER":
                entity.Status = "PENDIENTE";
                entity.PayrollAdjustmentType = string.Empty;
                entity.ClearanceActionNote = "Comprobación reabierta";
                break;
            case "RECHAZAR":
                entity.Status = "RECHAZADO";
                entity.ClearanceActionNote = "Movimiento rechazado desde seguimiento";
                break;
            case "ELIMINAR_POLIZA":
                entity.PolicyNumber = string.Empty;
                entity.Status = "PENDIENTE";
                entity.ClearanceActionNote = "Póliza regresada/eliminada";
                break;
        }

        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);
        return Result<PettyCashVoucherClearanceLegacyDto>.Success(MapVoucherDto(entity));
    }

    private static PettyCashVoucherClearanceLegacyDto MapVoucherDto(PettyCashVoucherClearanceRecord e) =>
        new(
            e.Id, e.CompanyId, e.MovementFolio, e.PettyCashBoxId, e.PettyCashBoxName, e.ApplicantName, e.ConceptName,
            e.RequestedAmount, e.VerifiedAmount, e.RequestedAmount - e.VerifiedAmount,
            e.MovementDateUtc, e.DeliveryDateUtc, e.ReplenishmentDateUtc,
            e.Status, e.PayrollAdjustmentType, e.PolicyNumber, e.ClearanceActionNote);
}
