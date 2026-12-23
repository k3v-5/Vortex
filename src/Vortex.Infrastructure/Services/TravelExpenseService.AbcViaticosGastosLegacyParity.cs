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

public partial class TravelExpenseService
{
    public async Task<Result<IReadOnlyList<TravelExpenseConceptLegacyDto>>> ListExpenseConceptsLegacyAsync(
        int companyId,
        string? search = null,
        bool? onlyPettyCash = null,
        bool? onlyExpenseRequest = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TravelExpenseConceptLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.TravelExpenseConceptCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive);

        if (onlyPettyCash == true)
            query = query.Where(x => x.IsPettyCash);
        if (onlyExpenseRequest == true)
            query = query.Where(x => x.IsExpenseRequest);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x => x.ConceptName.ToUpper().Contains(term)
                                     || x.AccountingAccountCode.ToUpper().Contains(term));
        }

        var items = await query.OrderBy(x => x.ConceptName).ToListAsync(ct);
        return Result<IReadOnlyList<TravelExpenseConceptLegacyDto>>.Success(items.Select(MapConceptToDto).ToList());
    }

    public async Task<Result<TravelExpenseConceptLegacyDto>> GetExpenseConceptByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<TravelExpenseConceptLegacyDto>.Failure("Identificador inválido.", "VALIDATION");

        var entity = await _dbContext.TravelExpenseConceptCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        return entity == null
            ? Result<TravelExpenseConceptLegacyDto>.Failure("Concepto de gasto de viático no encontrado.", "NOT_FOUND")
            : Result<TravelExpenseConceptLegacyDto>.Success(MapConceptToDto(entity));
    }

    public async Task<Result<TravelExpenseConceptLegacyDto>> SaveExpenseConceptLegacyAsync(
        SaveTravelExpenseConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveTravelExpenseConceptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TravelExpenseConceptLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var conceptName = request.ConceptName.Trim();
        var duplicate = await _dbContext.TravelExpenseConceptCatalogs
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == request.CompanyId
                           && !x.IsDeleted
                           && x.Id != (request.Id ?? 0)
                           && x.ConceptName.ToUpper() == conceptName.ToUpperInvariant(), ct);
        if (duplicate)
            return Result<TravelExpenseConceptLegacyDto>.Failure(
                $"Ya existe un concepto de viáticos registrado con el nombre '{conceptName}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var acctId = request.RelateToOperatorAccountingAccount ? null : request.AccountingAccountId;
        var acctCode = request.RelateToOperatorAccountingAccount ? string.Empty : (request.AccountingAccountCode ?? string.Empty).Trim();
        var acctName = request.RelateToOperatorAccountingAccount ? string.Empty : (request.AccountingAccountName ?? string.Empty).Trim();

        TravelExpenseConceptCatalog entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.TravelExpenseConceptCatalogs
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<TravelExpenseConceptLegacyDto>.Failure("Concepto de viáticos no encontrado.", "NOT_FOUND");

            entity = existing;
            entity.ConceptName = conceptName;
            entity.TopeInter = request.TopeInter;
            entity.TopeTransCar = request.TopeTransCar;
            entity.RequiresReceipt = request.RequiresReceipt;
            entity.BreakDownTaxes = request.BreakDownTaxes;
            entity.IsReimbursement = request.IsReimbursement;
            entity.IsExpenseRequest = request.IsExpenseRequest;
            entity.IsPettyCash = request.IsPettyCash;
            entity.RelateToOperatorAccountingAccount = request.RelateToOperatorAccountingAccount;
            entity.AccountingAccountId = acctId;
            entity.AccountingAccountCode = acctCode;
            entity.AccountingAccountName = acctName;
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new TravelExpenseConceptCatalog
            {
                CompanyId = request.CompanyId,
                ConceptName = conceptName,
                TopeInter = request.TopeInter,
                TopeTransCar = request.TopeTransCar,
                RequiresReceipt = request.RequiresReceipt,
                BreakDownTaxes = request.BreakDownTaxes,
                IsReimbursement = request.IsReimbursement,
                IsExpenseRequest = request.IsExpenseRequest,
                IsPettyCash = request.IsPettyCash,
                RelateToOperatorAccountingAccount = request.RelateToOperatorAccountingAccount,
                AccountingAccountId = acctId,
                AccountingAccountCode = acctCode,
                AccountingAccountName = acctName,
                IsActive = request.IsActive,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TravelExpenseConceptCatalogs.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TravelExpenseConceptLegacyDto>.Success(MapConceptToDto(entity));
    }

    public async Task<Result<string>> DeleteExpenseConceptLegacyAsync(
        int companyId,
        int id,
        string? actorUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador inválido.", "VALIDATION");

        var entity = await _dbContext.TravelExpenseConceptCatalogs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Concepto de viáticos no encontrado.", "NOT_FOUND");

        var inUse = await _dbContext.TravelExpenseExpenseVouchers
            .IgnoreQueryFilters()
            .AnyAsync(v => v.CompanyId == companyId
                           && !v.IsDeleted
                           && v.ExpenseConceptName.ToUpper() == entity.ConceptName.ToUpperInvariant(), ct);
        if (inUse)
            return Result<string>.Failure(
                "No es posible eliminar el concepto porque ya está referenciado en comprobaciones de viáticos.", "CONFLICT");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("El registro fue eliminado correctamente.");
    }

    private static TravelExpenseConceptLegacyDto MapConceptToDto(TravelExpenseConceptCatalog entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.ConceptName,
            entity.TopeInter,
            entity.TopeTransCar,
            entity.RequiresReceipt,
            entity.BreakDownTaxes,
            entity.IsReimbursement,
            entity.IsExpenseRequest,
            entity.IsPettyCash,
            entity.RelateToOperatorAccountingAccount,
            entity.AccountingAccountId,
            entity.AccountingAccountCode,
            entity.AccountingAccountName,
            entity.IsActive,
            entity.CreatedAtUtc);
}
