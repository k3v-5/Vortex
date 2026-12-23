using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<IReadOnlyList<PersonnelRequisitionAuthorizationDto>>> ListPersonnelRequisitionAuthorizationsLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? profileRole = null,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var query = _dbContext.PersonnelRequisitionAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(r => r.Status == upperStatus);
            }

            if (startDate.HasValue)
            {
                var startUtc = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(r => r.RequestDate >= startUtc);
            }

            if (endDate.HasValue)
            {
                var endUtc = DateTime.SpecifyKind(endDate.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
                query = query.Where(r => r.RequestDate <= endUtc);
            }

            var list = await query
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new PersonnelRequisitionAuthorizationDto(
                    r.Id,
                    r.CompanyId,
                    r.RequisitionNumber,
                    r.DepartmentId,
                    r.DepartmentName,
                    r.JobPositionId,
                    r.JobPositionTitle,
                    r.RequestedHeadcount,
                    r.MonthlySalaryBudget,
                    r.RequiredStartDate,
                    r.Status,
                    r.HumanResourcesApprovalDate,
                    r.HumanResourcesApprovedBy,
                    r.ExecutiveApprovalDate,
                    r.ExecutiveApprovedBy,
                    r.RequestedBy,
                    r.RequestDate,
                    r.Comments))
                .ToListAsync(ct);

            return Result<IReadOnlyList<PersonnelRequisitionAuthorizationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<PersonnelRequisitionAuthorizationDto>>.Failure($"Error al listar autorizaciones de requisiciones: {ex.Message}");
        }
    }

    public async Task<Result<PersonnelRequisitionAuthorizationDto>> GetPersonnelRequisitionAuthorizationByIdLegacyAsync(
        int companyId,
        long id,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var record = await _dbContext.PersonnelRequisitionAuthorizationRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<PersonnelRequisitionAuthorizationDto>.Failure($"No se encontró la requisición con ID {id}.");
            }

            var dto = new PersonnelRequisitionAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.RequisitionNumber,
                record.DepartmentId,
                record.DepartmentName,
                record.JobPositionId,
                record.JobPositionTitle,
                record.RequestedHeadcount,
                record.MonthlySalaryBudget,
                record.RequiredStartDate,
                record.Status,
                record.HumanResourcesApprovalDate,
                record.HumanResourcesApprovedBy,
                record.ExecutiveApprovalDate,
                record.ExecutiveApprovedBy,
                record.RequestedBy,
                record.RequestDate,
                record.Comments);

            return Result<PersonnelRequisitionAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<PersonnelRequisitionAuthorizationDto>.Failure($"Error al obtener requisición: {ex.Message}");
        }
    }

    public async Task<Result<PersonnelRequisitionAuthorizationDto>> CreatePersonnelRequisitionAuthorizationLegacyAsync(
        int companyId,
        CreatePersonnelRequisitionAuthorizationRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var record = new PersonnelRequisitionAuthorizationRecord
            {
                CompanyId = effectiveCompanyId,
                RequisitionNumber = request.RequisitionNumber.Trim(),
                DepartmentId = request.DepartmentId,
                DepartmentName = request.DepartmentName.Trim(),
                JobPositionId = request.JobPositionId,
                JobPositionTitle = request.JobPositionTitle.Trim(),
                RequestedHeadcount = request.RequestedHeadcount,
                MonthlySalaryBudget = request.MonthlySalaryBudget,
                RequiredStartDate = request.RequiredStartDate,
                Status = "PENDIENTE",
                RequestedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                RequestDate = DateTime.UtcNow,
                Comments = request.Comments?.Trim(),
                CreatedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.PersonnelRequisitionAuthorizationRecords.Add(record);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new PersonnelRequisitionAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.RequisitionNumber,
                record.DepartmentId,
                record.DepartmentName,
                record.JobPositionId,
                record.JobPositionTitle,
                record.RequestedHeadcount,
                record.MonthlySalaryBudget,
                record.RequiredStartDate,
                record.Status,
                record.HumanResourcesApprovalDate,
                record.HumanResourcesApprovedBy,
                record.ExecutiveApprovalDate,
                record.ExecutiveApprovedBy,
                record.RequestedBy,
                record.RequestDate,
                record.Comments);

            return Result<PersonnelRequisitionAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<PersonnelRequisitionAuthorizationDto>.Failure($"Error al crear requisición de personal: {ex.Message}");
        }
    }

    public async Task<Result<int>> AuthorizePersonnelRequisitionsBatchLegacyAsync(
        int companyId,
        AuthorizePersonnelRequisitionsBatchRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            if (request.RequisitionIds == null || request.RequisitionIds.Count == 0)
            {
                return Result<int>.Failure("Debe seleccionar al menos una requisicion del personal.");
            }

            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var records = await _dbContext.PersonnelRequisitionAuthorizationRecords
                .Where(r => request.RequisitionIds.Contains(r.Id) && r.CompanyId == effectiveCompanyId && !r.IsDeleted)
                .ToListAsync(ct);

            var count = 0;
            var approvalDate = request.ApprovalDate ?? DateTime.UtcNow;
            var upperRole = request.ProfileRole?.Trim().ToUpperInvariant() ?? "ADMINISTRADOR";

            foreach (var r in records)
            {
                if (upperRole == "CAPITAL HUMANO")
                {
                    r.HumanResourcesApprovalDate = approvalDate;
                    r.HumanResourcesApprovedBy = string.IsNullOrWhiteSpace(username) ? "RH" : username.Trim();
                }
                else if (upperRole == "DIRECCION" || upperRole == "ADMINISTRADOR")
                {
                    r.ExecutiveApprovalDate = approvalDate;
                    r.ExecutiveApprovedBy = string.IsNullOrWhiteSpace(username) ? "DIRECCION" : username.Trim();
                    r.Status = "AUTORIZADA"; // Dirección otorga autorización final
                }

                r.UpdatedAtUtc = DateTime.UtcNow;
                r.UpdatedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
                count++;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(count);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Error al autorizar lote de requisiciones: {ex.Message}");
        }
    }

    public async Task<Result<PersonnelRequisitionsSummaryDto>> GetPersonnelRequisitionsSummaryLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
            var records = await _dbContext.PersonnelRequisitionAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted)
                .ToListAsync(ct);

            var total = records.Count;
            var pending = records.Count(r => r.Status == "PENDIENTE");
            var authorized = records.Count(r => r.Status == "AUTORIZADA");
            var rejected = records.Count(r => r.Status == "RECHAZADA");
            var totalBudget = records.Sum(r => r.MonthlySalaryBudget);

            var summary = new PersonnelRequisitionsSummaryDto(total, pending, authorized, rejected, totalBudget);
            return Result<PersonnelRequisitionsSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<PersonnelRequisitionsSummaryDto>.Failure($"Error al obtener resumen de requisiciones: {ex.Message}");
        }
    }
}
