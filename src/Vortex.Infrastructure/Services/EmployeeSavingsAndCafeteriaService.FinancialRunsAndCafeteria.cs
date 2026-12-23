using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsAndCafeteriaService
{
    public async Task<IEnumerable<FinancialRunProjectionDto>> GetFinancialRunProjectionsAsync(int savingsPeriodId, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var runs = await _context.SavingsFinancialRunDetails.AsNoTracking()
            .Where(r => r.SavingsPeriodId == savingsPeriodId && r.CompanyId == targetCompanyId)
            .OrderByDescending(r => r.ProjectionDateUtc)
            .ToListAsync(cancellationToken);

        return runs.Select(r => new FinancialRunProjectionDto(
            r.Id,
            r.CompanyId,
            r.RunFolio,
            r.SavingsPeriodId,
            r.CycleCode,
            r.SavingsAccountId,
            r.EmployeeId,
            r.EmployeeFullName,
            r.InitialSavingsBalance,
            r.ScheduledMonthlyContribution,
            r.EmployerMatchContribution,
            r.AccumulatedYieldEarned,
            r.LoanPrincipalBalance,
            r.LoanInterestPaid,
            r.ProjectedFinalEquity,
            r.AnnualizedYieldPercentage,
            r.ProjectionDateUtc,
            r.Status
        ));
    }

    public async Task<FinancialRunProjectionDto> GenerateFinancialRunProjectionAsync(int savingsAccountId, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var account = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == savingsAccountId && a.CompanyId == targetCompanyId, cancellationToken);
        if (account == null)
            throw new KeyNotFoundException($"Cuenta de ahorro #{savingsAccountId} no encontrada.");

        var cycle = await _context.SavingsFundCycles
            .FirstOrDefaultAsync(c => c.Id == account.SavingsCycleId && c.CompanyId == targetCompanyId, cancellationToken);
        var cycleCode = cycle?.CycleCode ?? "CAJA-ACTUAL";

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        var monthlyContribution = account.ScheduledDeductionAmount;
        var employerMatch = monthlyContribution * (policy.EmployerMatchingPercentage / 100.0m);
        var projectedYield = (account.TotalAccumulatedSavings + (monthlyContribution * 12m)) * 0.08m; 
        var projectedEquity = account.TotalAccumulatedSavings + (monthlyContribution * 12m) + (employerMatch * 12m) + projectedYield - account.CurrentOutstandingLoanBalance;

        var count = await _context.SavingsFinancialRunDetails.CountAsync(r => r.CompanyId == targetCompanyId, cancellationToken);
        var folio = $"CORR-{DateTime.UtcNow.Year}-{count + 1:D5}";

        var run = new SavingsFinancialRunDetail
        {
            CompanyId = targetCompanyId,
            RunFolio = folio,
            SavingsPeriodId = account.SavingsCycleId,
            CycleCode = cycleCode,
            SavingsAccountId = account.Id,
            EmployeeId = account.EmployeeId,
            EmployeeFullName = account.EmployeeFullName,
            InitialSavingsBalance = account.TotalAccumulatedSavings,
            ScheduledMonthlyContribution = monthlyContribution,
            EmployerMatchContribution = employerMatch,
            AccumulatedYieldEarned = projectedYield,
            LoanPrincipalBalance = account.CurrentOutstandingLoanBalance,
            LoanInterestPaid = account.CurrentOutstandingLoanBalance * 0.1m,
            ProjectedFinalEquity = Math.Max(0m, projectedEquity),
            AnnualizedYieldPercentage = 8.5m,
            ProjectionDateUtc = DateTime.UtcNow,
            CalculationEngineVersion = "v1.0-ACTUARIAL",
            Status = "PROYECTADO"
        };

        _context.SavingsFinancialRunDetails.Add(run);
        await LogAuditAsync(targetCompanyId, "SavingsFinancialRunDetail", run.Id, "GENERATE_PROJECTION", null, run, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new FinancialRunProjectionDto(
            run.Id,
            run.CompanyId,
            run.RunFolio,
            run.SavingsPeriodId,
            run.CycleCode,
            run.SavingsAccountId,
            run.EmployeeId,
            run.EmployeeFullName,
            run.InitialSavingsBalance,
            run.ScheduledMonthlyContribution,
            run.EmployerMatchContribution,
            run.AccumulatedYieldEarned,
            run.LoanPrincipalBalance,
            run.LoanInterestPaid,
            run.ProjectedFinalEquity,
            run.AnnualizedYieldPercentage,
            run.ProjectionDateUtc,
            run.Status
        );
    }

    public async Task<IEnumerable<CafeteriaMenuItemDto>> GetCafeteriaMenuItemsAsync(int? companyId = null, bool onlyAvailable = false, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.CafeteriaMenuItems.AsNoTracking().Where(m => m.CompanyId == targetCompanyId);

        if (onlyAvailable)
        {
            query = query.Where(m => m.IsAvailable && m.Status == "ACTIVO");
        }

        var list = await query.OrderBy(m => m.DisplayOrder).ThenBy(m => m.Name).ToListAsync(cancellationToken);

        return list.Select(m => new CafeteriaMenuItemDto(
            m.Id,
            m.CompanyId,
            m.ItemCode,
            m.Name,
            m.Description,
            m.Category,
            m.BasePrice,
            m.EmployerSubsidyPercentage,
            m.EmployeePrice,
            m.DisplayOrder,
            m.IsAvailable,
            m.Status
        ));
    }

    public async Task<CafeteriaMenuItemDto?> GetCafeteriaMenuItemByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var m = await _context.CafeteriaMenuItems.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == targetCompanyId, cancellationToken);
        if (m == null) return null;

        return new CafeteriaMenuItemDto(
            m.Id,
            m.CompanyId,
            m.ItemCode,
            m.Name,
            m.Description,
            m.Category,
            m.BasePrice,
            m.EmployerSubsidyPercentage,
            m.EmployeePrice,
            m.DisplayOrder,
            m.IsAvailable,
            m.Status
        );
    }

    public async Task<CafeteriaMenuItemDto> CreateCafeteriaMenuItemAsync(CreateCafeteriaMenuItemRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var validation = await _createMenuItemValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var targetCompanyId = ResolveCompanyId(companyId);
        var employeePrice = request.BasePrice * (1.0m - (request.EmployerSubsidyPercentage / 100.0m));

        var item = new CafeteriaMenuItem
        {
            CompanyId = targetCompanyId,
            ItemCode = request.ItemCode.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Category = request.Category.ToUpperInvariant(),
            BasePrice = request.BasePrice,
            EmployerSubsidyPercentage = request.EmployerSubsidyPercentage,
            EmployeePrice = Math.Round(employeePrice, 2),
            DisplayOrder = request.DisplayOrder,
            IsAvailable = true,
            Status = "ACTIVO"
        };

        _context.CafeteriaMenuItems.Add(item);

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "CafeteriaMenuItem", item.Id, "CREATE_MENU_ITEM", null, item, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new CafeteriaMenuItemDto(
            item.Id,
            item.CompanyId,
            item.ItemCode,
            item.Name,
            item.Description,
            item.Category,
            item.BasePrice,
            item.EmployerSubsidyPercentage,
            item.EmployeePrice,
            item.DisplayOrder,
            item.IsAvailable,
            item.Status
        );
    }

    public async Task<CafeteriaMenuItemDto> UpdateCafeteriaMenuItemAsync(int id, UpdateCafeteriaMenuItemRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var item = await _context.CafeteriaMenuItems
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == targetCompanyId, cancellationToken);
        if (item == null)
            throw new KeyNotFoundException($"Menú de comedor #{id} no encontrado.");

        var employeePrice = request.BasePrice * (1.0m - (request.EmployerSubsidyPercentage / 100.0m));

        item.Name = request.Name.Trim();
        item.Description = request.Description.Trim();
        item.Category = request.Category.ToUpperInvariant();
        item.BasePrice = request.BasePrice;
        item.EmployerSubsidyPercentage = request.EmployerSubsidyPercentage;
        item.EmployeePrice = Math.Round(employeePrice, 2);
        item.DisplayOrder = request.DisplayOrder;
        item.IsAvailable = request.IsAvailable;
        item.Status = request.Status.ToUpperInvariant();
        item.UpdatedAtUtc = DateTime.UtcNow;

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "CafeteriaMenuItem", item.Id, "UPDATE_MENU_ITEM", null, item, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new CafeteriaMenuItemDto(
            item.Id,
            item.CompanyId,
            item.ItemCode,
            item.Name,
            item.Description,
            item.Category,
            item.BasePrice,
            item.EmployerSubsidyPercentage,
            item.EmployeePrice,
            item.DisplayOrder,
            item.IsAvailable,
            item.Status
        );
    }

    public async Task<bool> DeleteCafeteriaMenuItemAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var item = await _context.CafeteriaMenuItems
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == targetCompanyId, cancellationToken);
        if (item == null) return false;

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.Status = "INACTIVO";

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "CafeteriaMenuItem", item.Id, "DELETE_MENU_ITEM", null, item, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

}
