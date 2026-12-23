using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<List<StaffRequisitionDto>>> GetStaffRequisitionsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, cancellationToken);

        var query = _dbContext.StaffRequisitions
            .Include(r => r.Candidates.Where(c => !c.IsDeleted))
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var list = await query
            .OrderByDescending(r => r.RequestDate)
            .ToListAsync(cancellationToken);

        var dtos = list.Select(MapToRequisitionDto).ToList();
        return Result<List<StaffRequisitionDto>>.Success(dtos);
    }

    public async Task<Result<StaffRequisitionDto>> GetStaffRequisitionByIdAsync(int companyId, int requisitionId, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, cancellationToken);

        var req = await _dbContext.StaffRequisitions
            .Include(r => r.Candidates.Where(c => !c.IsDeleted))
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == requisitionId && !r.IsDeleted, cancellationToken);

        if (req == null)
        {
            return Result<StaffRequisitionDto>.Failure($"No se encontró la requisición con ID {requisitionId}.");
        }

        return Result<StaffRequisitionDto>.Success(MapToRequisitionDto(req));
    }

    public async Task<Result<StaffRequisitionDto>> CreateStaffRequisitionAsync(CreateStaffRequisitionRequest request, CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var count = await _dbContext.StaffRequisitions
            .CountAsync(r => r.CompanyId == request.CompanyId, cancellationToken);
        var reqNumber = $"REQ-{year}-{(count + 1):D4}";

        var requisition = new StaffRequisition
        {
            CompanyId = request.CompanyId,
            RequisitionNumber = reqNumber,
            DepartmentId = request.DepartmentId,
            DepartmentName = request.DepartmentName,
            PositionTitle = request.PositionTitle,
            VacanciesRequested = request.VacanciesRequested,
            VacanciesFilled = 0,
            SalaryRangeMin = request.SalaryRangeMin,
            SalaryRangeMax = request.SalaryRangeMax,
            Justification = request.Justification,
            RequiredWorkerType = request.RequiredWorkerType,
            UrgencyLevel = request.UrgencyLevel,
            Status = "REQUESTED",
            RequestedBy = request.RequestedBy,
            RequestDate = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.RequestedBy
        };

        _dbContext.StaffRequisitions.Add(requisition);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetStaffRequisitionByIdAsync(request.CompanyId, requisition.Id, cancellationToken);
    }

    public async Task<Result<StaffRequisitionDto>> ApproveStaffRequisitionAsync(ApproveStaffRequisitionRequest request, CancellationToken cancellationToken = default)
    {
        var req = await _dbContext.StaffRequisitions
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.RequisitionId && !r.IsDeleted, cancellationToken);

        if (req == null)
        {
            return Result<StaffRequisitionDto>.Failure($"No existe la requisición con ID {request.RequisitionId}.");
        }

        var policy = _policyProvider.GetPolicy<IWorkforcePolicy>(request.CompanyId);

        if (request.IsApproved)
        {
            req.Status = "APPROVED";
            req.ApprovedBy = request.ApproverUser;
            req.ApprovalDate = DateTime.UtcNow;

            if (policy.RequiresDualAuthorizationApproval)
            {
                var payload = $"{req.CompanyId}|{req.RequisitionNumber}|{req.ApprovedBy}|{req.ApprovalDate:yyyyMMddHHmmss}|VORTEX-Control Interno-KEY";
                req.ApprovalTokenHmac = ComputeHmacSha256(payload, "VORTEX_ENTERPRISE_SECRET");
            }
        }
        else
        {
            req.Status = "REJECTED";
            req.RejectionReason = request.RejectionReason ?? "Rechazada por dirección";
        }

        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = request.ApproverUser;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetStaffRequisitionByIdAsync(request.CompanyId, req.Id, cancellationToken);
    }

    public async Task<Result<StaffRequisitionCandidateDto>> CreateCandidateAsync(RegisterCandidateRequest request, CancellationToken cancellationToken = default)
    {
        var req = await _dbContext.StaffRequisitions
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.StaffRequisitionId && !r.IsDeleted, cancellationToken);

        if (req == null)
        {
            return Result<StaffRequisitionCandidateDto>.Failure($"No existe la requisición con ID {request.StaffRequisitionId}.");
        }

        var candidate = new StaffRequisitionCandidate
        {
            CompanyId = request.CompanyId,
            StaffRequisitionId = request.StaffRequisitionId,
            CandidateName = request.CandidateName,
            CandidateRfc = request.CandidateRfc.ToUpperInvariant(),
            CandidatePhone = request.CandidatePhone,
            CandidateEmail = request.CandidateEmail,
            YearsOfExperience = request.YearsOfExperience,
            Status = "REGISTERED",
            EvaluationScore = 85.0m,
            EvaluationNotes = request.EvaluationNotes ?? "Candidato registrado para evaluación técnica y psicométrica.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "RECRUITER_USER"
        };

        if (req.Status == "APPROVED")
        {
            req.Status = "IN_RECRUITMENT";
        }

        _dbContext.StaffRequisitionCandidates.Add(candidate);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<StaffRequisitionCandidateDto>.Success(new StaffRequisitionCandidateDto(
            candidate.Id, candidate.CompanyId, candidate.StaffRequisitionId, candidate.CandidateName,
            candidate.CandidateRfc, candidate.CandidatePhone, candidate.CandidateEmail, candidate.YearsOfExperience,
            candidate.Status, candidate.EvaluationScore, candidate.EvaluationNotes, candidate.CreatedEmployeeId
        ));
    }

    public async Task<Result<EmployeeMasterDto>> HireCandidateAsync(HireCandidateRequest request, CancellationToken cancellationToken = default)
    {
        var candidate = await _dbContext.StaffRequisitionCandidates
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.StaffRequisitionId == request.StaffRequisitionId && c.Id == request.CandidateId && !c.IsDeleted, cancellationToken);

        if (candidate == null)
        {
            return Result<EmployeeMasterDto>.Failure($"No existe el candidato con ID {request.CandidateId} en la requisición.");
        }

        var req = await _dbContext.StaffRequisitions
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.StaffRequisitionId && !r.IsDeleted, cancellationToken);

        if (req == null)
        {
            return Result<EmployeeMasterDto>.Failure("No se encontró la requisición asociada.");
        }

        var createRequest = new CreateEmployeeMasterRequest(
            request.CompanyId,
            request.EmployeeNumber,
            candidate.CandidateName.Split(' ').FirstOrDefault() ?? candidate.CandidateName,
            null,
            candidate.CandidateName.Split(' ').Skip(1).FirstOrDefault() ?? "Contratado",
            null,
            null,
            DateTime.UtcNow.AddYears(-28),
            candidate.CandidateRfc,
            $"{candidate.CandidateRfc.Substring(0, Math.Min(10, candidate.CandidateRfc.Length))}HDFNNN01",
            "M",
            "O+",
            "SINGLE",
            req.DepartmentId,
            req.DepartmentName,
            1,
            req.PositionTitle,
            null,
            null,
            req.RequiredWorkerType,
            false,
            false,
            false,
            null,
            request.DailyWage,
            "WEEKLY",
            "INDEFINITE",
            request.HireDate,
            "34199012345",
            request.DailyWage * 1.0493m,
            "Av. Parque Industrial",
            "500",
            "66600",
            "Apodaca",
            "Nuevo León",
            candidate.CandidatePhone
        );

        var empRes = await CreateEmployeeAsync(createRequest, cancellationToken);
        if (!empRes.IsSuccess)
        {
            return Result<EmployeeMasterDto>.Failure(empRes.Error ?? "Error al generar el expediente del nuevo trabajador.");
        }

        candidate.Status = "SELECTED_HIRED";
        candidate.CreatedEmployeeId = empRes.Value!.Id;
        candidate.UpdatedAtUtc = DateTime.UtcNow;
        candidate.UpdatedBy = request.HiredByUser;

        req.VacanciesFilled += 1;
        if (req.VacanciesFilled >= req.VacanciesRequested)
        {
            req.Status = "FULFILLED";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return empRes;
    }
}
