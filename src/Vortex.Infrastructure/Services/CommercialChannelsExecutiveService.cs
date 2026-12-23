using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialChannels.Dtos;
using Vortex.Application.Features.CommercialChannels.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class CommercialChannelsExecutiveService : ICommercialChannelsExecutiveService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;

    public CommercialChannelsExecutiveService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<IReadOnlyList<CommercialSalesChannelDto>>> GetSalesChannelsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.CommercialSalesChannels
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new CommercialSalesChannelDto(
                x.Id,
                x.CompanyId,
                x.ChannelCode,
                x.ChannelName,
                x.Description,
                x.DefaultCommissionRatePercent,
                x.RequiresManagerApproval,
                x.Status,
                x.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CommercialSalesChannelDto>>.Success(list);
    }

    public async Task<Result<CommercialSalesChannelDto>> CreateSalesChannelAsync(CreateCommercialSalesChannelRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialChannelsExecutivePolicy>(CurrentCompanyId);
        if (!policy.ValidateChannelCommission(request.DefaultCommissionRatePercent))
        {
            return Result<CommercialSalesChannelDto>.Failure($"La comisión solicitada ({request.DefaultCommissionRatePercent}%) excede el límite permitido por la política activa ({policy.GetMaxExternalCommissionPercent()}%).");
        }

        var entity = new CommercialSalesChannel
        {
            CompanyId = CurrentCompanyId,
            ChannelCode = request.ChannelCode.Trim(),
            ChannelName = request.ChannelName.Trim(),
            Description = request.Description,
            DefaultCommissionRatePercent = request.DefaultCommissionRatePercent,
            RequiresManagerApproval = request.RequiresManagerApproval || policy.RequiresCreditNoteManagerApproval(),
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CommercialSalesChannels.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new CommercialSalesChannelDto(
            entity.Id,
            entity.CompanyId,
            entity.ChannelCode,
            entity.ChannelName,
            entity.Description,
            entity.DefaultCommissionRatePercent,
            entity.RequiresManagerApproval,
            entity.Status,
            entity.CreatedAtUtc
        );

        return Result<CommercialSalesChannelDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CommercialReturnReasonDto>>> GetReturnReasonsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.CommercialReturnReasons
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderBy(x => x.ReturnTypeName)
            .Select(x => new CommercialReturnReasonDto(
                x.Id,
                x.CompanyId,
                x.ReturnTypeCode,
                x.ReturnTypeName,
                x.Category,
                x.GeneratesCreditNote,
                x.RequiresClaimInspection,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CommercialReturnReasonDto>>.Success(list);
    }

    public async Task<Result<CommercialReturnReasonDto>> CreateReturnReasonAsync(CreateCommercialReturnReasonRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialChannelsExecutivePolicy>(CurrentCompanyId);

        var entity = new CommercialReturnReason
        {
            CompanyId = CurrentCompanyId,
            ReturnTypeCode = request.ReturnTypeCode.Trim(),
            ReturnTypeName = request.ReturnTypeName.Trim(),
            Category = request.Category,
            GeneratesCreditNote = request.GeneratesCreditNote,
            RequiresClaimInspection = request.RequiresClaimInspection || policy.RequiresCreditNoteManagerApproval(),
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CommercialReturnReasons.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new CommercialReturnReasonDto(
            entity.Id,
            entity.CompanyId,
            entity.ReturnTypeCode,
            entity.ReturnTypeName,
            entity.Category,
            entity.GeneratesCreditNote,
            entity.RequiresClaimInspection,
            entity.Status
        );

        return Result<CommercialReturnReasonDto>.Success(dto);
    }

    public async Task<Result<CommercialChannelsKpiSummaryDto>> GetKpiSummaryAsync(CancellationToken cancellationToken = default)
    {
        int channelsCount = await _dbContext.CommercialSalesChannels
            .CountAsync(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted && x.Status == "ACTIVO", cancellationToken);

        int executivesCount = await _dbContext.AccountExecutiveRelationships
            .CountAsync(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted && x.Status == "VIGENTE", cancellationToken);

        decimal agentCommissions = await _dbContext.ExternalCommissionAgentRecords
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .SumAsync(x => (decimal?)x.CommissionAccruedMxn, cancellationToken) ?? 0m;

        decimal inTransitRemittances = await _dbContext.OperationalRemittanceAudits
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted && x.Status == "EN_TRANSITO")
            .SumAsync(x => (decimal?)x.TotalAmountMxn, cancellationToken) ?? 0m;

        int fuelCardsCount = await _dbContext.FleetFuelElectronicCards
            .CountAsync(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted && x.Status == "ACTIVA", cancellationToken);

        decimal avgEfficiency = await _dbContext.WeeklyKilometerLogs
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted && x.FuelEfficiencyKmPerLiter > 0)
            .AverageAsync(x => (decimal?)x.FuelEfficiencyKmPerLiter, cancellationToken) ?? 2.85m;

        int traineesCount = await _dbContext.TraineeOperatorPayrollPeriods
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .SumAsync(x => (int?)x.EnrolledTraineesCount, cancellationToken) ?? 0;

        var kpis = new CommercialChannelsKpiSummaryDto(
            channelsCount,
            executivesCount,
            agentCommissions,
            inTransitRemittances,
            fuelCardsCount,
            Math.Round(avgEfficiency, 2),
            traineesCount
        );

        return Result<CommercialChannelsKpiSummaryDto>.Success(kpis);
    }
}
