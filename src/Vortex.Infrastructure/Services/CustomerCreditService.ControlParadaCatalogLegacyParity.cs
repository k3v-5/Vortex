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

public partial class CustomerCreditService
{
    public async Task<Result<IReadOnlyList<CustomerCreditValidationRuleDto>>> ListCustomerValidationRulesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<CustomerCreditValidationRuleDto>>.Failure("Empresa requerida.");
        }

        var rows = await _dbContext.CustomerCreditValidationRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .OrderBy(r => r.RuleName)
            .Select(r => new CustomerCreditValidationRuleDto(
                r.Id,
                r.CompanyId,
                r.RuleName,
                r.Description,
                r.SqlFunctionName,
                r.ApplicableComponent,
                r.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CustomerCreditValidationRuleDto>>.Success(rows);
    }

    public async Task<Result<CustomerCreditValidationRuleDto>> SaveCustomerValidationRuleCatalogLegacyAsync(
        SaveCustomerCreditValidationRuleRequest request,
        CancellationToken ct = default)
    {
        var validator = new SaveCustomerCreditValidationRuleRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<CustomerCreditValidationRuleDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var normalizedName = request.RuleName.Trim();
        var duplicateExists = await _dbContext.CustomerCreditValidationRules
            .IgnoreQueryFilters()
            .AnyAsync(r => !r.IsDeleted
                && r.CompanyId == request.CompanyId
                && r.RuleName.ToUpper() == normalizedName.ToUpper()
                && r.Id != request.Id, ct);

        if (duplicateExists)
        {
            return Result<CustomerCreditValidationRuleDto>.Failure("Ya existe una regla de validación de crédito con ese nombre.");
        }

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        CustomerCreditValidationRuleCatalog entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.CustomerCreditValidationRules
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
            {
                return Result<CustomerCreditValidationRuleDto>.Failure("Regla de crédito no encontrada.");
            }

            entity.RuleName = normalizedName;
            entity.Description = request.Description.Trim();
            entity.SqlFunctionName = request.SqlFunctionName.Trim();
            entity.ApplicableComponent = request.ApplicableComponent.Trim();
            entity.UpdatedAtUtc = utcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new CustomerCreditValidationRuleCatalog
            {
                CompanyId = request.CompanyId,
                RuleName = normalizedName,
                Description = request.Description.Trim(),
                SqlFunctionName = request.SqlFunctionName.Trim(),
                ApplicableComponent = request.ApplicableComponent.Trim(),
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.CustomerCreditValidationRules.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<CustomerCreditValidationRuleDto>.Success(new CustomerCreditValidationRuleDto(
            entity.Id,
            entity.CompanyId,
            entity.RuleName,
            entity.Description,
            entity.SqlFunctionName,
            entity.ApplicableComponent,
            entity.Status));
    }

    public async Task<Result<IReadOnlyList<CustomerValidationRuleAssignmentDto>>> ListCustomerAssignedRulesLegacyAsync(
        int companyId,
        int customerId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || customerId <= 0)
        {
            return Result<IReadOnlyList<CustomerValidationRuleAssignmentDto>>.Failure("Empresa y cliente son requeridos.");
        }

        var rows = await _dbContext.CustomerValidationRuleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId && a.CustomerId == customerId)
            .Join(
                _dbContext.CustomerCreditValidationRules.IgnoreQueryFilters().Where(r => !r.IsDeleted),
                a => a.ValidationCatalogId,
                r => r.Id,
                (a, r) => new CustomerValidationRuleAssignmentDto(
                    a.Id,
                    a.CompanyId,
                    a.CustomerId,
                    a.ValidationCatalogId,
                    r.RuleName,
                    a.DocumentTypeId,
                    a.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CustomerValidationRuleAssignmentDto>>.Success(rows);
    }

    public async Task<Result<CustomerValidationRuleAssignmentDto>> AssignCustomerValidationRuleLegacyAsync(
        AssignCustomerValidationRuleRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.CustomerId <= 0 || request.ValidationCatalogId <= 0)
        {
            return Result<CustomerValidationRuleAssignmentDto>.Failure("Empresa, cliente y regla de validación son obligatorios.");
        }

        var customerExists = await _dbContext.Customers
            .IgnoreQueryFilters()
            .AnyAsync(c => !c.IsDeleted && c.CompanyId == request.CompanyId && c.Id == request.CustomerId, ct);

        if (!customerExists)
        {
            return Result<CustomerValidationRuleAssignmentDto>.Failure("Cliente no encontrado en la empresa.");
        }

        var catalog = await _dbContext.CustomerCreditValidationRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.ValidationCatalogId, ct);

        if (catalog is null)
        {
            return Result<CustomerValidationRuleAssignmentDto>.Failure("Catálogo de regla de crédito no encontrado.");
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        var assignment = await _dbContext.CustomerValidationRuleAssignments
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => !a.IsDeleted
                && a.CompanyId == request.CompanyId
                && a.CustomerId == request.CustomerId
                && a.ValidationCatalogId == request.ValidationCatalogId, ct);

        if (assignment is null)
        {
            assignment = new CustomerValidationRuleAssignment
            {
                CompanyId = request.CompanyId,
                CustomerId = request.CustomerId,
                ValidationCatalogId = request.ValidationCatalogId,
                DocumentTypeId = request.DocumentTypeId,
                Status = normalizedStatus,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.CustomerValidationRuleAssignments.Add(assignment);
        }
        else
        {
            assignment.DocumentTypeId = request.DocumentTypeId;
            assignment.Status = normalizedStatus;
            assignment.UpdatedAtUtc = utcNow;
            assignment.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<CustomerValidationRuleAssignmentDto>.Success(new CustomerValidationRuleAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.CustomerId,
            assignment.ValidationCatalogId,
            catalog.RuleName,
            assignment.DocumentTypeId,
            assignment.Status));
    }
}
