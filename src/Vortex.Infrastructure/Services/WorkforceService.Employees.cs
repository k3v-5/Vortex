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
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<List<EmployeeMasterDto>>> GetEmployeesAsync(
        int companyId,
        string? workerType = null,
        string? status = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, cancellationToken);

        var query = _dbContext.EmployeeMasters
            .Include(e => e.Address)
            .Include(e => e.EmploymentRecord)
            .Include(e => e.SocialSecurity)
            .Include(e => e.DriverLicenses.Where(l => !l.IsDeleted))
            .Include(e => e.BankAccounts.Where(b => !b.IsDeleted))
            .Where(e => e.CompanyId == companyId && !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(workerType))
        {
            query = query.Where(e => e.WorkerType == workerType);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(e => e.EmploymentStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var st = searchTerm.Trim().ToLower();
            query = query.Where(e =>
                e.FullName.ToLower().Contains(st) ||
                e.EmployeeNumber.ToLower().Contains(st) ||
                e.Rfc.ToLower().Contains(st) ||
                e.Curp.ToLower().Contains(st));
        }

        var list = await query
            .OrderBy(e => e.EmployeeNumber)
            .ToListAsync(cancellationToken);

        var dtos = list.Select(MapToMasterDto).ToList();
        return Result<List<EmployeeMasterDto>>.Success(dtos);
    }

    public async Task<Result<EmployeeMasterDto>> GetEmployeeByIdAsync(int companyId, int employeeId, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, cancellationToken);

        var employee = await _dbContext.EmployeeMasters
            .Include(e => e.Address)
            .Include(e => e.EmploymentRecord)
            .Include(e => e.SocialSecurity)
            .Include(e => e.DriverLicenses.Where(l => !l.IsDeleted))
            .Include(e => e.BankAccounts.Where(b => !b.IsDeleted))
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, cancellationToken);

        if (employee == null)
        {
            return Result<EmployeeMasterDto>.Failure($"No se encontró al trabajador con ID {employeeId}.");
        }

        return Result<EmployeeMasterDto>.Success(MapToMasterDto(employee));
    }

    public async Task<Result<EmployeeMasterDto>> CreateEmployeeAsync(CreateEmployeeMasterRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IWorkforcePolicy>(request.CompanyId);

        var exists = await _dbContext.EmployeeMasters
            .AnyAsync(e => e.CompanyId == request.CompanyId && e.EmployeeNumber == request.EmployeeNumber && !e.IsDeleted, cancellationToken);
        if (exists)
        {
            return Result<EmployeeMasterDto>.Failure($"Ya existe un trabajador registrado con el número de nómina '{request.EmployeeNumber}'.");
        }

        var fullName = $"{request.FirstName} {(string.IsNullOrWhiteSpace(request.MiddleName) ? "" : request.MiddleName + " ")}{request.LastName} {(string.IsNullOrWhiteSpace(request.SecondLastName) ? "" : request.SecondLastName)}".Trim();
        var signaturePayload = $"{request.CompanyId}|{request.EmployeeNumber}|{request.Rfc}|{request.Curp}|{request.DateOfBirth:yyyyMMdd}|VORTEX-WORKFORCE";
        var signature = ComputeSha256(signaturePayload);

        var employee = new EmployeeMaster
        {
            CompanyId = request.CompanyId,
            EmployeeNumber = request.EmployeeNumber,
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            LastName = request.LastName,
            SecondLastName = request.SecondLastName,
            FullName = fullName,
            Nickname = request.Nickname,
            DateOfBirth = request.DateOfBirth,
            Rfc = request.Rfc.ToUpperInvariant(),
            Curp = request.Curp.ToUpperInvariant(),
            Gender = request.Gender,
            BloodType = request.BloodType,
            MaritalStatus = request.MaritalStatus,
            DepartmentId = request.DepartmentId,
            DepartmentName = request.DepartmentName,
            PositionId = request.PositionId,
            PositionTitle = request.PositionTitle,
            ImmediateSupervisorId = request.ImmediateSupervisorId,
            ImmediateSupervisorName = request.ImmediateSupervisorName,
            WorkerType = request.WorkerType,
            EmploymentStatus = "ACTIVE",
            IsExternalContractor = request.IsExternalContractor,
            IsExecutive = request.IsExecutive,
            IsUnionMember = request.IsUnionMember,
            UnionName = request.UnionName,
            DigitalSignatureSha256 = signature,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "RRHH_ADMIN"
        };

        _dbContext.EmployeeMasters.Add(employee);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var address = new EmployeeAddress
        {
            CompanyId = request.CompanyId,
            EmployeeId = employee.Id,
            Street = request.Street ?? "Av. de los Transportistas",
            ExternalNumber = request.ExternalNumber ?? "100",
            Neighborhood = "Zona Industrial",
            Municipality = request.Municipality ?? "Apodaca",
            State = request.State ?? "Nuevo León",
            PostalCode = request.PostalCode ?? "66600",
            MobilePhone = request.MobilePhone,
            Country = "MEXICO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "RRHH_ADMIN"
        };
        _dbContext.EmployeeAddresses.Add(address);

        var dailyWage = request.DailyWage;
        var sdi = Math.Round(dailyWage * 1.0493m, 4); 
        var empRecord = new EmployeeEmploymentRecord
        {
            CompanyId = request.CompanyId,
            EmployeeId = employee.Id,
            ContractType = request.ContractType,
            HireDate = request.HireDate,
            OriginalHireDate = request.HireDate,
            ProbationDays = policy.MinimumProbationDays,
            DailyWage = dailyWage,
            IntegratedDailyWage = sdi,
            MonthlyWage = dailyWage * 30,
            PaymentFrequency = request.PaymentFrequency,
            WorkShift = "DAY",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "RRHH_ADMIN"
        };
        _dbContext.EmployeeEmploymentRecords.Add(empRecord);

        var sbc = request.BaseContributionSalarySbc.GetValueOrDefault(sdi);
        var nss = string.IsNullOrWhiteSpace(request.SocialSecurityNumber) ? "34080000001" : request.SocialSecurityNumber;
        var socialSecurity = new EmployeeSocialSecurityRecord
        {
            CompanyId = request.CompanyId,
            EmployeeId = employee.Id,
            SocialSecurityNumber = nss,
            BaseContributionSalarySbc = sbc,
            EmployerRegistrationNumber = "Y6712345101",
            ImssClinicNumber = "UMF-19",
            ImssRegistrationDate = request.HireDate,
            HasInfonavitCredit = false,
            SatTaxRegimeCode = "605",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "RRHH_ADMIN"
        };
        _dbContext.EmployeeSocialSecurityRecords.Add(socialSecurity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Trabajador creado exitosamente: {EmployeeNumber} - {FullName} (Company: {CompanyId})",
            employee.EmployeeNumber, employee.FullName, employee.CompanyId);

        return await GetEmployeeByIdAsync(request.CompanyId, employee.Id, cancellationToken);
    }

    public async Task<Result<bool>> TerminateEmployeeAsync(int companyId, int employeeId, string reason, DateTime terminationDate, string authorizedBy, CancellationToken cancellationToken = default)
    {
        var employee = await _dbContext.EmployeeMasters
            .Include(e => e.EmploymentRecord)
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, cancellationToken);

        if (employee == null)
        {
            return Result<bool>.Failure($"No existe el trabajador con ID {employeeId}.");
        }

        employee.EmploymentStatus = "TERMINATED";
        employee.UpdatedAtUtc = DateTime.UtcNow;
        employee.UpdatedBy = authorizedBy;

        if (employee.EmploymentRecord != null)
        {
            employee.EmploymentRecord.TerminationDate = terminationDate;
            employee.EmploymentRecord.TerminationReason = reason;
            employee.EmploymentRecord.UpdatedAtUtc = DateTime.UtcNow;
            employee.EmploymentRecord.UpdatedBy = authorizedBy;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Trabajador dado de baja: {EmployeeNumber} - Motivo: {Reason} (Company: {CompanyId})",
            employee.EmployeeNumber, reason, companyId);

        return Result<bool>.Success(true);
    }
}
