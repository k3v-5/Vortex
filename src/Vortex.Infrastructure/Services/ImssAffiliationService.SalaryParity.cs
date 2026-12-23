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
    public async Task<Result<LegacyOperatorSalaryAccountCategoryDto>> GetSalaryCategoryByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.OperatorSalaryCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<LegacyOperatorSalaryAccountCategoryDto>.Failure("Registro no encontrado.");

        return Result<LegacyOperatorSalaryAccountCategoryDto>.Success(MapAccountCategory(item, string.Empty));
    }

    public async Task<Result<LegacyOperatorSalaryAccountCategoryDto>> SaveLegacySalaryAccountCategoryAsync(
        SaveLegacyOperatorSalaryAccountCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CategoryName))
            return Result<LegacyOperatorSalaryAccountCategoryDto>.Failure("El nombre es requerido.");

        if (!request.AccountingAccountId.HasValue || request.AccountingAccountId.Value <= 0)
            return Result<LegacyOperatorSalaryAccountCategoryDto>.Failure("La cuenta contable es requerida.");

        var companyId = CurrentCompanyId;
        var name = request.CategoryName.Trim();
        var accountId = request.AccountingAccountId.Value;
        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();

        var duplicateExists = await _dbContext.OperatorSalaryCategories
            .AnyAsync(x => x.CompanyId == companyId
                && !x.IsDeleted
                && x.Id != request.Id
                && x.CategoryName == name
                && x.AccountingAccountId == accountId, cancellationToken);

        if (duplicateExists)
            return Result<LegacyOperatorSalaryAccountCategoryDto>.Failure("Ya existe el nombre con esta cuenta contable", "-1");

        OperatorSalaryCategory entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.OperatorSalaryCategories
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacyOperatorSalaryAccountCategoryDto>.Failure("No se pudo guardado el registro, por favor contacte a soporte.");

            existing.CategoryName = name;
            existing.AccountingAccountId = accountId;
            existing.AccountingAccountName = request.AccountingAccountName?.Trim() ?? existing.AccountingAccountName;
            if (!string.IsNullOrWhiteSpace(request.TripType))
                existing.TripType = request.TripType.Trim().ToUpperInvariant();
            if (request.BaseDailySalary.HasValue)
                existing.BaseDailySalary = request.BaseDailySalary.Value;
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
                TripType = string.IsNullOrWhiteSpace(request.TripType) ? "SENCILLO" : request.TripType.Trim().ToUpperInvariant(),
                BaseDailySalary = request.BaseDailySalary ?? 0m,
                AccountingAccountId = accountId,
                AccountingAccountName = request.AccountingAccountName?.Trim(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.OperatorSalaryCategories.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<LegacyOperatorSalaryAccountCategoryDto>.Success(
            MapAccountCategory(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteLegacySalaryAccountCategoryAsync(
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var existing = await _dbContext.OperatorSalaryCategories
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    private static LegacyOperatorSalaryAccountCategoryDto MapAccountCategory(OperatorSalaryCategory e, string message) =>
        new(e.Id, e.CompanyId, e.CategoryCode, e.CategoryName, e.AccountingAccountId, e.AccountingAccountName, e.IsActive, message);
}
