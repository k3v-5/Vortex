using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Governance;

public sealed class GovernanceParametersService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public GovernanceParametersService(VortexDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<List<CompanyParameterSettingDto>>> GetCompanyParametersAsync(CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;

        var list = await _dbContext.CompanyParameterSettings
            .Where(e => e.CompanyId == companyId)
            .OrderBy(e => e.Category)
            .ThenBy(e => e.ParameterName)
            .Select(e => new CompanyParameterSettingDto(
                e.Id, e.CompanyId, e.ParameterKey, e.ParameterName, e.ParameterValue,
                e.DataType, e.Category, e.Description, e.IsEditable, e.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<List<CompanyParameterSettingDto>>.Success(list);
    }

    public async Task<Result<CompanyParameterSettingDto>> UpdateCompanyParameterAsync(SaveCompanyParameterSettingRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var param = await _dbContext.CompanyParameterSettings
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ParameterKey == request.ParameterKey, cancellationToken);

        if (param != null)
        {
            if (!param.IsEditable)
                return Result<CompanyParameterSettingDto>.Failure($"El parámetro {param.ParameterKey} está bloqueado para edición por políticas del sistema.");

            param.ParameterName = request.ParameterName.Trim();
            param.ParameterValue = request.ParameterValue.Trim();
            param.DataType = request.DataType.Trim().ToUpperInvariant();
            param.Category = request.Category.Trim().ToUpperInvariant();
            param.Description = request.Description.Trim();
            param.UpdatedAtUtc = DateTime.UtcNow;
            param.UpdatedBy = "SYSTEM";
        }
        else
        {
            param = new CompanyParameterSetting
            {
                CompanyId = companyId,
                ParameterKey = request.ParameterKey.Trim().ToUpperInvariant(),
                ParameterName = request.ParameterName.Trim(),
                ParameterValue = request.ParameterValue.Trim(),
                DataType = request.DataType.Trim().ToUpperInvariant(),
                Category = request.Category.Trim().ToUpperInvariant(),
                Description = request.Description.Trim(),
                IsEditable = request.IsEditable,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CompanyParameterSettings.Add(param);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CompanyParameterSettingDto>.Success(new CompanyParameterSettingDto(
            param.Id, param.CompanyId, param.ParameterKey, param.ParameterName, param.ParameterValue,
            param.DataType, param.Category, param.Description, param.IsEditable, param.CreatedAtUtc));
    }

    public async Task<Result<List<OperatingBaseParameterDto>>> GetBaseParametersAsync(int? baseId = null, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var query = from p in _dbContext.OperatingBaseParameters
                    join b in _dbContext.OperatingBases on p.BaseId equals b.Id
                    where p.CompanyId == companyId
                    select new { p, BaseName = b.Name };

        if (baseId.HasValue && baseId.Value > 0)
            query = query.Where(x => x.p.BaseId == baseId.Value);

        var results = await query
            .OrderBy(x => x.BaseName)
            .ThenBy(x => x.p.ParameterName)
            .Select(x => new OperatingBaseParameterDto(
                x.p.Id, x.p.CompanyId, x.p.BaseId, x.BaseName, x.p.ParameterKey,
                x.p.ParameterName, x.p.ParameterValue, x.p.DataType, x.p.Description, x.p.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<List<OperatingBaseParameterDto>>.Success(results);
    }

    public async Task<Result<OperatingBaseParameterDto>> UpdateBaseParameterAsync(SaveOperatingBaseParameterRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var baseEntity = await _dbContext.OperatingBases
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.BaseId, cancellationToken);

        if (baseEntity == null)
            return Result<OperatingBaseParameterDto>.Failure("La terminal / base operativa especificada no existe.");

        var param = await _dbContext.OperatingBaseParameters
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.BaseId == request.BaseId && e.ParameterKey == request.ParameterKey, cancellationToken);

        if (param != null)
        {
            param.ParameterName = request.ParameterName.Trim();
            param.ParameterValue = request.ParameterValue.Trim();
            param.DataType = request.DataType.Trim().ToUpperInvariant();
            param.Description = request.Description.Trim();
            param.UpdatedAtUtc = DateTime.UtcNow;
            param.UpdatedBy = "SYSTEM";
        }
        else
        {
            param = new OperatingBaseParameter
            {
                CompanyId = companyId,
                BaseId = request.BaseId,
                ParameterKey = request.ParameterKey.Trim().ToUpperInvariant(),
                ParameterName = request.ParameterName.Trim(),
                ParameterValue = request.ParameterValue.Trim(),
                DataType = request.DataType.Trim().ToUpperInvariant(),
                Description = request.Description.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.OperatingBaseParameters.Add(param);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<OperatingBaseParameterDto>.Success(new OperatingBaseParameterDto(
            param.Id, param.CompanyId, param.BaseId, baseEntity.Name, param.ParameterKey,
            param.ParameterName, param.ParameterValue, param.DataType, param.Description, param.CreatedAtUtc));
    }
}
