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

public partial class DriverTravelExpenseService
{
    public async Task<Result<IReadOnlyList<WorkerTravelExpensePolicyDto>>> ListWorkerExpensePoliciesLegacyAsync(
        int companyId,
        string? filter = null,
        bool onlyEligible = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkerTravelExpensePolicyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var empQuery = _context.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            empQuery = empQuery.Where(e =>
                e.FullName.ToUpper().Contains(term) ||
                e.EmployeeNumber.ToUpper().Contains(term) ||
                e.Rfc.ToUpper().Contains(term));
        }

        var employees = await empQuery.OrderBy(e => e.FullName).ToListAsync(ct);
        var empIds = employees.Select(e => e.Id).ToList();

        var policies = empIds.Count == 0
            ? []
            : await _context.WorkerTravelExpensePolicies
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted && empIds.Contains(p.EmployeeId))
                .ToDictionaryAsync(p => p.EmployeeId, ct);

        var bankReadyIds = empIds.Count == 0
            ? []
            : (await _context.EmployeeBankAccounts
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(b => b.CompanyId == companyId && !b.IsDeleted && empIds.Contains(b.EmployeeId))
                .Select(b => b.EmployeeId)
                .Distinct()
                .ToListAsync(ct)).ToHashSet();

        var accountingReadyIds = empIds.Count == 0
            ? []
            : (await _context.EmployeeAccountingAccountLinks
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == "ACTIVO" && empIds.Contains(a.EmployeeId))
                .Select(a => a.EmployeeId)
                .Distinct()
                .ToListAsync(ct)).ToHashSet();

        var rows = employees.Select(e =>
        {
            policies.TryGetValue(e.Id, out var policy);
            bool hasBank = bankReadyIds.Contains(e.Id) || (policy?.HasBankAccountReady ?? false);
            bool hasAccounting = accountingReadyIds.Contains(e.Id) || (policy?.HasAccountingAccountReady ?? false);
            return BuildWorkerPolicyDto(e, policy, hasBank, hasAccounting);
        });

        if (onlyEligible)
            rows = rows.Where(r => r.IsEligibleForExpenseSelection);

        return Result<IReadOnlyList<WorkerTravelExpensePolicyDto>>.Success(rows.ToList());
    }

    public async Task<Result<WorkerTravelExpensePolicyDto>> GetWorkerExpensePolicyByEmployeeLegacyAsync(
        int companyId,
        int employeeId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkerTravelExpensePolicyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var employee = await _context.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, ct);

        if (employee is null)
            return Result<WorkerTravelExpensePolicyDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var policy = await _context.WorkerTravelExpensePolicies
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.EmployeeId == employeeId && !p.IsDeleted, ct);

        bool hasBank = await _context.EmployeeBankAccounts
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(b => b.CompanyId == companyId && b.EmployeeId == employeeId && !b.IsDeleted, ct)
            || (policy?.HasBankAccountReady ?? false);

        bool hasAccounting = await _context.EmployeeAccountingAccountLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(a => a.CompanyId == companyId && a.EmployeeId == employeeId && !a.IsDeleted && a.Status == "ACTIVO", ct)
            || (policy?.HasAccountingAccountReady ?? false);

        return Result<WorkerTravelExpensePolicyDto>.Success(BuildWorkerPolicyDto(employee, policy, hasBank, hasAccounting));
    }

    public async Task<Result<WorkerTravelExpensePolicyDto>> SaveWorkerExpensePolicyLegacyAsync(
        int companyId,
        SaveWorkerTravelExpensePolicyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkerTravelExpensePolicyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var employee = await _context.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.EmployeeId && !e.IsDeleted, ct);

        if (employee is null)
            return Result<WorkerTravelExpensePolicyDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        if (request.MaxDailyFoodAmount < 0m || request.MaxDailyLodgingAmount < 0m || request.MaxDailyTollAmount < 0m
            || request.MaxDailyFuelAmount < 0m || request.MaxDailyOtherAmount < 0m)
        {
            return Result<WorkerTravelExpensePolicyDto>.Failure("Los topes diarios por concepto no pueden ser negativos.", "VALIDATION_ERROR");
        }

        bool hasBank = await _context.EmployeeBankAccounts
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(b => b.CompanyId == companyId && b.EmployeeId == employee.Id && !b.IsDeleted, ct);

        bool hasAccounting = await _context.EmployeeAccountingAccountLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(a => a.CompanyId == companyId && a.EmployeeId == employee.Id && !a.IsDeleted && a.Status == "ACTIVO", ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var policy = await _context.WorkerTravelExpensePolicies
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.EmployeeId == employee.Id && !p.IsDeleted, ct);

        if (policy is null)
        {
            policy = new WorkerTravelExpensePolicyRecord
            {
                CompanyId = companyId,
                EmployeeId = employee.Id,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.WorkerTravelExpensePolicies.Add(policy);
        }

        policy.EmployeeName = employee.FullName;
        policy.HasBankAccountReady = hasBank;
        policy.HasAccountingAccountReady = hasAccounting;
        policy.IsPolicyActive = request.IsPolicyActive;
        policy.PolicySummary = string.IsNullOrWhiteSpace(request.PolicySummary) ? null : request.PolicySummary.Trim();
        policy.MaxDailyFoodAmount = request.MaxDailyFoodAmount;
        policy.MaxDailyLodgingAmount = request.MaxDailyLodgingAmount;
        policy.MaxDailyTollAmount = request.MaxDailyTollAmount;
        policy.MaxDailyFuelAmount = request.MaxDailyFuelAmount;
        policy.MaxDailyOtherAmount = request.MaxDailyOtherAmount;
        policy.AllowCompanionAssignment = request.AllowCompanionAssignment;
        policy.AllowedCompanionScope = string.IsNullOrWhiteSpace(request.AllowedCompanionScope)
            ? "TODOS"
            : request.AllowedCompanionScope.Trim().ToUpperInvariant();
        policy.AuthorizedBy = actor;
        policy.Status = request.IsPolicyActive ? "ACTIVO" : "INACTIVO";
        policy.UpdatedBy = actor;
        policy.UpdatedAtUtc = now;

        await _context.SaveChangesAsync(ct);
        return await GetWorkerExpensePolicyByEmployeeLegacyAsync(companyId, employee.Id, ct);
    }

    public async Task<Result<string>> DeleteWorkerExpensePolicyLegacyAsync(
        int companyId,
        int policyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var policy = await _context.WorkerTravelExpensePolicies
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == policyId && !p.IsDeleted, ct);

        if (policy is null)
            return Result<string>.Failure("Política de gastos del trabajador no encontrada.", "NOT_FOUND");

        policy.Status = "ELIMINADO";
        policy.IsPolicyActive = false;
        policy.IsDeleted = true;
        policy.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        policy.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Política de gastos eliminada correctamente.");
    }

    public async Task<Result<string>> AttachCompanionToAdvanceLegacyAsync(
        AttachWorkerCompanionRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var advance = await _context.DriverTravelAdvances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && a.Id == request.AdvanceId && !a.IsDeleted, ct);

        if (advance is null)
            return Result<string>.Failure("Solicitud de viático no encontrada.", "NOT_FOUND");

        var eligibility = await GetWorkerExpensePolicyByEmployeeLegacyAsync(request.CompanyId, request.CompanionEmployeeId, ct);
        if (!eligibility.IsSuccess)
            return Result<string>.Failure(eligibility.Error ?? "Trabajador acompañante no encontrado.", eligibility.ErrorCode);

        var data = eligibility.Value!;
        if (!data.HasBankAccountReady || !data.HasAccountingAccountReady)
        {
            return Result<string>.Failure(
                "Debe agregar primero una Cuenta de Banco y Cuenta Contable para el trabajador",
                "VALIDATION_ERROR");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        advance.Comments = string.IsNullOrWhiteSpace(advance.Comments)
            ? $"Acompañante vinculado: {data.EmployeeName} (ID {data.EmployeeId})"
            : $"{advance.Comments} | Acompañante vinculado: {data.EmployeeName} (ID {data.EmployeeId})";
        advance.UpdatedBy = actor;
        advance.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Acompañante {data.EmployeeName} vinculado a viático {advance.Folio}.");
    }

    private static WorkerTravelExpensePolicyDto BuildWorkerPolicyDto(
        EmployeeMaster employee,
        WorkerTravelExpensePolicyRecord? policy,
        bool hasBank,
        bool hasAccounting) =>
        new(
            policy?.Id ?? 0,
            employee.CompanyId,
            employee.Id,
            employee.EmployeeNumber,
            employee.FullName,
            employee.WorkerType,
            hasBank,
            hasAccounting,
            hasBank && hasAccounting,
            policy?.IsPolicyActive ?? false,
            policy?.PolicySummary,
            policy?.MaxDailyFoodAmount ?? 0m,
            policy?.MaxDailyLodgingAmount ?? 0m,
            policy?.MaxDailyTollAmount ?? 0m,
            policy?.MaxDailyFuelAmount ?? 0m,
            policy?.MaxDailyOtherAmount ?? 0m,
            policy?.AllowCompanionAssignment ?? false,
            policy?.AllowedCompanionScope ?? "TODOS",
            policy?.AuthorizedBy,
            policy?.Status ?? "SIN_POLITICA");
}
