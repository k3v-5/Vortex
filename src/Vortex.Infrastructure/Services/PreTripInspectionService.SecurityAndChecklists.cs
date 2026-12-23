using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PreTripInspectionService
{
    public async Task<Result<Security17PointInspectionResponseDto>> CreateSecurity17PointInspectionAsync(RegisterSecurity17PointInspectionDto dto, CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
            return Result<Security17PointInspectionResponseDto>.Failure("El Id de empresa es obligatorio.");

        int count = await _dbContext.Security17PointInspections
            .IgnoreQueryFilters()
            .CountAsync(x => x.CompanyId == dto.CompanyId, ct);
        string folio = $"VTXSEC-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        bool allPointsPassed = dto.FrontBumperOk && dto.EngineCompartmentOk && dto.TiresRimsOk &&
                               dto.FloorUnderbodyOk && dto.FuelTanksOk && dto.CabInteriorOk &&
                               dto.DoorsLocksMechanismsOk && dto.FifthWheelOk && dto.FrontWallOk &&
                               dto.LeftSideOk && dto.RightSideOk && dto.RoofOk &&
                               dto.InsideFloorOk && dto.InsideCeilingOk && dto.InsideWallsOk &&
                               dto.KingPinOk && dto.SecuritySealIntact && !dto.HiddenCompartmentsDetected;

        string verdict = "LIBERADA_EXPORTACION";
        if (dto.HiddenCompartmentsDetected || !dto.SecuritySealIntact)
        {
            verdict = "RECHAZADA_RIESGO_SEGURIDAD";
        }
        else if (!allPointsPassed)
        {
            verdict = "RETENIDA_REVISION_ADUANAL";
        }

        var security = new Security17PointInspection
        {
            CompanyId = dto.CompanyId,
            SecurityInspectionFolio = folio,
            TrailerEconomicNumber = dto.TrailerEconomicNumber,
            InspectionDateUtc = DateTime.UtcNow,
            InspectorName = dto.InspectorName,
            SecuritySealNumber = dto.SecuritySealNumber,
            SecuritySealIntact = dto.SecuritySealIntact,
            FrontBumperOk = dto.FrontBumperOk,
            EngineCompartmentOk = dto.EngineCompartmentOk,
            TiresRimsOk = dto.TiresRimsOk,
            FloorUnderbodyOk = dto.FloorUnderbodyOk,
            FuelTanksOk = dto.FuelTanksOk,
            CabInteriorOk = dto.CabInteriorOk,
            DoorsLocksMechanismsOk = dto.DoorsLocksMechanismsOk,
            FifthWheelOk = dto.FifthWheelOk,
            FrontWallOk = dto.FrontWallOk,
            LeftSideOk = dto.LeftSideOk,
            RightSideOk = dto.RightSideOk,
            RoofOk = dto.RoofOk,
            InsideFloorOk = dto.InsideFloorOk,
            InsideCeilingOk = dto.InsideCeilingOk,
            InsideWallsOk = dto.InsideWallsOk,
            KingPinOk = dto.KingPinOk,
            HiddenCompartmentsDetected = dto.HiddenCompartmentsDetected,
            All17PointsPassed = allPointsPassed,
            SealPhotoEvidenceUrl = dto.SealPhotoEvidenceUrl,
            InspectionVerdict = verdict,
            Notes = dto.Notes
        };

        _dbContext.Security17PointInspections.Add(security);
        await _dbContext.SaveChangesAsync(ct);

        return Result<Security17PointInspectionResponseDto>.Success(MapSecurityToDto(security));
    }

    public async Task<PagedResult<Security17PointInspectionResponseDto>> GetSecurity17PointInspectionsAsync(int companyId, string? trailer, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _dbContext.Security17PointInspections
            .Where(s => companyId == 0 || s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(trailer))
            query = query.Where(s => s.TrailerEconomicNumber.Contains(trailer));

        int totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.InspectionDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var dtos = items.Select(MapSecurityToDto).ToList();
        return new PagedResult<Security17PointInspectionResponseDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<Result<SafetyChecklistTemplateResponseDto>> CreateSafetyChecklistTemplateAsync(CreateSafetyChecklistTemplateDto dto, CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
            return Result<SafetyChecklistTemplateResponseDto>.Failure("El Id de empresa es obligatorio.");

        var template = new SafetyChecklistTemplate
        {
            CompanyId = dto.CompanyId,
            TemplateCode = dto.TemplateCode,
            TemplateName = dto.TemplateName,
            VehicleType = dto.VehicleType,
            Version = dto.Version,
            IsActive = true,
            TotalCheckpoints = dto.TotalCheckpoints,
            MandatoryCheckpoints = dto.MandatoryCheckpoints,
            TemplateSchemaJson = dto.TemplateSchemaJson
        };

        _dbContext.SafetyChecklistTemplates.Add(template);
        await _dbContext.SaveChangesAsync(ct);

        return Result<SafetyChecklistTemplateResponseDto>.Success(MapTemplateToDto(template));
    }

    public async Task<IReadOnlyList<SafetyChecklistTemplateResponseDto>> GetSafetyChecklistTemplatesAsync(int companyId, string? vehicleType = null, CancellationToken ct = default)
    {
        var query = _dbContext.SafetyChecklistTemplates
            .Where(t => (companyId == 0 || t.CompanyId == companyId) && t.IsActive);

        if (!string.IsNullOrWhiteSpace(vehicleType))
            query = query.Where(t => t.VehicleType == vehicleType);

        var items = await query.OrderBy(t => t.TemplateName).ToListAsync(ct);
        return items.Select(MapTemplateToDto).ToList();
    }

    public async Task<Result<OperationalSafetyChecklistResponseDto>> ProcessOperationalSafetyChecklistAsync(ExecuteOperationalSafetyChecklistDto dto, CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
            return Result<OperationalSafetyChecklistResponseDto>.Failure("El Id de empresa es obligatorio.");

        var template = await _dbContext.SafetyChecklistTemplates.FindAsync(new object[] { dto.TemplateId }, ct);
        if (template == null)
            return Result<OperationalSafetyChecklistResponseDto>.Failure($"No se encontró la plantilla con ID {dto.TemplateId}.");

        int count = await _dbContext.OperationalSafetyChecklists.IgnoreQueryFilters().CountAsync(ct);
        string folio = $"CHK-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        string status = dto.ComplianceScore >= 90m ? "APROBADO" : (dto.ComplianceScore >= 70m ? "CON_OBSERVACIONES" : "RECHAZADO");

        var checklist = new OperationalSafetyChecklist
        {
            CompanyId = dto.CompanyId,
            ChecklistFolio = folio,
            TemplateId = dto.TemplateId,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            DriverName = dto.DriverName,
            InspectorName = dto.InspectorName,
            ExecutionDateUtc = DateTime.UtcNow,
            PassedCheckpoints = dto.PassedCheckpoints,
            FailedCheckpoints = dto.FailedCheckpoints,
            ComplianceScore = dto.ComplianceScore,
            ResultStatus = status,
            InspectorSignature = dto.InspectorSignature,
            DriverSignature = dto.DriverSignature,
            ResponsesJson = dto.ResponsesJson,
            Notes = dto.Notes
        };

        _dbContext.OperationalSafetyChecklists.Add(checklist);
        await _dbContext.SaveChangesAsync(ct);

        return Result<OperationalSafetyChecklistResponseDto>.Success(MapChecklistToDto(checklist, template.TemplateName));
    }

    public async Task<PagedResult<OperationalSafetyChecklistResponseDto>> GetOperationalSafetyChecklistsAsync(int companyId, string? unit, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _dbContext.OperationalSafetyChecklists
            .Include(c => c.Template)
            .Where(c => companyId == 0 || c.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unit))
            query = query.Where(c => c.UnitEconomicNumber.Contains(unit));

        int totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(c => c.ExecutionDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var dtos = items.Select(c => MapChecklistToDto(c, c.Template?.TemplateName ?? "Plantilla General")).ToList();
        return new PagedResult<OperationalSafetyChecklistResponseDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<Result<VehicleSafetyEquipmentResponseDto>> CreateVehicleSafetyEquipmentAsync(CreateVehicleSafetyEquipmentDto dto, CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
            return Result<VehicleSafetyEquipmentResponseDto>.Failure("El Id de empresa es obligatorio.");

        var equipment = new VehicleSafetyEquipmentCatalog
        {
            CompanyId = dto.CompanyId,
            EquipmentCode = dto.EquipmentCode,
            EquipmentName = dto.EquipmentName,
            Category = dto.Category,
            IsMandatoryForDispatch = dto.IsMandatoryForDispatch,
            StandardQuantityRequired = dto.StandardQuantityRequired,
            RequiresExpirationDate = dto.RequiresExpirationDate,
            NormativeReference = dto.NormativeReference,
            IsActive = true,
            Notes = dto.Notes
        };

        _dbContext.VehicleSafetyEquipmentCatalogs.Add(equipment);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VehicleSafetyEquipmentResponseDto>.Success(MapEquipmentToDto(equipment));
    }

    public async Task<IReadOnlyList<VehicleSafetyEquipmentResponseDto>> GetVehicleSafetyEquipmentAsync(int companyId, string? category = null, CancellationToken ct = default)
    {
        var query = _dbContext.VehicleSafetyEquipmentCatalogs
            .Where(e => (companyId == 0 || e.CompanyId == companyId) && e.IsActive);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(e => e.Category == category);

        var items = await query.OrderBy(e => e.Category).ThenBy(e => e.EquipmentName).ToListAsync(ct);
        return items.Select(MapEquipmentToDto).ToList();
    }

    private static Security17PointInspectionResponseDto MapSecurityToDto(Security17PointInspection s) => new(
        s.Id,
        s.CompanyId,
        s.SecurityInspectionFolio,
        s.TrailerEconomicNumber,
        s.InspectionDateUtc,
        s.InspectorName,
        s.SecuritySealNumber,
        s.SecuritySealIntact,
        s.FrontBumperOk,
        s.EngineCompartmentOk,
        s.TiresRimsOk,
        s.FloorUnderbodyOk,
        s.FuelTanksOk,
        s.CabInteriorOk,
        s.DoorsLocksMechanismsOk,
        s.FifthWheelOk,
        s.FrontWallOk,
        s.LeftSideOk,
        s.RightSideOk,
        s.RoofOk,
        s.InsideFloorOk,
        s.InsideCeilingOk,
        s.InsideWallsOk,
        s.KingPinOk,
        s.HiddenCompartmentsDetected,
        s.All17PointsPassed,
        s.SealPhotoEvidenceUrl,
        s.InspectionVerdict,
        s.Notes,
        s.CreatedAtUtc
    );

    private static SafetyChecklistTemplateResponseDto MapTemplateToDto(SafetyChecklistTemplate t) => new(
        t.Id,
        t.CompanyId,
        t.TemplateCode,
        t.TemplateName,
        t.VehicleType,
        t.Version,
        t.IsActive,
        t.TotalCheckpoints,
        t.MandatoryCheckpoints,
        t.TemplateSchemaJson,
        t.CreatedAtUtc
    );

    private static OperationalSafetyChecklistResponseDto MapChecklistToDto(OperationalSafetyChecklist c, string templateName) => new(
        c.Id,
        c.CompanyId,
        c.ChecklistFolio,
        c.TemplateId,
        templateName,
        c.UnitEconomicNumber,
        c.DriverName,
        c.InspectorName,
        c.ExecutionDateUtc,
        c.PassedCheckpoints,
        c.FailedCheckpoints,
        c.ComplianceScore,
        c.ResultStatus,
        c.InspectorSignature,
        c.DriverSignature,
        c.ResponsesJson,
        c.Notes,
        c.CreatedAtUtc
    );

    private static VehicleSafetyEquipmentResponseDto MapEquipmentToDto(VehicleSafetyEquipmentCatalog e) => new(
        e.Id,
        e.CompanyId,
        e.EquipmentCode,
        e.EquipmentName,
        e.Category,
        e.IsMandatoryForDispatch,
        e.StandardQuantityRequired,
        e.RequiresExpirationDate,
        e.NormativeReference,
        e.IsActive,
        e.Notes,
        e.CreatedAtUtc
    );
}
