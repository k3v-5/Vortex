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
        public async Task<Result<PhysicalMechanicalInspectionDto>> CreateInspectionAsync(
            CreateInspectionRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                int companyId = _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
                var policy = _policyProvider.GetPolicy<INormativeCompliancePolicy>(companyId);

                int count = await _dbContext.PhysicalMechanicalInspections
                    .IgnoreQueryFilters()
                    .CountAsync(cancellationToken);

                string folio = $"INSP-NOM068-{DateTime.UtcNow:yyyyMMdd}-{count + 1:D3}";

                var items = request.Items.Select(itemReq => new PhysicalMechanicalInspectionItem
                {
                    CompanyId = companyId,
                    SystemCategory = itemReq.SystemCategory.ToUpperInvariant(),
                    ItemConcept = itemReq.ItemConcept,
                    ConditionStatus = itemReq.ConditionStatus.ToUpperInvariant(),
                    DefectDescription = itemReq.DefectDescription ?? string.Empty,
                    CorrectiveAction = itemReq.CorrectiveAction ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = request.InspectorName
                }).ToList();

                var (overallResult, isOutOfService, reason) = policy.EvaluateInspectionResult(items);

                var inspection = new PhysicalMechanicalInspection
                {
                    CompanyId = companyId,
                    InspectionFolio = folio,
                    UnitId = request.UnitId,
                    EconomicNumber = request.EconomicNumber,
                    OperatorId = request.OperatorId,
                    OperatorName = request.OperatorName ?? string.Empty,
                    InspectorName = request.InspectorName,
                    InspectionDateUtc = request.InspectionDateUtc,
                    OdometerKm = request.OdometerKm,
                    InspectionType = request.InspectionType.ToUpperInvariant(),
                    OverallResult = overallResult,
                    IsOutOfService = isOutOfService,
                    OutOfServiceReason = isOutOfService ? reason : string.Empty,
                    MaintenanceOrderId = isOutOfService ? (15000 + count + 1) : null,
                    UvaDictamenFolio = request.UvaDictamenFolio ?? string.Empty,
                    UvaVerificationCenter = request.UvaVerificationCenter ?? string.Empty,
                    UvaHologramNumber = request.UvaHologramNumber ?? string.Empty,
                    UvaValidityExpirationDateUtc = request.UvaValidityExpirationDateUtc,
                    Comments = request.Comments ?? reason,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = request.InspectorName
                };

                await _dbContext.PhysicalMechanicalInspections.AddAsync(inspection, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                foreach (var it in items)
                {
                    it.InspectionId = inspection.Id;
                }

                await _dbContext.PhysicalMechanicalInspectionItems.AddRangeAsync(items, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                var itemDtos = items.Select(it => new PhysicalMechanicalInspectionItemDto(
                    it.Id,
                    it.InspectionId,
                    it.SystemCategory,
                    it.ItemConcept,
                    it.ConditionStatus,
                    it.DefectDescription,
                    it.CorrectiveAction
                )).ToList();

                var dto = new PhysicalMechanicalInspectionDto(
                    inspection.Id,
                    inspection.InspectionFolio,
                    inspection.UnitId,
                    inspection.EconomicNumber,
                    inspection.OperatorId,
                    inspection.OperatorName,
                    inspection.InspectorName,
                    inspection.InspectionDateUtc,
                    inspection.OdometerKm,
                    inspection.InspectionType,
                    inspection.OverallResult,
                    inspection.IsOutOfService,
                    inspection.OutOfServiceReason,
                    inspection.MaintenanceOrderId,
                    inspection.UvaDictamenFolio,
                    inspection.UvaVerificationCenter,
                    inspection.UvaHologramNumber,
                    inspection.UvaValidityExpirationDateUtc,
                    inspection.Comments,
                    inspection.CreatedAtUtc,
                    itemDtos
                );

                return Result<PhysicalMechanicalInspectionDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar inspección físico-mecánica.");
                return Result<PhysicalMechanicalInspectionDto>.Failure($"Error al procesar inspección: {ex.Message}");
            }
        }

        public async Task<Result<PhysicalMechanicalInspectionDto>> GetInspectionByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var inspection = await _dbContext.PhysicalMechanicalInspections
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

                if (inspection == null)
                {
                    return Result<PhysicalMechanicalInspectionDto>.Failure($"Inspección con ID {id} no encontrada.");
                }

                var items = await _dbContext.PhysicalMechanicalInspectionItems
                    .AsNoTracking()
                    .Where(it => it.InspectionId == id)
                    .Select(it => new PhysicalMechanicalInspectionItemDto(
                        it.Id,
                        it.InspectionId,
                        it.SystemCategory,
                        it.ItemConcept,
                        it.ConditionStatus,
                        it.DefectDescription,
                        it.CorrectiveAction
                    ))
                    .ToListAsync(cancellationToken);

                var dto = new PhysicalMechanicalInspectionDto(
                    inspection.Id,
                    inspection.InspectionFolio,
                    inspection.UnitId,
                    inspection.EconomicNumber,
                    inspection.OperatorId,
                    inspection.OperatorName,
                    inspection.InspectorName,
                    inspection.InspectionDateUtc,
                    inspection.OdometerKm,
                    inspection.InspectionType,
                    inspection.OverallResult,
                    inspection.IsOutOfService,
                    inspection.OutOfServiceReason,
                    inspection.MaintenanceOrderId,
                    inspection.UvaDictamenFolio,
                    inspection.UvaVerificationCenter,
                    inspection.UvaHologramNumber,
                    inspection.UvaValidityExpirationDateUtc,
                    inspection.Comments,
                    inspection.CreatedAtUtc,
                    items
                );

                return Result<PhysicalMechanicalInspectionDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar inspección físico-mecánica {InspectionId}.", id);
                return Result<PhysicalMechanicalInspectionDto>.Failure($"Error al consultar inspección: {ex.Message}");
            }
        }

        public async Task<Result<IReadOnlyList<PhysicalMechanicalInspectionDto>>> GetInspectionsAsync(
            string? inspectionType = null,
            string? overallResult = null,
            bool? isOutOfService = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _dbContext.PhysicalMechanicalInspections.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(inspectionType))
                {
                    query = query.Where(i => i.InspectionType == inspectionType.Trim().ToUpperInvariant());
                }

                if (!string.IsNullOrWhiteSpace(overallResult))
                {
                    query = query.Where(i => i.OverallResult == overallResult.Trim().ToUpperInvariant());
                }

                if (isOutOfService.HasValue)
                {
                    query = query.Where(i => i.IsOutOfService == isOutOfService.Value);
                }

                var inspections = await query
                    .OrderByDescending(i => i.InspectionDateUtc)
                    .ToListAsync(cancellationToken);

                var inspectionIds = inspections.Select(i => i.Id).ToList();

                var items = await _dbContext.PhysicalMechanicalInspectionItems
                    .AsNoTracking()
                    .Where(it => inspectionIds.Contains(it.InspectionId))
                    .ToListAsync(cancellationToken);

                var itemsGrouped = items.GroupBy(it => it.InspectionId)
                    .ToDictionary(g => g.Key, g => g.Select(it => new PhysicalMechanicalInspectionItemDto(
                        it.Id,
                        it.InspectionId,
                        it.SystemCategory,
                        it.ItemConcept,
                        it.ConditionStatus,
                        it.DefectDescription,
                        it.CorrectiveAction
                    )).ToList());

                var dtos = inspections.Select(i => new PhysicalMechanicalInspectionDto(
                    i.Id,
                    i.InspectionFolio,
                    i.UnitId,
                    i.EconomicNumber,
                    i.OperatorId,
                    i.OperatorName,
                    i.InspectorName,
                    i.InspectionDateUtc,
                    i.OdometerKm,
                    i.InspectionType,
                    i.OverallResult,
                    i.IsOutOfService,
                    i.OutOfServiceReason,
                    i.MaintenanceOrderId,
                    i.UvaDictamenFolio,
                    i.UvaVerificationCenter,
                    i.UvaHologramNumber,
                    i.UvaValidityExpirationDateUtc,
                    i.Comments,
                    i.CreatedAtUtc,
                    itemsGrouped.TryGetValue(i.Id, out var its) ? its : new List<PhysicalMechanicalInspectionItemDto>()
                )).ToList();

                return Result<IReadOnlyList<PhysicalMechanicalInspectionDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar lista de inspecciones físico-mecánicas.");
                return Result<IReadOnlyList<PhysicalMechanicalInspectionDto>>.Failure($"Error al consultar inspecciones: {ex.Message}");
            }
        }
    }
}
