using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Governance;

public sealed class GovernanceRequisitionsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger _logger;

    public GovernanceRequisitionsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<List<PersonnelRequisitionDto>>> GetRequisitionsAsync(string? status = null, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var query = from r in _dbContext.PersonnelRequisitions
                    join d in _dbContext.CorporateDepartments on r.DepartmentId equals d.Id
                    join p in _dbContext.CorporateJobPositions on r.JobPositionId equals p.Id
                    join b in _dbContext.OperatingBases on r.BaseId equals b.Id
                    where r.CompanyId == companyId
                    select new { r, DepartmentName = d.Name, JobPositionTitle = p.Title, BaseName = b.Name };

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.r.Status == st);
        }

        var rawList = await query.OrderByDescending(x => x.r.CreatedAtUtc).ToListAsync(cancellationToken);
        var reqIds = rawList.Select(x => x.r.Id).ToList();

        var evidences = await (from ev in _dbContext.PersonnelRequisitionDocumentEvidences
                               join it in _dbContext.RequisitionChecklistItems on ev.ChecklistItemId equals it.Id
                               where ev.CompanyId == companyId && reqIds.Contains(ev.RequisitionId)
                               select new { ev, ItemDescription = it.ItemDescription })
                              .ToListAsync(cancellationToken);

        var list = rawList.Select(x =>
        {
            var evList = evidences.Where(e => e.ev.RequisitionId == x.r.Id).Select(e => new PersonnelRequisitionDocumentEvidenceDto(
                e.ev.Id, e.ev.CompanyId, e.ev.RequisitionId, e.ev.ChecklistItemId, e.ItemDescription,
                e.ev.CandidateName, e.ev.FileName, e.ev.FileUrl, e.ev.DocumentExpiryDateUtc,
                e.ev.VerificationStatus, e.ev.VerifiedByName, e.ev.VerificationNotes, e.ev.CreatedAtUtc)).ToList();

            return new PersonnelRequisitionDto(
                x.r.Id, x.r.CompanyId, x.r.Folio, x.r.DepartmentId, x.DepartmentName,
                x.r.JobPositionId, x.JobPositionTitle, x.r.BaseId, x.BaseName, x.r.DirectBossName,
                x.r.PositionsRequestedCount, x.r.ContractType, x.r.RequisitionReason,
                x.r.MinOfferedSalaryMxn, x.r.MaxOfferedSalaryMxn, x.r.RequestedByName,
                x.r.HrApproverName, x.r.HrApprovalDateUtc, x.r.DirectorApproverName, x.r.DirectorApprovalDateUtc,
                x.r.Status, x.r.RejectionReason, x.r.InternalCandidatePreferred, x.r.Notes, x.r.CreatedAtUtc, evList);
        }).ToList();

        return Result<List<PersonnelRequisitionDto>>.Success(list);
    }

    public async Task<Result<PersonnelRequisitionDto>> CreateRequisitionAsync(CreatePersonnelRequisitionRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<ICorporateGovernancePolicy>(companyId);

        var maxVacancies = policy.GetMaxPersonnelPerRequisition();
        if (request.PositionsRequestedCount > maxVacancies)
            return Result<PersonnelRequisitionDto>.Failure($"El número de vacantes solicitadas ({request.PositionsRequestedCount}) supera el límite permitido por política institucional ({maxVacancies}).");

        var maxSalaryPolicy = policy.GetMaxRequisitionSalaryWithoutBoardApproval();
        if (request.MaxOfferedSalaryMxn > maxSalaryPolicy)
            return Result<PersonnelRequisitionDto>.Failure($"El salario ofertado (${request.MaxOfferedSalaryMxn:N2} MXN) excede el tope de ${maxSalaryPolicy:N2} MXN sin aprobación expresa del Consejo Directivo.");

        var dept = await _dbContext.CorporateDepartments.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.DepartmentId, cancellationToken);
        if (dept == null) return Result<PersonnelRequisitionDto>.Failure("El departamento solicitante no existe.");

        var pos = await _dbContext.CorporateJobPositions.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.JobPositionId, cancellationToken);
        if (pos == null) return Result<PersonnelRequisitionDto>.Failure("El puesto laboral no existe.");

        var baseEntity = await _dbContext.OperatingBases.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.BaseId, cancellationToken);
        if (baseEntity == null) return Result<PersonnelRequisitionDto>.Failure("La terminal o base no existe.");

        var folioCount = await _dbContext.PersonnelRequisitions.CountAsync(e => e.CompanyId == companyId, cancellationToken) + 1;
        var req = new PersonnelRequisition
        {
            CompanyId = companyId,
            Folio = $"REQ-{DateTime.UtcNow.Year}-{folioCount:D4}",
            DepartmentId = request.DepartmentId,
            JobPositionId = request.JobPositionId,
            BaseId = request.BaseId,
            DirectBossName = request.DirectBossName.Trim(),
            PositionsRequestedCount = request.PositionsRequestedCount,
            ContractType = request.ContractType.Trim().ToUpperInvariant(),
            RequisitionReason = request.RequisitionReason.Trim().ToUpperInvariant(),
            MinOfferedSalaryMxn = request.MinOfferedSalaryMxn,
            MaxOfferedSalaryMxn = request.MaxOfferedSalaryMxn,
            RequestedByName = request.RequestedByName.Trim(),
            Status = "PENDIENTE",
            InternalCandidatePreferred = request.InternalCandidatePreferred,
            Notes = request.Notes.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.PersonnelRequisitions.Add(req);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PersonnelRequisitionDto>.Success(new PersonnelRequisitionDto(
            req.Id, req.CompanyId, req.Folio, req.DepartmentId, dept.Name,
            req.JobPositionId, pos.Title, req.BaseId, baseEntity.Name, req.DirectBossName,
            req.PositionsRequestedCount, req.ContractType, req.RequisitionReason,
            req.MinOfferedSalaryMxn, req.MaxOfferedSalaryMxn, req.RequestedByName,
            req.HrApproverName, req.HrApprovalDateUtc, req.DirectorApproverName, req.DirectorApprovalDateUtc,
            req.Status, req.RejectionReason, req.InternalCandidatePreferred, req.Notes, req.CreatedAtUtc,
            new List<PersonnelRequisitionDocumentEvidenceDto>()));
    }

    public async Task<Result<PersonnelRequisitionDto>> ApproveByHrAsync(int requisitionId, ApproveRequisitionByHrRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var req = await _dbContext.PersonnelRequisitions.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == requisitionId, cancellationToken);
        if (req == null) return Result<PersonnelRequisitionDto>.Failure("La requisición no existe.");
        if (req.Status != "PENDIENTE")
            return Result<PersonnelRequisitionDto>.Failure($"No se puede aprobar por RH una requisición con estatus '{req.Status}'.");

        req.HrApproverName = request.ApproverName.Trim();
        req.HrApprovalDateUtc = DateTime.UtcNow;
        req.Status = "APROBADA_RH";
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = request.ApproverName.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetRequisitionsAsync(null, cancellationToken);
        return Result<PersonnelRequisitionDto>.Success(result.Value?.FirstOrDefault(x => x.Id == requisitionId)!);
    }

    public async Task<Result<PersonnelRequisitionDto>> ApproveByDirectorAsync(int requisitionId, ApproveRequisitionByDirectorRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<ICorporateGovernancePolicy>(companyId);

        var req = await _dbContext.PersonnelRequisitions.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == requisitionId, cancellationToken);
        if (req == null) return Result<PersonnelRequisitionDto>.Failure("La requisición no existe.");
        if (req.Status != "APROBADA_RH")
            return Result<PersonnelRequisitionDto>.Failure($"La requisición requiere validación previa de Capital Humano antes de Dirección General (Estatus actual: {req.Status}).");

        var pos = await _dbContext.CorporateJobPositions.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == req.JobPositionId, cancellationToken);
        var requiresDir = policy.RequiresDualDirectorApprovalForExecutivePositions(pos?.WorkerCategory ?? "OPERATIVO", req.MaxOfferedSalaryMxn);
        _logger.LogInformation("Autorización de Dirección para Requisición {Folio}: DualApprovalRequired={RequiresDir}", req.Folio, requiresDir);

        req.DirectorApproverName = request.ApproverName.Trim();
        req.DirectorApprovalDateUtc = DateTime.UtcNow;
        req.Status = "APROBADA_DIR";
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = request.ApproverName.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetRequisitionsAsync(null, cancellationToken);
        return Result<PersonnelRequisitionDto>.Success(result.Value?.FirstOrDefault(x => x.Id == requisitionId)!);
    }

    public async Task<Result<PersonnelRequisitionDto>> RejectRequisitionAsync(int requisitionId, RejectRequisitionRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var req = await _dbContext.PersonnelRequisitions.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == requisitionId, cancellationToken);
        if (req == null) return Result<PersonnelRequisitionDto>.Failure("La requisición no existe.");

        req.Status = "RECHAZADA";
        req.RejectionReason = request.RejectionReason.Trim();
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = request.ApproverName.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetRequisitionsAsync(null, cancellationToken);
        return Result<PersonnelRequisitionDto>.Success(result.Value?.FirstOrDefault(x => x.Id == requisitionId)!);
    }

    public async Task<Result<PersonnelRequisitionDocumentEvidenceDto>> AttachRequisitionEvidenceAsync(int requisitionId, AttachRequisitionEvidenceRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var req = await _dbContext.PersonnelRequisitions.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == requisitionId, cancellationToken);
        if (req == null) return Result<PersonnelRequisitionDocumentEvidenceDto>.Failure("La requisición especificada no existe.");

        var item = await _dbContext.RequisitionChecklistItems.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.ChecklistItemId, cancellationToken);
        if (item == null) return Result<PersonnelRequisitionDocumentEvidenceDto>.Failure("El requisito documental de checklist no existe.");

        var evidence = new PersonnelRequisitionDocumentEvidence
        {
            CompanyId = companyId,
            RequisitionId = requisitionId,
            ChecklistItemId = request.ChecklistItemId,
            CandidateName = request.CandidateName.Trim(),
            FileName = request.FileName.Trim(),
            FileUrl = request.FileUrl.Trim(),
            DocumentExpiryDateUtc = request.DocumentExpiryDateUtc,
            VerificationStatus = "VALIDADO",
            VerifiedByName = "SISTEMA_PORTAL_TALENTO",
            VerificationNotes = request.Notes?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.PersonnelRequisitionDocumentEvidences.Add(evidence);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PersonnelRequisitionDocumentEvidenceDto>.Success(new PersonnelRequisitionDocumentEvidenceDto(
            evidence.Id, evidence.CompanyId, evidence.RequisitionId, evidence.ChecklistItemId, item.ItemDescription,
            evidence.CandidateName, evidence.FileName, evidence.FileUrl, evidence.DocumentExpiryDateUtc,
            evidence.VerificationStatus, evidence.VerifiedByName, evidence.VerificationNotes, evidence.CreatedAtUtc));
    }
}
