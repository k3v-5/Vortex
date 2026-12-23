using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<CargoLashingAssignmentItemDto>>> GetCargoLashingAssignmentsAsync(
        CargoLashingAssignmentFilterDto filter,
        CancellationToken ct = default)
    {
        var companyId = filter.CompanyId ?? (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        var query = _context.CargoLashingAssignmentRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (filter.IdTrabajador.HasValue && filter.IdTrabajador.Value > 0)
        {
            query = query.Where(x => x.WorkerId == filter.IdTrabajador.Value);
        }

        if (filter.FechaIn.HasValue)
        {
            query = query.Where(x => x.LashingDateUtc >= filter.FechaIn.Value);
        }

        if (filter.FechaFin.HasValue)
        {
            query = query.Where(x => x.LashingDateUtc <= filter.FechaFin.Value);
        }

        if (filter.SinAmarre == true)
        {
            query = query.Where(x => x.DiurnoFactor == 0m && x.NocturnoFactor == 0m);
        }

        var list = await query
            .OrderByDescending(x => x.LashingDateUtc)
            .Take(250)
            .ToListAsync(ct);

        var assignmentIds = list.Select(x => x.AssignmentOrderId).Distinct().ToList();
        var assignmentOrders = await _context.AssignmentOrders
            .AsNoTracking()
            .Where(o => assignmentIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, o => o.Folio, ct);

        var workerIds = list.Select(x => x.WorkerId).Distinct().ToList();
        var employees = await _context.Employees
            .AsNoTracking()
            .Where(w => workerIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => !string.IsNullOrEmpty(w.FullName) ? w.FullName : $"{w.FirstName} {w.LastName}".Trim(), ct);

        var dtos = list.Select(x =>
        {
            assignmentOrders.TryGetValue(x.AssignmentOrderId, out var folio);
            employees.TryGetValue(x.WorkerId, out var workerName);

            return new CargoLashingAssignmentItemDto(
                Id: x.Id,
                CompanyId: x.CompanyId,
                AssignmentOrderId: x.AssignmentOrderId,
                AssignmentFolio: folio ?? $"VIAJE-{x.AssignmentOrderId}",
                WorkerId: x.WorkerId,
                WorkerName: workerName ?? $"Trabajador #{x.WorkerId}",
                LashingDateUtc: x.LashingDateUtc,
                LashingType: x.LashingType,
                DiurnoFactor: x.DiurnoFactor,
                NocturnoFactor: x.NocturnoFactor,
                HasMealAllowance: x.HasMealAllowance,
                IsForeignTrip: x.IsForeignTrip,
                IsHolidayTrip: x.IsHolidayTrip,
                Status: x.Status
            );
        }).ToList();

        return Result<IReadOnlyList<CargoLashingAssignmentItemDto>>.Success(dtos);
    }

    public async Task<Result<CargoLashingAssignmentItemDto>> SaveCargoLashingAssignmentAsync(
        SaveCargoLashingAssignmentRequest request,
        string username,
        CancellationToken ct = default)
    {
        if (request.FechaAmarre == default)
        {
            return Result<CargoLashingAssignmentItemDto>.Failure("Fecha de amarre es requerida.");
        }

        var entity = await _context.CargoLashingAssignmentRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId &&
                                      x.AssignmentOrderId == request.AssignmentOrderId &&
                                      x.WorkerId == request.WorkerId &&
                                      !x.IsDeleted, ct);

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        if (entity == null)
        {
            entity = new CargoLashingAssignmentRecord
            {
                CompanyId = request.CompanyId,
                AssignmentOrderId = request.AssignmentOrderId,
                WorkerId = request.WorkerId,
                LashingDateUtc = request.FechaAmarre,
                LashingType = request.Tipo,
                DiurnoFactor = request.Tipo == "Nocturno" ? 0m : request.Diurno,
                NocturnoFactor = request.Tipo == "Diurno" ? 0m : request.Nocturno,
                HasMealAllowance = request.Cena,
                IsForeignTrip = request.Foraneo,
                IsHolidayTrip = request.Festivo,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = user
            };
            _context.CargoLashingAssignmentRecords.Add(entity);
        }
        else
        {
            entity.LashingType = request.Tipo;
            entity.LashingDateUtc = request.FechaAmarre;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = user;

            switch (request.Tipo)
            {
                case "Diurno":
                    entity.DiurnoFactor = request.Diurno;
                    entity.NocturnoFactor = 0m;
                    break;
                case "Nocturno":
                    entity.NocturnoFactor = request.Nocturno;
                    entity.DiurnoFactor = 0m;
                    break;
                case "Cena":
                    entity.HasMealAllowance = request.Cena;
                    break;
                case "Foraneo":
                    entity.IsForeignTrip = request.Foraneo;
                    break;
                case "Festivo":
                    entity.IsHolidayTrip = request.Festivo;
                    break;
                default:
                    entity.DiurnoFactor = request.Diurno;
                    entity.NocturnoFactor = request.Nocturno;
                    entity.HasMealAllowance = request.Cena;
                    entity.IsForeignTrip = request.Foraneo;
                    entity.IsHolidayTrip = request.Festivo;
                    break;
            }
        }

        await _context.SaveChangesAsync(ct);

        var assignment = await _context.AssignmentOrders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == entity.AssignmentOrderId, ct);
        var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(w => w.Id == entity.WorkerId, ct);

        var dto = new CargoLashingAssignmentItemDto(
            Id: entity.Id,
            CompanyId: entity.CompanyId,
            AssignmentOrderId: entity.AssignmentOrderId,
            AssignmentFolio: assignment?.Folio ?? $"VIAJE-{entity.AssignmentOrderId}",
            WorkerId: entity.WorkerId,
            WorkerName: employee != null ? (!string.IsNullOrEmpty(employee.FullName) ? employee.FullName : $"{employee.FirstName} {employee.LastName}".Trim()) : $"Trabajador #{entity.WorkerId}",
            LashingDateUtc: entity.LashingDateUtc,
            LashingType: entity.LashingType,
            DiurnoFactor: entity.DiurnoFactor,
            NocturnoFactor: entity.NocturnoFactor,
            HasMealAllowance: entity.HasMealAllowance,
            IsForeignTrip: entity.IsForeignTrip,
            IsHolidayTrip: entity.IsHolidayTrip,
            Status: entity.Status
        );

        return Result<CargoLashingAssignmentItemDto>.Success(dto);
    }

    public async Task<Result<bool>> DeleteCargoLashingAssignmentAsync(
        int assignmentOrderId,
        int workerId,
        string username,
        CancellationToken ct = default)
    {
        var records = await _context.CargoLashingAssignmentRecords
            .Where(x => x.AssignmentOrderId == assignmentOrderId && x.WorkerId == workerId && !x.IsDeleted)
            .ToListAsync(ct);

        if (!records.Any())
        {
            return Result<bool>.Failure("No se encontró asignación de amarre para eliminar.");
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        foreach (var record in records)
        {
            record.IsDeleted = true;
            record.Status = "ELIMINADO";
            record.DeletedAtUtc = now;
            record.DeletedBy = user;
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
