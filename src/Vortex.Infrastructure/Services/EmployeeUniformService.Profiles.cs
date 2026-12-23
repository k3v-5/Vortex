using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeUniformService
{
    #region Matriz Antropométrica y Tallas de Colaborador

    public async Task<Result<IReadOnlyList<EmployeeUniformProfileDto>>> GetEmployeeProfilesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var profiles = await _context.EmployeeUniformProfiles
                .Where(x => x.CompanyId == companyId)
                .OrderBy(x => x.EmployeeNumber)
                .ToListAsync(cancellationToken);

            var dtos = profiles.Select(MapToProfileDto).ToList();
            return Result<IReadOnlyList<EmployeeUniformProfileDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar perfiles de tallas para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<EmployeeUniformProfileDto>>.Failure("No fue posible consultar los perfiles de tallas.");
        }
    }

    public async Task<Result<EmployeeUniformProfileDto>> GetEmployeeProfileByEmployeeIdAsync(int employeeId, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var profile = await _context.EmployeeUniformProfiles
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.CompanyId == companyId, cancellationToken);

            if (profile == null)
                return Result<EmployeeUniformProfileDto>.Failure($"No se encontró perfil de tallas configurado para el empleado {employeeId}.");

            return Result<EmployeeUniformProfileDto>.Success(MapToProfileDto(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar perfil de tallas para empleado {EmployeeId}", employeeId);
            return Result<EmployeeUniformProfileDto>.Failure("Error al consultar el perfil de tallas.");
        }
    }

    public async Task<Result<EmployeeUniformProfileDto>> UpdateEmployeeProfileAsync(SaveEmployeeUniformProfileRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _saveProfileValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<EmployeeUniformProfileDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<IUniformPolicy>(request.CompanyId);

            var entity = await _context.EmployeeUniformProfiles
                .FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId && x.CompanyId == request.CompanyId, cancellationToken);

            if (entity == null)
            {
                entity = new EmployeeUniformProfile
                {
                    EmployeeId = request.EmployeeId,
                    EmployeeNumber = request.EmployeeNumber.Trim(),
                    EmployeeName = request.EmployeeName.Trim(),
                    Department = request.Department.Trim(),
                    ShirtSize = request.ShirtSize.Trim(),
                    PantsSize = request.PantsSize.Trim(),
                    ShoeSize = request.ShoeSize.Trim(),
                    ReflectiveVestSize = request.ReflectiveVestSize.Trim(),
                    JacketSize = request.JacketSize.Trim(),
                    NextScheduledIssuanceDate = DateTime.UtcNow.AddMonths(policy.DefaultIssuanceCycleMonths),
                    Remarks = request.Remarks?.Trim(),
                    IsActive = true,
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };
                _context.EmployeeUniformProfiles.Add(entity);
            }
            else
            {
                entity.EmployeeNumber = request.EmployeeNumber.Trim();
                entity.EmployeeName = request.EmployeeName.Trim();
                entity.Department = request.Department.Trim();
                entity.ShirtSize = request.ShirtSize.Trim();
                entity.PantsSize = request.PantsSize.Trim();
                entity.ShoeSize = request.ShoeSize.Trim();
                entity.ReflectiveVestSize = request.ReflectiveVestSize.Trim();
                entity.JacketSize = request.JacketSize.Trim();
                entity.Remarks = request.Remarks?.Trim();
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = "SYSTEM";
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result<EmployeeUniformProfileDto>.Success(MapToProfileDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar perfil de tallas para empleado {EmployeeId}", request.EmployeeId);
            return Result<EmployeeUniformProfileDto>.Failure("Error al registrar la matriz de tallas del colaborador.");
        }
    }

    #endregion
}
