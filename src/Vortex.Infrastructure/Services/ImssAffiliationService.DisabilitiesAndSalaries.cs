using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class ImssAffiliationService
{
    #region Incapacidades Médicas IMSS
    public async Task<Result<IReadOnlyList<EmployeeMedicalDisabilityDto>>> GetDisabilitiesAsync(string? branch = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ImssDisabilityCertificates.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(branch))
            query = query.Where(x => x.DisabilityBranch == branch);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        var list = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => MapToDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmployeeMedicalDisabilityDto>>.Success(list);
    }

    public async Task<Result<EmployeeMedicalDisabilityDto>> GetDisabilityByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ImssDisabilityCertificates.FindAsync(new object[] { id }, cancellationToken);
        if (entity == null)
            return Result<EmployeeMedicalDisabilityDto>.Failure($"Incapacidad médica con ID {id} no encontrada.");

        return Result<EmployeeMedicalDisabilityDto>.Success(MapToDto(entity));
    }

    public async Task<Result<EmployeeMedicalDisabilityDto>> CreateDisabilityAsync(CreateMedicalDisabilityRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _disabilityValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<EmployeeMedicalDisabilityDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IImssAffiliationPolicy>(CurrentCompanyId);
        if (!policy.ValidateMedicalDisabilityDays(request.DisabilityBranch, request.DaysSubsidized, request.IsSt7Approved, out var policyError))
            return Result<EmployeeMedicalDisabilityDto>.Failure(policyError);

        var entity = new ImssDisabilityCertificate
        {
            CompanyId = CurrentCompanyId,
            EmployeeId = request.EmployeeId,
            EmployeeCode = request.EmployeeCode,
            EmployeeFullName = request.EmployeeFullName,
            CertificateFolio = request.CertificateFolio,
            DisabilityBranch = request.DisabilityBranch.ToUpperInvariant(),
            DisabilityType = request.DisabilityType.ToUpperInvariant(),
            DisabilityPercentage = request.DisabilityPercentage <= 0 ? 100m : request.DisabilityPercentage,
            StartDate = request.StartDate == default ? DateTime.UtcNow.Date : request.StartDate,
            EndDate = request.EndDate == default ? DateTime.UtcNow.Date.AddDays(request.DaysSubsidized) : request.EndDate,
            DaysSubsidized = request.DaysSubsidized,
            IsSt7Approved = request.IsSt7Approved,
            MedicalUnit = request.MedicalUnit,
            DoctorLicense = request.DoctorLicense,
            Status = "REGISTRADA",
            Observations = request.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.ImssDisabilityCertificates.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeMedicalDisabilityDto>.Success(MapToDto(entity));
    }

    public async Task<Result<EmployeeMedicalDisabilityDto>> AuditDisabilityAsync(int id, AuditMedicalDisabilityRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ImssDisabilityCertificates.FindAsync(new object[] { id }, cancellationToken);
        if (entity == null)
            return Result<EmployeeMedicalDisabilityDto>.Failure($"Incapacidad médica con ID {id} no encontrada.");

        entity.IsSt7Approved = request.HasSt7;
        entity.Status = request.IsApproved ? "AUDITADA" : "CANCELADA";
        if (!string.IsNullOrWhiteSpace(request.Observations))
            entity.Observations = request.Observations;

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<EmployeeMedicalDisabilityDto>.Success(MapToDto(entity));
    }
    #endregion

    #region Categorías Salariales de Operadores
    public async Task<Result<IReadOnlyList<OperatorSalaryCategoryDto>>> GetSalaryCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.OperatorSalaryCategories
            .AsNoTracking()
            .OrderBy(x => x.CategoryCode)
            .Select(x => MapToDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OperatorSalaryCategoryDto>>.Success(list);
    }

    public async Task<Result<OperatorSalaryCategoryDto>> CreateSalaryCategoryAsync(CreateOperatorSalaryCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _salaryCategoryValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<OperatorSalaryCategoryDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var exists = await _dbContext.OperatorSalaryCategories
            .AnyAsync(x => x.CategoryCode == request.CategoryCode, cancellationToken);

        if (exists)
            return Result<OperatorSalaryCategoryDto>.Failure($"Ya existe una categoría salarial con el código '{request.CategoryCode}'.");

        var entity = new OperatorSalaryCategory
        {
            CompanyId = CurrentCompanyId,
            CategoryCode = request.CategoryCode.ToUpperInvariant(),
            CategoryName = request.CategoryName,
            TripType = request.TripType.ToUpperInvariant(),
            BaseDailySalary = request.BaseDailySalary,
            PerformanceBonusPercentage = request.PerformanceBonusPercentage,
            MinimumExperienceYears = request.MinimumExperienceYears,
            IsActive = true,
            Observations = request.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.OperatorSalaryCategories.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<OperatorSalaryCategoryDto>.Success(MapToDto(entity));
    }
    #endregion
}
