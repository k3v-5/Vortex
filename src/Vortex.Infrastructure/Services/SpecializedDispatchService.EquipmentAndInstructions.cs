using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SpecializedDispatch.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedDispatchService
{
    public async Task<Result<List<UnitEquipmentRelationDto>>> GetEquipmentRelationsAsync(int companyId, bool? activeOnly = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.UnitEquipmentRelations
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (activeOnly.HasValue)
            {
                query = query.Where(r => r.IsActive == activeOnly.Value);
            }

            var list = await query
                .OrderByDescending(r => r.CoupledDateUtc)
                .Select(r => new UnitEquipmentRelationDto(
                    r.Id,
                    r.PrimaryUnitId,
                    r.PrimaryEconomicNumber,
                    r.SecondaryUnitId,
                    r.SecondaryEconomicNumber,
                    r.SecondaryType,
                    r.RelationshipType,
                    r.IsActive,
                    r.CoupledDateUtc,
                    r.DecoupledDateUtc,
                    r.DecoupledReason,
                    r.CompanyId
                ))
                .ToListAsync(ct);

            return Result<List<UnitEquipmentRelationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar relaciones de equipo para empresa {CompanyId}", companyId);
            return Result<List<UnitEquipmentRelationDto>>.Failure($"Error al consultar relaciones: {ex.Message}");
        }
    }

    public async Task<Result<UnitEquipmentRelationDto>> CoupleEquipmentAsync(int companyId, string user, CoupleEquipmentRelationRequest req, CancellationToken ct = default)
    {
        try
        {
            var entity = new UnitEquipmentRelation
            {
                PrimaryUnitId = req.PrimaryUnitId,
                PrimaryEconomicNumber = req.PrimaryEconomicNumber.Trim(),
                SecondaryUnitId = req.SecondaryUnitId,
                SecondaryEconomicNumber = req.SecondaryEconomicNumber.Trim(),
                SecondaryType = string.IsNullOrWhiteSpace(req.SecondaryType) ? "REMOLQUE" : req.SecondaryType.Trim().ToUpperInvariant(),
                RelationshipType = string.IsNullOrWhiteSpace(req.RelationshipType) ? "MANTENIMIENTO_PREVENTIVO" : req.RelationshipType.Trim().ToUpperInvariant(),
                IsActive = true,
                CoupledDateUtc = DateTime.UtcNow,
                CompanyId = companyId,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.UnitEquipmentRelations.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<UnitEquipmentRelationDto>.Success(new UnitEquipmentRelationDto(
                entity.Id,
                entity.PrimaryUnitId,
                entity.PrimaryEconomicNumber,
                entity.SecondaryUnitId,
                entity.SecondaryEconomicNumber,
                entity.SecondaryType,
                entity.RelationshipType,
                entity.IsActive,
                entity.CoupledDateUtc,
                entity.DecoupledDateUtc,
                entity.DecoupledReason,
                entity.CompanyId
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al acoplar equipos {Primary} y {Secondary}", req.PrimaryEconomicNumber, req.SecondaryEconomicNumber);
            return Result<UnitEquipmentRelationDto>.Failure($"Error al acoplar equipo: {ex.Message}");
        }
    }

    public async Task<Result<UnitEquipmentRelationDto>> DecoupleEquipmentAsync(int id, int companyId, string user, DecoupleEquipmentRelationRequest req, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.UnitEquipmentRelations
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

            if (entity == null)
            {
                return Result<UnitEquipmentRelationDto>.Failure("La relación de equipo no existe.");
            }

            entity.IsActive = false;
            entity.DecoupledDateUtc = DateTime.UtcNow;
            entity.DecoupledReason = req.DecoupledReason?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            return Result<UnitEquipmentRelationDto>.Success(new UnitEquipmentRelationDto(
                entity.Id,
                entity.PrimaryUnitId,
                entity.PrimaryEconomicNumber,
                entity.SecondaryUnitId,
                entity.SecondaryEconomicNumber,
                entity.SecondaryType,
                entity.RelationshipType,
                entity.IsActive,
                entity.CoupledDateUtc,
                entity.DecoupledDateUtc,
                entity.DecoupledReason,
                entity.CompanyId
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al desacoplar equipo {Id} para empresa {CompanyId}", id, companyId);
            return Result<UnitEquipmentRelationDto>.Failure($"Error al desacoplar equipo: {ex.Message}");
        }
    }

    public async Task<Result<List<CarrierInstructionDto>>> GetCarrierInstructionsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.CarrierInstructions
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .OrderBy(c => c.CarrierName)
                .Select(c => new CarrierInstructionDto(
                    c.Id,
                    c.CarrierId,
                    c.CarrierName,
                    c.ContactName,
                    c.ContactPhone,
                    c.OperatingZones,
                    c.InsurancePolicyNumber,
                    c.InsuranceExpiryDate,
                    c.HasGpsTrackingAgreement,
                    c.SpecialInstructions,
                    c.IsActive,
                    c.CompanyId
                ))
                .ToListAsync(ct);

            return Result<List<CarrierInstructionDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar transportistas para empresa {CompanyId}", companyId);
            return Result<List<CarrierInstructionDto>>.Failure($"Error al consultar transportistas: {ex.Message}");
        }
    }

    public async Task<Result<CarrierInstructionDto>> UpdateCarrierInstructionAsync(int companyId, string user, UpdateCarrierInstructionRequest req, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.CarrierInstructions
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.CarrierId == req.CarrierId && !c.IsDeleted, ct);

            if (entity != null)
            {
                entity.CarrierName = req.CarrierName.Trim();
                entity.ContactName = req.ContactName?.Trim() ?? string.Empty;
                entity.ContactPhone = req.ContactPhone?.Trim() ?? string.Empty;
                entity.OperatingZones = req.OperatingZones?.Trim() ?? string.Empty;
                entity.InsurancePolicyNumber = req.InsurancePolicyNumber?.Trim() ?? string.Empty;
                entity.InsuranceExpiryDate = req.InsuranceExpiryDate;
                entity.HasGpsTrackingAgreement = req.HasGpsTrackingAgreement;
                entity.SpecialInstructions = req.SpecialInstructions?.Trim() ?? string.Empty;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                entity = new CarrierInstruction
                {
                    CarrierId = req.CarrierId,
                    CarrierName = req.CarrierName.Trim(),
                    ContactName = req.ContactName?.Trim() ?? string.Empty,
                    ContactPhone = req.ContactPhone?.Trim() ?? string.Empty,
                    OperatingZones = req.OperatingZones?.Trim() ?? string.Empty,
                    InsurancePolicyNumber = req.InsurancePolicyNumber?.Trim() ?? string.Empty,
                    InsuranceExpiryDate = req.InsuranceExpiryDate,
                    HasGpsTrackingAgreement = req.HasGpsTrackingAgreement,
                    SpecialInstructions = req.SpecialInstructions?.Trim() ?? string.Empty,
                    IsActive = true,
                    CompanyId = companyId,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.CarrierInstructions.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<CarrierInstructionDto>.Success(new CarrierInstructionDto(
                entity.Id,
                entity.CarrierId,
                entity.CarrierName,
                entity.ContactName,
                entity.ContactPhone,
                entity.OperatingZones,
                entity.InsurancePolicyNumber,
                entity.InsuranceExpiryDate,
                entity.HasGpsTrackingAgreement,
                entity.SpecialInstructions,
                entity.IsActive,
                entity.CompanyId
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar instrucciones de transportista {Carrier}", req.CarrierName);
            return Result<CarrierInstructionDto>.Failure($"Error al actualizar transportista: {ex.Message}");
        }
    }
}
