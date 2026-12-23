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

public partial class TripInTransitAuditService
{
    public async Task<Result<PrintableTripBitacoraLegacyDto>> GetPrintableTripBitacoraLegacyAsync(
        int companyId,
        int assignmentOrderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || assignmentOrderId <= 0)
            return Result<PrintableTripBitacoraLegacyDto>.Failure("Empresa y orden de asignación son requeridas.", "VALIDATION_ERROR");

        var items = await _dbContext.TripBitacoraPrintableItems
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && i.AssignmentOrderId == assignmentOrderId && !i.IsDeleted)
            .OrderBy(i => i.SequenceOrder)
            .ThenBy(i => i.Id)
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<PrintableTripBitacoraLegacyDto>.Failure("Bitácora de viaje no encontrada.", "NOT_FOUND");

        var header = items[0];
        var legs = items
            .Where(i => string.Equals(i.ItemCategory, "TRAMO", StringComparison.OrdinalIgnoreCase))
            .Select(i => new PrintableBitacoraLegItemLegacyDto(
                i.Id,
                i.SequenceOrder,
                i.RouteOrConcept,
                i.MovementType,
                i.MovementTypeCode,
                i.Kilometers))
            .ToList();

        decimal totalLoadedKm = legs
            .Where(l => string.Equals(l.MovementTypeCode, "CARGADO", StringComparison.OrdinalIgnoreCase))
            .Sum(l => l.Kilometers);

        decimal totalEmptyKm = legs
            .Where(l => !string.Equals(l.MovementTypeCode, "CARGADO", StringComparison.OrdinalIgnoreCase))
            .Sum(l => l.Kilometers);

        var opPerceptions = ProjectConceptItems(items, "PERCEPCION_OPERADOR");
        var opExpenses = ProjectConceptItems(items, "GASTO_OPERADOR");
        var helperPerceptions = ProjectConceptItems(items, "PERCEPCION_AYUDANTE");
        var helperExpenses = ProjectConceptItems(items, "GASTO_AYUDANTE");

        var serviceOrders = items
            .Where(i => string.Equals(i.ItemCategory, "ORDEN_SERVICIO", StringComparison.OrdinalIgnoreCase))
            .Select(i => new PrintableBitacoraServiceOrderLegacyDto(i.Id, i.ServiceOrderCustomer))
            .ToList();

        var dto = new PrintableTripBitacoraLegacyDto(
            assignmentOrderId,
            header.BitacoraFolio,
            header.UnitCode,
            header.OperatorName,
            header.HelperName,
            ShowHelperSection: !string.IsNullOrWhiteSpace(header.HelperName),
            header.TripStartDateUtc,
            header.TripEndDateUtc,
            header.DieselLiters,
            totalLoadedKm,
            totalEmptyKm,
            TotalOperatorPerceptions: opPerceptions.Sum(x => x.Amount),
            TotalOperatorExpenses: opExpenses.Sum(x => x.Amount),
            TotalHelperPerceptions: helperPerceptions.Sum(x => x.Amount),
            TotalHelperExpenses: helperExpenses.Sum(x => x.Amount),
            legs,
            opPerceptions,
            opExpenses,
            helperPerceptions,
            helperExpenses,
            serviceOrders);

        return Result<PrintableTripBitacoraLegacyDto>.Success(dto);
    }

    public async Task<Result<PrintableTripBitacoraLegacyDto>> UpsertPrintableTripBitacoraDataLegacyAsync(
        SavePrintableTripBitacoraLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SavePrintableTripBitacoraLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PrintableTripBitacoraLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();

        var existing = await _dbContext.TripBitacoraPrintableItems
            .Where(i => i.CompanyId == request.CompanyId && i.AssignmentOrderId == request.AssignmentOrderId && !i.IsDeleted)
            .ToListAsync(ct);

        foreach (var old in existing)
        {
            old.IsDeleted = true;
            old.DeletedBy = actor;
            old.DeletedAtUtc = now;
        }

        foreach (var item in request.Items)
        {
            _dbContext.TripBitacoraPrintableItems.Add(new TripBitacoraPrintableItem
            {
                CompanyId = request.CompanyId,
                AssignmentOrderId = request.AssignmentOrderId,
                BitacoraFolio = request.BitacoraFolio.Trim(),
                UnitCode = request.UnitCode.Trim(),
                OperatorName = request.OperatorName.Trim(),
                HelperName = request.HelperName.Trim(),
                TripStartDateUtc = request.TripStartDateUtc,
                TripEndDateUtc = request.TripEndDateUtc,
                DieselLiters = request.DieselLiters,
                ItemCategory = item.ItemCategory.Trim().ToUpperInvariant(),
                SequenceOrder = item.SequenceOrder,
                RouteOrConcept = item.RouteOrConcept.Trim(),
                MovementType = item.MovementType.Trim(),
                MovementTypeCode = item.MovementTypeCode.Trim().ToUpperInvariant(),
                Kilometers = item.Kilometers,
                Amount = item.Amount,
                ItemStatus = string.IsNullOrWhiteSpace(item.ItemStatus) ? "ACTIVO" : item.ItemStatus.Trim().ToUpperInvariant(),
                ServiceOrderCustomer = item.ServiceOrderCustomer.Trim(),
                CreatedBy = actor,
                CreatedAtUtc = now
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetPrintableTripBitacoraLegacyAsync(request.CompanyId, request.AssignmentOrderId, ct);
    }

    private static List<PrintableBitacoraConceptItemLegacyDto> ProjectConceptItems(
        IEnumerable<TripBitacoraPrintableItem> items,
        string category)
    {
        return items
            .Where(i => string.Equals(i.ItemCategory, category, StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(i.ItemStatus, "ELIMINADO", StringComparison.OrdinalIgnoreCase))
            .Select(i => new PrintableBitacoraConceptItemLegacyDto(i.Id, i.RouteOrConcept, i.Amount, i.ItemStatus))
            .ToList();
    }
}
