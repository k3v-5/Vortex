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

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public async Task<PagedResult<PhysicalInspectionRecordDto>> GetPhysicalInspectionsAsync(int companyId, int? yardId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.PhysicalInspectionRecords.Include(p => p.Items).Where(p => p.CompanyId == companyId);
        if (yardId.HasValue && yardId.Value > 0)
            query = query.Where(p => p.YardLocationId == yardId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.InspectionDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => MapToInspectionDto(p))
            .ToListAsync(ct);

        return PagedResult<PhysicalInspectionRecordDto>.Create(items, total, pageNumber, pageSize);
    }

    public async Task<Result<PhysicalInspectionRecordDto>> GetPhysicalInspectionByIdAsync(int id, CancellationToken ct = default)
    {
        var inspection = await _context.PhysicalInspectionRecords.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == id, ct);
        if (inspection == null)
            return Result<PhysicalInspectionRecordDto>.Failure($"Inspección con ID {id} no encontrada.");

        return Result<PhysicalInspectionRecordDto>.Success(MapToInspectionDto(inspection));
    }

    public async Task<Result<PhysicalInspectionRecordDto>> CreatePhysicalInspectionAsync(CreatePhysicalInspectionRequest request, CancellationToken ct = default)
    {
        var count = await _context.PhysicalInspectionRecords.CountAsync(p => p.YardLocationId == request.YardLocationId, ct);
        var folio = $"INSP-068-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D3}";

        var domainItems = request.Items.Select(item => new PhysicalInspectionItem
        {
            CompanyId = request.CompanyId,
            Category = item.Category,
            PointDescription = item.PointDescription,
            IsCritical = item.IsCritical,
            Passed = item.Passed,
            ObservedValue = item.ObservedValue,
            DefectSeverity = item.DefectSeverity,
            CorrectiveAction = item.CorrectiveAction
        }).ToList();

        var policy = _policyProvider.GetPolicy<IYardAndGatePolicy>(request.CompanyId);
        var eval = policy.EvaluateNom068Inspection(domainItems);

        var record = new PhysicalInspectionRecord
        {
            CompanyId = request.CompanyId,
            YardLocationId = request.YardLocationId,
            Folio = folio,
            InspectionDateUtc = DateTime.UtcNow,
            TractorCode = request.TractorCode,
            TrailerCode = request.TrailerCode,
            DriverName = request.DriverName,
            InspectorName = request.InspectorName,
            Odometer = request.Odometer,
            TotalPointsInspected = eval.TotalPoints,
            PassedPoints = eval.PassedPoints,
            FailedPoints = eval.FailedPoints,
            HasCriticalFailures = eval.HasCriticalDefects,
            ResultStatus = eval.ResultStatus,
            PassedNom068 = eval.Passed,
            Remarks = request.Remarks,
            Items = domainItems
        };

        _context.PhysicalInspectionRecords.Add(record);
        await _context.SaveChangesAsync(ct);

        return Result<PhysicalInspectionRecordDto>.Success(MapToInspectionDto(record));
    }

    public async Task<PagedResult<CtpatInspectionRecordDto>> GetCtpatInspectionsAsync(int companyId, int? yardId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.CtpatInspectionRecords.Include(c => c.Points).Where(c => c.CompanyId == companyId);
        if (yardId.HasValue && yardId.Value > 0)
            query = query.Where(c => c.YardLocationId == yardId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(c => c.InspectionDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => MapToCtpatDto(c))
            .ToListAsync(ct);

        return PagedResult<CtpatInspectionRecordDto>.Create(items, total, pageNumber, pageSize);
    }

    public async Task<Result<CtpatInspectionRecordDto>> GetCtpatInspectionByIdAsync(int id, CancellationToken ct = default)
    {
        var record = await _context.CtpatInspectionRecords.Include(c => c.Points).FirstOrDefaultAsync(c => c.Id == id, ct);
        if (record == null)
            return Result<CtpatInspectionRecordDto>.Failure($"Inspección Seguridad con ID {id} no encontrada.");

        return Result<CtpatInspectionRecordDto>.Success(MapToCtpatDto(record));
    }

    public async Task<Result<CtpatInspectionRecordDto>> CreateCtpatInspectionAsync(CreateCtpatInspectionRequest request, CancellationToken ct = default)
    {
        var count = await _context.CtpatInspectionRecords.CountAsync(c => c.YardLocationId == request.YardLocationId, ct);
        var folio = $"VTXSEC-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D3}";

        var domainPoints = request.Points.Select(p => new CtpatInspectionPoint
        {
            CompanyId = request.CompanyId,
            PointNumber = p.PointNumber,
            SectionName = p.SectionName,
            InspectionCriteria = p.InspectionCriteria,
            IsCompliant = p.IsCompliant,
            AnomalyDescription = p.AnomalyDescription
        }).ToList();

        var policy = _policyProvider.GetPolicy<IYardAndGatePolicy>(request.CompanyId);
        var eval = policy.EvaluateCtpatInspection(domainPoints, request.VvttMethodVerified, request.SealNumberIso17712);

        var record = new CtpatInspectionRecord
        {
            CompanyId = request.CompanyId,
            YardLocationId = request.YardLocationId,
            Folio = folio,
            InspectionDateUtc = DateTime.UtcNow,
            TractorCode = request.TractorCode,
            TrailerOrContainerCode = request.TrailerOrContainerCode,
            ContainerType = request.ContainerType,
            SealNumberIso17712 = request.SealNumberIso17712,
            VvttMethodVerified = request.VvttMethodVerified,
            DriverName = request.DriverName,
            DriverB1FastCard = request.DriverB1FastCard,
            InspectorName = request.InspectorName,
            DestinationCity = request.DestinationCity,
            TotalPointsEvaluated = eval.TotalPoints,
            PointsCompliant = eval.CompliantPoints,
            HasAnomaliesOrTampering = eval.HasTamperingOrAnomalies,
            Status = eval.Status,
            SecurityAlertDispatched = eval.SecurityAlertRequired,
            DigitalSignatureToken = Guid.NewGuid().ToString("N")[..16].ToUpperInvariant(),
            Points = domainPoints
        };

        _context.CtpatInspectionRecords.Add(record);
        await _context.SaveChangesAsync(ct);

        return Result<CtpatInspectionRecordDto>.Success(MapToCtpatDto(record));
    }

    public async Task<PagedResult<YardMovementDto>> GetYardMovementsAsync(int companyId, int? yardId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.YardMovements.Include(m => m.YardLocation).Where(m => m.CompanyId == companyId);
        if (yardId.HasValue && yardId.Value > 0)
            query = query.Where(m => m.YardLocationId == yardId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(m => m.RequestedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(m => MapToMovementDto(m))
            .ToListAsync(ct);

        return PagedResult<YardMovementDto>.Create(items, total, pageNumber, pageSize);
    }

    public async Task<Result<YardMovementDto>> CreateYardMovementAsync(CreateYardMovementRequest request, CancellationToken ct = default)
    {
        var yard = await _context.YardLocations.FindAsync(new object[] { request.YardLocationId }, ct);
        if (yard == null)
            return Result<YardMovementDto>.Failure($"Patio con ID {request.YardLocationId} no encontrado.");

        var count = await _context.YardMovements.CountAsync(m => m.YardLocationId == request.YardLocationId, ct);
        var folio = $"MOV-PAT-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D3}";

        var movement = new YardMovement
        {
            CompanyId = request.CompanyId,
            YardLocationId = request.YardLocationId,
            YardLocation = yard,
            Folio = folio,
            TrailerOrContainerCode = request.TrailerOrContainerCode,
            OriginSpot = request.OriginSpot,
            DestinationSpot = request.DestinationSpot,
            HostlerUnitCode = request.HostlerUnitCode,
            HostlerDriverName = request.HostlerDriverName,
            MovementType = request.MovementType,
            Priority = request.Priority,
            Notes = request.Notes,
            Status = "PROGRAMADO",
            RequestedAtUtc = DateTime.UtcNow
        };

        _context.YardMovements.Add(movement);
        await _context.SaveChangesAsync(ct);

        return Result<YardMovementDto>.Success(MapToMovementDto(movement));
    }

    public async Task<Result<YardMovementDto>> UpdateYardMovementStatusAsync(int movementId, string newStatus, CancellationToken ct = default)
    {
        var movement = await _context.YardMovements.Include(m => m.YardLocation).FirstOrDefaultAsync(m => m.Id == movementId, ct);
        if (movement == null)
            return Result<YardMovementDto>.Failure($"Maniobra de patio con ID {movementId} no encontrada.");

        movement.Status = newStatus;
        if (newStatus == "EN_CURSO" && !movement.StartedAtUtc.HasValue)
            movement.StartedAtUtc = DateTime.UtcNow;
        else if (newStatus == "COMPLETADO")
            movement.CompletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<YardMovementDto>.Success(MapToMovementDto(movement));
    }

    private static PhysicalInspectionRecordDto MapToInspectionDto(PhysicalInspectionRecord p) => new(
        p.Id, p.CompanyId, p.YardLocationId, p.Folio, p.InspectionDateUtc, p.TractorCode, p.TrailerCode,
        p.DriverName, p.InspectorName, p.Odometer ?? 0m, p.TotalPointsInspected, p.PassedPoints, p.FailedPoints,
        p.HasCriticalFailures, p.ResultStatus, p.PassedNom068, p.Remarks, p.AuthorizedBy,
        p.Items.Select(i => new PhysicalInspectionItemDto(i.Id, i.Category, i.PointDescription, i.IsCritical, i.Passed, i.ObservedValue, i.DefectSeverity, i.CorrectiveAction)).ToList());

    private static CtpatInspectionRecordDto MapToCtpatDto(CtpatInspectionRecord c) => new(
        c.Id, c.CompanyId, c.YardLocationId, c.Folio, c.InspectionDateUtc, c.TractorCode, c.TrailerOrContainerCode,
        c.ContainerType ?? string.Empty, c.SealNumberIso17712 ?? string.Empty, c.VvttMethodVerified, c.DriverName,
        c.DriverB1FastCard, c.InspectorName, c.DestinationCity ?? string.Empty, c.TotalPointsEvaluated, c.PointsCompliant,
        c.HasAnomaliesOrTampering, c.Status, c.SecurityAlertDispatched, c.DigitalSignatureToken,
        c.Points.Select(p => new CtpatInspectionPointDto(p.Id, p.PointNumber, p.SectionName, p.InspectionCriteria, p.IsCompliant, p.AnomalyDescription, null)).ToList());

    private static YardMovementDto MapToMovementDto(YardMovement m) => new(
        m.Id, m.CompanyId, m.YardLocationId, m.YardLocation?.Name ?? string.Empty, m.Folio, m.TrailerOrContainerCode,
        m.OriginSpot, m.DestinationSpot, m.HostlerUnitCode, m.HostlerDriverName, m.MovementType,
        m.RequestedAtUtc, m.StartedAtUtc, m.CompletedAtUtc, m.Status, m.Priority, m.Notes);
}
