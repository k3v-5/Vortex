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
    #region Conceptos Maestros de Deducción
    public async Task<Result<IReadOnlyList<PayrollDeductionConceptDto>>> GetDeductionConceptsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.PayrollDeductionConcepts
            .AsNoTracking()
            .OrderBy(x => x.DeductionCode)
            .Select(x => MapToDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PayrollDeductionConceptDto>>.Success(list);
    }

    public async Task<Result<PayrollDeductionConceptDto>> CreateDeductionConceptAsync(CreatePayrollDeductionConceptRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _deductionConceptValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PayrollDeductionConceptDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var exists = await _dbContext.PayrollDeductionConcepts
            .AnyAsync(x => x.DeductionCode == request.DeductionCode, cancellationToken);

        if (exists)
            return Result<PayrollDeductionConceptDto>.Failure($"Ya existe un concepto de deducción con el código '{request.DeductionCode}'.");

        var entity = new PayrollDeductionConcept
        {
            CompanyId = CurrentCompanyId,
            DeductionCode = request.DeductionCode.ToUpperInvariant(),
            ConceptName = request.ConceptName,
            DeductionCategory = request.DeductionCategory.ToUpperInvariant(),
            SatDeductionCode = request.SatDeductionCode,
            IsRecurring = request.IsRecurring,
            DefaultPercentage = request.DefaultPercentage,
            DefaultAmount = request.DefaultAmount,
            ApplyToOperatorsOnly = request.ApplyToOperatorsOnly,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.PayrollDeductionConcepts.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PayrollDeductionConceptDto>.Success(MapToDto(entity));
    }
    #endregion

    #region Reglas de Deducción por Grupo
    public async Task<Result<IReadOnlyList<GroupDeductionRuleDto>>> GetGroupDeductionRulesAsync(string? targetGroup = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.GroupDeductionRules.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(targetGroup))
            query = query.Where(x => x.TargetGroup == targetGroup);

        var list = await query
            .OrderBy(x => x.DeductionCode)
            .Select(x => MapToDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<GroupDeductionRuleDto>>.Success(list);
    }

    public async Task<Result<GroupDeductionRuleDto>> CreateGroupDeductionRuleAsync(CreateGroupDeductionRuleRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _groupDeductionValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<GroupDeductionRuleDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var entity = new GroupDeductionRule
        {
            CompanyId = CurrentCompanyId,
            DeductionConceptId = request.DeductionConceptId,
            DeductionCode = request.DeductionCode.ToUpperInvariant(),
            TargetGroup = request.TargetGroup.ToUpperInvariant(),
            RuleType = request.RuleType.ToUpperInvariant(),
            RateValue = request.RateValue,
            MaxCapAmount = request.MaxCapAmount,
            Periodicity = request.Periodicity.ToUpperInvariant(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.GroupDeductionRules.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<GroupDeductionRuleDto>.Success(MapToDto(entity));
    }
    #endregion

    #region Salarios Mínimos y Parámetros UMA/UMI
    public async Task<Result<IReadOnlyList<MinimumWageRateDto>>> GetMinimumWageRatesAsync(int? year = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.MinimumWageRates.AsNoTracking();

        if (year.HasValue)
            query = query.Where(x => x.EffectiveYear == year.Value);

        var list = await query
            .OrderByDescending(x => x.EffectiveYear)
            .ThenBy(x => x.ZoneType)
            .Select(x => MapToDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MinimumWageRateDto>>.Success(list);
    }

    public async Task<Result<MinimumWageRateDto>> CreateMinimumWageRateAsync(CreateMinimumWageRateRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _minimumWageValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<MinimumWageRateDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var exists = await _dbContext.MinimumWageRates
            .AnyAsync(x => x.EffectiveYear == request.EffectiveYear && x.ZoneType == request.ZoneType, cancellationToken);

        if (exists)
            return Result<MinimumWageRateDto>.Failure($"Ya existe una tasa de salario mínimo para el año {request.EffectiveYear} y zona '{request.ZoneType}'.");

        var entity = new MinimumWageRate
        {
            CompanyId = CurrentCompanyId,
            EffectiveYear = request.EffectiveYear,
            ZoneType = request.ZoneType.ToUpperInvariant(),
            DailyWage = request.DailyWage,
            UmaDailyValue = request.UmaDailyValue,
            UmiDailyValue = request.UmiDailyValue,
            ImssUpperCapSalary = request.UmaDailyValue * 25m,
            IsActive = true,
            LegalDecreeReference = request.LegalDecreeReference,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.MinimumWageRates.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MinimumWageRateDto>.Success(MapToDto(entity));
    }
    #endregion

    #region Mandatos de Pensión Alimenticia
    public async Task<Result<IReadOnlyList<AlimonyPensionOrderDto>>> GetAlimonyOrdersAsync(string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AlimonyPensionOrders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        var list = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => MapToDto(x))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AlimonyPensionOrderDto>>.Success(list);
    }

    public async Task<Result<AlimonyPensionOrderDto>> GetAlimonyOrderByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.AlimonyPensionOrders.FindAsync(new object[] { id }, cancellationToken);
        if (entity == null)
            return Result<AlimonyPensionOrderDto>.Failure($"Mandato de pensión alimenticia con ID {id} no encontrado.");

        return Result<AlimonyPensionOrderDto>.Success(MapToDto(entity));
    }

    public async Task<Result<AlimonyPensionOrderDto>> CreateAlimonyOrderAsync(CreateAlimonyPensionOrderRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _alimonyValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<AlimonyPensionOrderDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IImssAffiliationPolicy>(CurrentCompanyId);

        decimal simulatedNetSalary = 15000m;
        decimal deductionAmount = request.PensionCalculationType.Contains("PORCENTAJE")
            ? simulatedNetSalary * (request.PercentageOrAmount / 100m)
            : request.PercentageOrAmount;

        if (!policy.ValidateAlimonyPensionLimit(deductionAmount, simulatedNetSalary, out var policyError))
            return Result<AlimonyPensionOrderDto>.Failure(policyError);

        var entity = new AlimonyPensionOrder
        {
            CompanyId = CurrentCompanyId,
            EmployeeId = request.EmployeeId,
            EmployeeCode = request.EmployeeCode,
            EmployeeFullName = request.EmployeeFullName,
            CourtFileNumber = request.CourtFileNumber,
            JudicialAuthority = request.JudicialAuthority,
            BeneficiaryName = request.BeneficiaryName,
            BeneficiaryRfc = request.BeneficiaryRfc,
            BeneficiaryBank = request.BeneficiaryBank,
            BeneficiaryClabe = request.BeneficiaryClabe,
            PensionCalculationType = request.PensionCalculationType.ToUpperInvariant(),
            PercentageOrAmount = request.PercentageOrAmount,
            AppliesToBonuses = request.AppliesToBonuses,
            OrderStartDate = request.OrderStartDate == default ? DateTime.UtcNow.Date : request.OrderStartDate,
            OrderEndDate = request.OrderEndDate,
            Status = "ACTIVA",
            Observations = request.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
        };

        _dbContext.AlimonyPensionOrders.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<AlimonyPensionOrderDto>.Success(MapToDto(entity));
    }

    public async Task<Result<AlimonyPensionOrderDto>> UpdateAlimonyOrderStatusAsync(int id, UpdateAlimonyPensionStatusRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.AlimonyPensionOrders.FindAsync(new object[] { id }, cancellationToken);
        if (entity == null)
            return Result<AlimonyPensionOrderDto>.Failure($"Mandato de pensión alimenticia con ID {id} no encontrado.");

        entity.Status = request.Status;
        if (!string.IsNullOrWhiteSpace(request.Observations))
            entity.Observations = request.Observations;

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<AlimonyPensionOrderDto>.Success(MapToDto(entity));
    }
    #endregion

    #region Mappers
    private static ImssAffiliationMovementDto MapToDto(ImssAffiliationMovement e) =>
        new(e.Id, e.CompanyId, e.EmployeeId, e.EmployeeCode, e.EmployeeFullName, e.Nss, e.Curp, e.Rfc,
            e.MovementType, e.MovementDate, e.DailyIntegratedSalary, e.BaseSalary, e.EmployerRegistration,
            e.IdseBatchFolio, e.SeparationReason, e.Status, e.AcknowledgmentNumber, e.Notes, e.CreatedAtUtc);

    private static EmployeeMedicalDisabilityDto MapToDto(ImssDisabilityCertificate e) =>
        new(e.Id, e.CompanyId, e.EmployeeId, e.EmployeeCode, e.EmployeeFullName, e.CertificateFolio,
            e.DisabilityBranch, e.DisabilityType, e.DisabilityPercentage, e.StartDate, e.EndDate,
            e.DaysSubsidized, e.IsSt7Approved, e.MedicalUnit, e.DoctorLicense, e.Status, e.Observations, e.CreatedAtUtc);

    private static OperatorSalaryCategoryDto MapToDto(OperatorSalaryCategory e) =>
        new(e.Id, e.CompanyId, e.CategoryCode, e.CategoryName, e.TripType, e.BaseDailySalary,
            e.PerformanceBonusPercentage, e.MinimumExperienceYears, e.IsActive, e.Observations, e.CreatedAtUtc);

    private static PayrollDeductionConceptDto MapToDto(PayrollDeductionConcept e) =>
        new(e.Id, e.CompanyId, e.DeductionCode, e.ConceptName, e.DeductionCategory, e.SatDeductionCode,
            e.IsRecurring, e.DefaultPercentage, e.DefaultAmount, e.ApplyToOperatorsOnly, e.IsActive, e.CreatedAtUtc);

    private static GroupDeductionRuleDto MapToDto(GroupDeductionRule e) =>
        new(e.Id, e.CompanyId, e.DeductionConceptId, e.DeductionCode, e.TargetGroup, e.RuleType,
            e.RateValue, e.MaxCapAmount, e.Periodicity, e.IsActive, e.CreatedAtUtc);

    private static MinimumWageRateDto MapToDto(MinimumWageRate e) =>
        new(e.Id, e.CompanyId, e.EffectiveYear, e.ZoneType, e.DailyWage, e.UmaDailyValue, e.UmiDailyValue,
            e.ImssUpperCapSalary, e.IsActive, e.LegalDecreeReference, e.CreatedAtUtc);

    private static AlimonyPensionOrderDto MapToDto(AlimonyPensionOrder e) =>
        new(e.Id, e.CompanyId, e.EmployeeId, e.EmployeeCode, e.EmployeeFullName, e.CourtFileNumber,
            e.JudicialAuthority, e.BeneficiaryName, e.BeneficiaryRfc, e.BeneficiaryBank, e.BeneficiaryClabe,
            e.PensionCalculationType, e.PercentageOrAmount, e.AppliesToBonuses, e.OrderStartDate,
            e.OrderEndDate, e.Status, e.Observations, e.CreatedAtUtc);
    #endregion
}
