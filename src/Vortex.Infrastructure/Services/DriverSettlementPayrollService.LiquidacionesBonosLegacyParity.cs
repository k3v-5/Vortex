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

public partial class DriverSettlementPayrollService
{
    private const string MsgBenefitAttached = "Se anexó correctamente la prestación";
    private const string MsgBenefitRemoved = "Se elimino correctamente la prestación";

    public async Task<Result<IReadOnlyList<SettlementBonusBenefitRuleLegacyDto>>> ListSettlementBonusBenefitRulesLegacyAsync(
        int companyId,
        int? workerEmployeeId = null,
        int? salaryTabulatorCatalogId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.SettlementBonusBenefitRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive);

        if (workerEmployeeId is > 0)
            query = query.Where(x => x.WorkerEmployeeId == workerEmployeeId.Value);

        if (salaryTabulatorCatalogId is > 0)
            query = query.Where(x => x.SalaryTabulatorCatalogId == salaryTabulatorCatalogId.Value);

        var list = await query
            .OrderBy(x => x.BenefitConceptName)
            .Select(x => new SettlementBonusBenefitRuleLegacyDto(
                x.Id,
                x.CompanyId,
                x.SalaryTabulatorCatalogId,
                x.WorkerEmployeeId,
                x.BenefitConceptId,
                x.BenefitConceptName,
                x.PercentageOfSalary,
                x.FixedAmount,
                x.IsActive))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SettlementBonusBenefitRuleLegacyDto>>.Success(list);
    }

    public async Task<Result<string>> SaveSettlementBonusBenefitRuleLegacyAsync(
        SaveSettlementBonusBenefitRuleLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        if (request.BenefitConceptId <= 0)
            return Result<string>.Failure("El concepto de prestación es requerido.");

        if (request.SalaryTabulatorCatalogId is not > 0 && request.WorkerEmployeeId is not > 0)
            return Result<string>.Failure("Debe seleccionar un catálogo de cálculo de salario o un trabajador.");

        if (request.PercentageOfSalary <= 0m && request.FixedAmount <= 0m)
            return Result<string>.Failure("Debe especificar un porcentaje de sueldo o un monto fijo.");

        var conceptName = (request.BenefitConceptName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(conceptName))
            conceptName = $"PRESTACION-{request.BenefitConceptId}";

        if (request.Id is > 0)
        {
            var rule = await _context.SettlementBonusBenefitRules
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (rule is null)
                return Result<string>.Failure("Regla de prestación no encontrada.");

            rule.SalaryTabulatorCatalogId = request.SalaryTabulatorCatalogId;
            rule.WorkerEmployeeId = request.WorkerEmployeeId;
            rule.BenefitConceptId = request.BenefitConceptId;
            rule.BenefitConceptName = conceptName;
            rule.PercentageOfSalary = request.PercentageOfSalary;
            rule.FixedAmount = request.FixedAmount;
            rule.UpdatedAtUtc = DateTime.UtcNow;
            rule.UpdatedBy = "SYSTEM";
        }
        else
        {
            var rule = new SettlementBonusBenefitRule
            {
                CompanyId = request.CompanyId,
                SalaryTabulatorCatalogId = request.SalaryTabulatorCatalogId,
                WorkerEmployeeId = request.WorkerEmployeeId,
                BenefitConceptId = request.BenefitConceptId,
                BenefitConceptName = conceptName,
                PercentageOfSalary = request.PercentageOfSalary,
                FixedAmount = request.FixedAmount,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _context.SettlementBonusBenefitRules.Add(rule);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(MsgBenefitAttached);
    }

    public async Task<Result<string>> DeleteSettlementBonusBenefitRuleLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        var rule = await _context.SettlementBonusBenefitRules
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (rule is null)
            return Result<string>.Failure("Regla de prestación no encontrada.");

        rule.IsActive = false;
        rule.IsDeleted = true;
        rule.DeletedAtUtc = DateTime.UtcNow;
        rule.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(MsgBenefitRemoved);
    }
}
