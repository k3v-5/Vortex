using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<PettyCashDeliveryConfirmationSummaryLegacyDto>> QueryPettyCashConfirmationsLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? pettyCashBoxName = null,
        string? userFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PettyCashDeliveryConfirmationSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMovimientoCajaChicaConfirma.aspx.cs defaults range to [Today.AddDays(-30), Today].
        var winStart = (startDateUtc ?? DateTime.UtcNow.Date.AddDays(-30)).Date;
        var winEnd = (endDateUtc ?? DateTime.UtcNow.Date).Date;
        if (winStart > winEnd)
            return Result<PettyCashDeliveryConfirmationSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _context.PettyCashDeliveryConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.MovementDateUtc.Date >= winStart && x.MovementDateUtc.Date <= winEnd);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.DeliveryStatus == st);
        }

        if (!string.IsNullOrWhiteSpace(pettyCashBoxName))
            query = query.Where(x => x.PettyCashBoxName.Contains(pettyCashBoxName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(userFilter))
            query = query.Where(x => x.BeneficiaryName.Contains(userFilter.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.MovementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var dtos = rows.Select(MapDeliveryConfirmDto).ToList();
        return Result<PettyCashDeliveryConfirmationSummaryLegacyDto>.Success(
            new PettyCashDeliveryConfirmationSummaryLegacyDto(winStart, winEnd, dtos.Sum(d => d.Amount), dtos));
    }

    public async Task<Result<PettyCashDeliveryConfirmationLegacyDto>> SavePettyCashConfirmationLegacyAsync(
        SavePettyCashDeliveryConfirmationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePettyCashDeliveryConfirmationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashDeliveryConfirmationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.MovementFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var movDate = (request.MovementDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _context.PettyCashDeliveryConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.MovementFolio == folio, ct);

        if (entity == null)
        {
            entity = new PettyCashDeliveryConfirmationRecord
            {
                CompanyId = request.CompanyId,
                MovementFolio = folio,
                PettyCashBoxName = request.PettyCashBoxName.Trim(),
                BeneficiaryName = request.BeneficiaryName.Trim(),
                ConceptName = request.ConceptName.Trim(),
                Amount = request.Amount,
                MovementDateUtc = movDate,
                DeliveryStatus = string.IsNullOrWhiteSpace(request.DeliveryStatus) ? "AUTORIZADO" : request.DeliveryStatus.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashDeliveryConfirmationRecords.Add(entity);
        }
        else
        {
            if (entity.DeliveryStatus == "ENTREGADO")
                return Result<PettyCashDeliveryConfirmationLegacyDto>.Failure("Un movimiento entregado no puede modificarse.", "ALREADY_DELIVERED");

            entity.PettyCashBoxName = request.PettyCashBoxName.Trim();
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.ConceptName = request.ConceptName.Trim();
            entity.Amount = request.Amount;
            entity.MovementDateUtc = movDate;
            entity.DeliveryStatus = string.IsNullOrWhiteSpace(request.DeliveryStatus) ? entity.DeliveryStatus : request.DeliveryStatus.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashDeliveryConfirmationLegacyDto>.Success(MapDeliveryConfirmDto(entity));
    }

    public async Task<Result<PettyCashDeliveryConfirmationLegacyDto>> DecidePettyCashDeliveryLegacyAsync(
        DecidePettyCashDeliveryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RecordId <= 0)
            return Result<PettyCashDeliveryConfirmationLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.PettyCashDeliveryConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RecordId, ct);
        if (entity == null)
            return Result<PettyCashDeliveryConfirmationLegacyDto>.Failure("No se encontró el movimiento de confirmación de caja chica.", "NOT_FOUND");

        // Legacy brwMovimientoCajaChicaConfirma.aspx.cs hides accept/reject once DeliveryStatus == "ENTREGADO".
        if (entity.DeliveryStatus == "ENTREGADO")
            return Result<PettyCashDeliveryConfirmationLegacyDto>.Failure("El movimiento ya fue entregado y no admite cambios.", "ALREADY_DELIVERED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        entity.DeliveryStatus = request.Deliver ? "ENTREGADO" : "RECHAZADO";
        entity.ConfirmedBy = actor;
        entity.ConfirmedAtUtc = now;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashDeliveryConfirmationLegacyDto>.Success(MapDeliveryConfirmDto(entity));
    }

    private static PettyCashDeliveryConfirmationLegacyDto MapDeliveryConfirmDto(PettyCashDeliveryConfirmationRecord e) =>
        new(
            e.Id, e.CompanyId, e.MovementFolio, e.PettyCashBoxName, e.BeneficiaryName, e.ConceptName,
            e.Amount, e.MovementDateUtc, e.DeliveryStatus, e.ConfirmedBy, e.ConfirmedAtUtc,
            e.DeliveryStatus != "ENTREGADO");
}
