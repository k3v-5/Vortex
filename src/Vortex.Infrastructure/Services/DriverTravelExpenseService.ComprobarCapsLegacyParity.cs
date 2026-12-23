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

public partial class DriverTravelExpenseService
{
    public async Task<Result<IReadOnlyList<ExpenseConceptCapCatalogDto>>> GetExpenseConceptCapsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _context.ExpenseConceptCapCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.ConceptName)
            .Select(x => new ExpenseConceptCapCatalogDto(
                x.Id,
                x.CompanyId,
                x.ConceptCode,
                x.ConceptName,
                x.MaxSingleAmountMxn,
                x.DailyOrPeriodConceptCapMxn,
                x.RequiresTripAssignment,
                x.RequiresOperatorCharge,
                x.AllowsChargeToOperatorToggle,
                x.AllowsArticulatedTeamSplit,
                x.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ExpenseConceptCapCatalogDto>>.Success(items);
    }

    public async Task<Result<ExpenseConceptCapCatalogDto>> SaveExpenseConceptCapLegacyAsync(
        SaveExpenseConceptCapCatalogRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<ExpenseConceptCapCatalogDto>.Failure("Es necesario capturar el nombre del concepto.");

        ExpenseConceptCapCatalogItem entity;
        if (request.Id > 0)
        {
            var existing = await _context.ExpenseConceptCapCatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId, ct);

            if (existing == null)
                return Result<ExpenseConceptCapCatalogDto>.Failure("Concepto de gasto no encontrado.");

            entity = existing;
        }
        else
        {
            entity = new ExpenseConceptCapCatalogItem
            {
                CompanyId = request.CompanyId,
                IsActive = true
            };
            _context.ExpenseConceptCapCatalogItems.Add(entity);
        }

        entity.ConceptCode = string.IsNullOrWhiteSpace(request.ConceptCode)
            ? $"CAP-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
            : request.ConceptCode.Trim().ToUpperInvariant();
        entity.ConceptName = request.ConceptName.Trim().ToUpperInvariant();
        entity.MaxSingleAmountMxn = Math.Round(request.MaxSingleAmountMxn, 2, MidpointRounding.AwayFromZero);
        entity.DailyOrPeriodConceptCapMxn = Math.Round(request.DailyOrPeriodConceptCapMxn, 2, MidpointRounding.AwayFromZero);
        entity.RequiresTripAssignment = request.RequiresTripAssignment;
        entity.RequiresOperatorCharge = request.RequiresOperatorCharge;
        entity.AllowsChargeToOperatorToggle = request.AllowsChargeToOperatorToggle;
        entity.AllowsArticulatedTeamSplit = request.AllowsArticulatedTeamSplit;

        await _context.SaveChangesAsync(ct);

        return Result<ExpenseConceptCapCatalogDto>.Success(new ExpenseConceptCapCatalogDto(
            entity.Id,
            entity.CompanyId,
            entity.ConceptCode,
            entity.ConceptName,
            entity.MaxSingleAmountMxn,
            entity.DailyOrPeriodConceptCapMxn,
            entity.RequiresTripAssignment,
            entity.RequiresOperatorCharge,
            entity.AllowsChargeToOperatorToggle,
            entity.AllowsArticulatedTeamSplit,
            entity.IsActive));
    }

    private async Task<int> ResolveOrCreateAdvanceIdAsync(
        int companyId,
        int requestedAdvanceId,
        int operatorId,
        int? assignmentOrderId,
        string performer,
        CancellationToken ct)
    {
        if (requestedAdvanceId > 0)
        {
            bool exists = await _context.DriverTravelAdvances
                .AnyAsync(a => a.Id == requestedAdvanceId && a.CompanyId == companyId, ct);
            if (exists)
                return requestedAdvanceId;
        }

        var existingAdvanceId = await _context.DriverTravelAdvances
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.OperatorEmployeeId == operatorId)
            .OrderByDescending(a => a.Id)
            .Select(a => a.Id)
            .FirstOrDefaultAsync(ct);

        if (existingAdvanceId > 0)
            return existingAdvanceId;

        var advance = new DriverTravelAdvance
        {
            CompanyId = companyId,
            Folio = $"VIAT-COMP-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            OperatorEmployeeId = operatorId,
            OperatorName = $"OPERADOR {operatorId}",
            UnitEconomicNumber = "N/A",
            AssignmentOrderId = assignmentOrderId,
            Status = DriverAdvanceStatus.DISPERSADO,
            CreatedBy = performer
        };
        _context.DriverTravelAdvances.Add(advance);
        await _context.SaveChangesAsync(ct);
        return advance.Id;
    }

    private static TravelExpenseComplementLegacyDto MapComplementDto(
        TravelExpenseProof proof,
        TravelExpenseProofLegacyExtension ext,
        string conceptName,
        string message) => new(
            proof.Id,
            proof.CompanyId,
            proof.DriverTravelAdvanceId,
            ext.OperatorId,
            proof.ExpenseConceptId ?? 0,
            conceptName,
            ext.AssignmentOrderId,
            ext.TripBitacoraFolio,
            ext.IsWithoutBitacoraAuthorized,
            ext.ChargeToOperator,
            ext.IsArticulatedTeamExpense,
            ext.TeamPartnerOperatorId,
            proof.TotalAmount,
            proof.DocumentFolio,
            proof.Observations ?? string.Empty,
            ext.LegacyStatus,
            ext.PaidAmountMxn,
            ext.PaymentFrequency,
            message);
}
