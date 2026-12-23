using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseAuditService
{
    public async Task<IReadOnlyList<TripSettlementAuditLogDto>> GetSettlementAuditLogsAsync(int companyId, int? tripAssignmentId = null, CancellationToken ct = default)
    {
        var query = _dbContext.TripSettlementAuditLogs
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (tripAssignmentId.HasValue && tripAssignmentId.Value > 0)
        {
            query = query.Where(a => a.TripAssignmentId == tripAssignmentId.Value);
        }

        var list = await query
            .OrderByDescending(a => a.PerformedAtUtc)
            .ToListAsync(ct);

        return list.Select(a => new TripSettlementAuditLogDto(
            a.Id,
            a.CompanyId,
            a.AuditFolio,
            a.TripAssignmentId,
            a.TripFolio,
            a.DriverEmployeeId,
            a.DriverFullName,
            a.EventType,
            a.PreviousStatus,
            a.NewStatus,
            a.NetSettlementAmountMxn,
            a.PerformedByUser,
            a.PerformedAtUtc,
            a.JustificationReason,
            a.HashValidationSha256
        )).ToList();
    }

    public async Task<TripSettlementAuditLogDto> CreateSettlementAuditLogAsync(CreateTripSettlementAuditLogRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.TripSettlementAuditLogs
            .CountAsync(a => a.CompanyId == request.CompanyId, ct);
        var folio = $"BIT-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var hash = GenerateSignature(folio, DateTime.UtcNow, request.NetSettlementAmountMxn, request.TripAssignmentId);

        var entity = new TripSettlementAuditLog
        {
            CompanyId = request.CompanyId,
            AuditFolio = folio,
            TripAssignmentId = request.TripAssignmentId,
            TripFolio = request.TripFolio,
            DriverEmployeeId = request.DriverEmployeeId,
            DriverFullName = request.DriverFullName,
            EventType = request.EventType,
            PreviousStatus = request.PreviousStatus,
            NewStatus = request.NewStatus,
            NetSettlementAmountMxn = request.NetSettlementAmountMxn,
            PerformedByUser = request.PerformedByUser,
            PerformedAtUtc = DateTime.UtcNow,
            JustificationReason = request.JustificationReason,
            HashValidationSha256 = hash,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.PerformedByUser
        };

        _dbContext.TripSettlementAuditLogs.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new TripSettlementAuditLogDto(
            entity.Id,
            entity.CompanyId,
            entity.AuditFolio,
            entity.TripAssignmentId,
            entity.TripFolio,
            entity.DriverEmployeeId,
            entity.DriverFullName,
            entity.EventType,
            entity.PreviousStatus,
            entity.NewStatus,
            entity.NetSettlementAmountMxn,
            entity.PerformedByUser,
            entity.PerformedAtUtc,
            entity.JustificationReason,
            entity.HashValidationSha256
        );
    }

    public async Task<IReadOnlyList<TripSettlementCommentDto>> GetSettlementCommentsAsync(int companyId, int tripAssignmentId, CancellationToken ct = default)
    {
        var list = await _dbContext.TripSettlementComments
            .Where(c => c.CompanyId == companyId && c.TripAssignmentId == tripAssignmentId && !c.IsDeleted)
            .OrderByDescending(c => c.CreatedAtUtc)
            .ToListAsync(ct);

        return list.Select(c => new TripSettlementCommentDto(
            c.Id,
            c.CompanyId,
            c.TripAssignmentId,
            c.TripFolio,
            c.AuthorUserName,
            c.Category,
            c.CommentText,
            c.RequiresSupervisorResolution,
            c.IsResolved,
            c.ResolvedBy,
            c.ResolvedAtUtc,
            c.CreatedAtUtc
        )).ToList();
    }

    public async Task<TripSettlementCommentDto> CreateSettlementCommentAsync(CreateTripSettlementCommentRequest request, CancellationToken ct = default)
    {
        var entity = new TripSettlementComment
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            TripFolio = request.TripFolio,
            AuthorUserName = request.AuthorUserName,
            Category = request.Category,
            CommentText = request.CommentText,
            RequiresSupervisorResolution = request.RequiresSupervisorResolution,
            IsResolved = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.AuthorUserName
        };

        _dbContext.TripSettlementComments.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new TripSettlementCommentDto(
            entity.Id,
            entity.CompanyId,
            entity.TripAssignmentId,
            entity.TripFolio,
            entity.AuthorUserName,
            entity.Category,
            entity.CommentText,
            entity.RequiresSupervisorResolution,
            entity.IsResolved,
            entity.ResolvedBy,
            entity.ResolvedAtUtc,
            entity.CreatedAtUtc
        );
    }

    public async Task<IReadOnlyList<OperationCancellationReasonDto>> GetCancellationReasonsAsync(int companyId, string? moduleCategory = null, CancellationToken ct = default)
    {
        var query = _dbContext.OperationCancellationReasons
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(moduleCategory))
        {
            query = query.Where(r => r.ModuleCategory == moduleCategory);
        }

        var list = await query
            .OrderBy(r => r.Code)
            .ToListAsync(ct);

        return list.Select(r => new OperationCancellationReasonDto(
            r.Id,
            r.CompanyId,
            r.Code,
            r.Name,
            r.ModuleCategory,
            r.RequiresSupervisorAuthorization,
            r.IsActive,
            r.Description
        )).ToList();
    }

    public async Task<OperationCancellationReasonDto> CreateCancellationReasonAsync(CreateOperationCancellationReasonRequest request, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IExtraordinaryExpenseAuditPolicy>(request.CompanyId);
        var reqSupervisor = request.RequiresSupervisorAuthorization || policy.RequiresSupervisorApprovalForCancellation(request.CompanyId, request.ModuleCategory);

        var entity = new OperationCancellationReason
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            ModuleCategory = request.ModuleCategory.Trim().ToUpperInvariant(),
            RequiresSupervisorAuthorization = reqSupervisor,
            IsActive = true,
            Description = request.Description,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.OperationCancellationReasons.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new OperationCancellationReasonDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.ModuleCategory,
            entity.RequiresSupervisorAuthorization,
            entity.IsActive,
            entity.Description
        );
    }

    public async Task<IReadOnlyList<ReasonToExpenseConceptMappingDto>> GetReasonMappingsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.ReasonToExpenseConceptMappings
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .OrderBy(m => m.ReasonCode)
            .ToListAsync(ct);

        return list.Select(m => new ReasonToExpenseConceptMappingDto(
            m.Id,
            m.CompanyId,
            m.CancellationReasonId,
            m.ReasonCode,
            m.ReasonName,
            m.ExpenseConceptId,
            m.ConceptCode,
            m.ConceptName,
            m.IsDeductible,
            m.Notes
        )).ToList();
    }

    public async Task<ReasonToExpenseConceptMappingDto> CreateReasonMappingAsync(CreateReasonToExpenseConceptMappingRequest request, CancellationToken ct = default)
    {
        var entity = new ReasonToExpenseConceptMapping
        {
            CompanyId = request.CompanyId,
            CancellationReasonId = request.CancellationReasonId,
            ReasonCode = request.ReasonCode,
            ReasonName = request.ReasonName,
            ExpenseConceptId = request.ExpenseConceptId,
            ConceptCode = request.ConceptCode,
            ConceptName = request.ConceptName,
            IsDeductible = request.IsDeductible,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.ReasonToExpenseConceptMappings.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new ReasonToExpenseConceptMappingDto(
            entity.Id,
            entity.CompanyId,
            entity.CancellationReasonId,
            entity.ReasonCode,
            entity.ReasonName,
            entity.ExpenseConceptId,
            entity.ConceptCode,
            entity.ConceptName,
            entity.IsDeductible,
            entity.Notes
        );
    }

    public async Task<IReadOnlyList<OperationalStatusAuditLogDto>> GetStatusAuditLogsAsync(int companyId, string? entityType = null, int? entityId = null, CancellationToken ct = default)
    {
        var query = _dbContext.OperationalStatusAuditLogs
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(a => a.EntityType == entityType);

        if (entityId.HasValue && entityId.Value > 0)
            query = query.Where(a => a.EntityId == entityId.Value);

        var list = await query
            .OrderByDescending(a => a.ChangedAtUtc)
            .ToListAsync(ct);

        return list.Select(a => new OperationalStatusAuditLogDto(
            a.Id,
            a.CompanyId,
            a.EntityType,
            a.EntityId,
            a.EntityFolio,
            a.PreviousStatus,
            a.NewStatus,
            a.ChangedByUser,
            a.ChangedAtUtc,
            a.CancellationReasonId,
            a.ReasonDescription,
            a.IsAccidentOrCasualty,
            a.Notes
        )).ToList();
    }

    public async Task<OperationalStatusAuditLogDto> CreateStatusAuditLogAsync(CreateOperationalStatusAuditLogRequest request, CancellationToken ct = default)
    {
        var entity = new OperationalStatusAuditLog
        {
            CompanyId = request.CompanyId,
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            EntityFolio = request.EntityFolio,
            PreviousStatus = request.PreviousStatus,
            NewStatus = request.NewStatus,
            ChangedByUser = request.ChangedByUser,
            ChangedAtUtc = DateTime.UtcNow,
            CancellationReasonId = request.CancellationReasonId,
            ReasonDescription = request.ReasonDescription,
            IsAccidentOrCasualty = request.IsAccidentOrCasualty,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.ChangedByUser
        };

        _dbContext.OperationalStatusAuditLogs.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new OperationalStatusAuditLogDto(
            entity.Id,
            entity.CompanyId,
            entity.EntityType,
            entity.EntityId,
            entity.EntityFolio,
            entity.PreviousStatus,
            entity.NewStatus,
            entity.ChangedByUser,
            entity.ChangedAtUtc,
            entity.CancellationReasonId,
            entity.ReasonDescription,
            entity.IsAccidentOrCasualty,
            entity.Notes
        );
    }
}
