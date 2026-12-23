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
    public async Task<Result<IReadOnlyList<DigitalAttachmentDto>>> GetAttachmentsAsync(
        string? entityType = null, string? entityId = null, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.DigitalAttachmentRecords.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(a => a.CompanyId == companyId.Value);

            if (!string.IsNullOrWhiteSpace(entityType))
                query = query.Where(a => a.EntityType == entityType);

            if (!string.IsNullOrWhiteSpace(entityId))
                query = query.Where(a => a.EntityId == entityId);

            var list = await query
                .OrderByDescending(a => a.CreatedAtUtc)
                .Select(a => new DigitalAttachmentDto(
                    a.Id, a.CompanyId, a.EntityType, a.EntityId, a.Folio, a.DocumentCategory, a.DocumentTypeName,
                    a.FileName, a.FileExtension, a.FilePath, a.FileSizeBytes, a.EffectiveDate, a.ExpirationDate,
                    a.CoverageType, a.PolicyNumber, a.InsuranceAmount, a.ValidationStatus, a.ValidatedBy,
                    a.ValidationDate, a.Notes, a.FileHashSha256))
                .ToListAsync(ct);

            return Result<IReadOnlyList<DigitalAttachmentDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<DigitalAttachmentDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<DigitalAttachmentDto>> CreateAttachmentAsync(
        CreateDigitalAttachmentRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = GetPolicy(companyId);
            var hash = policy.ComputeDocumentIntegrityHash($"{companyId}|{request.EntityType}|{request.EntityId}|{request.FileName}|{DateTime.UtcNow:O}");

            var att = new DigitalAttachmentRecord
            {
                CompanyId = companyId,
                EntityType = request.EntityType,
                EntityId = request.EntityId,
                Folio = request.Folio,
                DocumentCategory = request.DocumentCategory,
                DocumentTypeName = request.DocumentTypeName,
                FileName = request.FileName,
                FileExtension = request.FileExtension,
                FilePath = $"/vault/attachments/{companyId}/{request.EntityType}_{request.EntityId}_{Guid.NewGuid():N}{request.FileExtension}",
                FileSizeBytes = 2097152,
                EffectiveDate = request.EffectiveDate,
                ExpirationDate = request.ExpirationDate,
                CoverageType = request.CoverageType,
                PolicyNumber = request.PolicyNumber,
                InsuranceAmount = request.InsuranceAmount,
                ValidationStatus = "Pendiente",
                Notes = request.Notes,
                FileHashSha256 = hash,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.DigitalAttachmentRecords.Add(att);

            var audit = new IsoQualityAuditLog
            {
                CompanyId = companyId,
                ActionType = "ADJUNTO",
                EntityName = nameof(DigitalAttachmentRecord),
                EntityKey = $"{request.EntityType}:{request.EntityId}",
                PerformedBy = user,
                DetailsJson = JsonSerializer.Serialize(new { request.EntityType, request.EntityId, request.FileName, hash }),
                IntegrityHash = hash
            };
            _db.IsoQualityAuditLogs.Add(audit);

            await _db.SaveChangesAsync(ct);

            var dto = new DigitalAttachmentDto(
                att.Id, att.CompanyId, att.EntityType, att.EntityId, att.Folio, att.DocumentCategory, att.DocumentTypeName,
                att.FileName, att.FileExtension, att.FilePath, att.FileSizeBytes, att.EffectiveDate, att.ExpirationDate,
                att.CoverageType, att.PolicyNumber, att.InsuranceAmount, att.ValidationStatus, att.ValidatedBy,
                att.ValidationDate, att.Notes, att.FileHashSha256);

            return Result<DigitalAttachmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<DigitalAttachmentDto>.Failure($"Error al adjuntar documento digital: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TripDocumentDto>>> GetTripDocumentsAsync(int? tripId = null, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.TripDocumentRecords.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(t => t.CompanyId == companyId.Value);

            if (tripId.HasValue && tripId.Value > 0)
                query = query.Where(t => t.TripId == tripId.Value);

            var list = await query
                .OrderBy(t => t.DocumentName)
                .Select(t => new TripDocumentDto(
                    t.Id, t.CompanyId, t.TripId, t.TripFolio, t.DocumentCode, t.DocumentName, t.DocumentFolio,
                    t.IsRequiredForDispatch, t.IsSubmitted, t.SubmissionDate, t.FilePath, t.IsValidated,
                    t.ValidatedBy, t.ValidationDate, t.ValidationNotes, t.FileHashSha256, t.Status))
                .ToListAsync(ct);

            return Result<IReadOnlyList<TripDocumentDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<TripDocumentDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<TripDocumentDto>> CreateTripDocumentAsync(
        CreateTripDocumentRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = GetPolicy(companyId);
            var hash = policy.ComputeDocumentIntegrityHash($"{companyId}|{request.TripId}|{request.DocumentName}|{request.DocumentFolio}");

            var doc = new TripDocumentRecord
            {
                CompanyId = companyId,
                TripId = request.TripId,
                TripFolio = request.TripFolio,
                DocumentCode = request.DocumentCode,
                DocumentName = request.DocumentName,
                DocumentFolio = request.DocumentFolio,
                IsRequiredForDispatch = request.IsRequiredForDispatch,
                IsSubmitted = true,
                SubmissionDate = DateTime.UtcNow,
                FilePath = $"/vault/trips/{companyId}/{request.TripId}_{request.DocumentName}.pdf",
                IsValidated = false,
                FileHashSha256 = hash,
                Status = "Pendiente",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.TripDocumentRecords.Add(doc);
            await _db.SaveChangesAsync(ct);

            var dto = new TripDocumentDto(
                doc.Id, doc.CompanyId, doc.TripId, doc.TripFolio, doc.DocumentCode, doc.DocumentName, doc.DocumentFolio,
                doc.IsRequiredForDispatch, doc.IsSubmitted, doc.SubmissionDate, doc.FilePath, doc.IsValidated,
                doc.ValidatedBy, doc.ValidationDate, doc.ValidationNotes, doc.FileHashSha256, doc.Status);

            return Result<TripDocumentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<TripDocumentDto>.Failure($"Error al crear documento de viaje: {ex.Message}");
        }
    }

    public async Task<Result<TripDocumentDto>> ValidateTripDocumentAsync(
        ValidateTripDocumentRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var doc = await _db.TripDocumentRecords.FirstOrDefaultAsync(t => t.Id == request.TripDocumentId, ct);
            if (doc == null) return Result<TripDocumentDto>.Failure("Documento de viaje no encontrado.");

            var policy = GetPolicy(companyId);
            doc.IsValidated = request.IsValidated;
            doc.ValidatedBy = request.ValidatedBy;
            doc.ValidationDate = DateTime.UtcNow;
            doc.ValidationNotes = request.Notes;
            doc.Status = request.IsValidated ? "Validado" : "Rechazado";
            doc.UpdatedAtUtc = DateTime.UtcNow;
            doc.UpdatedBy = user;

            var auditHash = policy.ComputeDocumentIntegrityHash($"{doc.CompanyId}|{doc.TripId}|{doc.DocumentName}|VAL:{doc.Status}|{DateTime.UtcNow:O}");
            var audit = new IsoQualityAuditLog
            {
                CompanyId = companyId,
                ActionType = "DESPACHO_VALIDADO",
                EntityName = nameof(TripDocumentRecord),
                EntityKey = doc.TripFolio,
                PerformedBy = user,
                DetailsJson = JsonSerializer.Serialize(new { doc.TripId, doc.DocumentName, doc.Status, request.Notes }),
                IntegrityHash = auditHash
            };
            _db.IsoQualityAuditLogs.Add(audit);

            await _db.SaveChangesAsync(ct);

            var dto = new TripDocumentDto(
                doc.Id, doc.CompanyId, doc.TripId, doc.TripFolio, doc.DocumentCode, doc.DocumentName, doc.DocumentFolio,
                doc.IsRequiredForDispatch, doc.IsSubmitted, doc.SubmissionDate, doc.FilePath, doc.IsValidated,
                doc.ValidatedBy, doc.ValidationDate, doc.ValidationNotes, doc.FileHashSha256, doc.Status);

            return Result<TripDocumentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<TripDocumentDto>.Failure($"Error al validar documento de viaje: {ex.Message}");
        }
    }

    public async Task<Result<DispatchAuditEvaluationDto>> EvaluateDispatchComplianceAsync(
        int tripId, bool isInternational, int companyId, CancellationToken ct = default)
    {
        try
        {
            var tripDocs = await _db.TripDocumentRecords
                .Where(t => t.TripId == tripId)
                .ToListAsync(ct);

            var policy = GetPolicy(companyId);
            var eval = policy.ValidateDispatchCompliance(tripDocs, isInternational);

            var totalDocs = tripDocs.Count;
            var validatedDocs = tripDocs.Count(d => d.IsValidated);
            var tripFolio = tripDocs.FirstOrDefault()?.TripFolio ?? $"V-{tripId}";

            var result = new DispatchAuditEvaluationDto(
                tripId,
                tripFolio,
                eval.IsAllowed,
                eval.Reason,
                eval.MissingMandatoryDocuments,
                totalDocs,
                validatedDocs,
                policy.PolicyName
            );

            return Result<DispatchAuditEvaluationDto>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<DispatchAuditEvaluationDto>.Failure($"Error evaluando cumplimiento de despacho: {ex.Message}");
        }
    }
}
