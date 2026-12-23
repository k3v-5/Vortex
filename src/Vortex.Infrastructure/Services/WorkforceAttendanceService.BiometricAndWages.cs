using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceAttendanceService
{
    public async Task<Result<IReadOnlyList<BiometricAttendanceLogDto>>> GetTodayPunchesAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.BiometricAttendanceLogs
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.CheckTimestampUtc)
            .Take(100)
            .Select(x => new BiometricAttendanceLogDto(
                x.Id,
                x.CompanyId,
                x.DeviceId,
                x.DeviceName,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeFullName,
                x.CheckTimestampUtc,
                x.CheckType,
                x.LocationLatitude,
                x.LocationLongitude,
                x.VerificationMethod,
                x.IsManualOverride,
                x.OverrideJustification
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<BiometricAttendanceLogDto>>.Success(records);
    }

    public async Task<Result<BiometricAttendanceLogDto>> CreateBiometricPunchAsync(int companyId, RegisterBiometricPunchRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IWorkforceAttendancePolicy>(companyId);

        if (request.IsManualOverride && !policy.AllowManualBiometricClockOverride)
        {
            return Result<BiometricAttendanceLogDto>.Failure(
                "MANUAL_OVERRIDE_PROHIBITED",
                "La política institucional de seguridad Seguridad prohíbe capturas manuales de reloj checador.");
        }

        var entity = new BiometricAttendanceLog
        {
            CompanyId = companyId,
            DeviceId = request.DeviceId,
            DeviceName = request.DeviceName,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            CheckTimestampUtc = DateTime.UtcNow,
            CheckType = request.CheckType,
            LocationLatitude = request.LocationLatitude,
            LocationLongitude = request.LocationLongitude,
            VerificationMethod = request.VerificationMethod,
            IsManualOverride = request.IsManualOverride,
            OverrideJustification = request.OverrideJustification
        };

        _dbContext.BiometricAttendanceLogs.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new BiometricAttendanceLogDto(
            entity.Id, entity.CompanyId, entity.DeviceId, entity.DeviceName, entity.EmployeeId,
            entity.EmployeeNumber, entity.EmployeeFullName, entity.CheckTimestampUtc, entity.CheckType,
            entity.LocationLatitude, entity.LocationLongitude, entity.VerificationMethod,
            entity.IsManualOverride, entity.OverrideJustification
        );

        return Result<BiometricAttendanceLogDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<PayrollDeductionDto>>> GetDeductionsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.PayrollDeductionDefinitions
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Code)
            .Select(x => new PayrollDeductionDto(
                x.Id,
                x.CompanyId,
                x.Code,
                x.ConceptName,
                x.IsFixed,
                x.IsGlobal,
                x.IsPercentage,
                x.DefaultAmountMxn,
                x.DefaultPercentage,
                x.AppliesToOperatorsOnly,
                x.SatDeductionCode,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PayrollDeductionDto>>.Success(records);
    }

    public async Task<Result<PayrollDeductionDto>> CreateDeductionAsync(int companyId, CreateDeductionRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.PayrollDeductionDefinitions
            .AnyAsync(x => x.CompanyId == companyId && x.Code == request.Code && !x.IsDeleted, cancellationToken);

        if (exists)
            return Result<PayrollDeductionDto>.Failure("DUPLICATE_CODE", $"El código de deducción '{request.Code}' ya existe.");

        var entity = new PayrollDeductionDefinition
        {
            CompanyId = companyId,
            Code = request.Code,
            ConceptName = request.ConceptName,
            IsFixed = request.IsFixed,
            IsGlobal = request.IsGlobal,
            IsPercentage = request.IsPercentage,
            DefaultAmountMxn = request.DefaultAmountMxn,
            DefaultPercentage = request.DefaultPercentage,
            AppliesToOperatorsOnly = request.AppliesToOperatorsOnly,
            SatDeductionCode = request.SatDeductionCode,
            Status = "ACTIVE"
        };

        _dbContext.PayrollDeductionDefinitions.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new PayrollDeductionDto(
            entity.Id, entity.CompanyId, entity.Code, entity.ConceptName, entity.IsFixed,
            entity.IsGlobal, entity.IsPercentage, entity.DefaultAmountMxn, entity.DefaultPercentage,
            entity.AppliesToOperatorsOnly, entity.SatDeductionCode, entity.Status
        );

        return Result<PayrollDeductionDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<WorkforceGroupDeductionDto>>> GetGroupDeductionRulesAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.WorkforceGroupDeductionRules
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.CalculationPriority)
            .Select(x => new WorkforceGroupDeductionDto(
                x.Id,
                x.CompanyId,
                x.DeductionId,
                x.DeductionCode,
                x.DeductionConcept,
                x.TargetGroupType,
                x.Percentage,
                x.MaximumCapMxn,
                x.CalculationPriority,
                x.ApplyOnlyToTripPay,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WorkforceGroupDeductionDto>>.Success(records);
    }

    public async Task<Result<WorkforceGroupDeductionDto>> CreateGroupDeductionRuleAsync(int companyId, CreateWorkforceGroupDeductionRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new WorkforceGroupDeductionRule
        {
            CompanyId = companyId,
            DeductionId = request.DeductionId,
            DeductionCode = request.DeductionCode,
            DeductionConcept = request.DeductionConcept,
            TargetGroupType = request.TargetGroupType,
            Percentage = request.Percentage,
            MaximumCapMxn = request.MaximumCapMxn,
            CalculationPriority = request.CalculationPriority,
            ApplyOnlyToTripPay = request.ApplyOnlyToTripPay,
            Status = "ACTIVE"
        };

        _dbContext.WorkforceGroupDeductionRules.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new WorkforceGroupDeductionDto(
            entity.Id, entity.CompanyId, entity.DeductionId, entity.DeductionCode, entity.DeductionConcept,
            entity.TargetGroupType, entity.Percentage, entity.MaximumCapMxn, entity.CalculationPriority,
            entity.ApplyOnlyToTripPay, entity.Status
        );

        return Result<WorkforceGroupDeductionDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<MinimumWageTabulatorDto>>> GetMinimumWageTabulatorsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.MinimumWageTabulators
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.EffectiveDate)
            .Select(x => new MinimumWageTabulatorDto(
                x.Id,
                x.CompanyId,
                x.EffectiveDate,
                x.GeneralMinimumWageMxn,
                x.NorthernBorderMinimumWageMxn,
                x.DailyUmaMxn,
                x.DailyUmiMxn,
                x.ProfessionalWageBenchmarkMxn,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MinimumWageTabulatorDto>>.Success(records);
    }

    public async Task<Result<MinimumWageTabulatorDto>> CreateMinimumWageTabulatorAsync(int companyId, CreateMinimumWageTabulatorRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new MinimumWageTabulator
        {
            CompanyId = companyId,
            EffectiveDate = request.EffectiveDate,
            GeneralMinimumWageMxn = request.GeneralMinimumWageMxn,
            NorthernBorderMinimumWageMxn = request.NorthernBorderMinimumWageMxn,
            DailyUmaMxn = request.DailyUmaMxn,
            DailyUmiMxn = request.DailyUmiMxn,
            ProfessionalWageBenchmarkMxn = request.ProfessionalWageBenchmarkMxn,
            Status = "ACTIVE"
        };

        _dbContext.MinimumWageTabulators.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new MinimumWageTabulatorDto(
            entity.Id, entity.CompanyId, entity.EffectiveDate, entity.GeneralMinimumWageMxn,
            entity.NorthernBorderMinimumWageMxn, entity.DailyUmaMxn, entity.DailyUmiMxn,
            entity.ProfessionalWageBenchmarkMxn, entity.Status
        );

        return Result<MinimumWageTabulatorDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EmployeeSeparationReasonDto>>> GetSeparationReasonsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.EmployeeSeparationReasons
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Code)
            .Select(x => new EmployeeSeparationReasonDto(
                x.Id,
                x.CompanyId,
                x.Code,
                x.Description,
                x.SeveranceCategory,
                x.RequiresBoardApproval,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmployeeSeparationReasonDto>>.Success(records);
    }

    public async Task<Result<EmployeeSeparationReasonDto>> CreateSeparationReasonAsync(int companyId, CreateSeparationReasonRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.EmployeeSeparationReasons
            .AnyAsync(x => x.CompanyId == companyId && x.Code == request.Code && !x.IsDeleted, cancellationToken);

        if (exists)
            return Result<EmployeeSeparationReasonDto>.Failure("DUPLICATE_CODE", $"El código de motivo de baja '{request.Code}' ya existe.");

        var entity = new EmployeeSeparationReason
        {
            CompanyId = companyId,
            Code = request.Code,
            Description = request.Description,
            SeveranceCategory = request.SeveranceCategory,
            RequiresBoardApproval = request.RequiresBoardApproval,
            Status = "ACTIVE"
        };

        _dbContext.EmployeeSeparationReasons.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new EmployeeSeparationReasonDto(
            entity.Id, entity.CompanyId, entity.Code, entity.Description,
            entity.SeveranceCategory, entity.RequiresBoardApproval, entity.Status
        );

        return Result<EmployeeSeparationReasonDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OperationalIncidentDto>>> GetOperationalIncidentsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.OperationalIncidentRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.IncidentDate)
            .Select(x => new OperationalIncidentDto(
                x.Id,
                x.Folio,
                x.CompanyId,
                x.IncidentType,
                x.Severity,
                x.ReportedBy,
                x.IncidentDate,
                x.Description,
                x.ResolutionNotes,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OperationalIncidentDto>>.Success(records);
    }

    public async Task<Result<OperationalIncidentDto>> CreateOperationalIncidentAsync(int companyId, CreateOperationalIncidentRequest request, CancellationToken cancellationToken = default)
    {
        var folio = $"INC-{companyId}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

        var entity = new OperationalIncidentRecord
        {
            Folio = folio,
            CompanyId = companyId,
            IncidentType = request.IncidentType,
            Severity = request.Severity,
            ReportedBy = request.ReportedBy,
            IncidentDate = request.IncidentDate,
            Description = request.Description,
            ResolutionNotes = request.ResolutionNotes,
            Status = "OPEN"
        };

        _dbContext.OperationalIncidentRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new OperationalIncidentDto(
            entity.Id, entity.Folio, entity.CompanyId, entity.IncidentType, entity.Severity,
            entity.ReportedBy, entity.IncidentDate, entity.Description, entity.ResolutionNotes, entity.Status
        );

        return Result<OperationalIncidentDto>.Success(dto);
    }
}
