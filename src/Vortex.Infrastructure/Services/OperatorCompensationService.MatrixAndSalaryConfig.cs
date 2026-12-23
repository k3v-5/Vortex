using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OperatorCompensation.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OperatorCompensationService
{
    public async Task<List<OperatorWageMatrixRuleDto>> GetMatrixRulesAsync(int companyId, int? wageScaleId = null, CancellationToken cancellationToken = default)
    {

        var query = _dbContext.OperatorWageMatrixRules
            .Where(r => r.CompanyId == companyId);

        if (wageScaleId.HasValue && wageScaleId.Value > 0)
        {
            query = query.Where(r => r.WageScaleId == wageScaleId.Value);
        }

        return await query
            .Include(r => r.WageScale)
            .Include(r => r.WageCategory)
            .OrderBy(r => r.MinKilometers)
            .Select(r => new OperatorWageMatrixRuleDto(
                r.Id,
                r.CompanyId,
                r.WageScaleId,
                r.WageScale != null ? r.WageScale.Name : "Tabulador Estándar",
                r.WageCategoryId,
                r.WageCategory != null ? r.WageCategory.Name : null,
                r.RuleName,
                r.MinKilometers,
                r.MaxKilometers,
                r.LoadedRatePerKmPrimaryOperator,
                r.EmptyRatePerKmPrimaryOperator,
                r.LoadedRatePerKmSecondaryOperator,
                r.EmptyRatePerKmSecondaryOperator,
                r.HazMatLoadedSurchargePerKm,
                r.FullDoubleTrailerSurchargePerKm,
                r.BorderTransferFixedBonus,
                r.EffectiveFrom,
                r.EffectiveTo,
                r.IsActive
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<OperatorWageMatrixRuleDto> CreateMatrixRuleAsync(CreateMatrixRuleRequest request, CancellationToken cancellationToken = default)
    {
        var scale = await _dbContext.OperatorWageScales.FindAsync(new object[] { request.WageScaleId }, cancellationToken);
        if (scale == null)
            throw new InvalidOperationException($"El tabulador con ID {request.WageScaleId} no existe.");

        var entity = new OperatorWageMatrixRule
        {
            CompanyId = request.CompanyId,
            WageScaleId = request.WageScaleId,
            WageCategoryId = request.WageCategoryId,
            RuleName = request.RuleName.Trim(),
            MinKilometers = request.MinKilometers,
            MaxKilometers = request.MaxKilometers,
            LoadedRatePerKmPrimaryOperator = request.LoadedRatePerKmPrimaryOperator,
            EmptyRatePerKmPrimaryOperator = request.EmptyRatePerKmPrimaryOperator,
            LoadedRatePerKmSecondaryOperator = request.LoadedRatePerKmSecondaryOperator,
            EmptyRatePerKmSecondaryOperator = request.EmptyRatePerKmSecondaryOperator,
            HazMatLoadedSurchargePerKm = request.HazMatLoadedSurchargePerKm,
            FullDoubleTrailerSurchargePerKm = request.FullDoubleTrailerSurchargePerKm,
            BorderTransferFixedBonus = request.BorderTransferFixedBonus,
            EffectiveFrom = request.EffectiveFrom,
            IsActive = true
        };

        _dbContext.OperatorWageMatrixRules.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        string? catName = null;
        if (request.WageCategoryId.HasValue)
        {
            var cat = await _dbContext.OperatorWageCategories.FindAsync(new object[] { request.WageCategoryId.Value }, cancellationToken);
            catName = cat?.Name;
        }

        return new OperatorWageMatrixRuleDto(
            entity.Id,
            entity.CompanyId,
            entity.WageScaleId,
            scale.Name,
            entity.WageCategoryId,
            catName,
            entity.RuleName,
            entity.MinKilometers,
            entity.MaxKilometers,
            entity.LoadedRatePerKmPrimaryOperator,
            entity.EmptyRatePerKmPrimaryOperator,
            entity.LoadedRatePerKmSecondaryOperator,
            entity.EmptyRatePerKmSecondaryOperator,
            entity.HazMatLoadedSurchargePerKm,
            entity.FullDoubleTrailerSurchargePerKm,
            entity.BorderTransferFixedBonus,
            entity.EffectiveFrom,
            entity.EffectiveTo,
            entity.IsActive
        );
    }

    public async Task<List<OperatorAgreementCompensationRuleDto>> GetAgreementCompensationRulesAsync(int companyId, CancellationToken cancellationToken = default)
    {

        return await _dbContext.OperatorAgreementCompensationRules
            .Where(r => r.CompanyId == companyId)
            .OrderBy(r => r.AgreementFolio)
            .Select(r => new OperatorAgreementCompensationRuleDto(
                r.Id,
                r.CompanyId,
                r.AgreementId,
                r.AgreementFolio,
                r.CustomerName,
                r.OrderClassificationId,
                r.PrimaryPaymentMethod,
                r.PrimaryPaymentValue,
                r.PrimaryReferenceAmount,
                r.SecondaryPaymentMethod,
                r.SecondaryPaymentValue,
                r.SecondaryReferenceAmount,
                r.RequiresProofOfDeliveryPod,
                r.Status
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<OperatorAgreementCompensationRuleDto> CreateAgreementCompensationRuleAsync(CreateAgreementCompensationRuleRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new OperatorAgreementCompensationRule
        {
            CompanyId = request.CompanyId,
            AgreementId = request.AgreementId,
            AgreementFolio = request.AgreementFolio.Trim().ToUpperInvariant(),
            CustomerName = request.CustomerName.Trim(),
            OrderClassificationId = request.OrderClassificationId,
            PrimaryPaymentMethod = request.PrimaryPaymentMethod,
            PrimaryPaymentValue = request.PrimaryPaymentValue,
            PrimaryReferenceAmount = request.PrimaryReferenceAmount,
            SecondaryPaymentMethod = request.SecondaryPaymentMethod,
            SecondaryPaymentValue = request.SecondaryPaymentValue,
            SecondaryReferenceAmount = request.SecondaryReferenceAmount,
            RequiresProofOfDeliveryPod = request.RequiresProofOfDeliveryPod,
            Status = "ACTIVE"
        };

        _dbContext.OperatorAgreementCompensationRules.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OperatorAgreementCompensationRuleDto(
            entity.Id,
            entity.CompanyId,
            entity.AgreementId,
            entity.AgreementFolio,
            entity.CustomerName,
            entity.OrderClassificationId,
            entity.PrimaryPaymentMethod,
            entity.PrimaryPaymentValue,
            entity.PrimaryReferenceAmount,
            entity.SecondaryPaymentMethod,
            entity.SecondaryPaymentValue,
            entity.SecondaryReferenceAmount,
            entity.RequiresProofOfDeliveryPod,
            entity.Status
        );
    }

    public async Task<List<OperatorBaseSalaryConfigurationDto>> GetBaseSalaryConfigurationsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        return await _dbContext.OperatorBaseSalaryConfigurations
            .Where(c => c.CompanyId == companyId)
            .Select(c => new OperatorBaseSalaryConfigurationDto(
                c.Id,
                c.CompanyId,
                c.WorkerType,
                c.TripType,
                c.GuaranteedWeeklySalary,
                c.MinimumDailyWage,
                c.PunctualityBonusWeekly,
                c.SafetyFuelPerformanceBonusPerKm,
                c.IsActive
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<OperatorBaseSalaryConfigurationDto> UpdateBaseSalaryConfigurationAsync(UpdateBaseSalaryConfigRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.OperatorBaseSalaryConfigurations
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.WorkerType == request.WorkerType && c.TripType == request.TripType, cancellationToken);

        if (existing == null)
        {
            existing = new OperatorBaseSalaryConfiguration
            {
                CompanyId = request.CompanyId,
                WorkerType = request.WorkerType,
                TripType = request.TripType,
                GuaranteedWeeklySalary = request.GuaranteedWeeklySalary,
                MinimumDailyWage = request.MinimumDailyWage,
                PunctualityBonusWeekly = request.PunctualityBonusWeekly,
                SafetyFuelPerformanceBonusPerKm = request.SafetyFuelPerformanceBonusPerKm,
                IsActive = true
            };
            _dbContext.OperatorBaseSalaryConfigurations.Add(existing);
        }
        else
        {
            existing.GuaranteedWeeklySalary = request.GuaranteedWeeklySalary;
            existing.MinimumDailyWage = request.MinimumDailyWage;
            existing.PunctualityBonusWeekly = request.PunctualityBonusWeekly;
            existing.SafetyFuelPerformanceBonusPerKm = request.SafetyFuelPerformanceBonusPerKm;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OperatorBaseSalaryConfigurationDto(
            existing.Id,
            existing.CompanyId,
            existing.WorkerType,
            existing.TripType,
            existing.GuaranteedWeeklySalary,
            existing.MinimumDailyWage,
            existing.PunctualityBonusWeekly,
            existing.SafetyFuelPerformanceBonusPerKm,
            existing.IsActive
        );
    }
}
