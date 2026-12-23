using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialChannels.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CommercialChannelsExecutiveService
{
    public async Task<Result<IReadOnlyList<AccountExecutiveRelationshipDto>>> GetAccountExecutivesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.AccountExecutiveRelationships
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderBy(x => x.ExecutiveName)
            .Select(x => new AccountExecutiveRelationshipDto(
                x.Id,
                x.CompanyId,
                x.ExecutiveCode,
                x.ExecutiveName,
                x.ExecutiveEmail,
                x.ClientId,
                x.ClientBusinessName,
                x.CommissionSplitPercent,
                x.AssignmentDateUtc,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AccountExecutiveRelationshipDto>>.Success(list);
    }

    public async Task<Result<AccountExecutiveRelationshipDto>> AssignAccountExecutiveAsync(AssignAccountExecutiveRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new AccountExecutiveRelationship
        {
            CompanyId = CurrentCompanyId,
            ExecutiveCode = request.ExecutiveCode.Trim(),
            ExecutiveName = request.ExecutiveName.Trim(),
            ExecutiveEmail = request.ExecutiveEmail.Trim(),
            ClientId = request.ClientId,
            ClientBusinessName = request.ClientBusinessName.Trim(),
            CommissionSplitPercent = request.CommissionSplitPercent,
            AssignmentDateUtc = DateTime.UtcNow,
            Status = "VIGENTE",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.AccountExecutiveRelationships.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new AccountExecutiveRelationshipDto(
            entity.Id,
            entity.CompanyId,
            entity.ExecutiveCode,
            entity.ExecutiveName,
            entity.ExecutiveEmail,
            entity.ClientId,
            entity.ClientBusinessName,
            entity.CommissionSplitPercent,
            entity.AssignmentDateUtc,
            entity.Status
        );

        return Result<AccountExecutiveRelationshipDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ExternalCommissionAgentRecordDto>>> GetCommissionAgentsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.ExternalCommissionAgentRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderByDescending(x => x.CommissionAccruedMxn)
            .Select(x => new ExternalCommissionAgentRecordDto(
                x.Id,
                x.CompanyId,
                x.AgentCode,
                x.AgentFullName,
                x.TaxIdRfc,
                x.BankClabe,
                x.TotalSalesAttributedMxn,
                x.CommissionAccruedMxn,
                x.CommissionPaidMxn,
                x.BalanceOutstandingMxn,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ExternalCommissionAgentRecordDto>>.Success(list);
    }

    public async Task<Result<ExternalCommissionAgentRecordDto>> CreateCommissionAgentAsync(RegisterCommissionAgentRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new ExternalCommissionAgentRecord
        {
            CompanyId = CurrentCompanyId,
            AgentCode = request.AgentCode.Trim(),
            AgentFullName = request.AgentFullName.Trim(),
            TaxIdRfc = request.TaxIdRfc.Trim().ToUpperInvariant(),
            BankClabe = request.BankClabe.Trim(),
            TotalSalesAttributedMxn = 0,
            CommissionAccruedMxn = 0,
            CommissionPaidMxn = 0,
            BalanceOutstandingMxn = 0,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ExternalCommissionAgentRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new ExternalCommissionAgentRecordDto(
            entity.Id,
            entity.CompanyId,
            entity.AgentCode,
            entity.AgentFullName,
            entity.TaxIdRfc,
            entity.BankClabe,
            entity.TotalSalesAttributedMxn,
            entity.CommissionAccruedMxn,
            entity.CommissionPaidMxn,
            entity.BalanceOutstandingMxn,
            entity.Status
        );

        return Result<ExternalCommissionAgentRecordDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OperationalRemittanceAuditDto>>> GetRemittancesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.OperationalRemittanceAudits
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderByDescending(x => x.DispatchedAtUtc)
            .Select(x => new OperationalRemittanceAuditDto(
                x.Id,
                x.CompanyId,
                x.RemittanceFolio,
                x.OriginTerminalName,
                x.DestinationTerminalName,
                x.TotalAmountMxn,
                x.CourierTrackingReference,
                x.AuthorizedByUserId,
                x.DispatchedAtUtc,
                x.ReceivedAtUtc,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OperationalRemittanceAuditDto>>.Success(list);
    }

    public async Task<Result<OperationalRemittanceAuditDto>> CreateRemittanceAsync(CreateRemittanceRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialChannelsExecutivePolicy>(CurrentCompanyId);

        var entity = new OperationalRemittanceAudit
        {
            CompanyId = CurrentCompanyId,
            RemittanceFolio = request.RemittanceFolio.Trim(),
            OriginTerminalName = request.OriginTerminalName.Trim(),
            DestinationTerminalName = request.DestinationTerminalName.Trim(),
            TotalAmountMxn = request.TotalAmountMxn,
            CourierTrackingReference = request.CourierTrackingReference.Trim(),
            AuthorizedByUserId = policy.RequiresDoubleSignoffForRemittances() ? "AUDITOR_GERENCIA_CENTRAL" : "SUPERVISOR_PATIO",
            DispatchedAtUtc = DateTime.UtcNow,
            Status = "EN_TRANSITO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.OperationalRemittanceAudits.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new OperationalRemittanceAuditDto(
            entity.Id,
            entity.CompanyId,
            entity.RemittanceFolio,
            entity.OriginTerminalName,
            entity.DestinationTerminalName,
            entity.TotalAmountMxn,
            entity.CourierTrackingReference,
            entity.AuthorizedByUserId,
            entity.DispatchedAtUtc,
            entity.ReceivedAtUtc,
            entity.Status
        );

        return Result<OperationalRemittanceAuditDto>.Success(dto);
    }
}
