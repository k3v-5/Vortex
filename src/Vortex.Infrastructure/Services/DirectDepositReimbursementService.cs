using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class DirectDepositReimbursementService : IDirectDepositReimbursementService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public DirectDepositReimbursementService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<DirectDepositSummaryDto>> GetSummaryMetricsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var deposits = await _dbContext.DirectDepositRequests
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && !d.IsDeleted)
                .ToListAsync(cancellationToken);

            var reimbursements = await _dbContext.RouteExpenseReimbursements
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(cancellationToken);

            var viaticos = await _dbContext.AdditionalViaticoDeposits
                .AsNoTracking()
                .Where(v => v.CompanyId == companyId && !v.IsDeleted)
                .ToListAsync(cancellationToken);

            var pettyCash = await _dbContext.PettyCashTreasuryDisbursements
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            var summary = new DirectDepositSummaryDto(
                TotalDirectDepositsCount: deposits.Count,
                TotalDirectDepositsAmount: deposits.Sum(d => d.Amount),
                PendingDirectDepositsCount: deposits.Count(d => d.Status == "SOLICITADO"),
                PendingDirectDepositsAmount: deposits.Where(d => d.Status == "SOLICITADO").Sum(d => d.Amount),
                TotalReimbursementsCount: reimbursements.Count,
                TotalReimbursementsAmount: reimbursements.Sum(r => r.ClaimedAmount),
                PendingReimbursementsCount: reimbursements.Count(r => r.Status == "SOLICITADO" || r.Status == "EN_REVISION"),
                PendingReimbursementsAmount: reimbursements.Where(r => r.Status == "SOLICITADO" || r.Status == "EN_REVISION").Sum(r => r.ClaimedAmount),
                AdditionalViaticosCount: viaticos.Count,
                AdditionalViaticosAmount: viaticos.Sum(v => v.RequestedAmount),
                PettyCashDisbursementsCount: pettyCash.Count,
                PettyCashDisbursementsAmount: pettyCash.Sum(p => p.DisbursementAmount)
            );

            return Result<DirectDepositSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<DirectDepositSummaryDto>.Failure($"Error al obtener métricas de depósitos: {ex.Message}");
        }
    }

    public async Task<Result<List<DirectDepositAuditLogDto>>> GetAuditLogsAsync(
        int companyId,
        string? entityType = null,
        int? entityId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.DirectDepositAuditLogs
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(entityType))
        {
            query = query.Where(a => a.EntityType == entityType);
        }

        if (entityId.HasValue && entityId.Value > 0)
        {
            query = query.Where(a => a.EntityId == entityId.Value);
        }

        var list = await query
            .OrderByDescending(a => a.EventTimestampUtc)
            .Take(100)
            .Select(a => new DirectDepositAuditLogDto(
                a.Id,
                a.CompanyId,
                a.EntityType,
                a.EntityId,
                a.Folio,
                a.ActionType,
                a.EventTimestampUtc,
                a.PerformedByUser,
                a.DetailsJson,
                a.SecurityVerificationDigest
            ))
            .ToListAsync(cancellationToken);

        return Result<List<DirectDepositAuditLogDto>>.Success(list);
    }
}
