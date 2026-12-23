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

public partial class TerminalYardControlService
{
    private static readonly HashSet<string> AllowedYardConceptTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "GASTO",
        "PERCEPCION",
        "DEDUCCION"
    };

    public async Task<Result<List<YardExpenseConceptLegacyDto>>> GetYardExpenseConceptsLegacyAsync(
        int companyId,
        string? conceptType = null,
        CancellationToken ct = default)
    {
        var query = _context.YardExpenseConceptCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(conceptType))
        {
            var norm = conceptType.Trim().ToUpperInvariant();
            query = query.Where(x => x.ConceptType == norm);
        }

        var list = await query
            .OrderBy(x => x.ConceptName)
            .Select(x => new YardExpenseConceptLegacyDto(
                x.Id,
                x.CompanyId,
                x.ConceptName,
                x.ConceptType,
                x.IsIncome,
                x.AccountingAccountCode,
                x.IsOperatorAccountingAccount,
                x.OperatorAccountTypeId,
                x.OperatorAccountTypeName,
                x.IsActive))
            .ToListAsync(ct);

        return Result<List<YardExpenseConceptLegacyDto>>.Success(list);
    }

    public async Task<Result<(string Message, YardExpenseConceptLegacyDto Data)>> SaveYardExpenseConceptLegacyAsync(
        SaveYardExpenseConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<(string, YardExpenseConceptLegacyDto)>.Failure("Favor de capturar el nombre del concepto.");

        var normalizedType = string.IsNullOrWhiteSpace(request.ConceptType)
            ? "GASTO"
            : request.ConceptType.Trim().ToUpperInvariant();

        if (!AllowedYardConceptTypes.Contains(normalizedType))
            return Result<(string, YardExpenseConceptLegacyDto)>.Failure("Tipo de concepto inválido. Use Gasto, Percepcion o Deduccion.");

        if (request.IsOperatorAccountingAccount && (!request.OperatorAccountTypeId.HasValue || request.OperatorAccountTypeId <= 0))
            return Result<(string, YardExpenseConceptLegacyDto)>.Failure("Favor de capturar el tipo de cuenta.");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        YardExpenseConceptCatalogItem entity;

        if (request.Id > 0)
        {
            var existing = await _context.YardExpenseConceptCatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId, ct);

            if (existing == null)
                return Result<(string, YardExpenseConceptLegacyDto)>.Failure("Ocurrió un error al intentar guardar el registro");

            entity = existing;
            entity.UpdatedBy = performer;
        }
        else
        {
            entity = new YardExpenseConceptCatalogItem
            {
                CompanyId = request.CompanyId,
                IsActive = true,
                CreatedBy = performer
            };
            _context.YardExpenseConceptCatalogItems.Add(entity);
        }

        entity.ConceptName = request.ConceptName.Trim().ToUpperInvariant();
        entity.ConceptType = normalizedType;
        entity.IsIncome = string.Equals(normalizedType, "PERCEPCION", StringComparison.OrdinalIgnoreCase);
        entity.AccountingAccountCode = string.IsNullOrWhiteSpace(request.AccountingAccountCode)
            ? null
            : request.AccountingAccountCode.Trim().ToUpperInvariant();
        entity.IsOperatorAccountingAccount = request.IsOperatorAccountingAccount;
        entity.OperatorAccountTypeId = request.IsOperatorAccountingAccount ? request.OperatorAccountTypeId : null;
        entity.OperatorAccountTypeName = request.IsOperatorAccountingAccount && !string.IsNullOrWhiteSpace(request.OperatorAccountTypeName)
            ? request.OperatorAccountTypeName.Trim().ToUpperInvariant()
            : null;

        await _context.SaveChangesAsync(ct);

        var dto = new YardExpenseConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ConceptName,
            entity.ConceptType,
            entity.IsIncome,
            entity.AccountingAccountCode,
            entity.IsOperatorAccountingAccount,
            entity.OperatorAccountTypeId,
            entity.OperatorAccountTypeName,
            entity.IsActive);

        return Result<(string, YardExpenseConceptLegacyDto)>.Success(("Gasto De Patio Guardado Gorrectamente", dto));
    }

    public async Task<Result<string>> DeleteYardExpenseConceptLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _context.YardExpenseConceptCatalogItems
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (existing == null)
            return Result<string>.Failure("Ocurrió un error al intentar guardar el registro");

        existing.IsActive = false;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        _context.YardExpenseConceptCatalogItems.Remove(existing);
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Gasto De Patio Eliminado Gorrectamente");
    }
}
