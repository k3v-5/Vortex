using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<RequisitionDocumentationChecklistDto>> GetRequisitionDocumentationChecklistAsync(
        int requisitionId,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var req = await _dbContext.PersonnelRequisitions
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == requisitionId && r.CompanyId == companyId && !r.IsDeleted, cancellationToken);

        if (req == null)
            return Result<RequisitionDocumentationChecklistDto>.Failure(
                "Se detecto un error al recuperar datos de la requisicion..");

        var evidences = await _dbContext.PersonnelRequisitionDocumentEvidences
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.RequisitionId == requisitionId && !e.IsDeleted)
            .ToListAsync(cancellationToken);

        var itemsById = await _dbContext.RequisitionChecklistItems
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted)
            .ToDictionaryAsync(i => i.Id, cancellationToken);

        var detailStates = evidences.Select(e =>
        {
            itemsById.TryGetValue(e.ChecklistItemId, out var meta);
            return new RequisitionChecklistDetailStateDto(
                meta?.SectionId ?? 0,
                e.ChecklistItemId,
                e.VerificationStatus == "VALIDADO");
        }).ToList();

        var totalCount = detailStates.Count;
        var progress = totalCount == 0
            ? 0m
            : Math.Round(detailStates.Count(d => d.IsCompleted) * 100m / totalCount, 2);

        var candidate = evidences.FirstOrDefault()?.CandidateName ?? string.Empty;

        return Result<RequisitionDocumentationChecklistDto>.Success(
            new RequisitionDocumentationChecklistDto(requisitionId, 0, candidate, progress, detailStates, string.Empty));
    }

    public async Task<Result<RequisitionDocumentationChecklistDto>> SaveRequisitionDocumentationChecklistAsync(
        SaveRequisitionDocumentationChecklistRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var req = await _dbContext.PersonnelRequisitions
            .FirstOrDefaultAsync(r => r.Id == request.RequisitionId && r.CompanyId == companyId && !r.IsDeleted, cancellationToken);

        if (req == null)
            return Result<RequisitionDocumentationChecklistDto>.Failure(
                "Ocurrio un error al momento de Guardar el Registro. Favor de contactar a Soporte.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var employeeName = string.IsNullOrWhiteSpace(request.EmployeeFullName) ? req.RequestedByName : request.EmployeeFullName.Trim();

        var existingEvidences = await _dbContext.PersonnelRequisitionDocumentEvidences
            .Where(e => e.CompanyId == companyId && e.RequisitionId == request.RequisitionId && !e.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var item in request.Items)
        {
            var match = existingEvidences.FirstOrDefault(e => e.ChecklistItemId == item.ChecklistItemId);
            var status = item.IsCompleted ? "VALIDADO" : "PENDIENTE_REVISION";
            var notes = $"EMP:{request.EmployeeId}|SEC:{item.SectionId}";

            if (match != null)
            {
                match.VerificationStatus = status;
                match.CandidateName = employeeName;
                match.VerifiedByName = performer;
                match.VerificationNotes = notes;
                match.UpdatedAtUtc = DateTime.UtcNow;
                match.UpdatedBy = performer;
            }
            else
            {
                _dbContext.PersonnelRequisitionDocumentEvidences.Add(new PersonnelRequisitionDocumentEvidence
                {
                    CompanyId = companyId,
                    RequisitionId = request.RequisitionId,
                    ChecklistItemId = item.ChecklistItemId,
                    CandidateName = employeeName,
                    FileName = $"CHK_ITEM_{item.ChecklistItemId}",
                    FileUrl = $"checklist://requisitions/{request.RequisitionId}/items/{item.ChecklistItemId}",
                    VerificationStatus = status,
                    VerifiedByName = performer,
                    VerificationNotes = notes,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = performer
                });
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var calculatedProgress = request.Items.Count == 0
            ? (request.ProgressPercent ?? 0m)
            : Math.Round(request.Items.Count(i => i.IsCompleted) * 100m / request.Items.Count, 2);

        return Result<RequisitionDocumentationChecklistDto>.Success(
            new RequisitionDocumentationChecklistDto(
                request.RequisitionId,
                request.EmployeeId,
                employeeName,
                calculatedProgress,
                request.Items,
                "Registro guardado."));
    }

    public async Task<Result<string>> DeleteRequisitionDocumentationChecklistAsync(
        int requisitionId,
        string user,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var evidences = await _dbContext.PersonnelRequisitionDocumentEvidences
            .Where(e => e.CompanyId == companyId && e.RequisitionId == requisitionId && !e.IsDeleted)
            .ToListAsync(cancellationToken);

        if (evidences.Count == 0)
            return Result<string>.Failure(
                "¡Error al Eliminar Requisicion de Personal, intente nuevamente o llame a soporte por favor!..");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        foreach (var e in evidences)
        {
            e.IsDeleted = true;
            e.DeletedAtUtc = DateTime.UtcNow;
            e.DeletedBy = performer;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("¡Requisicion de Personal eliminada correctamente!..");
    }
}
