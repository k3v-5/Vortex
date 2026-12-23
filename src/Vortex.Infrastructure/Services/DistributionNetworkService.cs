using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.DistributionNetwork.Dtos;
using Vortex.Application.Features.DistributionNetwork.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class DistributionNetworkService : IDistributionNetworkService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<DistributionNetworkService> _logger;

    public DistributionNetworkService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<DistributionNetworkService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    private int GetCurrentCompanyId() => _tenantContext.CurrentCompanyId <= 0 ? 1 : _tenantContext.CurrentCompanyId;
    private string GetCurrentUser() => string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? "SYSTEM" : _tenantContext.CurrentUser;

    public async Task<Result<DistributionCenterDto>> CreateOrUpdateCenterAsync(
        int? id,
        CreateOrUpdateDistributionCenterPayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            DistributionCenter? center;
            if (id.HasValue && id.Value > 0)
            {
                center = await _dbContext.DistributionCenters
                    .FirstOrDefaultAsync(c => c.Id == id.Value && c.CompanyId == companyId, cancellationToken);

                if (center == null)
                    return Result<DistributionCenterDto>.Failure("El centro de distribución o concesionario especificado no existe.");

                center.Code = payload.Code.Trim();
                center.CommercialName = payload.CommercialName.Trim();
                center.LegalName = payload.LegalName.Trim();
                center.TaxId = payload.TaxId.Trim().ToUpper();
                center.ForeignTaxId = payload.ForeignTaxId.Trim();
                center.FiscalResidence = string.IsNullOrWhiteSpace(payload.FiscalResidence) ? "MEX" : payload.FiscalResidence.Trim();
                center.FacilityType = (DistributionFacilityType)payload.FacilityType;
                center.BrandManufacturer = payload.BrandManufacturer.Trim();
                center.Zone = payload.Zone.Trim();
                center.IsActive = payload.IsActive;
                center.IsBorderCrossing = payload.IsBorderCrossing;
                center.IsSeaport = payload.IsSeaport;
                center.IsWarehouse = payload.IsWarehouse;
                center.RequiresSatCartaPorteValidation = payload.RequiresSatCartaPorteValidation;
                center.UpdatedAtUtc = DateTime.UtcNow;
                center.UpdatedBy = user;
            }
            else
            {
                center = new DistributionCenter
                {
                    CompanyId = companyId,
                    Code = payload.Code.Trim(),
                    CommercialName = payload.CommercialName.Trim(),
                    LegalName = payload.LegalName.Trim(),
                    TaxId = payload.TaxId.Trim().ToUpper(),
                    ForeignTaxId = payload.ForeignTaxId.Trim(),
                    FiscalResidence = string.IsNullOrWhiteSpace(payload.FiscalResidence) ? "MEX" : payload.FiscalResidence.Trim(),
                    FacilityType = (DistributionFacilityType)payload.FacilityType,
                    BrandManufacturer = payload.BrandManufacturer.Trim(),
                    Zone = payload.Zone.Trim(),
                    IsActive = payload.IsActive,
                    IsBorderCrossing = payload.IsBorderCrossing,
                    IsSeaport = payload.IsSeaport,
                    IsWarehouse = payload.IsWarehouse,
                    RequiresSatCartaPorteValidation = payload.RequiresSatCartaPorteValidation,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };

                _dbContext.DistributionCenters.Add(center);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<DistributionCenterDto>.Success(MapToDto(center));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear o actualizar centro de distribución.");
            return Result<DistributionCenterDto>.Failure($"Error al guardar centro de distribución: {ex.Message}");
        }
    }

    public async Task<Result<DistributionFacilityDetailDto>> GetFacilityDetailAsync(
        int centerId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            var center = await _dbContext.DistributionCenters
                .FirstOrDefaultAsync(c => c.Id == centerId && c.CompanyId == companyId, cancellationToken);

            if (center == null)
                return Result<DistributionFacilityDetailDto>.Failure("El distribuidor solicitado no existe.");

            var address = await _dbContext.DistributionFacilityAddresses
                .FirstOrDefaultAsync(a => a.DistributionCenterId == centerId && a.CompanyId == companyId, cancellationToken);

            var schedule = await _dbContext.DistributionOperatingSchedules
                .FirstOrDefaultAsync(s => s.DistributionCenterId == centerId && s.CompanyId == companyId, cancellationToken);

            var clientAssignments = await _dbContext.DistributionClientAssignments
                .Where(a => a.DistributionCenterId == centerId && a.CompanyId == companyId)
                .Select(a => MapToDto(a))
                .ToListAsync(cancellationToken);

            var slaAgreements = await _dbContext.DistributionSlaAgreements
                .Where(s => s.DistributionCenterId == centerId && s.CompanyId == companyId)
                .Select(s => MapToDto(s))
                .ToListAsync(cancellationToken);

            var portalUsers = await _dbContext.DistributionPortalUsers
                .Where(u => u.DistributionCenterId == centerId && u.CompanyId == companyId)
                .Select(u => MapToDto(u))
                .ToListAsync(cancellationToken);

            var detail = new DistributionFacilityDetailDto(
                Center: MapToDto(center),
                Address: address != null ? MapToDto(address) : null,
                Schedule: schedule != null ? MapToDto(schedule) : null,
                ClientAssignments: clientAssignments,
                SlaAgreements: slaAgreements,
                PortalUsers: portalUsers
            );

            return Result<DistributionFacilityDetailDto>.Success(detail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle del centro de distribución {CenterId}", centerId);
            return Result<DistributionFacilityDetailDto>.Failure($"Error al consultar detalle: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<DistributionCenterDto>>> GetCentersAsync(
        string? zone = null,
        string? facilityType = null,
        bool? activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            var query = _dbContext.DistributionCenters
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId);

            if (activeOnly.HasValue && activeOnly.Value)
            {
                query = query.Where(c => c.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(zone))
            {
                query = query.Where(c => c.Zone == zone.Trim());
            }

            if (!string.IsNullOrWhiteSpace(facilityType) && Enum.TryParse<DistributionFacilityType>(facilityType, true, out var fType))
            {
                query = query.Where(c => c.FacilityType == fType);
            }

            var list = await query
                .OrderBy(c => c.CommercialName)
                .Select(c => MapToDto(c))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<DistributionCenterDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar centros de distribución.");
            return Result<IReadOnlyList<DistributionCenterDto>>.Failure($"Error al consultar centros: {ex.Message}");
        }
    }

    public async Task<Result<DistributionSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            int totalFacilities = await _dbContext.DistributionCenters.CountAsync(c => c.CompanyId == companyId, cancellationToken);
            int activeDealers = await _dbContext.DistributionCenters.CountAsync(c => c.CompanyId == companyId && c.IsActive && (c.FacilityType == DistributionFacilityType.DISTRIBUIDOR || c.FacilityType == DistributionFacilityType.CONCESIONARIO), cancellationToken);
            int activeCedis = await _dbContext.DistributionCenters.CountAsync(c => c.CompanyId == companyId && c.IsActive && c.FacilityType == DistributionFacilityType.CEDIS, cancellationToken);
            int seaportsAndBorders = await _dbContext.DistributionCenters.CountAsync(c => c.CompanyId == companyId && c.IsActive && (c.IsSeaport || c.IsBorderCrossing), cancellationToken);
            int clientAssignments = await _dbContext.DistributionClientAssignments.CountAsync(a => a.CompanyId == companyId && a.IsActive, cancellationToken);
            int slas = await _dbContext.DistributionSlaAgreements.CountAsync(s => s.CompanyId == companyId && s.IsActive, cancellationToken);
            int portalUsers = await _dbContext.DistributionPortalUsers.CountAsync(u => u.CompanyId == companyId && u.IsActive && u.IsPortalAccessEnabled, cancellationToken);

            var summary = new DistributionSummaryDto(
                TotalFacilities: totalFacilities,
                ActiveDealers: activeDealers,
                ActiveCedis: activeCedis,
                SeaportsAndBorderCrossings: seaportsAndBorders,
                TotalClientAssignments: clientAssignments,
                SlaAgreementsConfigured: slas,
                PortalUsersActive: portalUsers
            );

            return Result<DistributionSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar resumen ejecutivo de red de distribución.");
            return Result<DistributionSummaryDto>.Failure($"Error al generar resumen: {ex.Message}");
        }
    }
}
