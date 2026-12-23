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

public partial class FleetMasterService
{
    public async Task<Result<List<ChecklistInspectionSummaryLegacyDto>>> QueryChecklistInspectionSummariesLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? verdict = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ChecklistInspectionSummaryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ChecklistInspectionSummaryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(verdict) && !string.Equals(verdict, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.OverallVerdict == verdict.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.InspectionDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<ChecklistInspectionSummaryLegacyDto>>.Success(rows.Select(MapChecklistDto).ToList());
    }

    public async Task<Result<ChecklistInspectionSummaryLegacyDto>> UpsertChecklistInspectionSummaryLegacyAsync(
        UpsertChecklistInspectionSummaryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertChecklistInspectionSummaryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ChecklistInspectionSummaryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        ChecklistInspectionSummaryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.ChecklistInspectionSummaryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<ChecklistInspectionSummaryLegacyDto>.Failure($"Inspección checklist #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new ChecklistInspectionSummaryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.ChecklistInspectionSummaryRecords.Add(entity);
        }

        entity.InspectionFolio = request.InspectionFolio.Trim();
        entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.InspectorName = request.InspectorName.Trim();
        entity.InspectionDateUtc = request.InspectionDateUtc;
        entity.PassedItemsCount = request.PassedItemsCount;
        entity.FailedItemsCount = request.FailedItemsCount;
        entity.OverallVerdict = request.FailedItemsCount >= 3 ? "RECHAZADO" : (request.FailedItemsCount > 0 ? "CONDICIONADO" : "APROBADO");
        entity.Observations = request.Observations.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<ChecklistInspectionSummaryLegacyDto>.Success(MapChecklistDto(entity));
    }

    public async Task<Result<List<PreTripInspectionFollowUpOrderLegacyDto>>> QueryPreTripInspectionFollowUpOrdersLegacyAsync(
        int companyId,
        string? economicNumber = null,
        string? orderStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PreTripInspectionFollowUpOrderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.PreTripInspectionFollowUpOrderRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(economicNumber))
            query = query.Where(x => x.EconomicNumber.Contains(economicNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(orderStatus))
            query = query.Where(x => x.OrderStatus == orderStatus.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PreTripInspectionFollowUpOrderLegacyDto>>.Success(rows.Select(MapPreTripFollowUpDto).ToList());
    }

    public async Task<Result<PreTripInspectionFollowUpOrderLegacyDto>> UpsertPreTripInspectionFollowUpLegacyAsync(
        UpsertPreTripInspectionFollowUpLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPreTripInspectionFollowUpLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PreTripInspectionFollowUpOrderLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        PreTripInspectionFollowUpOrderRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.PreTripInspectionFollowUpOrderRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<PreTripInspectionFollowUpOrderLegacyDto>.Failure($"Seguimiento previo al viaje #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new PreTripInspectionFollowUpOrderRecord
            {
                CompanyId = request.CompanyId,
                WorkshopId = 15,
                OrderType = "MIXTA",
                OrderStatus = "PENDIENTE",
                TaskDisablingStatus = 1,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.PreTripInspectionFollowUpOrderRecords.Add(entity);
        }

        entity.InspectionId = request.InspectionId;
        entity.EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant();
        entity.UnitId = request.UnitId;
        entity.OperatorId = request.OperatorId;
        entity.SelectedConceptHeaders = request.SelectedConceptHeaders.Trim();
        entity.Comments = string.IsNullOrWhiteSpace(request.Comments) ? "Desde Inspecciones" : request.Comments.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<PreTripInspectionFollowUpOrderLegacyDto>.Success(MapPreTripFollowUpDto(entity));
    }

    public async Task<Result<PreTripInspectionFollowUpOrderLegacyDto>> GeneratePreTripMaintenanceOrderLegacyAsync(
        GeneratePreTripMaintenanceOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.FollowUpRecordId <= 0)
            return Result<PreTripInspectionFollowUpOrderLegacyDto>.Failure("CompanyId y FollowUpRecordId son obligatorios.", "VALIDATION_ERROR");

        var concepts = (request.ConceptHeaders ?? [])
            .Select(c => c.Trim())
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .ToList();

        if (concepts.Count == 0)
            return Result<PreTripInspectionFollowUpOrderLegacyDto>.Failure("No se creo la orden de mtto ya que no existen actividades de inspección", "NO_INSPECTION_ACTIVITIES");

        var entity = await _context.PreTripInspectionFollowUpOrderRecords
            .FirstOrDefaultAsync(x => x.Id == request.FollowUpRecordId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<PreTripInspectionFollowUpOrderLegacyDto>.Failure($"Seguimiento previo al viaje #{request.FollowUpRecordId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.SelectedConceptHeaders = string.Join('|', concepts);
        entity.WorkshopId = 15;
        entity.OrderType = "MIXTA";
        entity.OrderStatus = "ABIERTA";
        entity.Comments = "Desde Inspecciones";
        entity.GeneratedMaintenanceOrderFolio = $"OM-PV-{entity.CompanyId}-{entity.Id:D5}";
        entity.TaskDisablingStatus = 2;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PreTripInspectionFollowUpOrderLegacyDto>.Success(MapPreTripFollowUpDto(entity));
    }

    private static ChecklistInspectionSummaryLegacyDto MapChecklistDto(ChecklistInspectionSummaryRecord x) => new(
        x.Id, x.CompanyId, x.InspectionFolio, x.UnitNumber, x.OperatorName, x.InspectorName,
        x.InspectionDateUtc, x.PassedItemsCount, x.FailedItemsCount, x.OverallVerdict, x.Observations);

    private static PreTripInspectionFollowUpOrderLegacyDto MapPreTripFollowUpDto(PreTripInspectionFollowUpOrderRecord x) => new(
        x.Id, x.CompanyId, x.InspectionId, x.EconomicNumber, x.UnitId, x.OperatorId, x.WorkshopId,
        x.OrderType, x.SelectedConceptHeaders, x.GeneratedMaintenanceOrderFolio, x.OrderStatus,
        x.TaskDisablingStatus, x.Comments);
}
