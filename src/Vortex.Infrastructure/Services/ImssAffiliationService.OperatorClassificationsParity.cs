using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ImssAffiliationService
{
    public async Task<Result<LegacyOperatorClassificationDto>> GetOperatorClassificationByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.OperatorSalaryCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<LegacyOperatorClassificationDto>.Failure("Registro no encontrado.");

        return Result<LegacyOperatorClassificationDto>.Success(new LegacyOperatorClassificationDto(
            item.Id,
            item.CompanyId,
            item.CategoryName,
            item.Observations ?? string.Empty,
            string.Empty
        ));
    }

    public async Task<Result<LegacyOperatorClassificationDto>> SaveLegacyOperatorClassificationAsync(
        SaveLegacyOperatorClassificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<LegacyOperatorClassificationDto>.Failure("Nombre es requerido");

        var companyId = CurrentCompanyId;
        var name = request.Nombre.Trim();
        var desc = request.Descripcion?.Trim() ?? string.Empty;
        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();

        OperatorSalaryCategory entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.OperatorSalaryCategories
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacyOperatorClassificationDto>.Failure("No se pudo guardar el registro, por favor llame a soporte");

            existing.CategoryName = name;
            existing.Observations = desc;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var generatedCode = $"OP-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            entity = new OperatorSalaryCategory
            {
                CompanyId = companyId,
                CategoryCode = generatedCode,
                CategoryName = name,
                Observations = desc,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.OperatorSalaryCategories.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<LegacyOperatorClassificationDto>.Success(new LegacyOperatorClassificationDto(
            entity.Id,
            entity.CompanyId,
            entity.CategoryName,
            entity.Observations ?? string.Empty,
            "El registro se guardó correctamente"
        ));
    }

    public async Task<Result<string>> DeleteLegacyOperatorClassificationAsync(
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        var existing = await _dbContext.OperatorSalaryCategories
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Registro no encontrado.");

        var inUseWorkers = await _dbContext.Employees
            .AnyAsync(e => e.CompanyId == companyId && !e.IsDeleted
                && e.DriverProfile != null
                && e.DriverProfile.DriverCategory == existing.CategoryCode, cancellationToken);

        var inUseCostMatrix = await _dbContext.TripCostMatrices
            .AnyAsync(m => m.CompanyId == companyId && !m.IsDeleted
                && m.OperatorCategory == existing.CategoryCode
                && m.Status == "ACTIVO", cancellationToken);

        if (inUseWorkers || inUseCostMatrix)
            return Result<string>.Failure("Esta categoría no se puede eliminar porque ya se encuentra en uso", "-1");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El registro se Eliminó correctamente");
    }
}
