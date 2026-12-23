using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SystemAdministrationService
{
    public async Task<Result<ValidationRuleExtendedLegacyDto>> UpdateCompanyParameterRuleValueLegacyAsync(
        UpdateCompanyParameterRuleValueLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new UpdateCompanyParameterRuleValueLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<ValidationRuleExtendedLegacyDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var rule = await _dbContext.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.ValidationRuleId, ct);

        if (rule is null)
        {
            return Result<ValidationRuleExtendedLegacyDto>.Failure("No se encontró la regla de validación solicitada.");
        }

        var ext = await _dbContext.ValidationRuleMetadataExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == request.CompanyId && e.WorkflowActiveValidationRuleId == rule.Id, ct);

        if (ext is null)
        {
            return Result<ValidationRuleExtendedLegacyDto>.Failure("La regla seleccionada no cuenta con parámetro configurable por empresa.");
        }

        var trimmedValue = request.ParameterValue.Trim();
        var dataType = ext.CompanyParameterDataType.Trim().ToUpperInvariant();
        if (dataType == "INT" && !int.TryParse(trimmedValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return Result<ValidationRuleExtendedLegacyDto>.Failure("El valor del parámetro debe ser un entero válido.");
        }

        if (dataType is "DECIMAL" or "NUMERIC"
            && !decimal.TryParse(trimmedValue, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
        {
            return Result<ValidationRuleExtendedLegacyDto>.Failure("El valor del parámetro debe ser decimal válido.");
        }

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        ext.CompanyParameterValue = trimmedValue;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ValidationRuleExtendedLegacyDto>.Success(MapValidationRuleDto(rule, ext));
    }

    public async Task<Result<CompanyDynamicValidationFlagLegacyDto>> ToggleCompanyConfigFlagLegacyAsync(
        ToggleCompanyConfigFlagLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.FlagFieldName))
        {
            return Result<CompanyDynamicValidationFlagLegacyDto>.Failure("Empresa y nombre de parámetro son requeridos.");
        }

        var fieldName = request.FlagFieldName.Trim();
        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        var flag = await _dbContext.CompanyDynamicValidationFlags
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(f => !f.IsDeleted && f.CompanyId == request.CompanyId && f.FlagFieldName == fieldName, ct);

        if (flag is null)
        {
            flag = new CompanyDynamicValidationFlag
            {
                CompanyId = request.CompanyId,
                FlagFieldName = fieldName,
                RuleCode = string.IsNullOrWhiteSpace(request.RuleCode) ? fieldName.ToUpperInvariant() : request.RuleCode.Trim().ToUpperInvariant(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? fieldName : request.Description.Trim(),
                IsEnabled = request.IsEnabled,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.CompanyDynamicValidationFlags.Add(flag);
        }
        else
        {
            flag.IsEnabled = request.IsEnabled;
            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                flag.Description = request.Description.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.RuleCode))
            {
                flag.RuleCode = request.RuleCode.Trim().ToUpperInvariant();
            }

            flag.UpdatedAtUtc = utcNow;
            flag.UpdatedBy = actor;
        }

        if (!string.IsNullOrWhiteSpace(flag.RuleCode))
        {
            var linkedRule = await _dbContext.WorkflowActiveValidationRules
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted
                    && r.CompanyId == request.CompanyId
                    && r.ValidationRuleCode.ToUpper() == flag.RuleCode.ToUpper(), ct);

            if (linkedRule is not null)
            {
                linkedRule.IsActiveForCompany = request.IsEnabled;
                linkedRule.UpdatedAtUtc = utcNow;
                linkedRule.UpdatedBy = actor;
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<CompanyDynamicValidationFlagLegacyDto>.Success(new CompanyDynamicValidationFlagLegacyDto(
            flag.Id,
            flag.CompanyId,
            flag.FlagFieldName,
            flag.RuleCode,
            flag.Description,
            flag.IsEnabled,
            flag.MenuOption,
            flag.CallSite));
    }

    public async Task<Result<CustomScreenValidationLegacyDto>> UpdateCustomScreenValidationLegacyAsync(
        UpdateCustomScreenValidationLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0
            || string.IsNullOrWhiteSpace(request.Component)
            || string.IsNullOrWhiteSpace(request.Module)
            || string.IsNullOrWhiteSpace(request.SubModule))
        {
            return Result<CustomScreenValidationLegacyDto>.Failure("Empresa, componente, módulo y submódulo son obligatorios.");
        }

        var component = request.Component.Trim();
        var module = request.Module.Trim();
        var subModule = request.SubModule.Trim();
        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        CustomScreenValidationSetting? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.CustomScreenValidationSettings
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.Id == request.Id.Value, ct);
        }

        entity ??= await _dbContext.CustomScreenValidationSettings
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted
                && s.CompanyId == request.CompanyId
                && s.Component == component
                && s.Module == module
                && s.SubModule == subModule, ct);

        if (entity is null)
        {
            entity = new CustomScreenValidationSetting
            {
                CompanyId = request.CompanyId,
                Component = component,
                Module = module,
                SubModule = subModule,
                IsVisible = request.IsVisible,
                CanModify = request.CanModify,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.CustomScreenValidationSettings.Add(entity);
        }
        else
        {
            entity.Component = component;
            entity.Module = module;
            entity.SubModule = subModule;
            entity.IsVisible = request.IsVisible;
            entity.CanModify = request.CanModify;
            entity.UpdatedAtUtc = utcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<CustomScreenValidationLegacyDto>.Success(new CustomScreenValidationLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Component,
            entity.Module,
            entity.SubModule,
            entity.IsVisible,
            entity.CanModify,
            entity.Status));
    }

    public async Task<Result<bool>> SetUserValidationOverrideLegacyAsync(
        SetUserValidationOverrideLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.RuleCode))
        {
            return Result<bool>.Failure("Empresa, usuario y código de regla son requeridos.");
        }

        var username = request.Username.Trim().ToLowerInvariant();
        var ruleCode = request.RuleCode.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        var existing = await _dbContext.UserValidationOverrideSettings
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => !u.IsDeleted
                && u.CompanyId == request.CompanyId
                && u.Username == username
                && u.RuleCode == ruleCode, ct);

        if (existing is null)
        {
            existing = new UserValidationOverrideSetting
            {
                CompanyId = request.CompanyId,
                Username = username,
                RuleCode = ruleCode,
                RuleDescription = request.RuleDescription?.Trim() ?? string.Empty,
                IsEnabled = request.IsEnabled,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.UserValidationOverrideSettings.Add(existing);
        }
        else
        {
            existing.IsEnabled = request.IsEnabled;
            if (!string.IsNullOrWhiteSpace(request.RuleDescription))
            {
                existing.RuleDescription = request.RuleDescription.Trim();
            }

            existing.UpdatedAtUtc = utcNow;
            existing.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(existing.IsEnabled);
    }
}
