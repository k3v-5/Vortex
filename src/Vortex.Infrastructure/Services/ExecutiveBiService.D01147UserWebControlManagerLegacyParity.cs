using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<List<UserDynamicWebControlRuleLegacyDto>>> ListUserDynamicWebControlRulesLegacyAsync(
        int companyId,
        int targetUserId,
        string? module = null,
        string? subModule = null,
        string? componentId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<UserDynamicWebControlRuleLegacyDto>>.Failure("Empresa inválida.", "VALIDATION_ERROR");

        if (targetUserId <= 0)
            return Result<List<UserDynamicWebControlRuleLegacyDto>>.Failure("Selecciona un usuario para continuar.", "VALIDATION_ERROR");

        var query = _dbContext.UserDynamicWebControlRuleConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.TargetUserId == targetUserId);

        if (!string.IsNullOrWhiteSpace(module))
        {
            var term = module.Trim();
            query = query.Where(x => x.Module.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(subModule))
        {
            var term = subModule.Trim();
            query = query.Where(x => x.SubModule.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(componentId))
        {
            var term = componentId.Trim();
            query = query.Where(x => x.ComponentId.Contains(term));
        }

        var rows = await query
            .OrderBy(x => x.Module)
            .ThenBy(x => x.SubModule)
            .ThenBy(x => x.ComponentId)
            .ThenBy(x => x.ComponentProperty)
            .ToListAsync(ct);

        return Result<List<UserDynamicWebControlRuleLegacyDto>>.Success(rows.Select(MapUserDynamicWebControlRuleDto).ToList());
    }

    public async Task<Result<UserDynamicWebControlRuleLegacyDto>> SaveUserDynamicWebControlRuleLegacyAsync(
        SaveUserDynamicWebControlRuleLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveUserDynamicWebControlRuleLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UserDynamicWebControlRuleLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var module = request.Module.Trim();
        var subModule = string.IsNullOrWhiteSpace(request.SubModule) ? string.Empty : request.SubModule.Trim();
        var componentType = request.ComponentType.Trim();
        var componentId = request.ComponentId.Trim();
        var componentProperty = request.ComponentProperty.Trim();
        var dataType = request.PropertyDataType.Trim().ToLowerInvariant();

        string normalizedValue;
        if (dataType == "boolean")
        {
            if (!bool.TryParse(request.ComponentValue, out var parsedBool))
                return Result<UserDynamicWebControlRuleLegacyDto>.Failure("Para propiedades booleanas, el valor debe ser true o false.", "VALIDATION_ERROR");

            normalizedValue = parsedBool.ToString();
        }
        else
        {
            normalizedValue = request.ComponentValue?.Trim() ?? string.Empty;
        }

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.UserDynamicWebControlRuleConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.TargetUserId == request.TargetUserId
                && x.Module == module
                && x.ComponentType == componentType
                && x.ComponentId == componentId
                && x.ComponentProperty == componentProperty, ct);

        if (entity == null)
        {
            entity = new UserDynamicWebControlRuleConfigRecord
            {
                CompanyId = request.CompanyId,
                TargetUserId = request.TargetUserId,
                TargetUserLogin = request.TargetUserLogin.Trim(),
                Module = module,
                SubModule = subModule,
                ComponentType = componentType,
                ComponentId = componentId,
                ComponentProperty = componentProperty,
                PropertyDataType = dataType,
                ComponentValue = normalizedValue,
                IsActive = request.IsActive,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.UserDynamicWebControlRuleConfigRecords.Add(entity);
        }
        else
        {
            entity.TargetUserLogin = request.TargetUserLogin.Trim();
            entity.SubModule = subModule;
            entity.PropertyDataType = dataType;
            entity.ComponentValue = normalizedValue;
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<UserDynamicWebControlRuleLegacyDto>.Success(MapUserDynamicWebControlRuleDto(entity));
    }

    private static UserDynamicWebControlRuleLegacyDto MapUserDynamicWebControlRuleDto(UserDynamicWebControlRuleConfigRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.TargetUserId,
            x.TargetUserLogin,
            x.Module,
            x.SubModule,
            x.ComponentType,
            x.ComponentId,
            x.ComponentProperty,
            x.PropertyDataType,
            x.ComponentValue,
            x.IsActive);
}
