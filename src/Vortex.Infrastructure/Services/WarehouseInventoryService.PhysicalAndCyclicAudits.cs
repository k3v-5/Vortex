using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
	public async Task<List<PhysicalInventoryAuditDto>> GetPhysicalAuditsAsync(int companyId, int? warehouseStoreId, PhysicalAuditStatus? status, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<PhysicalInventoryAudit> query = from a in _dbContext.PhysicalInventoryAudits.Include((PhysicalInventoryAudit a) => a.Items)
			where a.CompanyId == (long)companyId && !a.IsDeleted
			select a;
		if (warehouseStoreId.HasValue && warehouseStoreId.Value > 0)
		{
			query = query.Where((PhysicalInventoryAudit a) => a.WarehouseStoreId == (long)((int?)warehouseStoreId).Value);
		}
		if (status.HasValue)
		{
			query = query.Where((PhysicalInventoryAudit a) => (int)a.Status == (int)((PhysicalAuditStatus?)status).Value);
		}
		return await (from a in query.OrderByDescending((PhysicalInventoryAudit a) => a.ScheduledDateUtc).Skip((pageNumber - 1) * pageSize).Take(pageSize)
			select new PhysicalInventoryAuditDto(a.Id, a.CompanyId, a.WarehouseStoreId, a.AuditFolio, a.AuditType, a.ScheduledDateUtc, a.AuditorEmployeeName, a.Status, a.TotalSkusAudited, a.DiscrepantItemsCount, a.TotalNetCostAdjustment, a.Notes, a.Items.Select((PhysicalInventoryAuditItem i) => new PhysicalInventoryAuditItemDto(i.Id, i.PhysicalInventoryAuditId, i.ProductCode, i.Description, i.TheoreticalStock, i.CountedPhysicalStock, i.DiscrepancyQuantity, i.UnitCost, i.DiscrepancyCost)).ToList())).ToListAsync(ct);
	}

	public async Task<PhysicalInventoryAuditDto> GetPhysicalAuditByIdAsync(long id, CancellationToken ct = default(CancellationToken))
	{
		PhysicalInventoryAudit? a = await _dbContext.PhysicalInventoryAudits.Include((PhysicalInventoryAudit x) => x.Items).FirstOrDefaultAsync((PhysicalInventoryAudit x) => x.Id == id && !x.IsDeleted, ct);
		if (a == null)
		{
			throw new KeyNotFoundException($"Auditoría física con ID {id} no encontrada.");
		}
		return new PhysicalInventoryAuditDto(a.Id, a.CompanyId, a.WarehouseStoreId, a.AuditFolio, a.AuditType, a.ScheduledDateUtc, a.AuditorEmployeeName, a.Status, a.TotalSkusAudited, a.DiscrepantItemsCount, a.TotalNetCostAdjustment, a.Notes, a.Items.Select((PhysicalInventoryAuditItem i) => new PhysicalInventoryAuditItemDto(i.Id, i.PhysicalInventoryAuditId, i.ProductCode, i.Description, i.TheoreticalStock, i.CountedPhysicalStock, i.DiscrepancyQuantity, i.UnitCost, i.DiscrepancyCost)).ToList());
	}

	public async Task<PhysicalInventoryAuditDto> CreatePhysicalAuditAsync(CreatePhysicalInventoryAuditDto request, CancellationToken ct = default(CancellationToken))
	{
		PhysicalInventoryAudit audit = new PhysicalInventoryAudit
		{
			CompanyId = request.CompanyId,
			WarehouseStoreId = request.WarehouseStoreId,
			AuditFolio = request.AuditFolio.Trim().ToUpperInvariant(),
			AuditType = request.AuditType,
			ScheduledDateUtc = request.ScheduledDateUtc,
			AuditorEmployeeName = request.AuditorEmployeeName,
			Status = PhysicalAuditStatus.Programado,
			Notes = (request.Notes ?? string.Empty),
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.AuditorEmployeeName
		};
		_dbContext.PhysicalInventoryAudits.Add(audit);
		await _dbContext.SaveChangesAsync(ct);
		return new PhysicalInventoryAuditDto(audit.Id, audit.CompanyId, audit.WarehouseStoreId, audit.AuditFolio, audit.AuditType, audit.ScheduledDateUtc, audit.AuditorEmployeeName, audit.Status, 0, 0, 0m, audit.Notes, new List<PhysicalInventoryAuditItemDto>());
	}

	public async Task<PhysicalInventoryAuditDto> ReconcilePhysicalAuditAsync(ReconcilePhysicalAuditDto request, CancellationToken ct = default(CancellationToken))
	{
		PhysicalInventoryAudit? audit = await _dbContext.PhysicalInventoryAudits.Include((PhysicalInventoryAudit a) => a.Items).FirstOrDefaultAsync((PhysicalInventoryAudit a) => a.Id == request.PhysicalInventoryAuditId && !a.IsDeleted, ct);
		if (audit == null)
		{
			throw new KeyNotFoundException($"Auditoría física con ID {request.PhysicalInventoryAuditId} no encontrada.");
		}
		IWarehouseInventoryPolicy policy = _tenantPolicyProvider.GetPolicy<IWarehouseInventoryPolicy>((int)audit.CompanyId);
		int discrepantCount = 0;
		decimal totalAdjustmentCost = 0m;
		_dbContext.PhysicalInventoryAuditItems.RemoveRange(audit.Items);
		audit.Items.Clear();
		foreach (RecordAuditCountItemDto countItem in request.CountedItems)
		{
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == audit.CompanyId && s.WarehouseStoreId == audit.WarehouseStoreId && s.ProductCode == countItem.ProductCode && !s.IsDeleted, ct);
			decimal theoretical = stockItem?.CurrentPhysicalStock ?? 0m;
			decimal unitCost = stockItem?.AverageUnitCost ?? 0m;
			decimal diff = countItem.CountedPhysicalStock - theoretical;
			decimal diffCost = diff * unitCost;
			if (diff != 0m)
			{
				discrepantCount++;
			}
			totalAdjustmentCost += diffCost;
			audit.Items.Add(new PhysicalInventoryAuditItem
			{
				ProductCode = countItem.ProductCode,
				Description = (stockItem?.Description ?? countItem.ProductCode),
				Aisle = (stockItem?.Aisle ?? string.Empty),
				BinLocation = (stockItem?.BinLocation ?? string.Empty),
				TheoreticalStock = theoretical,
				CountedPhysicalStock = countItem.CountedPhysicalStock,
				DiscrepancyQuantity = diff,
				UnitCost = unitCost,
				DiscrepancyCost = diffCost
			});
		}
		policy.ValidatePhysicalAuditReconciliation(totalAdjustmentCost, request.IsAuthorizedBySupervisor);
		foreach (PhysicalInventoryAuditItem auditLine in audit.Items)
		{
			WarehouseStockItem? stockItem2 = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == audit.CompanyId && s.WarehouseStoreId == audit.WarehouseStoreId && s.ProductCode == auditLine.ProductCode && !s.IsDeleted, ct);
			if (stockItem2 != null)
			{
				decimal diff2 = auditLine.DiscrepancyQuantity;
				stockItem2.CurrentPhysicalStock = auditLine.CountedPhysicalStock;
				stockItem2.AvailableStock = auditLine.CountedPhysicalStock - stockItem2.ReservedStock;
				stockItem2.TotalInventoryValue = stockItem2.CurrentPhysicalStock * stockItem2.AverageUnitCost;
				stockItem2.UpdatedAtUtc = DateTime.UtcNow;
				stockItem2.UpdatedBy = request.AuthorizedByUser;
				if (diff2 != 0m)
				{
					InventoryKardexMovement kardex = new InventoryKardexMovement
					{
						CompanyId = audit.CompanyId,
						WarehouseStoreId = audit.WarehouseStoreId,
						ProductCode = auditLine.ProductCode,
						MovementDateUtc = DateTime.UtcNow,
						MovementFolio = audit.AuditFolio,
						MovementType = ((diff2 > 0m) ? KardexMovementType.AjusteFisicoAlta : KardexMovementType.AjusteFisicoBaja),
						QuantityChange = diff2,
						BalanceQuantity = stockItem2.CurrentPhysicalStock,
						UnitCost = stockItem2.AverageUnitCost,
						TotalMovementCost = Math.Abs(diff2 * stockItem2.AverageUnitCost),
						BalanceTotalValue = stockItem2.TotalInventoryValue,
						ReferenceWorkOrderOrInvoice = audit.AuditFolio,
						Notes = "Ajuste por auditoría física " + audit.AuditFolio,
						CreatedBy = request.AuthorizedByUser
					};
					_dbContext.InventoryKardexMovements.Add(kardex);
				}
			}
		}
		audit.Status = PhysicalAuditStatus.ConciliadoAjustado;
		audit.TotalSkusAudited = request.CountedItems.Count;
		audit.DiscrepantItemsCount = discrepantCount;
		audit.TotalNetCostAdjustment = totalAdjustmentCost;
		audit.ReconciledDateUtc = DateTime.UtcNow;
		audit.ReconciledByUserName = request.AuthorizedByUser;
		audit.IsSupervisorApproved = request.IsAuthorizedBySupervisor;
		audit.UpdatedAtUtc = DateTime.UtcNow;
		audit.UpdatedBy = request.AuthorizedByUser;
		await _dbContext.SaveChangesAsync(ct);
		return new PhysicalInventoryAuditDto(audit.Id, audit.CompanyId, audit.WarehouseStoreId, audit.AuditFolio, audit.AuditType, audit.ScheduledDateUtc, audit.AuditorEmployeeName, audit.Status, audit.TotalSkusAudited, audit.DiscrepantItemsCount, audit.TotalNetCostAdjustment, audit.Notes, audit.Items.Select((PhysicalInventoryAuditItem i) => new PhysicalInventoryAuditItemDto(i.Id, i.PhysicalInventoryAuditId, i.ProductCode, i.Description, i.TheoreticalStock, i.CountedPhysicalStock, i.DiscrepancyQuantity, i.UnitCost, i.DiscrepancyCost)).ToList());
	}

	public async Task<Result<IReadOnlyList<WarehouseCyclicAuditSummaryDto>>> GetCyclicAuditsAsync(long companyId, long? warehouseId = null, WarehouseCyclicAuditStatus? status = null, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<WarehouseCyclicAudit> query = _dbContext.WarehouseCyclicAudits.Where((WarehouseCyclicAudit a) => a.CompanyId == companyId && !a.IsDeleted);
		if (warehouseId.HasValue && warehouseId.Value > 0)
		{
			query = query.Where((WarehouseCyclicAudit a) => a.WarehouseId == ((long?)warehouseId).Value);
		}
		if (status.HasValue)
		{
			query = query.Where((WarehouseCyclicAudit a) => (int)a.Status == (int)((WarehouseCyclicAuditStatus?)status).Value);
		}
		return Result<IReadOnlyList<WarehouseCyclicAuditSummaryDto>>.Success(await (from a in query
			orderby a.ScheduledDateUtc descending
			select new WarehouseCyclicAuditSummaryDto(a.Id, a.CompanyId, a.AuditFolio, a.WarehouseId, a.WarehouseCode, a.AbcClassificationFilter, a.ScheduledDateUtc, a.ExecutionDateUtc, a.AuditorEmployeeName, a.SupervisorEmployeeName, a.TotalItemsAudited, a.ItemsWithDiscrepancyCount, a.NetDiscrepancyAmountMxn, a.Status)).ToListAsync(ct));
	}

	public async Task<Result<WarehouseCyclicAuditDetailDto>> GetCyclicAuditByIdAsync(long id, CancellationToken ct = default(CancellationToken))
	{
		WarehouseCyclicAudit? audit = await _dbContext.WarehouseCyclicAudits.Include((WarehouseCyclicAudit a) => a.Lines).FirstOrDefaultAsync((WarehouseCyclicAudit a) => a.Id == id && !a.IsDeleted, ct);
		if (audit == null)
		{
			return Result<WarehouseCyclicAuditDetailDto>.Failure($"Auditoría cíclica ID {id} no encontrada.");
		}
		WarehouseCyclicAuditDetailDto dto = new WarehouseCyclicAuditDetailDto(Lines: audit.Lines.Select((WarehouseCyclicAuditLine l) => new WarehouseCyclicAuditLineDto(l.Id, l.CyclicAuditId, l.AuditFolio, l.ProductId, l.ProductCode, l.ProductName, l.TheoreticalStock, l.CountedPhysicalStock, l.DiscrepancyQuantity, l.UnitCostMxn, l.DiscrepancyAmountMxn, l.DiscrepancyReason, l.StorageBinLocation, l.IsResolved)).ToList(), Id: audit.Id, CompanyId: audit.CompanyId, AuditFolio: audit.AuditFolio, WarehouseId: audit.WarehouseId, WarehouseCode: audit.WarehouseCode, AbcClassificationFilter: audit.AbcClassificationFilter, ScheduledDateUtc: audit.ScheduledDateUtc, ExecutionDateUtc: audit.ExecutionDateUtc, AuditorEmployeeId: audit.AuditorEmployeeId, AuditorEmployeeName: audit.AuditorEmployeeName, SupervisorEmployeeId: audit.SupervisorEmployeeId, SupervisorEmployeeName: audit.SupervisorEmployeeName, TotalItemsAudited: audit.TotalItemsAudited, ItemsWithDiscrepancyCount: audit.ItemsWithDiscrepancyCount, NetDiscrepancyAmountMxn: audit.NetDiscrepancyAmountMxn, Status: audit.Status, SupervisorNotes: audit.SupervisorNotes);
		return Result<WarehouseCyclicAuditDetailDto>.Success(dto);
	}

	public async Task<Result<WarehouseCyclicAuditDetailDto>> ScheduleCyclicAuditAsync(ScheduleCyclicAuditRequest request, CancellationToken ct = default(CancellationToken))
	{
		if (_scheduleAuditValidator != null)
		{
			ValidationResult validation = await _scheduleAuditValidator.ValidateAsync(request, ct);
			if (!validation.IsValid)
			{
				return Result<WarehouseCyclicAuditDetailDto>.Failure(string.Join("; ", validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
			}
		}
		int auditCount = await _dbContext.WarehouseCyclicAudits.CountAsync((WarehouseCyclicAudit a) => a.CompanyId == request.CompanyId, ct);
		string folio = $"AUD-{DateTime.UtcNow:yyyyMMdd}-{auditCount + 1:D4}";
		WarehouseCyclicAudit audit = new WarehouseCyclicAudit
		{
			CompanyId = request.CompanyId,
			AuditFolio = folio,
			WarehouseId = request.WarehouseId,
			WarehouseCode = request.WarehouseCode.Trim().ToUpperInvariant(),
			AbcClassificationFilter = request.AbcClassificationFilter,
			ScheduledDateUtc = request.ScheduledDateUtc,
			AuditorEmployeeId = request.AuditorEmployeeId,
			AuditorEmployeeName = request.AuditorEmployeeName.Trim(),
			Status = WarehouseCyclicAuditStatus.DraftScheduled,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.AuditorEmployeeName
		};
		_dbContext.WarehouseCyclicAudits.Add(audit);
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(request.CompanyId, "WarehouseCyclicAudit", audit.Id, "SCHEDULE_AUDIT", $"Auditoría cíclica {folio} programada en {request.WarehouseCode}.", request.AuditorEmployeeName, ct);
		WarehouseCyclicAuditDetailDto dto = new WarehouseCyclicAuditDetailDto(audit.Id, audit.CompanyId, audit.AuditFolio, audit.WarehouseId, audit.WarehouseCode, audit.AbcClassificationFilter, audit.ScheduledDateUtc, null, audit.AuditorEmployeeId, audit.AuditorEmployeeName, null, string.Empty, 0, 0, 0m, audit.Status, string.Empty, new List<WarehouseCyclicAuditLineDto>());
		return Result<WarehouseCyclicAuditDetailDto>.Success(dto);
	}

	public async Task<Result<WarehouseCyclicAuditDetailDto>> CreateCyclicAuditCountsAsync(RecordCyclicAuditCountsRequest request, CancellationToken ct = default(CancellationToken))
	{
		if (_recordCountsValidator != null)
		{
			ValidationResult validation = await _recordCountsValidator.ValidateAsync(request, ct);
			if (!validation.IsValid)
			{
				return Result<WarehouseCyclicAuditDetailDto>.Failure(string.Join("; ", validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
			}
		}
		WarehouseCyclicAudit? audit = await _dbContext.WarehouseCyclicAudits.Include((WarehouseCyclicAudit a) => a.Lines).FirstOrDefaultAsync((WarehouseCyclicAudit a) => a.Id == request.CyclicAuditId && !a.IsDeleted, ct);
		if (audit == null)
		{
			return Result<WarehouseCyclicAuditDetailDto>.Failure($"Auditoría cíclica ID {request.CyclicAuditId} no encontrada.");
		}
		if (audit.Status == WarehouseCyclicAuditStatus.ReconciledClosed || audit.Status == WarehouseCyclicAuditStatus.Cancelled)
		{
			return Result<WarehouseCyclicAuditDetailDto>.Failure("La auditoría " + audit.AuditFolio + " ya se encuentra cerrada o cancelada.");
		}
		_dbContext.WarehouseCyclicAuditLines.RemoveRange(audit.Lines);
		audit.Lines.Clear();
		int discrepancyCount = 0;
		decimal netDiscrepancyAmount = 0m;
		foreach (CyclicAuditLineInputDto lineInput in request.CountedLines)
		{
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == audit.CompanyId && s.WarehouseStoreId == audit.WarehouseId && (s.ProductId == lineInput.ProductId || s.ProductCode == lineInput.ProductCode) && !s.IsDeleted, ct);
			decimal theoreticalStock = stockItem?.CurrentPhysicalStock ?? 0m;
			decimal unitCost = stockItem?.AverageUnitCost ?? 0m;
			decimal discrepancyQty = lineInput.CountedPhysicalStock - theoreticalStock;
			decimal discrepancyAmt = discrepancyQty * unitCost;
			if (discrepancyQty != 0m)
			{
				discrepancyCount++;
			}
			netDiscrepancyAmount += discrepancyAmt;
			WarehouseCyclicAuditLine line = new WarehouseCyclicAuditLine
			{
				CompanyId = audit.CompanyId,
				CyclicAuditId = audit.Id,
				AuditFolio = audit.AuditFolio,
				ProductId = lineInput.ProductId,
				ProductCode = lineInput.ProductCode,
				ProductName = lineInput.ProductName,
				TheoreticalStock = theoreticalStock,
				CountedPhysicalStock = lineInput.CountedPhysicalStock,
				DiscrepancyQuantity = discrepancyQty,
				UnitCostMxn = unitCost,
				DiscrepancyAmountMxn = discrepancyAmt,
				DiscrepancyReason = (lineInput.DiscrepancyReason ?? string.Empty),
				StorageBinLocation = (lineInput.StorageBinLocation ?? stockItem?.BinLocation ?? string.Empty),
				IsResolved = false,
				CreatedAtUtc = DateTime.UtcNow,
				CreatedBy = request.AuditorEmployeeName
			};
			audit.Lines.Add(line);
		}
		audit.TotalItemsAudited = request.CountedLines.Count;
		audit.ItemsWithDiscrepancyCount = discrepancyCount;
		audit.NetDiscrepancyAmountMxn = netDiscrepancyAmount;
		audit.ExecutionDateUtc = DateTime.UtcNow;
		audit.Status = WarehouseCyclicAuditStatus.UnderSupervisionReview;
		audit.UpdatedAtUtc = DateTime.UtcNow;
		audit.UpdatedBy = request.AuditorEmployeeName;
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(audit.CompanyId, "WarehouseCyclicAudit", audit.Id, "RECORD_COUNTS", $"Conteos físicos registrados para {audit.AuditFolio}. Discrepancias: {discrepancyCount} partidas, Importe: ${netDiscrepancyAmount:N2} MXN.", request.AuditorEmployeeName, ct);
		return await GetCyclicAuditByIdAsync(audit.Id, ct);
	}

	public async Task<Result<WarehouseCyclicAuditDetailDto>> CloseCyclicAuditAsync(CloseCyclicAuditRequest request, CancellationToken ct = default(CancellationToken))
	{
		WarehouseCyclicAudit? audit = await _dbContext.WarehouseCyclicAudits.Include((WarehouseCyclicAudit a) => a.Lines).FirstOrDefaultAsync((WarehouseCyclicAudit a) => a.Id == request.CyclicAuditId && !a.IsDeleted, ct);
		if (audit == null)
		{
			return Result<WarehouseCyclicAuditDetailDto>.Failure($"Auditoría cíclica ID {request.CyclicAuditId} no encontrada.");
		}
		IWarehouseInventoryPolicy policy = _tenantPolicyProvider.GetPolicy<IWarehouseInventoryPolicy>((int)audit.CompanyId);
		var (requiresEscalation, escalationReason) = policy.ValidateCyclicDiscrepancy(audit.NetDiscrepancyAmountMxn, audit.ItemsWithDiscrepancyCount);
		string notes = request.SupervisorNotes ?? string.Empty;
		if (requiresEscalation)
		{
			notes = (string.IsNullOrWhiteSpace(notes) ? ("[ESCALACIÓN DIRECTIVA]: " + escalationReason) : (notes + " | [ESCALACIÓN DIRECTIVA]: " + escalationReason));
		}
		audit.SupervisorEmployeeId = request.SupervisorEmployeeId;
		audit.SupervisorEmployeeName = request.SupervisorEmployeeName;
		audit.SupervisorNotes = notes;
		audit.Status = WarehouseCyclicAuditStatus.ReconciledClosed;
		audit.UpdatedAtUtc = DateTime.UtcNow;
		audit.UpdatedBy = request.SupervisorEmployeeName;
		foreach (WarehouseCyclicAuditLine line in audit.Lines)
		{
			line.IsResolved = true;
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == audit.CompanyId && s.WarehouseStoreId == audit.WarehouseId && (s.ProductId == line.ProductId || s.ProductCode == line.ProductCode) && !s.IsDeleted, ct);
			if (stockItem != null)
			{
				stockItem.CurrentPhysicalStock = line.CountedPhysicalStock;
				stockItem.AvailableStock = Math.Max(0m, line.CountedPhysicalStock - stockItem.ReservedStock);
				stockItem.TotalInventoryValue = stockItem.CurrentPhysicalStock * stockItem.AverageUnitCost;
				stockItem.UpdatedAtUtc = DateTime.UtcNow;
				stockItem.UpdatedBy = request.SupervisorEmployeeName;
			}
		}
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(audit.CompanyId, "WarehouseCyclicAudit", audit.Id, "CLOSE_AUDIT", $"Auditoría {audit.AuditFolio} conciliada y cerrada por {request.SupervisorEmployeeName}. {notes}", request.SupervisorEmployeeName, ct);
		return await GetCyclicAuditByIdAsync(audit.Id, ct);
	}
}
