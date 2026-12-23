using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService : IWarehouseInventoryService
{
	private readonly VortexDbContext _dbContext;
	private readonly ITenantPolicyProvider _tenantPolicyProvider;
	private readonly IValidator<CreateWarehouseRequest>? _createWarehouseValidator;
	private readonly IValidator<CreateOrUpdateStockItemRequest>? _stockItemValidator;
	private readonly IValidator<RegisterExpressIssueRequest>? _expressIssueValidator;
	private readonly IValidator<CreateInterWarehouseTransferRequest>? _transferValidator;
	private readonly IValidator<ScheduleCyclicAuditRequest>? _scheduleAuditValidator;
	private readonly IValidator<RecordCyclicAuditCountsRequest>? _recordCountsValidator;

	public WarehouseInventoryService(
		VortexDbContext dbContext,
		ITenantPolicyProvider tenantPolicyProvider,
		IValidator<CreateWarehouseRequest>? createWarehouseValidator = null,
		IValidator<CreateOrUpdateStockItemRequest>? stockItemValidator = null,
		IValidator<RegisterExpressIssueRequest>? expressIssueValidator = null,
		IValidator<CreateInterWarehouseTransferRequest>? transferValidator = null,
		IValidator<ScheduleCyclicAuditRequest>? scheduleAuditValidator = null,
		IValidator<RecordCyclicAuditCountsRequest>? recordCountsValidator = null)
	{
		_dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
		_tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
		_createWarehouseValidator = createWarehouseValidator;
		_stockItemValidator = stockItemValidator;
		_expressIssueValidator = expressIssueValidator;
		_transferValidator = transferValidator;
		_scheduleAuditValidator = scheduleAuditValidator;
		_recordCountsValidator = recordCountsValidator;
	}

	public async Task<WarehouseDashboardSummaryDto> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default(CancellationToken))
	{
		var stockQuery = _dbContext.WarehouseStockItems
			.AsNoTracking()
			.Where((WarehouseStockItem s) => s.CompanyId == (long)companyId && !s.IsDeleted);

		int totalWarehouses = await _dbContext.WarehouseStores.CountAsync((WarehouseStore w) => w.CompanyId == (long)companyId && !w.IsDeleted, ct);
		int totalSkus = await stockQuery.CountAsync(ct);
		decimal totalValuation = await stockQuery.SumAsync((WarehouseStockItem s) => (decimal?)((s.TotalInventoryValue > 0m) ? s.TotalInventoryValue : (s.CurrentPhysicalStock * s.AverageUnitCost)), ct) ?? 0m;
		int activeAlerts = await stockQuery.CountAsync((WarehouseStockItem s) => s.CurrentPhysicalStock <= s.ReorderPoint, ct);
		return new WarehouseDashboardSummaryDto(totalWarehouses, totalSkus, totalValuation, activeAlerts);
	}

	public async Task<List<WarehouseStoreDto>> GetWarehouseStoresAsync(int companyId, CancellationToken ct = default(CancellationToken))
	{
		return await (from w in _dbContext.WarehouseStores
			where w.CompanyId == (long)companyId && !w.IsDeleted
			orderby w.Code
			select new WarehouseStoreDto(w.Id, w.CompanyId, w.Code, w.Name, w.WarehouseType, w.StreetAddress, w.City, w.State, w.Telephone, w.ManagerEmployeeId, w.ManagerName, w.StorageCapacityM3, w.IsDefault, w.AccountingAccountCode, w.Notes, w.IsActive, w.CreatedAtUtc)).ToListAsync(ct);
	}

	public async Task<WarehouseStoreDto> GetWarehouseStoreByIdAsync(long id, CancellationToken ct = default(CancellationToken))
	{
		WarehouseStore? w = await _dbContext.WarehouseStores.FirstOrDefaultAsync((WarehouseStore x) => x.Id == id && !x.IsDeleted, ct);
		if (w == null)
		{
			throw new KeyNotFoundException($"Almacén con ID {id} no encontrado.");
		}
		return new WarehouseStoreDto(w.Id, w.CompanyId, w.Code, w.Name, w.WarehouseType, w.StreetAddress, w.City, w.State, w.Telephone, w.ManagerEmployeeId, w.ManagerName, w.StorageCapacityM3, w.IsDefault, w.AccountingAccountCode, w.Notes, w.IsActive, w.CreatedAtUtc);
	}

	public async Task<WarehouseStoreDto> CreateWarehouseStoreAsync(CreateWarehouseStoreDto request, CancellationToken ct = default(CancellationToken))
	{
		WarehouseStore store = new WarehouseStore
		{
			CompanyId = request.CompanyId,
			Code = request.Code.Trim().ToUpperInvariant(),
			Name = request.Name.Trim(),
			WarehouseType = request.WarehouseType,
			StreetAddress = request.StreetAddress?.Trim() ?? string.Empty,
			City = request.City?.Trim() ?? string.Empty,
			State = request.State?.Trim() ?? string.Empty,
			Telephone = request.Telephone?.Trim() ?? string.Empty,
			ManagerEmployeeId = request.ManagerEmployeeId,
			ManagerName = request.ManagerName?.Trim() ?? string.Empty,
			StorageCapacityM3 = request.StorageCapacityM3,
			IsDefault = request.IsDefault,
			AccountingAccountCode = request.AccountingAccountCode?.Trim() ?? string.Empty,
			Notes = request.Notes?.Trim() ?? string.Empty,
			IsActive = true,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = "SYSTEM"
		};
		_dbContext.WarehouseStores.Add(store);
		await _dbContext.SaveChangesAsync(ct);
		return new WarehouseStoreDto(store.Id, store.CompanyId, store.Code, store.Name, store.WarehouseType, store.StreetAddress, store.City, store.State, store.Telephone, store.ManagerEmployeeId, store.ManagerName, store.StorageCapacityM3, store.IsDefault, store.AccountingAccountCode, store.Notes, store.IsActive, store.CreatedAtUtc);
	}

	public async Task<Result<WarehouseKpiSummaryDto>> GetKpiSummaryAsync(long companyId, CancellationToken ct = default(CancellationToken))
	{
		int totalWarehouses = await _dbContext.WarehouseMasters.CountAsync((WarehouseMaster w) => w.CompanyId == companyId && !w.IsDeleted, ct);
		List<WarehouseStockItem> stockItems = await _dbContext.WarehouseStockItems.Where((WarehouseStockItem s) => s.CompanyId == companyId && !s.IsDeleted).ToListAsync(ct);
		int totalCatalogedProducts = stockItems.Count;
		decimal totalInventoryValuationMxn = stockItems.Sum((WarehouseStockItem s) => s.CurrentPhysicalStock * s.AverageUnitCost);
		DateTime currentMonthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		int expressIssuesCount = await _dbContext.WarehouseMovementDocuments.CountAsync((WarehouseMovementDocument m) => m.CompanyId == companyId && !m.IsDeleted && (int)m.DocumentType == 2 && m.DocumentDateUtc >= currentMonthStart, ct);
		int inTransitTransfers = await _dbContext.WarehouseMovementDocuments.CountAsync((WarehouseMovementDocument m) => m.CompanyId == companyId && !m.IsDeleted && (int)m.DocumentType == 3 && (int)m.Status == 2, ct);
		int pendingAuditsCount = await _dbContext.WarehouseCyclicAudits.CountAsync((WarehouseCyclicAudit a) => a.CompanyId == companyId && !a.IsDeleted && (int)a.Status != 4 && (int)a.Status != 5, ct);
		decimal totalStockVarianceMxn = (await _dbContext.WarehouseCyclicAudits.Where((WarehouseCyclicAudit a) => a.CompanyId == companyId && !a.IsDeleted && a.ScheduledDateUtc >= currentMonthStart).ToListAsync(ct)).Sum((WarehouseCyclicAudit a) => a.NetDiscrepancyAmountMxn);
		WarehouseKpiSummaryDto dto = new WarehouseKpiSummaryDto(totalWarehouses, totalCatalogedProducts, totalInventoryValuationMxn, expressIssuesCount, inTransitTransfers, pendingAuditsCount, totalStockVarianceMxn);
		return Result<WarehouseKpiSummaryDto>.Success(dto);
	}

	public async Task<Result<IReadOnlyList<WarehouseSummaryDto>>> GetWarehousesAsync(long companyId, bool? activeOnly = null, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<WarehouseMaster> query = _dbContext.WarehouseMasters.Where((WarehouseMaster w) => w.CompanyId == companyId && !w.IsDeleted);
		if (activeOnly.HasValue && activeOnly.Value)
		{
			query = query.Where((WarehouseMaster w) => w.IsActive);
		}
		return Result<IReadOnlyList<WarehouseSummaryDto>>.Success(await (from w in query
			orderby w.WarehouseCode
			select new WarehouseSummaryDto(w.Id, w.CompanyId, w.WarehouseCode, w.Name, w.WarehouseType, w.PhysicalAddress, w.IsActive, w.AllowsNegativeStock, w.RequiresDualSignOffForTransfers, w.ManagerEmployeeName)).ToListAsync(ct));
	}

	public async Task<Result<WarehouseSummaryDto>> GetWarehouseByIdAsync(long id, CancellationToken ct = default(CancellationToken))
	{
		WarehouseMaster? w = await _dbContext.WarehouseMasters.FirstOrDefaultAsync((WarehouseMaster x) => x.Id == id && !x.IsDeleted, ct);
		if (w == null)
		{
			return Result<WarehouseSummaryDto>.Failure($"Almacén con ID {id} no encontrado.");
		}
		WarehouseSummaryDto dto = new WarehouseSummaryDto(w.Id, w.CompanyId, w.WarehouseCode, w.Name, w.WarehouseType, w.PhysicalAddress, w.IsActive, w.AllowsNegativeStock, w.RequiresDualSignOffForTransfers, w.ManagerEmployeeName);
		return Result<WarehouseSummaryDto>.Success(dto);
	}

	public async Task<Result<WarehouseSummaryDto>> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken ct = default(CancellationToken))
	{
		if (_createWarehouseValidator != null)
		{
			ValidationResult validation = await _createWarehouseValidator.ValidateAsync(request, ct);
			if (!validation.IsValid)
			{
				return Result<WarehouseSummaryDto>.Failure(string.Join("; ", validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
			}
		}
		string normalizedCode = request.WarehouseCode.Trim().ToUpperInvariant();
		string normalizedName = request.Name.Trim().ToLowerInvariant();
		if (await _dbContext.WarehouseMasters.AnyAsync((WarehouseMaster w) => w.CompanyId == request.CompanyId && !w.IsDeleted && (w.WarehouseCode == normalizedCode || w.Name.ToLower() == normalizedName), ct))
		{
			return Result<WarehouseSummaryDto>.Failure("El almacen que quiere guardar ya existe, si requiere actualizarlo busque por ID y seleccione para editar.");
		}
		WarehouseMaster warehouse = new WarehouseMaster
		{
			CompanyId = request.CompanyId,
			WarehouseCode = request.WarehouseCode.Trim().ToUpperInvariant(),
			Name = request.Name.Trim(),
			WarehouseType = request.WarehouseType,
			PhysicalAddress = request.PhysicalAddress.Trim(),
			IsActive = true,
			AllowsNegativeStock = request.AllowsNegativeStock,
			RequiresDualSignOffForTransfers = request.RequiresDualSignOffForTransfers,
			ManagerEmployeeId = request.ManagerEmployeeId,
			ManagerEmployeeName = request.ManagerEmployeeName.Trim(),
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = "SYSTEM"
		};
		_dbContext.WarehouseMasters.Add(warehouse);
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(warehouse.CompanyId, "WarehouseMaster", warehouse.Id, "CREATE", $"Almacén {warehouse.WarehouseCode} - {warehouse.Name} registrado.", "SYSTEM", ct);
		WarehouseSummaryDto dto = new WarehouseSummaryDto(warehouse.Id, warehouse.CompanyId, warehouse.WarehouseCode, warehouse.Name, warehouse.WarehouseType, warehouse.PhysicalAddress, warehouse.IsActive, warehouse.AllowsNegativeStock, warehouse.RequiresDualSignOffForTransfers, warehouse.ManagerEmployeeName);
		return Result<WarehouseSummaryDto>.Success(dto);
	}

	public async Task<Result<WarehouseSummaryDto>> UpdateWarehouseAsync(UpdateWarehouseRequest request, CancellationToken ct = default(CancellationToken))
	{
		WarehouseMaster? warehouse = await _dbContext.WarehouseMasters.FirstOrDefaultAsync((WarehouseMaster w) => w.Id == request.Id && !w.IsDeleted, ct);
		if (warehouse == null)
		{
			return Result<WarehouseSummaryDto>.Failure($"Almacén con ID {request.Id} no encontrado.");
		}
		warehouse.Name = request.Name.Trim();
		warehouse.WarehouseType = request.WarehouseType;
		warehouse.PhysicalAddress = request.PhysicalAddress.Trim();
		warehouse.IsActive = request.IsActive;
		warehouse.AllowsNegativeStock = request.AllowsNegativeStock;
		warehouse.RequiresDualSignOffForTransfers = request.RequiresDualSignOffForTransfers;
		warehouse.ManagerEmployeeId = request.ManagerEmployeeId;
		warehouse.ManagerEmployeeName = request.ManagerEmployeeName.Trim();
		warehouse.UpdatedAtUtc = DateTime.UtcNow;
		warehouse.UpdatedBy = "SYSTEM";
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(warehouse.CompanyId, "WarehouseMaster", warehouse.Id, "UPDATE", "Almacén " + warehouse.WarehouseCode + " actualizado.", "SYSTEM", ct);
		WarehouseSummaryDto dto = new WarehouseSummaryDto(warehouse.Id, warehouse.CompanyId, warehouse.WarehouseCode, warehouse.Name, warehouse.WarehouseType, warehouse.PhysicalAddress, warehouse.IsActive, warehouse.AllowsNegativeStock, warehouse.RequiresDualSignOffForTransfers, warehouse.ManagerEmployeeName);
		return Result<WarehouseSummaryDto>.Success(dto);
	}

	public async Task<Result<bool>> DeleteWarehouseAsync(long id, long companyId, string user, CancellationToken ct = default(CancellationToken))
	{
		WarehouseMaster? warehouse = await _dbContext.WarehouseMasters.FirstOrDefaultAsync((WarehouseMaster w) => w.Id == id && w.CompanyId == companyId && !w.IsDeleted, ct);
		if (warehouse == null)
		{
			return Result<bool>.Failure($"Almacén con ID {id} no encontrado.");
		}
		bool hasProducts = await _dbContext.WarehouseStockItems.AnyAsync((WarehouseStockItem s) => s.CompanyId == companyId && s.WarehouseStoreId == id && !s.IsDeleted, ct)
			|| await _dbContext.WarehouseMovementDocuments.AnyAsync((WarehouseMovementDocument m) => m.CompanyId == companyId && (m.SourceWarehouseId == id || m.TargetWarehouseId == id) && !m.IsDeleted, ct);
		if (hasProducts)
		{
			return Result<bool>.Failure("No se puede eliminar el almacen porque tiene productos relacionados.");
		}
		warehouse.IsDeleted = true;
		warehouse.DeletedAtUtc = DateTime.UtcNow;
		warehouse.DeletedBy = user;
		await LogAuditAsync(warehouse.CompanyId, "WarehouseMaster", warehouse.Id, "DELETE", $"Almacén {warehouse.WarehouseCode} eliminado lógicamente.", user, ct);
		await _dbContext.SaveChangesAsync(ct);
		return Result<bool>.Success(true);
	}

	private async Task LogAuditAsync(long companyId, string entityName, long entityId, string action, string details, string performedBy, CancellationToken ct)
	{
		string raw = $"{companyId}|{entityName}|{entityId}|{action}|{DateTime.UtcNow:O}|{performedBy}";
				string hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
		WarehouseAuditLog log = new WarehouseAuditLog
		{
			CompanyId = companyId,
			EntityName = entityName,
			EntityId = entityId,
			Action = action,
			Details = details,
			AuditHash = hash,
			TimestampUtc = DateTime.UtcNow,
			PerformedBy = performedBy
		};
		_dbContext.WarehouseAuditLogs.Add(log);
		await _dbContext.SaveChangesAsync(ct);
	}
}
