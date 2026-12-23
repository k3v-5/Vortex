using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TelecomMobileDeviceService
{
    public async Task<Result<IReadOnlyList<TelecomAssignmentDto>>> GetAssignmentsAsync(string? status = null, string? search = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TelecomAssignments
            .Include(a => a.MobileDevice)
            .Include(a => a.SimCard)
            .Where(a => !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
            query = query.Where(a => a.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(a => a.AssignmentFolio.ToLower().Contains(s) || a.WorkerFullName.ToLower().Contains(s) || (a.UnitEconomicNumber != null && a.UnitEconomicNumber.ToLower().Contains(s)));
        }

        var list = await query
            .OrderByDescending(a => a.AssignmentDateUtc)
            .Select(a => new TelecomAssignmentDto(
                a.Id,
                a.CompanyId,
                a.AssignmentFolio,
                a.WorkerId,
                a.WorkerFullName,
                a.WorkerJobTitle,
                a.UnitId,
                a.UnitEconomicNumber,
                a.MobileDeviceId,
                a.MobileDevice != null ? a.MobileDevice.Imei : string.Empty,
                a.MobileDevice != null ? a.MobileDevice.Model : string.Empty,
                a.SimCardId,
                a.SimCard != null ? a.SimCard.PhoneNumber : string.Empty,
                a.AssignmentDateUtc,
                a.ReturnDateUtc,
                a.IsAssignedToThirdParty,
                a.ThirdPartySpecification,
                a.ResponsiveAgreementSignedSha256,
                a.IncludesVehicleCharger,
                a.IncludesHeavyDutyCase,
                a.IncludesScreenProtector,
                a.Status,
                a.ReturnConditionNotes
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomAssignmentDto>>.Success(list);
    }

    public async Task<Result<TelecomAssignmentDto>> AssignTerminalAsync(AssignTelecomTerminalPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var val = await _assignValidator.ValidateAsync(payload, cancellationToken);
        if (!val.IsValid)
            return Result<TelecomAssignmentDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var device = await _context.TelecomMobileDevices.FirstOrDefaultAsync(d => d.Id == payload.MobileDeviceId && !d.IsDeleted, cancellationToken);
        if (device == null)
            return Result<TelecomAssignmentDto>.Failure("Dispositivo móvil no encontrado.");

        if (device.Status != TelecomDeviceStatus.InStock)
            return Result<TelecomAssignmentDto>.Failure($"El dispositivo {device.Imei} no está en stock (Estado actual: {device.Status}).");

        var sim = await _context.TelecomSimCards.FirstOrDefaultAsync(s => s.Id == payload.SimCardId && !s.IsDeleted, cancellationToken);
        if (sim == null)
            return Result<TelecomAssignmentDto>.Failure("Tarjeta SIM no encontrada.");

        var policy = _policyProvider.GetPolicy<ITelecomAndMobileDevicePolicy>(CurrentCompanyId);

        var assignment = new TelecomAssignment
        {
            CompanyId = CurrentCompanyId,
            AssignmentFolio = $"ASG-TEL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}",
            WorkerId = payload.WorkerId,
            WorkerFullName = payload.WorkerFullName,
            WorkerJobTitle = payload.WorkerJobTitle,
            UnitId = payload.UnitId,
            UnitEconomicNumber = payload.UnitEconomicNumber,
            MobileDeviceId = payload.MobileDeviceId,
            SimCardId = payload.SimCardId,
            AssignmentDateUtc = DateTime.UtcNow,
            IsAssignedToThirdParty = payload.IsAssignedToThirdParty,
            ThirdPartySpecification = payload.ThirdPartySpecification,
            ResponsiveAgreementSignedSha256 = payload.ResponsiveAgreementSignedSha256,
            IncludesVehicleCharger = payload.IncludesVehicleCharger,
            IncludesHeavyDutyCase = payload.IncludesHeavyDutyCase,
            IncludesScreenProtector = payload.IncludesScreenProtector,
            Status = "ACTIVA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        if (!policy.ValidateAssignment(assignment, out var policyError))
            return Result<TelecomAssignmentDto>.Failure(policyError);

        device.Status = TelecomDeviceStatus.Assigned;
        device.UpdatedAtUtc = DateTime.UtcNow;
        device.UpdatedBy = user;

        sim.Status = TelecomSimStatus.Active;
        sim.UpdatedAtUtc = DateTime.UtcNow;
        sim.UpdatedBy = user;

        _context.TelecomAssignments.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomAssignmentDto>.Success(new TelecomAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.AssignmentFolio,
            assignment.WorkerId,
            assignment.WorkerFullName,
            assignment.WorkerJobTitle,
            assignment.UnitId,
            assignment.UnitEconomicNumber,
            assignment.MobileDeviceId,
            device.Imei,
            device.Model,
            assignment.SimCardId,
            sim.PhoneNumber,
            assignment.AssignmentDateUtc,
            assignment.ReturnDateUtc,
            assignment.IsAssignedToThirdParty,
            assignment.ThirdPartySpecification,
            assignment.ResponsiveAgreementSignedSha256,
            assignment.IncludesVehicleCharger,
            assignment.IncludesHeavyDutyCase,
            assignment.IncludesScreenProtector,
            assignment.Status,
            assignment.ReturnConditionNotes
        ));
    }

    public async Task<Result<TelecomAssignmentDto>> ReturnTerminalAsync(ReturnTelecomTerminalPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var val = await _returnValidator.ValidateAsync(payload, cancellationToken);
        if (!val.IsValid)
            return Result<TelecomAssignmentDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var assignment = await _context.TelecomAssignments
            .Include(a => a.MobileDevice)
            .Include(a => a.SimCard)
            .FirstOrDefaultAsync(a => a.Id == payload.AssignmentId && !a.IsDeleted, cancellationToken);

        if (assignment == null)
            return Result<TelecomAssignmentDto>.Failure("Asignación de telefonía no encontrada.");

        if (assignment.Status != "ACTIVA")
            return Result<TelecomAssignmentDto>.Failure($"La asignación no está activa (Estado actual: {assignment.Status}).");

        assignment.Status = "DEVUELTO";
        assignment.ReturnDateUtc = DateTime.UtcNow;
        assignment.ReturnConditionNotes = payload.ReturnConditionNotes;
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = user;

        if (assignment.MobileDevice != null)
        {
            assignment.MobileDevice.Status = payload.DeviceInGoodCondition ? TelecomDeviceStatus.InStock : TelecomDeviceStatus.InRepair;
            assignment.MobileDevice.UpdatedAtUtc = DateTime.UtcNow;
            assignment.MobileDevice.UpdatedBy = user;
        }

        if (assignment.SimCard != null)
        {
            assignment.SimCard.Status = TelecomSimStatus.Available;
            assignment.SimCard.UpdatedAtUtc = DateTime.UtcNow;
            assignment.SimCard.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomAssignmentDto>.Success(new TelecomAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.AssignmentFolio,
            assignment.WorkerId,
            assignment.WorkerFullName,
            assignment.WorkerJobTitle,
            assignment.UnitId,
            assignment.UnitEconomicNumber,
            assignment.MobileDeviceId,
            assignment.MobileDevice != null ? assignment.MobileDevice.Imei : string.Empty,
            assignment.MobileDevice != null ? assignment.MobileDevice.Model : string.Empty,
            assignment.SimCardId,
            assignment.SimCard != null ? assignment.SimCard.PhoneNumber : string.Empty,
            assignment.AssignmentDateUtc,
            assignment.ReturnDateUtc,
            assignment.IsAssignedToThirdParty,
            assignment.ThirdPartySpecification,
            assignment.ResponsiveAgreementSignedSha256,
            assignment.IncludesVehicleCharger,
            assignment.IncludesHeavyDutyCase,
            assignment.IncludesScreenProtector,
            assignment.Status,
            assignment.ReturnConditionNotes
        ));
    }

    public async Task<Result<IReadOnlyList<TelecomBusinessLineDto>>> GetBusinessLinesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _context.TelecomBusinessLines
            .Where(b => !b.IsDeleted)
            .OrderBy(b => b.LineCode)
            .Select(b => new TelecomBusinessLineDto(
                b.Id,
                b.CompanyId,
                b.LineCode,
                b.LineName,
                b.SubLineCode,
                b.SubLineName,
                b.CostCenterCode,
                b.SystemComments,
                b.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomBusinessLineDto>>.Success(list);
    }

    public async Task<Result<TelecomBusinessLineDto>> CreateOrUpdateBusinessLineAsync(CreateOrUpdateTelecomBusinessLinePayload payload, string user, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(payload.LineCode) || string.IsNullOrWhiteSpace(payload.LineName))
            return Result<TelecomBusinessLineDto>.Failure("El código y nombre de línea de negocio son obligatorios.");

        TelecomBusinessLine? bl;
        if (payload.Id.HasValue && payload.Id.Value > 0)
        {
            bl = await _context.TelecomBusinessLines.FirstOrDefaultAsync(b => b.Id == payload.Id.Value && !b.IsDeleted, cancellationToken);
            if (bl == null)
                return Result<TelecomBusinessLineDto>.Failure("Línea de negocio no encontrada.");

            bl.LineCode = payload.LineCode;
            bl.LineName = payload.LineName;
            bl.SubLineCode = payload.SubLineCode;
            bl.SubLineName = payload.SubLineName;
            bl.CostCenterCode = payload.CostCenterCode;
            bl.SystemComments = payload.SystemComments;
            bl.UpdatedAtUtc = DateTime.UtcNow;
            bl.UpdatedBy = user;
        }
        else
        {
            bl = new TelecomBusinessLine
            {
                CompanyId = CurrentCompanyId,
                LineCode = payload.LineCode,
                LineName = payload.LineName,
                SubLineCode = payload.SubLineCode,
                SubLineName = payload.SubLineName,
                CostCenterCode = payload.CostCenterCode,
                SystemComments = payload.SystemComments,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.TelecomBusinessLines.Add(bl);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomBusinessLineDto>.Success(new TelecomBusinessLineDto(
            bl.Id,
            bl.CompanyId,
            bl.LineCode,
            bl.LineName,
            bl.SubLineCode,
            bl.SubLineName,
            bl.CostCenterCode,
            bl.SystemComments,
            bl.IsActive
        ));
    }
}
