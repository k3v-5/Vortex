using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TollBoothAndIaveService : ITollBoothAndIaveService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateTollBoothMasterDto> _createBoothValidator;
    private readonly IValidator<ImportIaveTagTransactionDto> _importTransactionValidator;
    private readonly IValidator<AuthorizeTollTransactionDto> _authorizeValidator;
    private readonly IValidator<ReconcileTollWithCfdiDto> _reconcileCfdiValidator;
    private readonly IValidator<RegisterTollDisputeDto> _disputeValidator;
    private readonly IValidator<AssignTollToTripLiquidationDto> _assignLiquidationValidator;
    private readonly ITollIntegrationClient? _tollClient;

    public TollBoothAndIaveService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext,
        IValidator<CreateTollBoothMasterDto> createBoothValidator,
        IValidator<ImportIaveTagTransactionDto> importTransactionValidator,
        IValidator<AuthorizeTollTransactionDto> authorizeValidator,
        IValidator<ReconcileTollWithCfdiDto> reconcileCfdiValidator,
        IValidator<RegisterTollDisputeDto> disputeValidator,
        IValidator<AssignTollToTripLiquidationDto> assignLiquidationValidator,
        ITollIntegrationClient? tollClient = null)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _tenantContext = tenantContext;
        _createBoothValidator = createBoothValidator;
        _importTransactionValidator = importTransactionValidator;
        _authorizeValidator = authorizeValidator;
        _reconcileCfdiValidator = reconcileCfdiValidator;
        _disputeValidator = disputeValidator;
        _assignLiquidationValidator = assignLiquidationValidator;
        _tollClient = tollClient;
    }

    private int EffectiveCompanyId(int companyId) => companyId != 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);

    public async Task<Result<TollBoothDashboardMetricsDto>> GetDashboardMetricsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);

            var boothsCount = await _dbContext.TollBoothMasters
                .AsNoTracking()
                .CountAsync(b => b.CompanyId == targetCompanyId && !b.IsDeleted, cancellationToken);

            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            var monthlyTransactions = await _dbContext.IaveTagTransactions
                .AsNoTracking()
                .Where(t => t.CompanyId == targetCompanyId && !t.IsDeleted && t.CrossingDateTimeUtc >= startOfMonth)
                .ToListAsync(cancellationToken);

            var pendingReconciliations = await _dbContext.IaveTagTransactions
                .AsNoTracking()
                .CountAsync(t => t.CompanyId == targetCompanyId && !t.IsDeleted && (t.ReconciliationStatus == "Pending" || t.ReconciliationStatus == "DiscrepancyPending"), cancellationToken);

            var autoReconciled = await _dbContext.IaveTagTransactions
                .AsNoTracking()
                .CountAsync(t => t.CompanyId == targetCompanyId && !t.IsDeleted && t.ReconciliationStatus == "AutoReconciled", cancellationToken);

            var disputes = await _dbContext.TollClearanceDisputes
                .AsNoTracking()
                .Where(d => d.CompanyId == targetCompanyId && !d.IsDeleted && (d.Status == "Registered" || d.Status == "UnderReview"))
                .ToListAsync(cancellationToken);

            var pendingAuthorizations = await _dbContext.IaveTagTransactions
                .AsNoTracking()
                .CountAsync(t => t.CompanyId == targetCompanyId && !t.IsDeleted && !t.IsAuthorized && t.ReconciliationStatus == "Pending", cancellationToken);

            var metrics = new TollBoothDashboardMetricsDto(
                TotalRegisteredBooths: boothsCount,
                TotalMonthlyCrossings: monthlyTransactions.Count,
                TotalTollDebitedAmount: monthlyTransactions.Sum(t => t.DebitedAmount),
                PendingReconciliationsCount: pendingReconciliations,
                AutoReconciledCount: autoReconciled,
                ActiveDisputesCount: disputes.Count,
                TotalDisputedAmount: disputes.Sum(d => d.ClaimedAmount),
                PendingAuthorizationsCount: pendingAuthorizations
            );

            return Result<TollBoothDashboardMetricsDto>.Success(metrics);
        }
        catch (Exception ex)
        {
            return Result<TollBoothDashboardMetricsDto>.Failure($"Error al obtener métricas del dashboard de casetas: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TollBoothMasterDto>>> GetTollBoothsAsync(int companyId, string? searchTerm, string? concessionaire, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var query = _dbContext.TollBoothMasters
                .AsNoTracking()
                .Where(b => b.CompanyId == targetCompanyId && !b.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(b => b.BoothCode.ToLower().Contains(term) || b.Name.ToLower().Contains(term) || b.HighwaySection.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(concessionaire))
            {
                var conc = concessionaire.Trim().ToLower();
                query = query.Where(b => b.Concessionaire.ToLower() == conc);
            }

            var list = await query
                .OrderBy(b => b.Name)
                .Select(b => MapToDto(b))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TollBoothMasterDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<TollBoothMasterDto>>.Failure($"Error al consultar casetas maestras: {ex.Message}");
        }
    }

    public async Task<Result<TollBoothMasterDto>> GetTollBoothByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var booth = await _dbContext.TollBoothMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == targetCompanyId && !b.IsDeleted, cancellationToken);

            if (booth == null)
            {
                return Result<TollBoothMasterDto>.Failure($"No se encontró la caseta con ID {id}.");
            }

            return Result<TollBoothMasterDto>.Success(MapToDto(booth));
        }
        catch (Exception ex)
        {
            return Result<TollBoothMasterDto>.Failure($"Error al consultar la caseta: {ex.Message}");
        }
    }

    public async Task<Result<TollBoothMasterDto>> CreateTollBoothAsync(CreateTollBoothMasterDto dto, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _createBoothValidator.ValidateAsync(dto, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<TollBoothMasterDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var targetCompanyId = EffectiveCompanyId(companyId);

            var existing = await _dbContext.TollBoothMasters
                .AnyAsync(b => b.CompanyId == targetCompanyId && b.BoothCode == dto.BoothCode && !b.IsDeleted, cancellationToken);
            if (existing)
            {
                return Result<TollBoothMasterDto>.Failure($"Ya existe una caseta registrada con el código '{dto.BoothCode}'.");
            }

            var entity = new TollBoothMaster
            {
                CompanyId = targetCompanyId,
                BoothCode = dto.BoothCode.Trim().ToUpperInvariant(),
                Name = dto.Name.Trim(),
                Concessionaire = dto.Concessionaire.Trim().ToUpperInvariant(),
                HighwaySection = dto.HighwaySection.Trim(),
                State = dto.State.Trim(),
                Municipality = dto.Municipality?.Trim() ?? string.Empty,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Rate2Axles = dto.Rate2Axles,
                Rate3Axles = dto.Rate3Axles,
                Rate4Axles = dto.Rate4Axles,
                Rate5Axles = dto.Rate5Axles,
                Rate6Axles = dto.Rate6Axles,
                Rate7Axles = dto.Rate7Axles,
                Rate8Axles = dto.Rate8Axles,
                Rate9Axles = dto.Rate9Axles,
                IaveCode = dto.IaveCode?.Trim() ?? string.Empty,
                RequiresCfdi = dto.RequiresCfdi,
                Status = "Active",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            _dbContext.TollBoothMasters.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var policy = _tenantPolicyProvider.GetPolicy<ITollBoothAndIavePolicy>(targetCompanyId);
            var securityHash = policy.GenerateBoothSecurityDigest(entity);

            _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
            {
                CompanyId = targetCompanyId,
                EntityType = nameof(TollBoothMaster),
                EntityId = entity.Id,
                Action = "CREATE",
                Details = $"Caseta {entity.BoothCode} - {entity.Name} registrada con éxito. Tarifas configuradas.",
                PerformedBy = username,
                PerformedAtUtc = DateTime.UtcNow,
                SecurityHash = securityHash
            });
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<TollBoothMasterDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<TollBoothMasterDto>.Failure($"Error al crear la caseta: {ex.Message}");
        }
    }

    public async Task<Result<TollBoothMasterDto>> UpdateTollBoothAsync(int id, UpdateTollBoothMasterDto dto, int companyId, string username, CancellationToken cancellationToken = default)
    {
        try
        {
            var targetCompanyId = EffectiveCompanyId(companyId);
            var entity = await _dbContext.TollBoothMasters
                .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == targetCompanyId && !b.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<TollBoothMasterDto>.Failure($"Caseta con ID {id} no encontrada.");
            }

            entity.Name = dto.Name.Trim();
            entity.Concessionaire = dto.Concessionaire.Trim().ToUpperInvariant();
            entity.HighwaySection = dto.HighwaySection.Trim();
            entity.State = dto.State.Trim();
            entity.Municipality = dto.Municipality?.Trim() ?? string.Empty;
            entity.Latitude = dto.Latitude;
            entity.Longitude = dto.Longitude;
            entity.Rate2Axles = dto.Rate2Axles;
            entity.Rate3Axles = dto.Rate3Axles;
            entity.Rate4Axles = dto.Rate4Axles;
            entity.Rate5Axles = dto.Rate5Axles;
            entity.Rate6Axles = dto.Rate6Axles;
            entity.Rate7Axles = dto.Rate7Axles;
            entity.Rate8Axles = dto.Rate8Axles;
            entity.Rate9Axles = dto.Rate9Axles;
            entity.IaveCode = dto.IaveCode?.Trim() ?? string.Empty;
            entity.RequiresCfdi = dto.RequiresCfdi;
            entity.Status = dto.Status;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = username;

            var policy = _tenantPolicyProvider.GetPolicy<ITollBoothAndIavePolicy>(targetCompanyId);
            var securityHash = policy.GenerateBoothSecurityDigest(entity);

            _dbContext.TollReconciliationAuditLogs.Add(new TollReconciliationAuditLog
            {
                CompanyId = targetCompanyId,
                EntityType = nameof(TollBoothMaster),
                EntityId = entity.Id,
                Action = "UPDATE",
                Details = $"Caseta {entity.BoothCode} actualizada. Nuevas tarifas aplicadas.",
                PerformedBy = username,
                PerformedAtUtc = DateTime.UtcNow,
                SecurityHash = securityHash
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<TollBoothMasterDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return Result<TollBoothMasterDto>.Failure($"Error al actualizar la caseta: {ex.Message}");
        }
    }
}
