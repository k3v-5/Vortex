using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Features.CommercialAgreements.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FreightCommercialService : IFreightCommercialService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<FreightCommercialService> _logger;

    public FreightCommercialService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        ILogger<FreightCommercialService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId;
    private IFreightCommercialPolicy Policy => _policyProvider.GetPolicy<IFreightCommercialPolicy>(CurrentCompanyId);

    public async Task<Result<FreightCommercialKpisDto>> GetKpisAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var activeAgreements = await _dbContext.CommercialAgreements
                .CountAsync(a => a.Status == "VIGENTE" && !a.IsDeleted, cancellationToken);

            var totalDeposits = await _dbContext.CustomerFreightDeposits
                .Where(d => d.Status != "CANCELADO" && !d.IsDeleted)
                .SumAsync(d => (decimal?)d.AvailableBalanceMxn, cancellationToken) ?? 0m;

            var pendingAuths = await _dbContext.CommercialAgreementApprovalLogs
                .CountAsync(l => l.Decision == "PENDIENTE" && !l.IsDeleted, cancellationToken);

            var totalCreditNotes = await _dbContext.CommercialFreightCreditNotes
                .Where(c => c.Status != "CANCELADA" && !c.IsDeleted)
                .SumAsync(c => (decimal?)c.AvailableBalanceMxn, cancellationToken) ?? 0m;

            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var totalApplied = await _dbContext.FreightInvoicePaymentApplications
                .Where(p => p.Status == "APLICADO" && p.ApplicationDateUtc >= startOfMonth && !p.IsDeleted)
                .SumAsync(p => (decimal?)p.TotalAppliedAmountMxn, cancellationToken) ?? 0m;

            return Result<FreightCommercialKpisDto>.Success(new FreightCommercialKpisDto(
                activeAgreements,
                totalDeposits,
                pendingAuths,
                totalCreditNotes,
                totalApplied
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs comerciales de convenios y depósitos.");
            return Result<FreightCommercialKpisDto>.Failure($"Error al calcular KPIs comerciales: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CommercialAgreementAddendumFolioDto>>> GetAgreementAddendumsAsync(int agreementId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CommercialAgreementAddendumFolios
                .Where(a => (agreementId == 0 || a.CommercialAgreementId == agreementId) && !a.IsDeleted)
                .OrderByDescending(a => a.AddendumVersion)
                .Select(a => new CommercialAgreementAddendumFolioDto(
                    a.Id,
                    a.CompanyId,
                    a.CommercialAgreementId,
                    a.FolioNumber,
                    a.AddendumDescription,
                    a.AddendumVersion,
                    a.EffectiveStartDateUtc,
                    a.EffectiveEndDateUtc,
                    a.AdjustedFuelBasePriceMxn,
                    a.GeneralRateAdjustmentPercentage,
                    a.Status,
                    a.ApprovedBy,
                    a.ApprovedAtUtc,
                    a.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CommercialAgreementAddendumFolioDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar adendas de convenio comercial.");
            return Result<IReadOnlyList<CommercialAgreementAddendumFolioDto>>.Failure($"Error al consultar adendas: {ex.Message}");
        }
    }

    public async Task<Result<CommercialAgreementAddendumFolioDto>> CreateAgreementAddendumAsync(CreateCommercialAgreementAddendumFolioRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = new CommercialAgreementAddendumFolio
            {
                CompanyId = CurrentCompanyId,
                CommercialAgreementId = request.CommercialAgreementId,
                FolioNumber = request.FolioNumber.Trim().ToUpperInvariant(),
                AddendumDescription = request.AddendumDescription.Trim(),
                AddendumVersion = request.AddendumVersion,
                EffectiveStartDateUtc = request.EffectiveStartDateUtc,
                EffectiveEndDateUtc = request.EffectiveEndDateUtc,
                AdjustedFuelBasePriceMxn = request.AdjustedFuelBasePriceMxn,
                GeneralRateAdjustmentPercentage = request.GeneralRateAdjustmentPercentage,
                Status = request.Status,
                ApprovedBy = "GERENCIA_COMERCIAL",
                ApprovedAtUtc = DateTime.UtcNow
            };

            _dbContext.CommercialAgreementAddendumFolios.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialAgreementAddendumFolioDto>.Success(new CommercialAgreementAddendumFolioDto(
                entity.Id,
                entity.CompanyId,
                entity.CommercialAgreementId,
                entity.FolioNumber,
                entity.AddendumDescription,
                entity.AddendumVersion,
                entity.EffectiveStartDateUtc,
                entity.EffectiveEndDateUtc,
                entity.AdjustedFuelBasePriceMxn,
                entity.GeneralRateAdjustmentPercentage,
                entity.Status,
                entity.ApprovedBy,
                entity.ApprovedAtUtc,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar adenda de convenio de venta.");
            return Result<CommercialAgreementAddendumFolioDto>.Failure($"Error al registrar adenda: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CommercialAgreementApprovalLogDto>>> GetAgreementApprovalLogsAsync(int? agreementId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CommercialAgreementApprovalLogs
                .Where(l => (!agreementId.HasValue || l.CommercialAgreementId == agreementId.Value) && !l.IsDeleted)
                .OrderByDescending(l => l.CreatedAtUtc)
                .Select(l => new CommercialAgreementApprovalLogDto(
                    l.Id,
                    l.CompanyId,
                    l.CommercialAgreementId,
                    l.AgreementFolio,
                    l.CustomerName,
                    l.AgreedFreightRateMxn,
                    l.TargetProfitMarginPercentage,
                    l.ApprovalLevelRequired,
                    l.Decision,
                    l.ReviewerComments,
                    l.ReviewerUserName,
                    l.DecidedAtUtc,
                    l.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CommercialAgreementApprovalLogDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bitácora de autorizaciones de convenios.");
            return Result<IReadOnlyList<CommercialAgreementApprovalLogDto>>.Failure($"Error al consultar bitácora: {ex.Message}");
        }
    }

    public async Task<Result<CommercialAgreementApprovalLogDto>> EvaluateAgreementApprovalAsync(EvaluateAgreementApprovalRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var requiresGeneralManager = Policy.RequiresGeneralManagerApprovalForAgreement(request.TargetProfitMarginPercentage, 0m);

            var entity = new CommercialAgreementApprovalLog
            {
                CompanyId = CurrentCompanyId,
                CommercialAgreementId = request.CommercialAgreementId,
                AgreementFolio = request.AgreementFolio.Trim().ToUpperInvariant(),
                CustomerName = request.CustomerName.Trim(),
                AgreedFreightRateMxn = request.AgreedFreightRateMxn,
                TargetProfitMarginPercentage = request.TargetProfitMarginPercentage,
                ApprovalLevelRequired = requiresGeneralManager ? "DIRECCION_GENERAL" : "GERENCIA_COMERCIAL",
                Decision = request.Decision.Trim().ToUpperInvariant(),
                ReviewerComments = request.ReviewerComments?.Trim() ?? string.Empty,
                ReviewerUserName = "COMERCIAL_ADMIN",
                DecidedAtUtc = DateTime.UtcNow
            };

            _dbContext.CommercialAgreementApprovalLogs.Add(entity);

            var agreement = await _dbContext.CommercialAgreements
                .FirstOrDefaultAsync(a => a.Id == request.CommercialAgreementId, cancellationToken);
            if (agreement != null)
            {
                agreement.Status = request.Decision == "APROBADO" ? "VIGENTE" : "OBSERVADO";
                agreement.AuthorizedBy = entity.ReviewerUserName;
                agreement.AuthorizedAtUtc = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialAgreementApprovalLogDto>.Success(new CommercialAgreementApprovalLogDto(
                entity.Id,
                entity.CompanyId,
                entity.CommercialAgreementId,
                entity.AgreementFolio,
                entity.CustomerName,
                entity.AgreedFreightRateMxn,
                entity.TargetProfitMarginPercentage,
                entity.ApprovalLevelRequired,
                entity.Decision,
                entity.ReviewerComments,
                entity.ReviewerUserName,
                entity.DecidedAtUtc,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al evaluar autorización de convenio.");
            return Result<CommercialAgreementApprovalLogDto>.Failure($"Error al evaluar autorización: {ex.Message}");
        }
    }
}
