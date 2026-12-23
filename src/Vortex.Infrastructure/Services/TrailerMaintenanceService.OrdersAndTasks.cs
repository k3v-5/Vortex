using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class TrailerMaintenanceService
{
	public async Task<List<EquipmentMaintenanceOrderDto>> GetMaintenanceOrdersAsync(int? equipmentId = null, MaintenanceOrderStatus? status = null, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<EquipmentMaintenanceOrder> query = _dbContext.EquipmentMaintenanceOrders.AsNoTracking().AsQueryable();
		if (equipmentId.HasValue)
		{
			query = query.Where((EquipmentMaintenanceOrder o) => o.EquipmentId == ((int?)equipmentId).Value);
		}
		if (status.HasValue)
		{
			query = query.Where((EquipmentMaintenanceOrder o) => (int)o.Status == (int)((MaintenanceOrderStatus?)status).Value);
		}
		List<EquipmentMaintenanceOrder> orders = await query.OrderByDescending((EquipmentMaintenanceOrder o) => o.ScheduledDateUtc).ToListAsync(ct);
		List<int> orderIds = orders.Select((EquipmentMaintenanceOrder o) => o.Id).ToList();
		List<MaintenanceTaskItem> allTasks = await (from t in _dbContext.MaintenanceTaskItems.AsNoTracking()
			where orderIds.Contains(t.MaintenanceOrderId)
			select t).ToListAsync(ct);
		return orders.Select((EquipmentMaintenanceOrder o) =>
		{
			List<MaintenanceTaskItemDto> tasks = allTasks.Where((MaintenanceTaskItem t) => t.MaintenanceOrderId == o.Id).Select(MapTaskDto).ToList();
			return MapOrderDto(o, tasks);
		}).ToList();
	}

	public async Task<EquipmentMaintenanceOrderDto?> GetMaintenanceOrderByIdAsync(int id, CancellationToken ct = default(CancellationToken))
	{
		EquipmentMaintenanceOrder? order = await _dbContext.EquipmentMaintenanceOrders.AsNoTracking().FirstOrDefaultAsync((EquipmentMaintenanceOrder o) => o.Id == id, ct);
		if (order == null)
		{
			return null;
		}
		return MapOrderDto(tasks: await (from t in _dbContext.MaintenanceTaskItems.AsNoTracking()
			where t.MaintenanceOrderId == order.Id
			select MapTaskDto(t)).ToListAsync(ct), o: order);
	}

	public async Task<EquipmentMaintenanceOrderDto> CreateMaintenanceOrderAsync(CreateEquipmentMaintenanceOrderRequest request, CancellationToken ct = default(CancellationToken))
	{
		TowingEquipment equipment = (await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == request.EquipmentId, ct)) ?? throw new KeyNotFoundException($"Equipo {request.EquipmentId} no encontrado.");
		string yearMonth = DateTime.UtcNow.ToString("yyyyMM");
		int countThisMonth = await _dbContext.EquipmentMaintenanceOrders.CountAsync((EquipmentMaintenanceOrder o) => o.Folio.StartsWith($"MTO-REM-{yearMonth}"), ct);
		string folio = $"MTO-REM-{yearMonth}-{countThisMonth + 1:D4}";
		EquipmentMaintenanceOrder order = new EquipmentMaintenanceOrder
		{
			CompanyId = CurrentCompanyId,
			Folio = folio,
			EquipmentId = equipment.Id,
			EquipmentCode = equipment.EquipmentCode,
			EquipmentType = equipment.EquipmentType,
			OrderType = request.OrderType,
			Priority = request.Priority,
			WorkshopType = request.WorkshopType,
			WorkshopLocation = request.WorkshopLocation.Trim(),
			ExternalVendorId = request.ExternalVendorId,
			ExternalVendorName = request.ExternalVendorName,
			OdometerKmAtService = request.OdometerKmAtService,
			ReeferEngineHoursAtService = request.ReeferEngineHoursAtService,
			ScheduledDateUtc = request.ScheduledDateUtc,
			ServiceStartDateUtc = DateTime.UtcNow,
			PromisedDeliveryDateUtc = request.PromisedDeliveryDateUtc,
			EstimatedCostMxn = request.EstimatedCostMxn,
			ReportedDefectDescription = request.ReportedDefectDescription.Trim(),
			AssignedTechnicianName = request.AssignedTechnicianName.Trim(),
			SupervisorApprovedBy = request.SupervisorApprovedBy.Trim(),
			Status = MaintenanceOrderStatus.InProgressWorkshop,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = "SYSTEM"
		};
		equipment.Status = TowingEquipmentStatus.InMaintenanceWorkshop;
		equipment.IsAvailableForDispatch = false;
		_dbContext.EquipmentMaintenanceOrders.Add(order);
		await _dbContext.SaveChangesAsync(ct);
		_logger.LogInformation("Creada orden de mantenimiento {Folio} para equipo {Equipment}", order.Folio, equipment.EquipmentCode);
		return MapOrderDto(order, new List<MaintenanceTaskItemDto>());
	}

	public async Task<EquipmentMaintenanceOrderDto> UpdateOrderStatusAsync(UpdateEquipmentMaintenanceOrderStatusRequest request, CancellationToken ct = default(CancellationToken))
	{
		EquipmentMaintenanceOrder order = (await _dbContext.EquipmentMaintenanceOrders.FirstOrDefaultAsync((EquipmentMaintenanceOrder o) => o.Id == request.OrderId, ct)) ?? throw new KeyNotFoundException($"Orden con ID {request.OrderId} no encontrada.");
		order.Status = request.NewStatus;
		order.WorkPerformedSummary = request.WorkPerformedSummary.Trim();
		order.ActualLaborCostMxn = request.ActualLaborCostMxn;
		order.ActualSparePartsCostMxn = request.ActualSparePartsCostMxn;
		order.ActualTiresCostMxn = request.ActualTiresCostMxn;
		order.TotalActualCostMxn = request.ActualLaborCostMxn + request.ActualSparePartsCostMxn + request.ActualTiresCostMxn;
		order.ExternalInvoiceNumber = request.ExternalInvoiceNumber;
		order.UpdatedAtUtc = DateTime.UtcNow;
		order.UpdatedBy = "SYSTEM";
		if (request.NewStatus == MaintenanceOrderStatus.CompletedQualityCheck || request.NewStatus == MaintenanceOrderStatus.ClosedBilled)
		{
			order.ServiceCompletionDateUtc = DateTime.UtcNow;
		}
		await _dbContext.SaveChangesAsync(ct);
		return MapOrderDto(order, null);
	}

	public async Task<EquipmentMaintenanceOrderDto> CertifyAndCloseOrderAsync(int orderId, string authorizer, CancellationToken ct = default(CancellationToken))
	{
		EquipmentMaintenanceOrder order = (await _dbContext.EquipmentMaintenanceOrders.FirstOrDefaultAsync((EquipmentMaintenanceOrder o) => o.Id == orderId, ct)) ?? throw new KeyNotFoundException($"Orden con ID {orderId} no encontrada.");
		TowingEquipment equipment = (await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == order.EquipmentId, ct)) ?? throw new KeyNotFoundException($"Equipo {order.EquipmentId} no encontrado.");
		ITrailerMaintenancePolicy policy = CurrentPolicy;
		order.Status = MaintenanceOrderStatus.ClosedBilled;
		order.ServiceCompletionDateUtc = DateTime.UtcNow;
		order.SupervisorApprovedBy = authorizer.Trim();
		order.CertificationDigitalSealSha256 = policy.GenerateMaintenanceCertificationSeal(equipment, order, authorizer);
		order.UpdatedAtUtc = DateTime.UtcNow;
		order.UpdatedBy = authorizer;
		equipment.Status = TowingEquipmentStatus.ActiveAvailable;
		equipment.IsAvailableForDispatch = true;
		equipment.LastMaintenanceDateUtc = DateTime.UtcNow;
		equipment.NextScheduledMaintenanceKm = equipment.CurrentKilometers + policy.PreventiveMaintenanceIntervalKm;
		if (equipment.HasReeferUnit)
		{
			equipment.NextScheduledReeferServiceHours = equipment.ReeferEngineHours + policy.ReeferServiceIntervalHours;
			if (order.OrderType == MaintenanceOrderType.ReeferCalibration)
			{
				equipment.LastReeferCalibrationDateUtc = DateTime.UtcNow;
			}
		}
		equipment.SecurityDigitalSealSha256 = order.CertificationDigitalSealSha256;
		await _dbContext.SaveChangesAsync(ct);
		_logger.LogInformation("Orden {Folio} certificada y cerrada exitosamente con sello {Seal}", order.Folio, order.CertificationDigitalSealSha256);
		return MapOrderDto(order, null);
	}

	public async Task<List<MaintenanceTaskItemDto>> GetTasksByOrderIdAsync(int orderId, CancellationToken ct = default(CancellationToken))
	{
		return await (from t in _dbContext.MaintenanceTaskItems.AsNoTracking()
			where t.MaintenanceOrderId == orderId
			orderby t.Id
			select MapTaskDto(t)).ToListAsync(ct);
	}

	public async Task<MaintenanceTaskItemDto> AddTaskItemAsync(CreateMaintenanceTaskItemRequest request, CancellationToken ct = default(CancellationToken))
	{
		MaintenanceTaskItem task = new MaintenanceTaskItem
		{
			CompanyId = CurrentCompanyId,
			MaintenanceOrderId = request.MaintenanceOrderId,
			TaskCode = request.TaskCode.Trim().ToUpper(),
			TaskName = request.TaskName.Trim(),
			TaskCategory = request.TaskCategory.Trim(),
			IsPreventive = request.IsPreventive,
			StandardLaborMinutes = request.StandardLaborMinutes,
			ActualLaborMinutes = request.ActualLaborMinutes,
			CostLaborMxn = request.CostLaborMxn,
			CostPartsMxn = request.CostPartsMxn,
			IsCompleted = false,
			TechnicianNotes = request.TechnicianNotes.Trim(),
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = "SYSTEM"
		};
		_dbContext.MaintenanceTaskItems.Add(task);
		await _dbContext.SaveChangesAsync(ct);
		return MapTaskDto(task);
	}

	public async Task<bool> CompleteTaskItemAsync(int taskId, string notes, CancellationToken ct = default(CancellationToken))
	{
		MaintenanceTaskItem? task = await _dbContext.MaintenanceTaskItems.FirstOrDefaultAsync((MaintenanceTaskItem t) => t.Id == taskId, ct);
		if (task == null)
		{
			return false;
		}
		task.IsCompleted = true;
		task.TechnicianNotes = (string.IsNullOrWhiteSpace(task.TechnicianNotes) ? notes.Trim() : (task.TechnicianNotes + " | " + notes.Trim()));
		task.UpdatedAtUtc = DateTime.UtcNow;
		task.UpdatedBy = "SYSTEM";
		await _dbContext.SaveChangesAsync(ct);
		return true;
	}

	private static EquipmentMaintenanceOrderDto MapOrderDto(EquipmentMaintenanceOrder o, List<MaintenanceTaskItemDto>? tasks)
	{
		return new EquipmentMaintenanceOrderDto(o.Id, o.CompanyId, o.Folio, o.EquipmentId, o.EquipmentCode, o.EquipmentType, o.OrderType, o.Priority, o.WorkshopType, o.WorkshopLocation, o.ExternalVendorId, o.ExternalVendorName, o.ExternalInvoiceNumber, o.OdometerKmAtService, o.ReeferEngineHoursAtService, o.ScheduledDateUtc, o.ServiceStartDateUtc, o.ServiceCompletionDateUtc, o.PromisedDeliveryDateUtc, o.EstimatedCostMxn, o.ActualLaborCostMxn, o.ActualSparePartsCostMxn, o.ActualTiresCostMxn, o.TotalActualCostMxn, o.ReportedDefectDescription, o.WorkPerformedSummary, o.AssignedTechnicianName, o.SupervisorApprovedBy, o.Status, o.CertificationDigitalSealSha256, o.CreatedAtUtc, tasks);
	}

	private static MaintenanceTaskItemDto MapTaskDto(MaintenanceTaskItem t)
	{
		return new MaintenanceTaskItemDto(t.Id, t.CompanyId, t.MaintenanceOrderId, t.TaskCode, t.TaskName, t.TaskCategory, t.IsPreventive, t.StandardLaborMinutes, t.ActualLaborMinutes, t.CostLaborMxn, t.CostPartsMxn, t.IsCompleted, t.TechnicianNotes, t.CreatedAtUtc);
	}
}
