using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services
{
    public partial class NormativeComplianceService : INormativeComplianceService
    {
        public async Task<Result<VehicleWeightAndDimensionAuditDto>> CreateWeightDimensionAuditAsync(
            CreateWeightDimensionAuditRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                int companyId = _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
                var policy = _policyProvider.GetPolicy<INormativeCompliancePolicy>(companyId);

                decimal overweightKg = Math.Max(0, request.ActualGrossWeightKg - request.MaximumAuthorizedWeightKg);
                decimal overweightPct = request.MaximumAuthorizedWeightKg > 0
                    ? Math.Round((overweightKg / request.MaximumAuthorizedWeightKg) * 100.0m, 2)
                    : 0m;

                var (status, reason) = policy.EvaluateWeightCompliance(
                    request.ConfigurationCode,
                    request.RoadClassification,
                    request.ActualGrossWeightKg,
                    request.MaximumAuthorizedWeightKg,
                    request.HasConnectivityAuthorization);

                if (request.TotalWidthMeters > 2.60m)
                {
                    status = "EXCESO_DIMENSIONES";
                    reason = $"Ancho medido de {request.TotalWidthMeters:F2} m excede el límite máximo reglamentario de 2.60 m.";
                }
                else if (request.TotalHeightMeters > 4.25m)
                {
                    status = "EXCESO_DIMENSIONES";
                    reason = $"Altura medida de {request.TotalHeightMeters:F2} m excede el límite máximo reglamentario de 4.25 m.";
                }
                else if (request.MaxAuthorizedLengthMeters > 0 && request.TotalLengthMeters > request.MaxAuthorizedLengthMeters)
                {
                    status = "EXCESO_DIMENSIONES";
                    reason = $"Longitud total de {request.TotalLengthMeters:F2} m supera el largo autorizado de {request.MaxAuthorizedLengthMeters:F2} m para configuración {request.ConfigurationCode}.";
                }

                int count = await _dbContext.VehicleWeightAndDimensionAudits
                    .IgnoreQueryFilters()
                    .CountAsync(cancellationToken);

                string folio = $"AUD-NOM012-{DateTime.UtcNow:yyyyMMdd}-{count + 1:D3}";

                var audit = new VehicleWeightAndDimensionAudit
                {
                    CompanyId = companyId,
                    AuditFolio = folio,
                    UnitId = request.UnitId,
                    EconomicNumber = request.EconomicNumber,
                    Trailer1Id = request.Trailer1Id,
                    Trailer1EconomicNumber = request.Trailer1EconomicNumber ?? string.Empty,
                    Trailer2Id = request.Trailer2Id,
                    Trailer2EconomicNumber = request.Trailer2EconomicNumber ?? string.Empty,
                    DollyId = request.DollyId,
                    DollyEconomicNumber = request.DollyEconomicNumber ?? string.Empty,
                    ConfigurationCode = request.ConfigurationCode.ToUpperInvariant(),
                    RoadClassification = request.RoadClassification.ToUpperInvariant(),
                    MaximumAuthorizedWeightKg = request.MaximumAuthorizedWeightKg,
                    ActualGrossWeightKg = request.ActualGrossWeightKg,
                    TareWeightKg = request.TareWeightKg,
                    PayloadWeightKg = request.PayloadWeightKg,
                    OverweightKg = overweightKg,
                    OverweightPercentage = overweightPct,
                    TotalLengthMeters = request.TotalLengthMeters,
                    MaxAuthorizedLengthMeters = request.MaxAuthorizedLengthMeters,
                    TotalWidthMeters = request.TotalWidthMeters,
                    TotalHeightMeters = request.TotalHeightMeters,
                    HasConnectivityAuthorization = request.HasConnectivityAuthorization,
                    ConnectivityAuthorizationFolio = request.ConnectivityAuthorizationFolio ?? string.Empty,
                    ConnectivityAuthorizationExpiryDateUtc = request.ConnectivityAuthorizationExpiryDateUtc,
                    ScaleTicketFolio = request.ScaleTicketFolio ?? string.Empty,
                    OriginLocation = request.OriginLocation ?? string.Empty,
                    DestinationLocation = request.DestinationLocation ?? string.Empty,
                    ComplianceStatus = status,
                    InspectorNotes = string.IsNullOrWhiteSpace(request.InspectorNotes) ? reason : $"{request.InspectorNotes} [{reason}]",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "AUDITOR_SICT"
                };

                await _dbContext.VehicleWeightAndDimensionAudits.AddAsync(audit, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return Result<VehicleWeightAndDimensionAuditDto>.Success(MapToAuditDto(audit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear auditoría de pesos y dimensiones NOM-012.");
                return Result<VehicleWeightAndDimensionAuditDto>.Failure($"Error al procesar auditoría NOM-012: {ex.Message}");
            }
        }

        public async Task<Result<IReadOnlyList<VehicleWeightAndDimensionAuditDto>>> GetWeightDimensionAuditsAsync(
            string? roadClassification = null,
            string? complianceStatus = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _dbContext.VehicleWeightAndDimensionAudits.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(roadClassification))
                {
                    query = query.Where(a => a.RoadClassification == roadClassification.Trim().ToUpperInvariant());
                }

                if (!string.IsNullOrWhiteSpace(complianceStatus))
                {
                    query = query.Where(a => a.ComplianceStatus == complianceStatus.Trim().ToUpperInvariant());
                }

                var list = await query
                    .OrderByDescending(a => a.CreatedAtUtc)
                    .Select(a => MapToAuditDto(a))
                    .ToListAsync(cancellationToken);

                return Result<IReadOnlyList<VehicleWeightAndDimensionAuditDto>>.Success(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar auditorías de pesos y dimensiones.");
                return Result<IReadOnlyList<VehicleWeightAndDimensionAuditDto>>.Failure($"Error al consultar auditorías: {ex.Message}");
            }
        }

        private static VehicleWeightAndDimensionAuditDto MapToAuditDto(VehicleWeightAndDimensionAudit a) =>
            new(
                a.Id,
                a.AuditFolio,
                a.UnitId,
                a.EconomicNumber,
                a.Trailer1Id,
                a.Trailer1EconomicNumber,
                a.Trailer2Id,
                a.Trailer2EconomicNumber,
                a.DollyId,
                a.DollyEconomicNumber,
                a.ConfigurationCode,
                a.RoadClassification,
                a.MaximumAuthorizedWeightKg,
                a.ActualGrossWeightKg,
                a.TareWeightKg,
                a.PayloadWeightKg,
                a.OverweightKg,
                a.OverweightPercentage,
                a.TotalLengthMeters,
                a.MaxAuthorizedLengthMeters,
                a.TotalWidthMeters,
                a.TotalHeightMeters,
                a.HasConnectivityAuthorization,
                a.ConnectivityAuthorizationFolio,
                a.ConnectivityAuthorizationExpiryDateUtc,
                a.ScaleTicketFolio,
                a.OriginLocation,
                a.DestinationLocation,
                a.ComplianceStatus,
                a.InspectorNotes,
                a.CreatedAtUtc
            );
    }
}
