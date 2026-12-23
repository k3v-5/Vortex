using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialMachineryWeighingService
{
    public async Task<Result<IndustrialMachineryUnitDto>> CreateMachineryUnitAsync(RegisterMachineryUnitRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.IndustrialMachineryUnits
            .AnyAsync(u => u.EconomicNumber == request.EconomicNumber && u.CompanyId == CurrentCompanyId, cancellationToken);

        if (existing)
            return Result<IndustrialMachineryUnitDto>.Failure($"La maquinaria con número económico '{request.EconomicNumber}' ya existe.");

        var unit = new IndustrialMachineryUnit
        {
            CompanyId = CurrentCompanyId,
            EconomicNumber = request.EconomicNumber,
            MachineryType = request.MachineryType,
            Brand = request.Brand,
            Model = request.Model,
            ModelYear = request.ModelYear,
            SerialVinNumber = request.SerialVinNumber,
            CurrentHourMeter = request.CurrentHourMeter,
            OperatingCapacityTons = request.OperatingCapacityTons,
            AssignedBaseLocation = request.AssignedBaseLocation,
            Status = "DISPONIBLE",
            HourlyRentalRate = request.HourlyRentalRate,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.IndustrialMachineryUnits.Add(unit);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<IndustrialMachineryUnitDto>.Success(MapMachineryUnit(unit));
    }

    public async Task<Result<IReadOnlyList<IndustrialMachineryUnitDto>>> GetMachineryUnitsAsync(string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.IndustrialMachineryUnits
            .AsNoTracking()
            .Where(u => u.CompanyId == CurrentCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(u => u.Status == status);

        var list = await query
            .OrderBy(u => u.EconomicNumber)
            .Select(u => MapMachineryUnit(u))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<IndustrialMachineryUnitDto>>.Success(list);
    }

    public async Task<Result<MachineryWorkOrderTaskDto>> LogMachineryTaskAsync(LogMachineryWorkTaskRequest request, CancellationToken cancellationToken = default)
    {
        var unit = await _dbContext.IndustrialMachineryUnits
            .FirstOrDefaultAsync(u => u.Id == request.MachineryUnitId && u.CompanyId == CurrentCompanyId, cancellationToken);

        if (unit == null)
            return Result<MachineryWorkOrderTaskDto>.Failure($"No existe la unidad de maquinaria con ID {request.MachineryUnitId}.");

        decimal hoursWorked = request.FinalHourMeter - request.InitialHourMeter;
        if (hoursWorked <= 0)
            return Result<MachineryWorkOrderTaskDto>.Failure("El horómetro final debe ser superior al horómetro inicial.");

        decimal subtotal = hoursWorked * request.HourlyRate;

        var task = new MachineryWorkOrderTask
        {
            CompanyId = CurrentCompanyId,
            MachineryUnitId = request.MachineryUnitId,
            ShippingOrderId = request.ShippingOrderId,
            TaskCode = request.TaskCode,
            TaskDescription = request.TaskDescription,
            WorkDate = request.WorkDate,
            InitialHourMeter = request.InitialHourMeter,
            FinalHourMeter = request.FinalHourMeter,
            TotalHoursWorked = hoursWorked,
            HourlyRate = request.HourlyRate,
            SubtotalAmount = subtotal,
            OperatorEmployeeId = request.OperatorEmployeeId,
            OperatorName = request.OperatorName,
            Status = "REGISTRADA",
            SupervisorNotes = request.SupervisorNotes,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.MachineryWorkOrderTasks.Add(task);

        if (request.FinalHourMeter > unit.CurrentHourMeter)
        {
            unit.CurrentHourMeter = request.FinalHourMeter;
            unit.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MachineryWorkOrderTaskDto>.Success(MapMachineryTask(task));
    }

    public async Task<Result<IReadOnlyList<MachineryWorkOrderTaskDto>>> GetMachineryTasksAsync(int? machineryUnitId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.MachineryWorkOrderTasks
            .AsNoTracking()
            .Where(t => t.CompanyId == CurrentCompanyId);

        if (machineryUnitId.HasValue && machineryUnitId.Value > 0)
            query = query.Where(t => t.MachineryUnitId == machineryUnitId.Value);

        var list = await query
            .OrderByDescending(t => t.WorkDate)
            .Take(100)
            .Select(t => MapMachineryTask(t))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MachineryWorkOrderTaskDto>>.Success(list);
    }

    private static IndustrialMachineryUnitDto MapMachineryUnit(IndustrialMachineryUnit u) =>
        new(u.Id, u.CompanyId, u.EconomicNumber, u.MachineryType, u.Brand, u.Model, u.ModelYear,
            u.SerialVinNumber, u.CurrentHourMeter, u.OperatingCapacityTons, u.AssignedBaseLocation,
            u.Status, u.HourlyRentalRate, u.Notes, u.CreatedAtUtc);

    private static MachineryWorkOrderTaskDto MapMachineryTask(MachineryWorkOrderTask t) =>
        new(t.Id, t.CompanyId, t.MachineryUnitId, t.ShippingOrderId, t.TaskCode, t.TaskDescription,
            t.WorkDate, t.InitialHourMeter, t.FinalHourMeter, t.TotalHoursWorked, t.HourlyRate,
            t.SubtotalAmount, t.OperatorEmployeeId, t.OperatorName, t.Status, t.SupervisorNotes, t.CreatedAtUtc);
}
