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

public partial class EmployeeSavingsAndCafeteriaService : IEmployeeSavingsAndCafeteriaService
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<EmployeeSavingsAndCafeteriaService> _logger;
    private readonly IValidator<CreateSavingsContributionRequest> _createContributionValidator;
    private readonly IValidator<CreateSavingsPeriodCycleRequest> _createCycleValidator;
    private readonly IValidator<RequestSavingsLoanApplication> _requestLoanValidator;
    private readonly IValidator<TripartiteApproveLoanRequest> _tripartiteApproveLoanValidator;
    private readonly IValidator<CreateCafeteriaMenuItemRequest> _createMenuItemValidator;
    private readonly IValidator<IssueMealTicketRequest> _issueMealTicketValidator;
    private readonly IValidator<CalculateOperatorAnnualDeductionRequest> _calculateDeductionValidator;

    public EmployeeSavingsAndCafeteriaService(
        VortexDbContext context,
        ITenantContext tenantContext,
        ILogger<EmployeeSavingsAndCafeteriaService> logger,
        IValidator<CreateSavingsContributionRequest> createContributionValidator,
        IValidator<CreateSavingsPeriodCycleRequest> createCycleValidator,
        IValidator<RequestSavingsLoanApplication> requestLoanValidator,
        IValidator<TripartiteApproveLoanRequest> tripartiteApproveLoanValidator,
        IValidator<CreateCafeteriaMenuItemRequest> createMenuItemValidator,
        IValidator<IssueMealTicketRequest> issueMealTicketValidator,
        IValidator<CalculateOperatorAnnualDeductionRequest> calculateDeductionValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createContributionValidator = createContributionValidator ?? throw new ArgumentNullException(nameof(createContributionValidator));
        _createCycleValidator = createCycleValidator ?? throw new ArgumentNullException(nameof(createCycleValidator));
        _requestLoanValidator = requestLoanValidator ?? throw new ArgumentNullException(nameof(requestLoanValidator));
        _tripartiteApproveLoanValidator = tripartiteApproveLoanValidator ?? throw new ArgumentNullException(nameof(tripartiteApproveLoanValidator));
        _createMenuItemValidator = createMenuItemValidator ?? throw new ArgumentNullException(nameof(createMenuItemValidator));
        _issueMealTicketValidator = issueMealTicketValidator ?? throw new ArgumentNullException(nameof(issueMealTicketValidator));
        _calculateDeductionValidator = calculateDeductionValidator ?? throw new ArgumentNullException(nameof(calculateDeductionValidator));
    }

    private int ResolveCompanyId(int? companyId)
    {
        var target = companyId ?? _tenantContext.CurrentCompanyId;
        return target <= 0 ? 1 : target;
    }

    public async Task<IEnumerable<SavingsContributionRecordDto>> GetContributionsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.SavingsContributions.AsNoTracking().Where(c => c.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var list = await query.OrderByDescending(c => c.ContributionDateUtc).ToListAsync(cancellationToken);
        var accountIds = list.Select(c => c.SavingsAccountId).Distinct().ToList();
        var accounts = await _context.EmployeeSavingsAccounts.AsNoTracking()
            .Where(a => accountIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => a.EmployeeFullName, cancellationToken);

        return list.Select(c => new SavingsContributionRecordDto(
            c.Id,
            c.CompanyId,
            c.ContributionFolio,
            c.SavingsAccountId,
            c.EmployeeId,
            accounts.TryGetValue(c.SavingsAccountId, out var name) ? name : $"Empleado #{c.EmployeeId}",
            c.ContributionType,
            c.ContributionAmount,
            c.ContributionAmount,
            c.ContributionAmount * 0.5m, 
            c.ContributionAmount * 1.5m,
            c.ContributionDateUtc,
            c.Status,
            c.Notes,
            c.CreatedBy,
            c.CreatedAtUtc
        ));
    }

    public async Task<SavingsContributionRecordDto> CreateContributionAsync(CreateSavingsContributionRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var validation = await _createContributionValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        var calc = policy.CalculateContribution(request.MonthlySalary, request.RequestedAmount, request.UmaDailyValue);

        var account = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == request.SavingsAccountId && a.CompanyId == targetCompanyId, cancellationToken);
        if (account == null)
            throw new KeyNotFoundException($"Cuenta de ahorro #{request.SavingsAccountId} no encontrada.");

        var count = await _context.SavingsContributions.CountAsync(c => c.CompanyId == targetCompanyId, cancellationToken);
        var folio = $"APOR-{DateTime.UtcNow.Year}-{count + 1:D5}";

        var contribution = new SavingsContribution
        {
            CompanyId = targetCompanyId,
            ContributionFolio = folio,
            SavingsAccountId = account.Id,
            EmployeeId = account.EmployeeId,
            ContributionType = request.ContributionType,
            ContributionAmount = calc.EmployeeAllowedContribution,
            ContributionDateUtc = DateTime.UtcNow,
            PaymentModule = "NOMINA",
            Status = "REGISTRADA",
            Notes = $"{calc.ComplianceNotes}. Aportación patronal: ${calc.EmployerMatchingContribution:N2}. {request.Notes}".Trim()
        };

        _context.SavingsContributions.Add(contribution);

        account.TotalAccumulatedSavings += calc.TotalContribution;
        account.UpdatedAtUtc = DateTime.UtcNow;

        await LogAuditAsync(targetCompanyId, "SavingsContribution", contribution.Id, "CREATE_CONTRIBUTION", null, contribution, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new SavingsContributionRecordDto(
            contribution.Id,
            contribution.CompanyId,
            contribution.ContributionFolio,
            contribution.SavingsAccountId,
            contribution.EmployeeId,
            account.EmployeeFullName,
            contribution.ContributionType,
            calc.EmployeeRequestedContribution,
            calc.EmployeeAllowedContribution,
            calc.EmployerMatchingContribution,
            calc.TotalContribution,
            contribution.ContributionDateUtc,
            contribution.Status,
            contribution.Notes,
            null,
            null
        );
    }

    public async Task<SavingsContributionRecordDto> AuthorizeContributionAsync(AuthorizeSavingsContributionRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var contribution = await _context.SavingsContributions
            .FirstOrDefaultAsync(c => c.Id == request.ContributionId && c.CompanyId == targetCompanyId, cancellationToken);
        if (contribution == null)
            throw new KeyNotFoundException($"Aportación #{request.ContributionId} no encontrada.");

        contribution.Status = "APLICADA";
        contribution.Notes = $"{contribution.Notes} | Autorizado por {request.ApprovedBy}: {request.ApprovalNotes}".Trim();
        contribution.UpdatedAtUtc = DateTime.UtcNow;
        contribution.UpdatedBy = request.ApprovedBy;

        var account = await _context.EmployeeSavingsAccounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == contribution.SavingsAccountId, cancellationToken);

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "SavingsContribution", contribution.Id, "AUTHORIZE_CONTRIBUTION", null, contribution, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new SavingsContributionRecordDto(
            contribution.Id,
            contribution.CompanyId,
            contribution.ContributionFolio,
            contribution.SavingsAccountId,
            contribution.EmployeeId,
            account?.EmployeeFullName ?? $"Empleado #{contribution.EmployeeId}",
            contribution.ContributionType,
            contribution.ContributionAmount,
            request.AuthorizedAmount,
            request.AuthorizedAmount * 0.5m,
            request.AuthorizedAmount * 1.5m,
            contribution.ContributionDateUtc,
            contribution.Status,
            contribution.Notes,
            request.ApprovedBy,
            DateTime.UtcNow
        );
    }

    public async Task<int> BatchAuthorizeContributionsAsync(BatchAuthorizeContributionsRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var pending = await _context.SavingsContributions
            .Where(c => request.ContributionIds.Contains(c.Id) && c.CompanyId == targetCompanyId && c.Status == "REGISTRADA")
            .ToListAsync(cancellationToken);

        foreach (var item in pending)
        {
            item.Status = "APLICADA";
            item.UpdatedBy = request.ApprovedBy;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.Notes = $"{item.Notes} | Aprobado en lote por {request.ApprovedBy}".Trim();
        }

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "SavingsContributionBatch", 0, "BATCH_AUTHORIZE", null, new { Count = pending.Count, request.ApprovedBy }, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
        return pending.Count;
    }

}
