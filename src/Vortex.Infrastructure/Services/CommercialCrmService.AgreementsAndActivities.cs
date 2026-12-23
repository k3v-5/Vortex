using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CommercialCrmService
{
    public async Task<PagedResult<CommercialSalesAgreementDto>> GetSalesAgreementsPagedAsync(int companyId, int page, int pageSize, string? status, CancellationToken ct = default)
    {

        var query = _dbContext.CommercialSalesAgreements.AsNoTracking().Where(a => a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(a => a.AgreementStatus == status);
        }

        int total = await query.CountAsync(ct);

        var items = await query.OrderByDescending(a => a.ValidFrom)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new CommercialSalesAgreementDto(
                a.Id,
                a.CompanyId,
                a.AgreementFolio,
                a.CrmCompanyAccountId,
                "Cliente Corporativo",
                a.AgreementTitle,
                a.ValidFrom,
                a.ValidTo,
                a.AgreedFreightRate,
                a.RateType,
                a.RequiresCofeprisValidation,
                a.CofeprisSector,
                a.SanitaryRegistrationNumber,
                a.AgreementStatus,
                a.ApprovedBy,
                a.ApprovedAtUtc,
                a.ApprovalComments,
                a.SecurityTokenSha256
            )).ToListAsync(ct);

        return PagedResult<CommercialSalesAgreementDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<CommercialSalesAgreementDto>> GetSalesAgreementByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var a = await _dbContext.CommercialSalesAgreements.AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (a == null)
            return Result<CommercialSalesAgreementDto>.Failure("Convenio comercial no encontrado.");

        return Result<CommercialSalesAgreementDto>.Success(new CommercialSalesAgreementDto(
            a.Id,
            a.CompanyId,
            a.AgreementFolio,
            a.CrmCompanyAccountId,
            "Cuenta Comercial",
            a.AgreementTitle,
            a.ValidFrom,
            a.ValidTo,
            a.AgreedFreightRate,
            a.RateType,
            a.RequiresCofeprisValidation,
            a.CofeprisSector,
            a.SanitaryRegistrationNumber,
            a.AgreementStatus,
            a.ApprovedBy,
            a.ApprovedAtUtc,
            a.ApprovalComments,
            a.SecurityTokenSha256
        ));
    }

    public async Task<Result<CommercialSalesAgreementDto>> CreateSalesAgreementAsync(int companyId, CreateSalesAgreementRequest request, string user, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialCrmPolicy>(companyId);

        if (request.RequiresCofeprisValidation && !policy.ValidateCofeprisCompliance(request.CofeprisSector, request.SanitaryRegistrationNumber))
        {
            return Result<CommercialSalesAgreementDto>.Failure("El convenio requiere registro sanitario COFEPRIS válido conforme a la política corporativa.");
        }

        string folio = $"CNV-{DateTime.UtcNow.Year}-{Random.Shared.Next(10000, 99999)}";
        string token = ComputeTokenHash($"{folio}:{request.CrmCompanyAccountId}:{request.AgreedFreightRate:F2}");

        var agreement = new CommercialSalesAgreement
        {
            CompanyId = companyId,
            AgreementFolio = folio,
            CrmCompanyAccountId = request.CrmCompanyAccountId,
            AgreementTitle = request.AgreementTitle.Trim(),
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo,
            AgreedFreightRate = request.AgreedFreightRate,
            RateType = request.RateType,
            RequiresCofeprisValidation = request.RequiresCofeprisValidation,
            CofeprisSector = request.CofeprisSector,
            SanitaryRegistrationNumber = request.SanitaryRegistrationNumber,
            AgreementStatus = "PENDING_APPROVAL",
            SecurityTokenSha256 = token,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.CommercialSalesAgreements.Add(agreement);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CommercialSalesAgreementDto>.Success(new CommercialSalesAgreementDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementFolio,
            agreement.CrmCompanyAccountId,
            "Cuenta Comercial",
            agreement.AgreementTitle,
            agreement.ValidFrom,
            agreement.ValidTo,
            agreement.AgreedFreightRate,
            agreement.RateType,
            agreement.RequiresCofeprisValidation,
            agreement.CofeprisSector,
            agreement.SanitaryRegistrationNumber,
            agreement.AgreementStatus,
            agreement.ApprovedBy,
            agreement.ApprovedAtUtc,
            agreement.ApprovalComments,
            agreement.SecurityTokenSha256
        ));
    }

    public async Task<Result<CommercialSalesAgreementDto>> AuthorizeSalesAgreementAsync(int companyId, AuthorizeSalesAgreementRequest request, CancellationToken ct = default)
    {
        var agreement = await _dbContext.CommercialSalesAgreements.FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.AgreementId, ct);
        if (agreement == null) return Result<CommercialSalesAgreementDto>.Failure("Convenio de venta no encontrado.");

        agreement.AgreementStatus = "AUTHORIZED";
        agreement.ApprovedBy = request.ApprovedBy.Trim();
        agreement.ApprovedAtUtc = DateTime.UtcNow;
        agreement.ApprovalComments = request.Comments ?? "Convenio formalizado conforme a tabulador comercial.";
        agreement.SecurityTokenSha256 = ComputeTokenHash($"{agreement.AgreementFolio}:{agreement.CrmCompanyAccountId}:AUTHORIZED:{agreement.ApprovedBy}");
        agreement.UpdatedAtUtc = DateTime.UtcNow;
        agreement.UpdatedBy = request.ApprovedBy;

        await _dbContext.SaveChangesAsync(ct);

        return Result<CommercialSalesAgreementDto>.Success(new CommercialSalesAgreementDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementFolio,
            agreement.CrmCompanyAccountId,
            "Cuenta Comercial",
            agreement.AgreementTitle,
            agreement.ValidFrom,
            agreement.ValidTo,
            agreement.AgreedFreightRate,
            agreement.RateType,
            agreement.RequiresCofeprisValidation,
            agreement.CofeprisSector,
            agreement.SanitaryRegistrationNumber,
            agreement.AgreementStatus,
            agreement.ApprovedBy,
            agreement.ApprovedAtUtc,
            agreement.ApprovalComments,
            agreement.SecurityTokenSha256
        ));
    }

    public async Task<Result<List<CrmActivityScheduleDto>>> GetScheduledActivitiesAsync(int companyId, int? executiveId, CancellationToken ct = default)
    {
        var query = _dbContext.CrmActivitySchedules.AsNoTracking().Where(a => a.CompanyId == companyId);
        if (executiveId.HasValue && executiveId.Value > 0)
        {
            query = query.Where(a => a.ExecutiveId == executiveId.Value);
        }

        var list = await query.OrderBy(a => a.ScheduledStartUtc)
            .Select(a => new CrmActivityScheduleDto(
                a.Id,
                a.CompanyId,
                a.CrmCompanyAccountId,
                "Cliente Asignado",
                a.ExecutiveId,
                null,
                a.ActivityType,
                a.Subject,
                a.Description,
                a.ScheduledStartUtc,
                a.ScheduledEndUtc,
                a.ActivityStatus,
                a.OutcomeNotes
            )).ToListAsync(ct);

        return Result<List<CrmActivityScheduleDto>>.Success(list);
    }

    public async Task<Result<CrmActivityScheduleDto>> ScheduleActivityAsync(int companyId, ScheduleCrmActivityRequest request, string user, CancellationToken ct = default)
    {
        var activity = new CrmActivitySchedule
        {
            CompanyId = companyId,
            CrmCompanyAccountId = request.CrmCompanyAccountId,
            ExecutiveId = request.ExecutiveId,
            ActivityType = request.ActivityType,
            Subject = request.Subject.Trim(),
            Description = request.Description.Trim(),
            ScheduledStartUtc = request.ScheduledStartUtc,
            ScheduledEndUtc = request.ScheduledEndUtc,
            ActivityStatus = "SCHEDULED",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.CrmActivitySchedules.Add(activity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CrmActivityScheduleDto>.Success(new CrmActivityScheduleDto(
            activity.Id,
            activity.CompanyId,
            activity.CrmCompanyAccountId,
            "Cuenta Comercial",
            activity.ExecutiveId,
            null,
            activity.ActivityType,
            activity.Subject,
            activity.Description,
            activity.ScheduledStartUtc,
            activity.ScheduledEndUtc,
            activity.ActivityStatus,
            activity.OutcomeNotes
        ));
    }

    public async Task<Result<CrmActivityScheduleDto>> CompleteActivityAsync(int companyId, CompleteCrmActivityRequest request, string user, CancellationToken ct = default)
    {
        var act = await _dbContext.CrmActivitySchedules.FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.ActivityId, ct);
        if (act == null) return Result<CrmActivityScheduleDto>.Failure("Actividad no encontrada.");

        act.ActivityStatus = "COMPLETED";
        act.OutcomeNotes = request.OutcomeNotes.Trim();
        act.UpdatedAtUtc = DateTime.UtcNow;
        act.UpdatedBy = user;

        await _dbContext.SaveChangesAsync(ct);

        return Result<CrmActivityScheduleDto>.Success(new CrmActivityScheduleDto(
            act.Id,
            act.CompanyId,
            act.CrmCompanyAccountId,
            "Cuenta Comercial",
            act.ExecutiveId,
            null,
            act.ActivityType,
            act.Subject,
            act.Description,
            act.ScheduledStartUtc,
            act.ScheduledEndUtc,
            act.ActivityStatus,
            act.OutcomeNotes
        ));
    }
}
