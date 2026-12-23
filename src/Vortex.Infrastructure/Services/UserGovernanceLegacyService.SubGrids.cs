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

public partial class UserGovernanceLegacyService
{
    public async Task<Result<IReadOnlyList<UserAlertSettingDto>>> GetUserAlertsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<IReadOnlyList<UserAlertSettingDto>>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var rows = await _db.UserAlertConfigurations
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted)
            .OrderBy(x => x.AlertCode)
            .ToListAsync(ct);

        return Result<IReadOnlyList<UserAlertSettingDto>>.Success(rows.Select(MapAlertDto).ToList());
    }

    public async Task<Result<UserAlertSettingDto>> SaveUserAlertAsync(
        SaveUserAlertSettingRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.UserId <= 0 || request.AlertId <= 0)
            return Result<UserAlertSettingDto>.Failure("Empresa, usuario y alerta son requeridos.", "VALIDATION");

        var userCheck = await GetExpenseTargetUserAsync(request.CompanyId, request.UserId, ct);
        if (!userCheck.IsSuccess)
            return Result<UserAlertSettingDto>.Failure(userCheck.Error!, userCheck.ErrorCode);

        var actor = NormalizeActor(request.ActorUser);
        var entity = await _db.UserAlertConfigurations
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UserId == request.UserId && x.AlertId == request.AlertId && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new UserAlertConfigurationRecord
            {
                CompanyId = request.CompanyId,
                UserId = request.UserId,
                AlertId = request.AlertId,
                AlertCode = request.AlertCode.Trim(),
                AlertName = request.AlertName.Trim(),
                IsEnabled = request.IsEnabled,
                ParameterValue = request.ParameterValue ?? 0,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.UserAlertConfigurations.Add(entity);
        }
        else
        {
            entity.AlertCode = string.IsNullOrWhiteSpace(request.AlertCode) ? entity.AlertCode : request.AlertCode.Trim();
            entity.AlertName = string.IsNullOrWhiteSpace(request.AlertName) ? entity.AlertName : request.AlertName.Trim();
            entity.IsEnabled = request.IsEnabled;
            if (request.ParameterValue.HasValue)
                entity.ParameterValue = request.ParameterValue.Value;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return Result<UserAlertSettingDto>.Success(MapAlertDto(entity));
    }

    public async Task<Result<UserAlertSettingDto>> UpdateUserAlertParamAsync(
        UpdateUserAlertParamRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.UserId <= 0 || request.AlertId <= 0)
            return Result<UserAlertSettingDto>.Failure("Empresa, usuario y alerta son requeridos.", "VALIDATION");

        var entity = await _db.UserAlertConfigurations
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UserId == request.UserId && x.AlertId == request.AlertId && !x.IsDeleted, ct);

        if (entity == null || !entity.IsEnabled)
            return Result<UserAlertSettingDto>.Failure("Debe habilitar primero la alerta antes de configurar su parámetro.", "ALERT_NOT_ENABLED");

        entity.ParameterValue = request.ParameterValue;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = NormalizeActor(request.ActorUser);
        await _db.SaveChangesAsync(ct);
        return Result<UserAlertSettingDto>.Success(MapAlertDto(entity));
    }

    public async Task<Result<IReadOnlyList<UserRuleOverrideDto>>> GetUserRulesAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<IReadOnlyList<UserRuleOverrideDto>>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var rows = await _db.UserBusinessRuleOverrides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted)
            .OrderBy(x => x.RuleCode)
            .ToListAsync(ct);

        return Result<IReadOnlyList<UserRuleOverrideDto>>.Success(rows.Select(MapRuleDto).ToList());
    }

    public async Task<Result<UserRuleOverrideDto>> SaveUserRuleAsync(
        SaveUserRuleOverrideRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.UserId <= 0 || request.RuleId <= 0)
            return Result<UserRuleOverrideDto>.Failure("Empresa, usuario y regla son requeridos.", "VALIDATION");

        var userCheck = await GetExpenseTargetUserAsync(request.CompanyId, request.UserId, ct);
        if (!userCheck.IsSuccess)
            return Result<UserRuleOverrideDto>.Failure(userCheck.Error!, userCheck.ErrorCode);

        var actor = NormalizeActor(request.ActorUser);
        var entity = await _db.UserBusinessRuleOverrides
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UserId == request.UserId && x.RuleId == request.RuleId && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new UserBusinessRuleOverrideRecord
            {
                CompanyId = request.CompanyId,
                UserId = request.UserId,
                RuleId = request.RuleId,
                RuleCode = request.RuleCode.Trim(),
                RuleDescription = request.RuleDescription.Trim(),
                MenuOption = request.MenuOption.Trim(),
                IsEnabled = request.IsEnabled,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.UserBusinessRuleOverrides.Add(entity);
        }
        else
        {
            entity.IsEnabled = request.IsEnabled;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return Result<UserRuleOverrideDto>.Success(MapRuleDto(entity));
    }

    public async Task<Result<IReadOnlyList<UserNotificationChannelDto>>> GetUserNotificationsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<IReadOnlyList<UserNotificationChannelDto>>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var rows = await _db.UserNotificationChannels
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted)
            .OrderBy(x => x.ChannelMedium)
            .ToListAsync(ct);

        return Result<IReadOnlyList<UserNotificationChannelDto>>.Success(rows.Select(MapNotificationDto).ToList());
    }

    public async Task<Result<UserNotificationChannelDto>> SaveUserNotificationAsync(
        SaveUserNotificationChannelRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.UserId <= 0 || request.NotificationId <= 0)
            return Result<UserNotificationChannelDto>.Failure("Empresa, usuario y notificación son requeridos.", "VALIDATION");

        var userCheck = await GetExpenseTargetUserAsync(request.CompanyId, request.UserId, ct);
        if (!userCheck.IsSuccess)
            return Result<UserNotificationChannelDto>.Failure(userCheck.Error!, userCheck.ErrorCode);

        var medium = string.IsNullOrWhiteSpace(request.ChannelMedium) ? "EMAIL" : request.ChannelMedium.Trim().ToUpperInvariant();
        if (request.IsEnabled && medium == "EMAIL" && string.IsNullOrWhiteSpace(userCheck.Value!.Email))
            return Result<UserNotificationChannelDto>.Failure("El usuario debe contar con correo electrónico para habilitar notificaciones por EMAIL.", "VALIDATION");

        var actor = NormalizeActor(request.ActorUser);
        var entity = await _db.UserNotificationChannels
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UserId == request.UserId && x.NotificationId == request.NotificationId && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new UserNotificationChannelRecord
            {
                CompanyId = request.CompanyId,
                UserId = request.UserId,
                NotificationId = request.NotificationId,
                ChannelMedium = medium,
                Description = request.Description.Trim(),
                IsEnabled = request.IsEnabled,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.UserNotificationChannels.Add(entity);
        }
        else
        {
            entity.ChannelMedium = medium;
            entity.Description = string.IsNullOrWhiteSpace(request.Description) ? entity.Description : request.Description.Trim();
            entity.IsEnabled = request.IsEnabled;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return Result<UserNotificationChannelDto>.Success(MapNotificationDto(entity));
    }

    public async Task<Result<IReadOnlyList<UserAutoReportSubscriptionDto>>> GetUserAutoReportsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<IReadOnlyList<UserAutoReportSubscriptionDto>>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var rows = await _db.UserAutoReportSubscriptions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted)
            .OrderBy(x => x.ReportName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<UserAutoReportSubscriptionDto>>.Success(rows.Select(MapAutoReportDto).ToList());
    }

    public async Task<Result<UserAutoReportSubscriptionDto>> AddUserAutoReportAsync(
        AddUserAutoReportSubscriptionRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.UserId <= 0 || request.AutoReportId <= 0)
            return Result<UserAutoReportSubscriptionDto>.Failure("Empresa, usuario y reporte automático son requeridos.", "VALIDATION");

        var userCheck = await GetExpenseTargetUserAsync(request.CompanyId, request.UserId, ct);
        if (!userCheck.IsSuccess)
            return Result<UserAutoReportSubscriptionDto>.Failure(userCheck.Error!, userCheck.ErrorCode);

        var dup = await _db.UserAutoReportSubscriptions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UserId == request.UserId && x.AutoReportId == request.AutoReportId && !x.IsDeleted, ct);

        if (dup != null)
            return Result<UserAutoReportSubscriptionDto>.Failure("El reporte automático ya está ligado al usuario.", "CONFLICT");

        var entity = new UserAutoReportSubscriptionRecord
        {
            CompanyId = request.CompanyId,
            UserId = request.UserId,
            AutoReportId = request.AutoReportId,
            ReportName = request.ReportName.Trim(),
            RecipientTo = string.IsNullOrWhiteSpace(request.RecipientTo) ? userCheck.Value!.Email : request.RecipientTo.Trim(),
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = NormalizeActor(request.ActorUser)
        };
        _db.UserAutoReportSubscriptions.Add(entity);
        await _db.SaveChangesAsync(ct);
        return Result<UserAutoReportSubscriptionDto>.Success(MapAutoReportDto(entity));
    }

    public async Task<Result<bool>> DeleteUserAutoReportAsync(
        int companyId,
        int userId,
        int subscriptionId,
        string actorUser,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<bool>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var entity = await _db.UserAutoReportSubscriptions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId && x.Id == subscriptionId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<bool>.Failure("Suscripción de reporte automático no encontrada.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.Status = "BAJA";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(actorUser);
        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
