using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardDockGateControl.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardDockGateControlService
{
    public async Task<Result<SecuritySealInspectionDto>> CreateSecuritySealInspectionAsync(RegisterSecuritySealInspectionPayload payload, CancellationToken ct = default)
    {
        var validation = await _sealValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<SecuritySealInspectionDto>.Failure(validation.Errors.First().ErrorMessage);
        }

        var companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IYardDockGateControlPolicy>(companyId);

        var gateLog = await _dbContext.GateAccessLogs
            .FirstOrDefaultAsync(g => g.Id == payload.GateAccessLogId && g.CompanyId == companyId, ct);

        if (gateLog == null)
        {
            return Result<SecuritySealInspectionDto>.Failure("El registro de caseta asociado no fue encontrado.");
        }

        var entity = new SecuritySealInspection
        {
            CompanyId = companyId,
            GateAccessLogId = payload.GateAccessLogId,
            AssignmentOrderId = payload.AssignmentOrderId,
            TrailerNumber = payload.TrailerNumber.Trim(),
            SealNumber1 = payload.SealNumber1.Trim(),
            SealNumber2 = payload.SealNumber2?.Trim(),
            SealNumber3 = payload.SealNumber3?.Trim(),
            SealStatus = payload.SealStatus,
            FiscalAuthorityOrigin = payload.FiscalAuthorityOrigin.Trim(),
            InspectorName = payload.InspectorName.Trim(),
            PhotoEvidenceUrl = payload.PhotoEvidenceUrl?.Trim(),
            DiscrepancyNotes = payload.DiscrepancyNotes?.Trim(),
            IsAuditedByMesaControl = false
        };

        var policyCheck = policy.ValidateSealInspection(entity);
        if (!policyCheck.IsValid)
        {
            return Result<SecuritySealInspectionDto>.Failure(policyCheck.Message);
        }

        _dbContext.SecuritySealInspections.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<SecuritySealInspectionDto>.Success(new SecuritySealInspectionDto(
            entity.Id, entity.CompanyId, entity.GateAccessLogId, gateLog.Folio,
            entity.TrailerNumber, entity.SealNumber1, entity.SealNumber2, entity.SealNumber3,
            entity.SealStatus.ToString(), entity.FiscalAuthorityOrigin, entity.InspectorName,
            entity.PhotoEvidenceUrl, entity.IsAuditedByMesaControl, entity.AuditedBy,
            entity.AuditedAtUtc, entity.DiscrepancyNotes, entity.CreatedAtUtc
        ));
    }

    public async Task<Result<SecuritySealInspectionDto>> AuditSecuritySealByMesaControlAsync(int sealInspectionId, string auditorName, string? notes, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var entity = await _dbContext.SecuritySealInspections
            .Include(s => s.GateAccessLog)
            .FirstOrDefaultAsync(s => s.Id == sealInspectionId && s.CompanyId == companyId, ct);

        if (entity == null)
        {
            return Result<SecuritySealInspectionDto>.Failure("La inspección de sello fiscal no existe.");
        }

        entity.IsAuditedByMesaControl = true;
        entity.AuditedBy = auditorName.Trim();
        entity.AuditedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(notes))
        {
            entity.DiscrepancyNotes = string.IsNullOrWhiteSpace(entity.DiscrepancyNotes)
                ? notes.Trim()
                : $"{entity.DiscrepancyNotes} | MesaControl: {notes.Trim()}";
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<SecuritySealInspectionDto>.Success(new SecuritySealInspectionDto(
            entity.Id, entity.CompanyId, entity.GateAccessLogId, entity.GateAccessLog != null ? entity.GateAccessLog.Folio : string.Empty,
            entity.TrailerNumber, entity.SealNumber1, entity.SealNumber2, entity.SealNumber3,
            entity.SealStatus.ToString(), entity.FiscalAuthorityOrigin, entity.InspectorName,
            entity.PhotoEvidenceUrl, entity.IsAuditedByMesaControl, entity.AuditedBy,
            entity.AuditedAtUtc, entity.DiscrepancyNotes, entity.CreatedAtUtc
        ));
    }

    public async Task<Result<List<SecuritySealInspectionDto>>> GetSecuritySealInspectionsAsync(int? gateAccessLogId = null, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _dbContext.SecuritySealInspections
            .Include(s => s.GateAccessLog)
            .Where(s => s.CompanyId == companyId);

        if (gateAccessLogId.HasValue && gateAccessLogId.Value > 0)
        {
            query = query.Where(s => s.GateAccessLogId == gateAccessLogId.Value);
        }

        var list = await query
            .OrderByDescending(s => s.CreatedAtUtc)
            .Select(s => new SecuritySealInspectionDto(
                s.Id, s.CompanyId, s.GateAccessLogId, s.GateAccessLog != null ? s.GateAccessLog.Folio : string.Empty,
                s.TrailerNumber, s.SealNumber1, s.SealNumber2, s.SealNumber3,
                s.SealStatus.ToString(), s.FiscalAuthorityOrigin, s.InspectorName,
                s.PhotoEvidenceUrl, s.IsAuditedByMesaControl, s.AuditedBy,
                s.AuditedAtUtc, s.DiscrepancyNotes, s.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<List<SecuritySealInspectionDto>>.Success(list);
    }

    public async Task<Result<DockDemurrageDto>> CreateDockDemurrageAsync(RecordDockDemurragePayload payload, CancellationToken ct = default)
    {
        var validation = await _demurrageValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<DockDemurrageDto>.Failure(validation.Errors.First().ErrorMessage);
        }

        var companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IYardDockGateControlPolicy>(companyId);

        var bay = await _dbContext.YardDockBays
            .FirstOrDefaultAsync(b => b.Id == payload.YardDockBayId && b.CompanyId == companyId, ct);

        if (bay == null)
        {
            return Result<DockDemurrageDto>.Failure("El andén especificado no existe.");
        }

        var allowedFree = payload.AllowedFreeMinutes > 0 ? payload.AllowedFreeMinutes : policy.MaxFreeDemurrageMinutes;
        var departure = payload.DepartureFromDockUtc ?? DateTime.UtcNow;
        var totalStay = (int)Math.Max(0, (departure - payload.ArrivalAtDockUtc).TotalMinutes);
        var excess = Math.Max(0, totalStay - allowedFree);

        DemurrageSemaphore semaphore = DemurrageSemaphore.VERDE;
        string status = "EN_TIEMPO";

        if (excess > 0)
        {
            semaphore = DemurrageSemaphore.ROJO;
            status = "EXCEDIDO";
        }
        else if (totalStay >= allowedFree * 0.75)
        {
            semaphore = DemurrageSemaphore.AMARILLO;
            status = "POR_VENCER";
        }

        var entity = new DockDemurrageRecord
        {
            CompanyId = companyId,
            YardDockBayId = payload.YardDockBayId,
            AssignmentOrderId = payload.AssignmentOrderId,
            UnitEconomicNumber = payload.UnitEconomicNumber.Trim(),
            TrailerNumber = payload.TrailerNumber.Trim(),
            ArrivalAtDockUtc = payload.ArrivalAtDockUtc,
            OperationsStartUtc = payload.OperationsStartUtc,
            OperationsEndUtc = payload.OperationsEndUtc,
            DepartureFromDockUtc = payload.DepartureFromDockUtc,
            AllowedFreeMinutes = allowedFree,
            TotalMinutesAtDock = totalStay,
            ExcessDemurrageMinutes = excess,
            ColorSemaphore = semaphore,
            DemurrageStatus = status,
            CustomerChargeAmount = payload.CustomerChargeAmount,
            Justification = payload.Justification
        };

        var policyCheck = policy.ValidateDemurrageCalculation(entity);
        if (!policyCheck.IsValid)
        {
            return Result<DockDemurrageDto>.Failure(policyCheck.Message);
        }

        _dbContext.DockDemurrageRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<DockDemurrageDto>.Success(new DockDemurrageDto(
            entity.Id, entity.CompanyId, entity.YardDockBayId, bay.BayNumber,
            entity.AssignmentOrderId, entity.UnitEconomicNumber, entity.TrailerNumber,
            entity.ArrivalAtDockUtc, entity.OperationsStartUtc, entity.OperationsEndUtc,
            entity.DepartureFromDockUtc, entity.AllowedFreeMinutes, entity.TotalMinutesAtDock,
            entity.ExcessDemurrageMinutes, entity.ColorSemaphore.ToString(), entity.DemurrageStatus,
            entity.CustomerChargeAmount, entity.Justification
        ));
    }

    public async Task<Result<List<DockDemurrageDto>>> GetDockDemurrageRecordsAsync(int? yardDockBayId = null, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _dbContext.DockDemurrageRecords
            .Include(d => d.YardDockBay)
            .Where(d => d.CompanyId == companyId);

        if (yardDockBayId.HasValue && yardDockBayId.Value > 0)
        {
            query = query.Where(d => d.YardDockBayId == yardDockBayId.Value);
        }

        var list = await query
            .OrderByDescending(d => d.ArrivalAtDockUtc)
            .Select(d => new DockDemurrageDto(
                d.Id, d.CompanyId, d.YardDockBayId, d.YardDockBay != null ? d.YardDockBay.BayNumber : string.Empty,
                d.AssignmentOrderId, d.UnitEconomicNumber, d.TrailerNumber,
                d.ArrivalAtDockUtc, d.OperationsStartUtc, d.OperationsEndUtc,
                d.DepartureFromDockUtc, d.AllowedFreeMinutes, d.TotalMinutesAtDock,
                d.ExcessDemurrageMinutes, d.ColorSemaphore.ToString(), d.DemurrageStatus,
                d.CustomerChargeAmount, d.Justification
            ))
            .ToListAsync(ct);

        return Result<List<DockDemurrageDto>>.Success(list);
    }

    public async Task<Result<EquipmentToolInspectionDto>> CreateEquipmentToolInspectionAsync(RegisterEquipmentToolInspectionPayload payload, CancellationToken ct = default)
    {
        var validation = await _toolValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<EquipmentToolInspectionDto>.Failure(validation.Errors.First().ErrorMessage);
        }

        var companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IYardDockGateControlPolicy>(companyId);

        var entity = new EquipmentToolInspection
        {
            CompanyId = companyId,
            GateAccessLogId = payload.GateAccessLogId,
            UnitEconomicNumber = payload.UnitEconomicNumber.Trim(),
            TrailerNumber = payload.TrailerNumber?.Trim(),
            OperatorName = payload.OperatorName.Trim(),
            InspectionDateUtc = DateTime.UtcNow,
            HasTarpaulins = payload.HasTarpaulins,
            TarpaulinsCount = payload.TarpaulinsCount,
            HasChains = payload.HasChains,
            ChainsCount = payload.ChainsCount,
            HasBinders = payload.HasBinders,
            BindersCount = payload.BindersCount,
            HasExtinguisher = payload.HasExtinguisher,
            HasReflectiveTriangles = payload.HasReflectiveTriangles,
            HasToolkit = payload.HasToolkit,
            InspectionResult = payload.InspectionResult,
            Observations = payload.Observations
        };

        var policyCheck = policy.ValidateToolInspectionForGateExit(entity);
        if (!policyCheck.CanExit)
        {
            return Result<EquipmentToolInspectionDto>.Failure(policyCheck.Message);
        }

        _dbContext.EquipmentToolInspections.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<EquipmentToolInspectionDto>.Success(new EquipmentToolInspectionDto(
            entity.Id, entity.CompanyId, entity.GateAccessLogId, entity.UnitEconomicNumber,
            entity.TrailerNumber, entity.OperatorName, entity.InspectionDateUtc,
            entity.HasTarpaulins, entity.TarpaulinsCount, entity.HasChains, entity.ChainsCount,
            entity.HasBinders, entity.BindersCount, entity.HasExtinguisher, entity.HasReflectiveTriangles,
            entity.HasToolkit, entity.InspectionResult.ToString(), entity.Observations
        ));
    }

    public async Task<Result<List<EquipmentToolInspectionDto>>> GetEquipmentToolInspectionsAsync(string? unitEconomicNumber = null, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _dbContext.EquipmentToolInspections
            .Where(e => e.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitEconomicNumber))
        {
            query = query.Where(e => e.UnitEconomicNumber == unitEconomicNumber.Trim());
        }

        var list = await query
            .OrderByDescending(e => e.InspectionDateUtc)
            .Select(e => new EquipmentToolInspectionDto(
                e.Id, e.CompanyId, e.GateAccessLogId, e.UnitEconomicNumber,
                e.TrailerNumber, e.OperatorName, e.InspectionDateUtc,
                e.HasTarpaulins, e.TarpaulinsCount, e.HasChains, e.ChainsCount,
                e.HasBinders, e.BindersCount, e.HasExtinguisher, e.HasReflectiveTriangles,
                e.HasToolkit, e.InspectionResult.ToString(), e.Observations
            ))
            .ToListAsync(ct);

        return Result<List<EquipmentToolInspectionDto>>.Success(list);
    }
}
