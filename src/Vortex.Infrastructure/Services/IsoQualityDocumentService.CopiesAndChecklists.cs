using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityDocumentService
{
    public async Task<Result<IReadOnlyList<IsoUncontrolledCopyDto>>> GetUncontrolledCopiesAsync(
        int? companyId = null, int? isoDocumentId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.IsoUncontrolledCopyLogs.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(c => c.CompanyId == companyId.Value);

            if (isoDocumentId.HasValue && isoDocumentId.Value > 0)
                query = query.Where(c => c.IsoDocumentId == isoDocumentId.Value);

            var list = await query
                .OrderByDescending(c => c.IssueDate)
                .Select(c => new IsoUncontrolledCopyDto(
                    c.Id, c.CompanyId, c.IsoDocumentId, c.DocumentCode, c.DocumentTitle, c.RequesterName,
                    c.DepartmentName, c.PurposeReason, c.IssueDate, c.WatermarkText, c.CopiesIssued,
                    c.AuthorizedBy, c.DigitalSignatureHash, c.Status))
                .ToListAsync(ct);

            return Result<IReadOnlyList<IsoUncontrolledCopyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<IsoUncontrolledCopyDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IsoUncontrolledCopyDto>> IssueUncontrolledCopyAsync(
        IssueUncontrolledCopyRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var doc = await _db.IsoQualityDocuments.AsNoTracking().FirstOrDefaultAsync(d => d.Id == request.IsoDocumentId, ct);
            if (doc == null) return Result<IsoUncontrolledCopyDto>.Failure("Documento ISO no encontrado.");

            var policy = GetPolicy(companyId);
            var hash = policy.ComputeDocumentIntegrityHash($"{companyId}|{doc.DocumentCode}|COPIA_NO_CONTROLADA|{request.RequesterName}|{DateTime.UtcNow:O}");

            var copy = new IsoUncontrolledCopyLog
            {
                CompanyId = companyId,
                IsoDocumentId = doc.Id,
                DocumentCode = doc.DocumentCode,
                DocumentTitle = doc.Title,
                RequesterName = request.RequesterName,
                DepartmentName = request.DepartmentName,
                PurposeReason = request.PurposeReason,
                IssueDate = DateTime.UtcNow,
                WatermarkText = $"COPIA NO CONTROLADA - EMISIÓN: {DateTime.UtcNow:yyyy-MM-dd} - SOLICITÓ: {request.RequesterName}",
                CopiesIssued = request.CopiesIssued,
                AuthorizedBy = request.AuthorizedBy,
                DigitalSignatureHash = hash,
                Status = "Emitida",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.IsoUncontrolledCopyLogs.Add(copy);

            var audit = new IsoQualityAuditLog
            {
                CompanyId = companyId,
                ActionType = "COPIA_NO_CONTROLADA",
                EntityName = nameof(IsoUncontrolledCopyLog),
                EntityKey = doc.DocumentCode,
                PerformedBy = user,
                DetailsJson = JsonSerializer.Serialize(new { doc.DocumentCode, request.RequesterName, request.CopiesIssued, hash }),
                IntegrityHash = hash
            };
            _db.IsoQualityAuditLogs.Add(audit);

            await _db.SaveChangesAsync(ct);

            var dto = new IsoUncontrolledCopyDto(
                copy.Id, copy.CompanyId, copy.IsoDocumentId, copy.DocumentCode, copy.DocumentTitle, copy.RequesterName,
                copy.DepartmentName, copy.PurposeReason, copy.IssueDate, copy.WatermarkText, copy.CopiesIssued,
                copy.AuthorizedBy, copy.DigitalSignatureHash, copy.Status);

            return Result<IsoUncontrolledCopyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<IsoUncontrolledCopyDto>.Failure($"Error emitiendo copia no controlada: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<PersonnelChecklistDto>>> GetPersonnelChecklistsAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.PersonnelDocumentChecklists.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(c => c.CompanyId == companyId.Value);

            var list = await query
                .OrderBy(c => c.ChecklistCode)
                .Select(c => new PersonnelChecklistDto(
                    c.Id, c.CompanyId, c.ChecklistCode, c.ChecklistName, c.TargetJobRole, c.Description,
                    c.IsMandatoryForHire, c.IsMandatoryForDispatch, c.Status,
                    _db.PersonnelChecklistSections.Count(s => s.ChecklistId == c.Id),
                    0
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<PersonnelChecklistDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<PersonnelChecklistDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<PersonnelChecklistDto>> CreatePersonnelChecklistAsync(
        CreatePersonnelChecklistRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var c = new PersonnelDocumentChecklist
            {
                CompanyId = companyId,
                ChecklistCode = request.ChecklistCode,
                ChecklistName = request.ChecklistName,
                TargetJobRole = request.TargetJobRole,
                Description = request.Description,
                IsMandatoryForHire = request.IsMandatoryForHire,
                IsMandatoryForDispatch = request.IsMandatoryForDispatch,
                Status = "Activo",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.PersonnelDocumentChecklists.Add(c);
            await _db.SaveChangesAsync(ct);

            var dto = new PersonnelChecklistDto(
                c.Id, c.CompanyId, c.ChecklistCode, c.ChecklistName, c.TargetJobRole, c.Description,
                c.IsMandatoryForHire, c.IsMandatoryForDispatch, c.Status, 0, 0);

            return Result<PersonnelChecklistDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<PersonnelChecklistDto>.Failure($"Error al crear checklist: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<PersonnelChecklistItemDto>>> GetPersonnelChecklistItemsAsync(
        int? companyId = null, int? sectionId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.PersonnelChecklistItems.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(i => i.CompanyId == companyId.Value);

            if (sectionId.HasValue && sectionId.Value > 0)
                query = query.Where(i => i.SectionId == sectionId.Value);

            var list = await (from item in query
                              join sec in _db.PersonnelChecklistSections on item.SectionId equals sec.Id into secJoin
                              from sec in secJoin.DefaultIfEmpty()
                              orderby item.ItemCode
                              select new PersonnelChecklistItemDto(
                                  item.Id,
                                  item.CompanyId,
                                  item.SectionId,
                                  sec != null ? sec.SectionName : "General",
                                  item.ItemCode,
                                  item.RequirementName,
                                  item.IsMandatory,
                                  item.RequiresExpirationDate,
                                  item.ValidityPeriodMonths,
                                  item.AlertThresholdDays,
                                  item.AppliesToCategory,
                                  item.Status
                              )).ToListAsync(ct);

            return Result<IReadOnlyList<PersonnelChecklistItemDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<PersonnelChecklistItemDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<PersonnelChecklistItemDto>> CreatePersonnelItemAsync(
        CreatePersonnelItemRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = GetPolicy(companyId);
            var threshold = policy.GetPersonnelAlertThresholdDays(request.ItemCode);

            var item = new PersonnelChecklistItem
            {
                CompanyId = companyId,
                SectionId = request.SectionId,
                ItemCode = request.ItemCode,
                RequirementName = request.RequirementName,
                IsMandatory = request.IsMandatory,
                RequiresExpirationDate = request.RequiresExpirationDate,
                ValidityPeriodMonths = request.ValidityPeriodMonths,
                AlertThresholdDays = threshold,
                AppliesToCategory = request.AppliesToCategory,
                Status = "Activo",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.PersonnelChecklistItems.Add(item);
            await _db.SaveChangesAsync(ct);

            var secName = (await _db.PersonnelChecklistSections.FindAsync(new object[] { request.SectionId }, ct))?.SectionName ?? "General";

            var dto = new PersonnelChecklistItemDto(
                item.Id, item.CompanyId, item.SectionId, secName, item.ItemCode, item.RequirementName,
                item.IsMandatory, item.RequiresExpirationDate, item.ValidityPeriodMonths, item.AlertThresholdDays,
                item.AppliesToCategory, item.Status);

            return Result<PersonnelChecklistItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<PersonnelChecklistItemDto>.Failure($"Error al crear requisito: {ex.Message}");
        }
    }
}
