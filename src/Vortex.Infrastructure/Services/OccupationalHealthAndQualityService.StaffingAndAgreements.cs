using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthAndQualityService
{
    public async Task<Result<WorkerStaffingRequisitionDto>> CreateStaffingRequisitionAsync(
        CreateStaffingRequisitionRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _requisitionValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerStaffingRequisitionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        string folio = $"REQ-{DateTime.UtcNow:yyyyMM}-{DateTime.UtcNow.Ticks % 1000:D3}";

        var req = new WorkerStaffingRequisition
        {
            CompanyId = request.CompanyId,
            RequisitionFolio = folio,
            JobPositionTitle = request.JobPositionTitle,
            RequestingDepartment = request.RequestingDepartment,
            VacanciesCount = request.VacanciesCount,
            JustificationReason = request.JustificationReason,
            ProposedSalaryRangeMin = request.ProposedSalaryRangeMin,
            ProposedSalaryRangeMax = request.ProposedSalaryRangeMax,
            RequisitionStatus = StaffingRequisitionStatus.Solicitada,
            Status = "ACTIVO"
        };

        _context.WorkerStaffingRequisitions.Add(req);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<WorkerStaffingRequisitionDto>.Success(new WorkerStaffingRequisitionDto(
            req.Id,
            req.CompanyId,
            req.RequisitionFolio,
            req.JobPositionTitle,
            req.RequestingDepartment,
            req.VacanciesCount,
            req.JustificationReason,
            req.ProposedSalaryRangeMin,
            req.ProposedSalaryRangeMax,
            req.RequisitionStatus,
            req.ApprovedByUserName,
            req.ApprovedAtUtc,
            req.Status
        ));
    }

    public async Task<Result<PagedResult<WorkerStaffingRequisitionDto>>> GetStaffingRequisitionsPagedAsync(
        int companyId,
        StaffingRequisitionStatus? status,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.WorkerStaffingRequisitions
            .AsNoTracking()
            .Where(r => companyId == 0 || r.CompanyId == companyId);

        if (status.HasValue)
            query = query.Where(r => r.RequisitionStatus == status.Value);

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new WorkerStaffingRequisitionDto(
                r.Id,
                r.CompanyId,
                r.RequisitionFolio,
                r.JobPositionTitle,
                r.RequestingDepartment,
                r.VacanciesCount,
                r.JustificationReason,
                r.ProposedSalaryRangeMin,
                r.ProposedSalaryRangeMax,
                r.RequisitionStatus,
                r.ApprovedByUserName,
                r.ApprovedAtUtc,
                r.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<WorkerStaffingRequisitionDto>>.Success(
            new PagedResult<WorkerStaffingRequisitionDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<WorkerStaffingAssignmentDto>> AssignWorkerToAreaAsync(
        AssignWorkerToAreaRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _assignmentValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerStaffingAssignmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var assignment = new WorkerStaffingAssignment
        {
            CompanyId = request.CompanyId,
            WorkerId = request.WorkerId,
            WorkerEmployeeNumber = request.WorkerEmployeeNumber,
            WorkerFullName = request.WorkerFullName,
            AssignmentAreaType = request.AssignmentAreaType,
            AssignmentSpecificLocation = request.AssignmentSpecificLocation,
            EffectiveStartDate = request.EffectiveStartDate,
            SupervisorWorkerName = request.SupervisorWorkerName,
            Remarks = request.Remarks,
            Status = "ACTIVO"
        };

        _context.WorkerStaffingAssignments.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<WorkerStaffingAssignmentDto>.Success(new WorkerStaffingAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.WorkerId,
            assignment.WorkerEmployeeNumber,
            assignment.WorkerFullName,
            assignment.AssignmentAreaType,
            assignment.AssignmentSpecificLocation,
            assignment.EffectiveStartDate,
            assignment.EffectiveEndDate,
            assignment.SupervisorWorkerName,
            assignment.Remarks,
            assignment.Status
        ));
    }

    public async Task<Result<PagedResult<WorkerStaffingAssignmentDto>>> GetWorkerAssignmentsPagedAsync(
        int companyId,
        string? areaType,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.WorkerStaffingAssignments
            .AsNoTracking()
            .Where(a => companyId == 0 || a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(areaType))
            query = query.Where(a => a.AssignmentAreaType.ToLower() == areaType.ToLower());

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.EffectiveStartDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new WorkerStaffingAssignmentDto(
                a.Id,
                a.CompanyId,
                a.WorkerId,
                a.WorkerEmployeeNumber,
                a.WorkerFullName,
                a.AssignmentAreaType,
                a.AssignmentSpecificLocation,
                a.EffectiveStartDate,
                a.EffectiveEndDate,
                a.SupervisorWorkerName,
                a.Remarks,
                a.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<WorkerStaffingAssignmentDto>>.Success(
            new PagedResult<WorkerStaffingAssignmentDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<WorkerIncidentAgreementDto>> CreateIncidentAgreementAsync(
        RegisterIncidentAgreementRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _agreementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerIncidentAgreementDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        string folio = $"ACTA-{DateTime.UtcNow:yyyyMM}-{DateTime.UtcNow.Ticks % 1000:D3}";

        var agreement = new WorkerIncidentAgreement
        {
            CompanyId = request.CompanyId,
            AgreementFolio = folio,
            WorkerId = request.WorkerId,
            WorkerEmployeeNumber = request.WorkerEmployeeNumber,
            WorkerFullName = request.WorkerFullName,
            IncidentDate = request.IncidentDate,
            AgreementDate = DateTime.UtcNow,
            IncidentCategory = request.IncidentCategory,
            DescriptionOfFacts = request.DescriptionOfFacts,
            SettlementTerms = request.SettlementTerms,
            HumanResourcesRepresentative = request.HumanResourcesRepresentative,
            UnionRepresentative = request.UnionRepresentative,
            Status = "FIRMADO"
        };

        _context.WorkerIncidentAgreements.Add(agreement);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<WorkerIncidentAgreementDto>.Success(new WorkerIncidentAgreementDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementFolio,
            agreement.WorkerId,
            agreement.WorkerEmployeeNumber,
            agreement.WorkerFullName,
            agreement.IncidentDate,
            agreement.AgreementDate,
            agreement.IncidentCategory,
            agreement.DescriptionOfFacts,
            agreement.SettlementTerms,
            agreement.HumanResourcesRepresentative,
            agreement.UnionRepresentative,
            agreement.Status
        ));
    }

    public async Task<Result<PagedResult<WorkerIncidentAgreementDto>>> GetIncidentAgreementsPagedAsync(
        int companyId,
        int? workerId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.WorkerIncidentAgreements
            .AsNoTracking()
            .Where(a => companyId == 0 || a.CompanyId == companyId);

        if (workerId.HasValue && workerId.Value > 0)
            query = query.Where(a => a.WorkerId == workerId.Value);

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.AgreementDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new WorkerIncidentAgreementDto(
                a.Id,
                a.CompanyId,
                a.AgreementFolio,
                a.WorkerId,
                a.WorkerEmployeeNumber,
                a.WorkerFullName,
                a.IncidentDate,
                a.AgreementDate,
                a.IncidentCategory,
                a.DescriptionOfFacts,
                a.SettlementTerms,
                a.HumanResourcesRepresentative,
                a.UnionRepresentative,
                a.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<WorkerIncidentAgreementDto>>.Success(
            new PagedResult<WorkerIncidentAgreementDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<List<HealthAndQualityLookupItemDto>>> GetLookupItemsAsync(
        int companyId,
        string categoryGroup,
        CancellationToken cancellationToken = default)
    {
        var list = await _context.HealthAndQualityLookupItems
            .AsNoTracking()
            .Where(l => (companyId == 0 || l.CompanyId == companyId || l.CompanyId == 0) &&
                        l.CategoryGroup.ToLower() == categoryGroup.ToLower() &&
                        l.Status == "ACTIVO")
            .OrderBy(l => l.Code)
            .Select(l => new HealthAndQualityLookupItemDto(
                l.Id,
                l.CompanyId,
                l.CategoryGroup,
                l.Code,
                l.Name,
                l.Description,
                l.ParentId,
                l.IsRevisionCheck,
                l.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<List<HealthAndQualityLookupItemDto>>.Success(list);
    }

    public async Task<Result<HealthAndQualityLookupItemDto>> CreateLookupItemAsync(
        int companyId,
        string categoryGroup,
        string code,
        string name,
        string description,
        int? parentId,
        bool isRevisionCheck,
        CancellationToken cancellationToken = default)
    {
        var item = new HealthAndQualityLookupItem
        {
            CompanyId = companyId,
            CategoryGroup = categoryGroup,
            Code = code,
            Name = name,
            Description = description,
            ParentId = parentId,
            IsRevisionCheck = isRevisionCheck,
            Status = "ACTIVO"
        };

        _context.HealthAndQualityLookupItems.Add(item);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<HealthAndQualityLookupItemDto>.Success(new HealthAndQualityLookupItemDto(
            item.Id,
            item.CompanyId,
            item.CategoryGroup,
            item.Code,
            item.Name,
            item.Description,
            item.ParentId,
            item.IsRevisionCheck,
            item.Status
        ));
    }
}
