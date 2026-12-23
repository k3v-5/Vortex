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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<CrmContactDirectoryLegacyDto>>> ListCrmContactsLegacyAsync(
        int companyId,
        string? contactFilter = null,
        string? companyFilter = null,
        string? contactType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CrmContactDirectoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.CrmContactDirectoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(contactFilter))
            query = query.Where(x => x.ContactName.Contains(contactFilter.Trim()));

        if (!string.IsNullOrWhiteSpace(companyFilter))
            query = query.Where(x => x.CrmCompanyName.Contains(companyFilter.Trim()));

        if (!string.IsNullOrWhiteSpace(contactType))
            query = query.Where(x => x.ContactType.Contains(contactType.Trim()));

        var rows = await query.OrderBy(x => x.ContactName).ToListAsync(ct);
        return Result<List<CrmContactDirectoryLegacyDto>>.Success(rows.Select(MapCrmContactDto).ToList());
    }

    public async Task<Result<CrmContactDirectoryLegacyDto>> SaveCrmContactLegacyAsync(
        SaveCrmContactDirectoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCrmContactDirectoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmContactDirectoryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        CrmContactDirectoryRecord? entity = null;
        if (request.ContactId is > 0)
        {
            entity = await _dbContext.CrmContactDirectoryRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ContactId.Value, ct);
        }

        if (entity == null)
        {
            entity = new CrmContactDirectoryRecord
            {
                CompanyId = request.CompanyId,
                CrmCompanyId = request.CrmCompanyId,
                CrmCompanyName = request.CrmCompanyName.Trim(),
                LocationId = request.LocationId,
                LocationName = string.IsNullOrWhiteSpace(request.LocationName) ? null : request.LocationName.Trim(),
                ContactName = request.ContactName.Trim(),
                ContactType = string.IsNullOrWhiteSpace(request.ContactType) ? "COMERCIAL" : request.ContactType.Trim().ToUpperInvariant(),
                Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
                Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
                SalesRepName = string.IsNullOrWhiteSpace(request.SalesRepName) ? null : request.SalesRepName.Trim(),
                ServiceType = string.IsNullOrWhiteSpace(request.ServiceType) ? null : request.ServiceType.Trim(),
                IsActive = true,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CrmContactDirectoryRecords.Add(entity);
        }
        else
        {
            entity.CrmCompanyId = request.CrmCompanyId;
            entity.CrmCompanyName = request.CrmCompanyName.Trim();
            entity.LocationId = request.LocationId;
            entity.LocationName = string.IsNullOrWhiteSpace(request.LocationName) ? null : request.LocationName.Trim();
            entity.ContactName = request.ContactName.Trim();
            entity.ContactType = string.IsNullOrWhiteSpace(request.ContactType) ? entity.ContactType : request.ContactType.Trim().ToUpperInvariant();
            entity.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
            entity.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
            entity.SalesRepName = string.IsNullOrWhiteSpace(request.SalesRepName) ? null : request.SalesRepName.Trim();
            entity.ServiceType = string.IsNullOrWhiteSpace(request.ServiceType) ? null : request.ServiceType.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CrmContactDirectoryLegacyDto>.Success(MapCrmContactDto(entity));
    }

    public async Task<Result<bool>> DeleteCrmContactLegacyAsync(
        int companyId,
        int contactId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.CrmContactDirectoryRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == contactId, ct);

        if (entity == null)
            return Result<bool>.Failure("Error al eliminar contacto. Contacte a soporte.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CrmContactTaskFollowUpLegacyDto>>> ListCrmContactTasksOrNotesLegacyAsync(
        int companyId,
        int contactId,
        string? entryKind = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || contactId <= 0)
            return Result<List<CrmContactTaskFollowUpLegacyDto>>.Failure("CompanyId y ContactId son obligatorios.", "VALIDATION_ERROR");

        var query = _dbContext.CrmContactTaskFollowUpRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.CrmContactId == contactId);

        if (!string.IsNullOrWhiteSpace(entryKind))
            query = query.Where(x => x.EntryKind == entryKind.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.ScheduledDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<CrmContactTaskFollowUpLegacyDto>>.Success(rows.Select(MapCrmTaskFollowUpDto).ToList());
    }

    public async Task<Result<CrmContactTaskFollowUpLegacyDto>> CreateCrmContactTaskOrNoteLegacyAsync(
        CreateCrmContactTaskOrNoteLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CreateCrmContactTaskOrNoteLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmContactTaskFollowUpLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var contactExists = await _dbContext.CrmContactDirectoryRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.CrmContactId, ct);

        if (!contactExists)
            return Result<CrmContactTaskFollowUpLegacyDto>.Failure("No fue posible obtener la informacion del contacto. Contacte a soporte", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var kind = request.EntryKind.Trim().ToUpperInvariant();
        var entity = new CrmContactTaskFollowUpRecord
        {
            CompanyId = request.CompanyId,
            CrmContactId = request.CrmContactId,
            EntryKind = kind,
            Description = request.Description.Trim(),
            ScheduledDateUtc = request.ScheduledDateUtc ?? nowUtc,
            LocationOrPlace = string.IsNullOrWhiteSpace(request.LocationOrPlace) ? null : request.LocationOrPlace.Trim(),
            Status = kind == "NOTA" ? "REGISTRADA" : "ACTIVO",
            CreatedAtUtc = nowUtc,
            CreatedBy = request.User.Trim()
        };

        _dbContext.CrmContactTaskFollowUpRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<CrmContactTaskFollowUpLegacyDto>.Success(MapCrmTaskFollowUpDto(entity));
    }

    public async Task<Result<CrmContactTaskFollowUpLegacyDto>> CloseCrmContactTaskLegacyAsync(
        CloseCrmContactTaskLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CloseCrmContactTaskLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmContactTaskFollowUpLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.CrmContactTaskFollowUpRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.TaskId, ct);

        if (entity == null)
            return Result<CrmContactTaskFollowUpLegacyDto>.Failure("Tarea CRM no encontrada.", "NOT_FOUND");

        entity.Status = "CERRADA";
        entity.DurationMinutes = request.DurationMinutes;
        entity.ClosingComment = request.ClosingComment.Trim();
        entity.AttachmentCount = Math.Max(0, request.AttachmentCount);
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<CrmContactTaskFollowUpLegacyDto>.Success(MapCrmTaskFollowUpDto(entity));
    }

    public async Task<Result<bool>> DeleteCrmContactTaskLegacyAsync(
        int companyId,
        int taskId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.CrmContactTaskFollowUpRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == taskId, ct);

        if (entity == null)
            return Result<bool>.Failure("Tarea CRM no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static CrmContactDirectoryLegacyDto MapCrmContactDto(CrmContactDirectoryRecord x) =>
        new(x.Id, x.CompanyId, x.CrmCompanyId, x.CrmCompanyName, x.LocationId, x.LocationName, x.ContactName, x.ContactType, x.Email, x.Phone, x.SalesRepName, x.ServiceType, x.IsActive);

    private static CrmContactTaskFollowUpLegacyDto MapCrmTaskFollowUpDto(CrmContactTaskFollowUpRecord x) =>
        new(x.Id, x.CrmContactId, x.EntryKind, x.Description, x.ScheduledDateUtc, x.LocationOrPlace, x.Status, x.DurationMinutes, x.ClosingComment, x.AttachmentCount);
}
