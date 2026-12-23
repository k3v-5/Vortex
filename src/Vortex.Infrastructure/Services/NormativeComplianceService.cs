using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services
{
    public partial class NormativeComplianceService : INormativeComplianceService
    {
        private readonly VortexDbContext _dbContext;
        private readonly ITenantPolicyProvider _policyProvider;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<NormativeComplianceService> _logger;

        public NormativeComplianceService(
            VortexDbContext dbContext,
            ITenantPolicyProvider policyProvider,
            ITenantContext tenantContext,
            ILogger<NormativeComplianceService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
            _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Result<SctRegulatoryPermitDto>> CreateSctPermitAsync(
            RegisterSctPermitRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                int companyId = _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;

                var permit = new SctRegulatoryPermit
                {
                    CompanyId = companyId,
                    PermitFolio = request.PermitFolio.ToUpperInvariant(),
                    PermitType = request.PermitType.ToUpperInvariant(),
                    UnitId = request.UnitId,
                    EconomicNumber = request.EconomicNumber ?? string.Empty,
                    TrailerId = request.TrailerId,
                    IssuedByAuthority = request.IssuedByAuthority ?? "SICT",
                    IssuedDateUtc = request.IssuedDateUtc,
                    ExpirationDateUtc = request.ExpirationDateUtc,
                    Status = request.ExpirationDateUtc <= DateTime.UtcNow ? "VENCIDO" : "VIGENTE",
                    DocumentUrl = request.DocumentUrl ?? string.Empty,
                    Notes = request.Notes ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "REGULATORY_AGENT"
                };

                await _dbContext.SctRegulatoryPermits.AddAsync(permit, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return Result<SctRegulatoryPermitDto>.Success(MapToPermitDto(permit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar permiso regulatorio SICT.");
                return Result<SctRegulatoryPermitDto>.Failure($"Error al registrar permiso: {ex.Message}");
            }
        }

        public async Task<Result<IReadOnlyList<SctRegulatoryPermitDto>>> GetSctPermitsAsync(
            string? permitType = null,
            string? status = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _dbContext.SctRegulatoryPermits.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(permitType))
                {
                    query = query.Where(p => p.PermitType == permitType.Trim().ToUpperInvariant());
                }

                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(p => p.Status == status.Trim().ToUpperInvariant());
                }

                var list = await query
                    .OrderBy(p => p.ExpirationDateUtc)
                    .Select(p => MapToPermitDto(p))
                    .ToListAsync(cancellationToken);

                return Result<IReadOnlyList<SctRegulatoryPermitDto>>.Success(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar permisos regulatorios SICT.");
                return Result<IReadOnlyList<SctRegulatoryPermitDto>>.Failure($"Error al consultar permisos: {ex.Message}");
            }
        }

        public async Task<Result<NormativeComplianceSummaryDto>> GetNormativeComplianceSummaryAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                int totalInspections = await _dbContext.PhysicalMechanicalInspections.CountAsync(cancellationToken);
                int outOfService = await _dbContext.PhysicalMechanicalInspections.CountAsync(i => i.IsOutOfService, cancellationToken);
                int approvedInspections = await _dbContext.PhysicalMechanicalInspections.CountAsync(i => i.OverallResult == "APROBADO_CONFORME", cancellationToken);
                int overweightAudits = await _dbContext.VehicleWeightAndDimensionAudits.CountAsync(a => a.ComplianceStatus != "APROBADO_CONFORME", cancellationToken);
                int activeEldAlerts = await _dbContext.DriverElectronicLogRecords.CountAsync(l => l.IsAlertActive, cancellationToken);
                int expiredPermits = await _dbContext.SctRegulatoryPermits.CountAsync(p => p.Status == "VENCIDO" || p.ExpirationDateUtc <= DateTime.UtcNow, cancellationToken);
                int pendingMaintenance = await _dbContext.PhysicalMechanicalInspections.CountAsync(i => i.MaintenanceOrderId.HasValue, cancellationToken);

                var summary = new NormativeComplianceSummaryDto(
                    totalInspections,
                    outOfService,
                    approvedInspections,
                    overweightAudits,
                    activeEldAlerts,
                    expiredPermits,
                    pendingMaintenance
                );

                return Result<NormativeComplianceSummaryDto>.Success(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular resumen de cumplimiento normativo.");
                return Result<NormativeComplianceSummaryDto>.Failure($"Error al calcular resumen: {ex.Message}");
            }
        }

        private static SctRegulatoryPermitDto MapToPermitDto(SctRegulatoryPermit p) =>
            new(
                p.Id,
                p.PermitFolio,
                p.PermitType,
                p.UnitId,
                p.EconomicNumber,
                p.TrailerId,
                p.IssuedByAuthority,
                p.IssuedDateUtc,
                p.ExpirationDateUtc,
                p.Status,
                p.DocumentUrl,
                p.Notes
            );
    }
}
