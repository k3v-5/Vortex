using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSocialSecurityService : IEmployeeSocialSecurityService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<EmployeeSocialSecurityService> _logger;

    public EmployeeSocialSecurityService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<EmployeeSocialSecurityService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<EmployeeSocialSecurityProfileDto>> CreateProfileAsync(CreateEmployeeSocialSecurityProfileRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var exists = await _dbContext.EmployeeSocialSecurityProfiles
                .AnyAsync(p => p.CompanyId == request.CompanyId && (p.EmployeeId == request.EmployeeId || p.Nss == request.Nss), cancellationToken);

            if (exists)
            {
                return Result<EmployeeSocialSecurityProfileDto>.Failure("Ya existe un expediente patronal de seguridad social registrado para este colaborador o NSS.");
            }

            var policy = _policyProvider.GetPolicy<ISocialSecurityPolicy>(request.CompanyId);
            var integrationFactor = policy.CalculateIntegrationFactor(request.SeniorityYears);
            var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, request.CompanyId, request.AffiliationDateUtc.Year, cancellationToken);
            var sbc = umaDaily > 0m
                ? policy.CalculateBaseContributionSalary(request.DailySalary, request.SeniorityYears, umaDaily)
                : Math.Round(request.DailySalary * integrationFactor, 2, MidpointRounding.AwayFromZero);

            var profile = new EmployeeSocialSecurityProfile
            {
                CompanyId = request.CompanyId,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Curp = request.Curp.Trim().ToUpperInvariant(),
                Rfc = request.Rfc.Trim().ToUpperInvariant(),
                Nss = request.Nss.Trim(),
                EmployerRegistrationNumber = request.EmployerRegistrationNumber.Trim(),
                Department = request.Department.Trim(),
                JobPosition = request.JobPosition.Trim(),
                WorkerType = request.WorkerType,
                WorkingDayType = request.WorkingDayType,
                DailySalary = request.DailySalary,
                IntegrationFactor = integrationFactor,
                BaseContributionSalarySbc = sbc,
                AffiliationDateUtc = request.AffiliationDateUtc,
                Status = SocialSecurityEmployeeStatus.Activo,
                MedicalClinicUmf = request.MedicalClinicUmf.Trim(),
                StateCodeImss = request.StateCodeImss.Trim(),
                HasInfonavitCredit = request.HasInfonavitCredit,
                HasFonacotCredit = request.HasFonacotCredit,
                Remarks = request.Remarks?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SS_SERVICE"
            };

            _dbContext.EmployeeSocialSecurityProfiles.Add(profile);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Expediente patronal IMSS creado para empleado {EmployeeNumber} con SBC {Sbc}", profile.EmployeeNumber, profile.BaseContributionSalarySbc);
            return Result<EmployeeSocialSecurityProfileDto>.Success(MapToDto(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear expediente de seguridad social para empleado {EmployeeNumber}", request.EmployeeNumber);
            return Result<EmployeeSocialSecurityProfileDto>.Failure($"Error al crear expediente de seguridad social: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeSocialSecurityProfileDto>> UpdateProfileAsync(UpdateEmployeeSocialSecurityProfileRequest request, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var profile = await _dbContext.EmployeeSocialSecurityProfiles
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == companyId, cancellationToken);

            if (profile == null)
            {
                return Result<EmployeeSocialSecurityProfileDto>.Failure("Expediente de seguridad social no encontrado.");
            }

            var policy = _policyProvider.GetPolicy<ISocialSecurityPolicy>(companyId);
            var integrationFactor = policy.CalculateIntegrationFactor(request.SeniorityYears);
            var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, companyId, ct: cancellationToken);
            var sbc = umaDaily > 0m
                ? policy.CalculateBaseContributionSalary(request.DailySalary, request.SeniorityYears, umaDaily)
                : Math.Round(request.DailySalary * integrationFactor, 2, MidpointRounding.AwayFromZero);

            profile.DailySalary = request.DailySalary;
            profile.IntegrationFactor = integrationFactor;
            profile.BaseContributionSalarySbc = sbc;
            profile.LastSbcModificationDateUtc = DateTime.UtcNow;
            profile.WorkerType = request.WorkerType;
            profile.WorkingDayType = request.WorkingDayType;
            profile.MedicalClinicUmf = request.MedicalClinicUmf.Trim();
            profile.HasInfonavitCredit = request.HasInfonavitCredit;
            profile.HasFonacotCredit = request.HasFonacotCredit;
            profile.Remarks = request.Remarks?.Trim();
            profile.UpdatedAtUtc = DateTime.UtcNow;
            profile.UpdatedBy = "SS_SERVICE";

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<EmployeeSocialSecurityProfileDto>.Success(MapToDto(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar expediente patronal IMSS ID {Id}", request.Id);
            return Result<EmployeeSocialSecurityProfileDto>.Failure($"Error al actualizar expediente: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeSocialSecurityProfileDto>> GetProfileByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.EmployeeSocialSecurityProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId, cancellationToken);

        return profile == null
            ? Result<EmployeeSocialSecurityProfileDto>.Failure("Expediente patronal no encontrado.")
            : Result<EmployeeSocialSecurityProfileDto>.Success(MapToDto(profile));
    }

    public async Task<Result<EmployeeSocialSecurityProfileDto>> GetProfileByEmployeeIdAsync(int employeeId, int companyId, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.EmployeeSocialSecurityProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.CompanyId == companyId, cancellationToken);

        return profile == null
            ? Result<EmployeeSocialSecurityProfileDto>.Failure("No se encontró expediente patronal para este colaborador.")
            : Result<EmployeeSocialSecurityProfileDto>.Success(MapToDto(profile));
    }

    public async Task<Result<IReadOnlyList<EmployeeSocialSecurityProfileDto>>> GetProfilesAsync(int companyId, SocialSecurityEmployeeStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.EmployeeSocialSecurityProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        var list = await query.OrderBy(p => p.EmployeeName).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<EmployeeSocialSecurityProfileDto>>.Success(list.Select(MapToDto).ToList());
    }


    private static EmployeeSocialSecurityProfileDto MapToDto(EmployeeSocialSecurityProfile p) => new(
        p.Id,
        p.EmployeeId,
        p.EmployeeNumber,
        p.EmployeeName,
        p.Curp,
        p.Rfc,
        p.Nss,
        p.EmployerRegistrationNumber,
        p.Department,
        p.JobPosition,
        p.WorkerType,
        p.WorkingDayType,
        p.DailySalary,
        p.IntegrationFactor,
        p.BaseContributionSalarySbc,
        p.AffiliationDateUtc,
        p.LastSbcModificationDateUtc,
        p.Status,
        p.MedicalClinicUmf,
        p.StateCodeImss,
        p.HasInfonavitCredit,
        p.HasFonacotCredit,
        p.Remarks,
        p.CompanyId
    );


}
