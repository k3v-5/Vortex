using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityAndComplianceService
{
    public async Task<Result<VolumetricControlParameterDto>> CreateVolumetricParameterAsync(
        CreateVolumetricParameterRequest request,
        CancellationToken ct = default)
    {
        var validation = await _volumetricValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VolumetricControlParameterDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _tenantPolicyProvider.GetPolicy<IIsoQualityAndCompliancePolicy>(request.CompanyId);
        decimal expansionTolerance = request.ExpansionTolerancePercentage > 0
            ? request.ExpansionTolerancePercentage
            : policy.GetVolumetricExpansionTolerancePercentage(request.FluidType);

        DateTime? nextDue = request.LastCalibrationDate.HasValue
            ? request.LastCalibrationDate.Value.AddMonths(request.CalibrationFrequencyMonths > 0 ? request.CalibrationFrequencyMonths : 12)
            : null;

        var param = new VolumetricControlParameter
        {
            CompanyId = request.CompanyId,
            ParameterCode = request.ParameterCode,
            TankEquipmentType = request.TankEquipmentType,
            FluidType = request.FluidType,
            MaxGrossCapacityLiters = request.MaxGrossCapacityLiters,
            ExpansionTolerancePercentage = expansionTolerance,
            VaporRecoverySystemRequired = request.VaporRecoverySystemRequired,
            CalibrationFrequencyMonths = request.CalibrationFrequencyMonths > 0 ? request.CalibrationFrequencyMonths : 12,
            LastCalibrationDate = request.LastCalibrationDate,
            NextCalibrationDueDate = nextDue,
            CalibrationCertificateFolio = request.CalibrationCertificateFolio,
            AccreditedLabName = string.IsNullOrWhiteSpace(request.AccreditedLabName) ? "Laboratorio Metrológico Acreditado EMA" : request.AccreditedLabName,
            Status = "ACTIVO"
        };

        _context.VolumetricControlParameters.Add(param);
        await _context.SaveChangesAsync(ct);

        return Result<VolumetricControlParameterDto>.Success(new VolumetricControlParameterDto(
            param.Id,
            param.CompanyId,
            param.ParameterCode,
            param.TankEquipmentType,
            param.FluidType,
            param.MaxGrossCapacityLiters,
            param.ExpansionTolerancePercentage,
            param.VaporRecoverySystemRequired,
            param.CalibrationFrequencyMonths,
            param.LastCalibrationDate,
            param.NextCalibrationDueDate,
            param.CalibrationCertificateFolio,
            param.AccreditedLabName,
            param.Status
        ));
    }

    public async Task<Result<PagedResult<VolumetricControlParameterDto>>> GetVolumetricParametersPagedAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.VolumetricControlParameters
            .AsNoTracking()
            .Where(v => companyId == 0 || v.CompanyId == companyId);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderBy(v => v.ParameterCode)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VolumetricControlParameterDto(
                v.Id,
                v.CompanyId,
                v.ParameterCode,
                v.TankEquipmentType,
                v.FluidType,
                v.MaxGrossCapacityLiters,
                v.ExpansionTolerancePercentage,
                v.VaporRecoverySystemRequired,
                v.CalibrationFrequencyMonths,
                v.LastCalibrationDate,
                v.NextCalibrationDueDate,
                v.CalibrationCertificateFolio,
                v.AccreditedLabName,
                v.Status
            ))
            .ToListAsync(ct);

        return Result<PagedResult<VolumetricControlParameterDto>>.Success(
            new PagedResult<VolumetricControlParameterDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<UserDynamicControlConfigurationDto>> UpdateDynamicControlConfigAsync(
        SaveDynamicControlConfigRequest request,
        CancellationToken ct = default)
    {
        var validation = await _dynamicControlValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<UserDynamicControlConfigurationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var config = await _context.UserDynamicControlConfigurations
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId &&
                                      c.UserId == request.UserId &&
                                      c.ScreenKey == request.ScreenKey &&
                                      c.ControlOrColumnId == request.ControlOrColumnId, ct);

        if (config == null)
        {
            config = new UserDynamicControlConfiguration
            {
                CompanyId = request.CompanyId,
                UserId = request.UserId,
                UserLogin = request.UserLogin,
                ScreenKey = request.ScreenKey,
                ControlOrColumnId = request.ControlOrColumnId,
                CustomDisplayName = request.CustomDisplayName,
                IsVisible = request.IsVisible,
                IsReadOnly = request.IsReadOnly,
                IsMandatory = request.IsMandatory,
                DisplayOrder = request.DisplayOrder,
                CustomSettingsJson = string.IsNullOrWhiteSpace(request.CustomSettingsJson) ? "{}" : request.CustomSettingsJson,
                Status = "ACTIVO"
            };
            _context.UserDynamicControlConfigurations.Add(config);
        }
        else
        {
            config.CustomDisplayName = request.CustomDisplayName;
            config.IsVisible = request.IsVisible;
            config.IsReadOnly = request.IsReadOnly;
            config.IsMandatory = request.IsMandatory;
            config.DisplayOrder = request.DisplayOrder;
            config.CustomSettingsJson = request.CustomSettingsJson;
            config.Status = "ACTIVO";
        }

        await _context.SaveChangesAsync(ct);

        return Result<UserDynamicControlConfigurationDto>.Success(new UserDynamicControlConfigurationDto(
            config.Id,
            config.CompanyId,
            config.UserId,
            config.UserLogin,
            config.ScreenKey,
            config.ControlOrColumnId,
            config.CustomDisplayName,
            config.IsVisible,
            config.IsReadOnly,
            config.IsMandatory,
            config.DisplayOrder,
            config.CustomSettingsJson,
            config.Status
        ));
    }

    public async Task<Result<List<UserDynamicControlConfigurationDto>>> GetDynamicControlConfigsAsync(
        int companyId,
        int userId,
        string screenKey,
        CancellationToken ct = default)
    {
        var list = await _context.UserDynamicControlConfigurations
            .AsNoTracking()
            .Where(c => (companyId == 0 || c.CompanyId == companyId) &&
                        (c.UserId == userId || c.UserId == 0) &&
                        c.ScreenKey.ToLower() == screenKey.ToLower() &&
                        c.Status == "ACTIVO")
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new UserDynamicControlConfigurationDto(
                c.Id,
                c.CompanyId,
                c.UserId,
                c.UserLogin,
                c.ScreenKey,
                c.ControlOrColumnId,
                c.CustomDisplayName,
                c.IsVisible,
                c.IsReadOnly,
                c.IsMandatory,
                c.DisplayOrder,
                c.CustomSettingsJson,
                c.Status
            ))
            .ToListAsync(ct);

        return Result<List<UserDynamicControlConfigurationDto>>.Success(list);
    }
}
