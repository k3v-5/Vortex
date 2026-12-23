using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SeveranceSettlementService
{
    public async Task<List<EmployeeTerminationCauseDto>> GetTerminationCausesAsync(int companyId)
    {
        var list = await _context.EmployeeTerminationCauses
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.Code)
            .ToListAsync();

        return list.Select(c => new EmployeeTerminationCauseDto(
            c.Id, c.CompanyId, c.Code, c.Description, c.LegalBasisLft,
            c.IsVoluntaryResignation, c.RequiresSeveranceIndemnity, c.RequiresSeniorityPremium,
            c.IsActive, c.Status
        )).ToList();
    }

    public async Task<EmployeeTerminationCauseDto> CreateTerminationCauseAsync(int companyId, CreateEmployeeTerminationCauseRequest request)
    {
        var cause = new EmployeeTerminationCause
        {
            CompanyId = companyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            LegalBasisLft = request.LegalBasisLft.Trim(),
            IsVoluntaryResignation = request.IsVoluntaryResignation,
            RequiresSeveranceIndemnity = request.RequiresSeveranceIndemnity,
            RequiresSeniorityPremium = request.RequiresSeniorityPremium,
            Status = "Active"
        };
        _context.EmployeeTerminationCauses.Add(cause);
        await _context.SaveChangesAsync();

        return new EmployeeTerminationCauseDto(
            cause.Id, cause.CompanyId, cause.Code, cause.Description, cause.LegalBasisLft,
            cause.IsVoluntaryResignation, cause.RequiresSeveranceIndemnity, cause.RequiresSeniorityPremium,
            cause.IsActive, cause.Status
        );
    }

    public async Task<List<EmployeeTerminationRequestDto>> GetTerminationRequestsAsync(int companyId)
    {
        var list = await _context.EmployeeTerminationRequests
            .Where(r => r.CompanyId == companyId)
            .OrderByDescending(r => r.Id)
            .ToListAsync();

        return list.Select(r => new EmployeeTerminationRequestDto(
            r.Id, r.CompanyId, r.Folio, r.EmployeeId, r.EmployeeCode, r.EmployeeFullName,
            r.DepartmentName, r.PositionTitle, r.HireDate, r.TerminationDate,
            r.TerminationCauseId, r.TerminationCauseName, r.ResignationLetterProof,
            r.AssetsReturned, r.AssetsChecklistNotes, r.SupervisorApprovalStatus,
            r.SupervisorApprovedBy, r.SupervisorApprovedAtUtc, r.HrApprovalStatus,
            r.HrApprovedBy, r.HrApprovedAtUtc, r.Status, r.CreatedAtUtc
        )).ToList();
    }

    public async Task<EmployeeTerminationRequestDto> CreateTerminationRequestAsync(int companyId, CreateEmployeeTerminationRequest request)
    {
        var cause = await _context.EmployeeTerminationCauses.FirstOrDefaultAsync(c => c.Id == request.TerminationCauseId);
        var count = await _context.EmployeeTerminationRequests.CountAsync(r => r.CompanyId == companyId);
        var folio = $"BAJA-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var entity = new EmployeeTerminationRequest
        {
            CompanyId = companyId,
            Folio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeCode = request.EmployeeCode,
            EmployeeFullName = request.EmployeeFullName,
            DepartmentName = request.DepartmentName,
            PositionTitle = request.PositionTitle,
            HireDate = request.HireDate,
            TerminationDate = request.TerminationDate,
            TerminationCauseId = request.TerminationCauseId,
            TerminationCauseName = cause?.Description ?? "Baja de Personal",
            ResignationLetterProof = request.ResignationLetterProof,
            AssetsReturned = request.AssetsReturned,
            AssetsChecklistNotes = request.AssetsChecklistNotes,
            SupervisorApprovalStatus = "Pending",
            HrApprovalStatus = "Pending",
            Status = "PendingSettlement"
        };
        _context.EmployeeTerminationRequests.Add(entity);
        await _context.SaveChangesAsync();

        return new EmployeeTerminationRequestDto(
            entity.Id, entity.CompanyId, entity.Folio, entity.EmployeeId, entity.EmployeeCode, entity.EmployeeFullName,
            entity.DepartmentName, entity.PositionTitle, entity.HireDate, entity.TerminationDate,
            entity.TerminationCauseId, entity.TerminationCauseName, entity.ResignationLetterProof,
            entity.AssetsReturned, entity.AssetsChecklistNotes, entity.SupervisorApprovalStatus,
            entity.SupervisorApprovedBy, entity.SupervisorApprovedAtUtc, entity.HrApprovalStatus,
            entity.HrApprovedBy, entity.HrApprovedAtUtc, entity.Status, entity.CreatedAtUtc
        );
    }

    public async Task<EmployeeTerminationRequestDto> AuthorizeTerminationRequestAsync(int companyId, AuthorizeEmployeeTerminationRequest request)
    {
        var entity = await _context.EmployeeTerminationRequests
            .FirstOrDefaultAsync(r => r.Id == request.RequestId && r.CompanyId == companyId);

        if (entity == null)
            throw new KeyNotFoundException($"No se encontró la solicitud de baja con ID {request.RequestId}.");

        if (request.ApprovalType.Equals("Supervisor", StringComparison.OrdinalIgnoreCase))
        {
            entity.SupervisorApprovalStatus = "Approved";
            entity.SupervisorApprovedBy = request.ApprovedBy;
            entity.SupervisorApprovedAtUtc = DateTime.UtcNow;
        }
        else
        {
            entity.HrApprovalStatus = "Approved";
            entity.HrApprovedBy = request.ApprovedBy;
            entity.HrApprovedAtUtc = DateTime.UtcNow;
        }

        if (entity.SupervisorApprovalStatus == "Approved" && entity.HrApprovalStatus == "Approved")
        {
            entity.Status = "Authorized";
        }

        await _context.SaveChangesAsync();

        return new EmployeeTerminationRequestDto(
            entity.Id, entity.CompanyId, entity.Folio, entity.EmployeeId, entity.EmployeeCode, entity.EmployeeFullName,
            entity.DepartmentName, entity.PositionTitle, entity.HireDate, entity.TerminationDate,
            entity.TerminationCauseId, entity.TerminationCauseName, entity.ResignationLetterProof,
            entity.AssetsReturned, entity.AssetsChecklistNotes, entity.SupervisorApprovalStatus,
            entity.SupervisorApprovedBy, entity.SupervisorApprovedAtUtc, entity.HrApprovalStatus,
            entity.HrApprovedBy, entity.HrApprovedAtUtc, entity.Status, entity.CreatedAtUtc
        );
    }
}
