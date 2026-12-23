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
    public async Task<Result<List<TripAttachmentDossierLegacyDto>>> ListTripAttachmentDossiersLegacyAsync(
        int companyId,
        string? tripFolio = null,
        string? attachmentTypeCode = null,
        string? employeeSubType = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TripAttachmentDossierLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.TripAttachmentDossierLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(tripFolio))
            query = query.Where(x => x.TripFolio.Contains(tripFolio.Trim()));
        if (!string.IsNullOrWhiteSpace(attachmentTypeCode))
            query = query.Where(x => x.AttachmentTypeCode == attachmentTypeCode.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(employeeSubType))
            query = query.Where(x => x.EmployeeSubType != null && x.EmployeeSubType.Contains(employeeSubType.Trim()));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<TripAttachmentDossierLegacyDto>>.Success(rows.Select(MapAttachmentDossierDto).ToList());
    }

    public async Task<Result<TripAttachmentDossierLegacyDto>> UpsertTripAttachmentDossierLegacyAsync(
        UpsertTripAttachmentDossierLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTripAttachmentDossierLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripAttachmentDossierLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var folio = request.DossierFolio.Trim().ToUpperInvariant();
        var entity = await _context.TripAttachmentDossierLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.DossierFolio == folio, ct);

        if (entity == null)
        {
            entity = new TripAttachmentDossierLegacyRecord
            {
                CompanyId = request.CompanyId,
                DossierFolio = folio,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.TripAttachmentDossierLegacyRecords.Add(entity);
        }

        entity.TripFolio = request.TripFolio.Trim().ToUpperInvariant();
        entity.ClientName = request.ClientName.Trim();
        entity.DriverName = request.DriverName.Trim();
        entity.TractorNumber = request.TractorNumber.Trim().ToUpperInvariant();
        entity.AttachmentTypeCode = request.AttachmentTypeCode.Trim().ToUpperInvariant();
        entity.AttachmentTypeName = request.AttachmentTypeName.Trim();
        entity.EmployeeSubType = request.EmployeeSubType?.Trim();
        entity.UploadedDocumentsCount = request.UploadedDocumentsCount;
        entity.ValidatedDocumentsCount = request.ValidatedDocumentsCount;
        entity.IsReleasedForBilling = request.IsReleasedForBilling;
        entity.Status = request.Status.Trim().ToUpperInvariant();
        entity.DocumentNotes = request.DocumentNotes?.Trim();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<TripAttachmentDossierLegacyDto>.Success(MapAttachmentDossierDto(entity));
    }

    public async Task<Result<List<TripDispatchDocumentPacketLegacyDto>>> ListTripDispatchDocumentPacketsLegacyAsync(
        int companyId,
        string? dispatchFolio = null,
        string? documentType = null,
        string? clientGroupName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TripDispatchDocumentPacketLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.TripDispatchDocumentPacketRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(dispatchFolio))
            query = query.Where(x => x.DispatchFolio.Contains(dispatchFolio.Trim()));
        if (!string.IsNullOrWhiteSpace(documentType))
            query = query.Where(x => x.DocumentType == documentType.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(clientGroupName))
            query = query.Where(x => x.ClientGroupName != null && x.ClientGroupName.Contains(clientGroupName.Trim()));

        var rows = await query.OrderBy(x => x.DispatchFolio).ThenBy(x => x.DocumentCode).ToListAsync(ct);
        return Result<List<TripDispatchDocumentPacketLegacyDto>>.Success(rows.Select(MapDispatchPacketDto).ToList());
    }

    public async Task<Result<TripDispatchDocumentPacketLegacyDto>> UpsertTripDispatchDocumentPacketLegacyAsync(
        UpsertTripDispatchDocumentPacketLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTripDispatchDocumentPacketLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripDispatchDocumentPacketLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var folio = request.DispatchFolio.Trim().ToUpperInvariant();
        var code = request.DocumentCode.Trim().ToUpperInvariant();
        var entity = await _context.TripDispatchDocumentPacketRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.DispatchFolio == folio && x.DocumentCode == code, ct);

        if (entity == null)
        {
            entity = new TripDispatchDocumentPacketRecord
            {
                CompanyId = request.CompanyId,
                DispatchFolio = folio,
                DocumentCode = code,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.TripDispatchDocumentPacketRecords.Add(entity);
        }

        entity.OrderId = request.OrderId;
        entity.CartaPorteId = request.CartaPorteId;
        entity.DocumentName = request.DocumentName.Trim();
        entity.DocumentType = request.DocumentType.Trim().ToUpperInvariant();
        entity.ClientGroupName = request.ClientGroupName?.Trim();
        entity.VehicleVin = request.VehicleVin?.Trim().ToUpperInvariant();
        entity.IsMandatory = request.IsMandatory;
        entity.ApiFilesToken = request.ApiFilesToken?.Trim();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<TripDispatchDocumentPacketLegacyDto>.Success(MapDispatchPacketDto(entity));
    }

    public async Task<Result<TripDispatchDocumentPacketLegacyDto>> ApproveDispatchDocumentPacketLegacyAsync(
        ApproveDispatchDocumentPacketLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ApproveDispatchDocumentPacketLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripDispatchDocumentPacketLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.DispatchFolio.Trim().ToUpperInvariant();
        var code = request.DocumentCode.Trim().ToUpperInvariant();
        var entity = await _context.TripDispatchDocumentPacketRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.DispatchFolio == folio && x.DocumentCode == code, ct);

        if (entity == null)
            return Result<TripDispatchDocumentPacketLegacyDto>.Failure("Documento de despacho no encontrado.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        entity.IsApproved = true;
        entity.VerifiedByUser = request.User.Trim();
        entity.VerificationDateUtc = nowUtc;
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<TripDispatchDocumentPacketLegacyDto>.Success(MapDispatchPacketDto(entity));
    }

    private static TripAttachmentDossierLegacyDto MapAttachmentDossierDto(TripAttachmentDossierLegacyRecord x)
    {
        return new TripAttachmentDossierLegacyDto(
            x.Id, x.CompanyId, x.DossierFolio, x.TripFolio, x.ClientName, x.DriverName,
            x.TractorNumber, x.AttachmentTypeCode, x.AttachmentTypeName, x.EmployeeSubType,
            x.UploadedDocumentsCount, x.ValidatedDocumentsCount, x.IsReleasedForBilling, x.Status, x.DocumentNotes);
    }

    private static TripDispatchDocumentPacketLegacyDto MapDispatchPacketDto(TripDispatchDocumentPacketRecord x)
    {
        return new TripDispatchDocumentPacketLegacyDto(
            x.Id, x.CompanyId, x.DispatchFolio, x.OrderId, x.CartaPorteId, x.DocumentCode,
            x.DocumentName, x.DocumentType, x.ClientGroupName, x.VehicleVin,
            x.IsMandatory, x.IsApproved, x.VerifiedByUser, x.VerificationDateUtc, x.ApiFilesToken);
    }
}
