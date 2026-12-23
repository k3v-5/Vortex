using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TripProfitabilityService : ITripProfitabilityService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public TripProfitabilityService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<TripCostParametersDto>> GetCostParametersAsync(int companyId, CancellationToken ct = default)
    {
        var parameters = await _dbContext.TripCostParameters
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Status == "ACTIVO", ct);

        if (parameters == null)
        {
            parameters = new TripCostParameters
            {
                CompanyId = companyId,
                CostDieselBase = 24.50m,
                CostMaintenancePerKm = 3.20m,
                CostInsurancePerKm = 1.15m,
                AdministrativeExpensesPercentage = 8.5m,
                Status = "ACTIVO",
                SystemComments = "Parámetros iniciales corporativos predeterminados",
                CreatedBy = "System"
            };
            _dbContext.TripCostParameters.Add(parameters);
            await _dbContext.SaveChangesAsync(ct);
        }

        return Result<TripCostParametersDto>.Success(new TripCostParametersDto(
            parameters.Id,
            parameters.CompanyId,
            parameters.CostDieselBase,
            parameters.CostMaintenancePerKm,
            parameters.CostInsurancePerKm,
            parameters.AdministrativeExpensesPercentage,
            parameters.Status,
            parameters.SystemComments,
            parameters.CreatedAtUtc));
    }

    public async Task<Result<TripCostParametersDto>> UpdateCostParametersAsync(int companyId, SaveTripCostParametersDto dto, string user, CancellationToken ct = default)
    {
        var parameters = await _dbContext.TripCostParameters
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Status == "ACTIVO", ct);

        if (parameters == null)
        {
            parameters = new TripCostParameters
            {
                CompanyId = companyId,
                CreatedBy = user
            };
            _dbContext.TripCostParameters.Add(parameters);
        }
        else
        {
            parameters.UpdatedAtUtc = DateTime.UtcNow;
            parameters.UpdatedBy = user;
        }

        parameters.CostDieselBase = dto.CostDieselBase;
        parameters.CostMaintenancePerKm = dto.CostMaintenancePerKm;
        parameters.CostInsurancePerKm = dto.CostInsurancePerKm;
        parameters.AdministrativeExpensesPercentage = dto.AdministrativeExpensesPercentage;
        parameters.SystemComments = dto.SystemComments;

        await _dbContext.SaveChangesAsync(ct);

        return Result<TripCostParametersDto>.Success(new TripCostParametersDto(
            parameters.Id,
            parameters.CompanyId,
            parameters.CostDieselBase,
            parameters.CostMaintenancePerKm,
            parameters.CostInsurancePerKm,
            parameters.AdministrativeExpensesPercentage,
            parameters.Status,
            parameters.SystemComments,
            parameters.CreatedAtUtc));
    }

    public async Task<Result<IReadOnlyList<TripCostMatrixDto>>> GetCostMatricesAsync(int companyId, CancellationToken ct = default)
    {
        var matrices = await _dbContext.TripCostMatrices
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && m.Status == "ACTIVO")
            .OrderBy(m => m.VehicleConfiguration)
            .ThenBy(m => m.OperatorCategory)
            .Select(m => new TripCostMatrixDto(
                m.Id,
                m.CompanyId,
                m.VehicleConfiguration,
                m.OperatorCategory,
                m.LoadedRatePerKm,
                m.EmptyRatePerKm,
                m.LoadedRateFullPerKm,
                m.EmptyRateFullPerKm,
                m.MinKm,
                m.MaxKm,
                m.LocalTripFlatRate,
                m.Currency,
                m.Status,
                m.SystemComments,
                m.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripCostMatrixDto>>.Success(matrices);
    }

    public async Task<Result<TripCostMatrixDto>> UpdateCostMatrixAsync(int companyId, SaveTripCostMatrixDto dto, string user, CancellationToken ct = default)
    {
        var matrix = new TripCostMatrix
        {
            CompanyId = companyId,
            VehicleConfiguration = dto.VehicleConfiguration.Trim(),
            OperatorCategory = dto.OperatorCategory.Trim(),
            LoadedRatePerKm = dto.LoadedRatePerKm,
            EmptyRatePerKm = dto.EmptyRatePerKm,
            LoadedRateFullPerKm = dto.LoadedRateFullPerKm,
            EmptyRateFullPerKm = dto.EmptyRateFullPerKm,
            MinKm = dto.MinKm,
            MaxKm = dto.MaxKm,
            LocalTripFlatRate = dto.LocalTripFlatRate,
            Currency = dto.Currency.ToUpperInvariant(),
            Status = "ACTIVO",
            SystemComments = dto.SystemComments,
            CreatedBy = user
        };

        _dbContext.TripCostMatrices.Add(matrix);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripCostMatrixDto>.Success(new TripCostMatrixDto(
            matrix.Id,
            matrix.CompanyId,
            matrix.VehicleConfiguration,
            matrix.OperatorCategory,
            matrix.LoadedRatePerKm,
            matrix.EmptyRatePerKm,
            matrix.LoadedRateFullPerKm,
            matrix.EmptyRateFullPerKm,
            matrix.MinKm,
            matrix.MaxKm,
            matrix.LocalTripFlatRate,
            matrix.Currency,
            matrix.Status,
            matrix.SystemComments,
            matrix.CreatedAtUtc));
    }

    public async Task<Result<bool>> DeleteCostMatrixAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var matrix = await _dbContext.TripCostMatrices
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId, ct);

        if (matrix == null)
            return Result<bool>.Failure("La tarifa de costeo no existe o no pertenece a la empresa.");

        matrix.IsDeleted = true;
        matrix.DeletedAtUtc = DateTime.UtcNow;
        matrix.DeletedBy = user;
        matrix.Status = "INACTIVO";

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<TripClosureTypeDto>>> GetClosureTypesAsync(int companyId, CancellationToken ct = default)
    {
        var types = await _dbContext.TripClosureTypes
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.IsActive)
            .OrderBy(t => t.Name)
            .Select(t => new TripClosureTypeDto(
                t.Id,
                t.CompanyId,
                t.Code,
                t.Name,
                t.Description,
                t.RequiresSupervisorApproval,
                t.DeductsOperatingBonus,
                t.IsActive,
                t.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripClosureTypeDto>>.Success(types);
    }

    public async Task<Result<TripClosureTypeDto>> UpdateClosureTypeAsync(int companyId, SaveTripClosureTypeDto dto, string user, CancellationToken ct = default)
    {
        var closureType = new TripClosureType
        {
            CompanyId = companyId,
            Code = dto.Code.Trim().ToUpperInvariant(),
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            RequiresSupervisorApproval = dto.RequiresSupervisorApproval,
            DeductsOperatingBonus = dto.DeductsOperatingBonus,
            IsActive = dto.IsActive,
            CreatedBy = user
        };

        _dbContext.TripClosureTypes.Add(closureType);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripClosureTypeDto>.Success(new TripClosureTypeDto(
            closureType.Id,
            closureType.CompanyId,
            closureType.Code,
            closureType.Name,
            closureType.Description,
            closureType.RequiresSupervisorApproval,
            closureType.DeductsOperatingBonus,
            closureType.IsActive,
            closureType.CreatedAtUtc));
    }
}
