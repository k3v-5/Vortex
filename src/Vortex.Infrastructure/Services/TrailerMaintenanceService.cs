using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TrailerMaintenanceService : ITrailerMaintenanceService
{
	private readonly VortexDbContext _dbContext;
	private readonly ITenantContext _tenantContext;
	private readonly ITenantPolicyProvider _policyProvider;
	private readonly ILogger<TrailerMaintenanceService> _logger;

	private int CurrentCompanyId => _tenantContext.CurrentCompanyId;
	private string CurrentUser => !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM";
	private ITrailerMaintenancePolicy CurrentPolicy => _policyProvider.GetPolicy<ITrailerMaintenancePolicy>(CurrentCompanyId != 0 ? CurrentCompanyId : TenantPolicyDefaults.StandardProfileId);

	public TrailerMaintenanceService(VortexDbContext dbContext, ITenantContext tenantContext, ITenantPolicyProvider policyProvider, ILogger<TrailerMaintenanceService> logger)
	{
		_dbContext = dbContext;
		_tenantContext = tenantContext;
		_policyProvider = policyProvider;
		_logger = logger;
	}

	public async Task<TrailerMaintenanceKpisDto> GetKpisAsync(CancellationToken ct = default(CancellationToken))
	{
		int total = await _dbContext.TowingEquipments.CountAsync(ct);
		int available = await _dbContext.TowingEquipments.CountAsync((TowingEquipment e) => e.IsAvailableForDispatch && (int)e.Status == 1, ct);
		int inWorkshop = await _dbContext.TowingEquipments.CountAsync((TowingEquipment e) => (int)e.Status == 3, ct);
		int scheduledPrev = await _dbContext.EquipmentMaintenanceOrders.CountAsync((EquipmentMaintenanceOrder o) => (int)o.OrderType == 1 && (int)o.Status == 1, ct);
		int activeCouplings = await _dbContext.DollyCouplingAssignments.CountAsync((DollyCouplingAssignment c) => c.IsActiveCoupling, ct);
		int reeferCount = await _dbContext.TowingEquipments.CountAsync((TowingEquipment e) => e.HasReeferUnit, ct);
		int alarmsCount = await _dbContext.ReeferTelemetryLogs.CountAsync((ReeferTelemetryLog l) => l.IsTemperatureDeviationExceeded, ct);
		decimal compliance = ((total > 0) ? Math.Round((decimal)available / (decimal)total * 100m, 2) : 100m);
		return new TrailerMaintenanceKpisDto(total, available, inWorkshop, scheduledPrev, activeCouplings, reeferCount, alarmsCount, compliance);
	}

	public async Task<PagedResult<TowingEquipmentDto>> GetPagedEquipmentsAsync(TrailerMaintenancePagedFilterRequest request, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<TowingEquipment> query = _dbContext.TowingEquipments.AsNoTracking().AsQueryable();
		if (!string.IsNullOrWhiteSpace(request.SearchTerm))
		{
			string term = request.SearchTerm.Trim().ToLower();
			query = query.Where((TowingEquipment e) => e.EquipmentCode.ToLower().Contains(term) || e.Brand.ToLower().Contains(term) || e.LicensePlate.ToLower().Contains(term) || e.CurrentLocationYard.ToLower().Contains(term));
		}
		if (request.EquipmentType.HasValue)
		{
			query = query.Where((TowingEquipment e) => (int)e.EquipmentType == (int)request.EquipmentType.Value);
		}
		if (request.Status.HasValue)
		{
			query = query.Where((TowingEquipment e) => (int)e.Status == (int)request.Status.Value);
		}
		if (request.HasReeferUnit.HasValue)
		{
			query = query.Where((TowingEquipment e) => e.HasReeferUnit == request.HasReeferUnit.Value);
		}
		if (!string.IsNullOrWhiteSpace(request.YardLocation))
		{
			query = query.Where((TowingEquipment e) => e.CurrentLocationYard.ToLower().Contains(request.YardLocation.Trim().ToLower()));
		}
		return new PagedResult<TowingEquipmentDto>(totalCount: await query.CountAsync(ct), items: await (from e in query.OrderBy((TowingEquipment e) => e.EquipmentCode).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize)
			select MapToDto(e)).ToListAsync(ct), pageIndex: request.Page, pageSize: request.PageSize);
	}

	public async Task<TowingEquipmentDto?> GetEquipmentByIdAsync(int id, CancellationToken ct = default(CancellationToken))
	{
		TowingEquipment? eq = await _dbContext.TowingEquipments.AsNoTracking().FirstOrDefaultAsync((TowingEquipment e) => e.Id == id, ct);
		return (eq == null) ? null : MapToDto(eq);
	}

	public async Task<TowingEquipmentDto> CreateEquipmentAsync(CreateTowingEquipmentRequest request, CancellationToken ct = default(CancellationToken))
	{
		var targetCompanyId = CurrentCompanyId != 0 ? CurrentCompanyId : TenantPolicyDefaults.StandardProfileId;
		var normalizedCode = request.EquipmentCode.Trim().ToUpperInvariant();
		var normalizedPlate = request.LicensePlate.Trim().ToUpperInvariant();
		var normalizedSerial = request.SerialNumber.Trim().ToUpperInvariant();

		if (await _dbContext.TowingEquipments.AnyAsync((TowingEquipment e) => e.EquipmentCode == normalizedCode, ct))
		{
			throw new InvalidOperationException($"El equipo con número económico '{request.EquipmentCode}' ya existe en la empresa.");
		}

		// Regla Canónica stp_Unidades_ValidaMismoVIN_v1:
		var existingBySerial = await _dbContext.TowingEquipments
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(e => e.CompanyId == targetCompanyId && e.SerialNumber == normalizedSerial, ct);

		if (existingBySerial != null)
		{
			if (existingBySerial.IsDeleted)
			{
				throw new InvalidOperationException($"Regla de Equipos (stp_Unidades_ValidaMismoVIN_v1): El equipo ID {existingBySerial.Id} ('{existingBySerial.EquipmentCode}') ya existe con ese número de serie pero se encuentra dado de baja. Debe reactivarlo.");
			}
			throw new InvalidOperationException($"Regla de Equipos (stp_Unidades_ValidaMismoVIN_v1): El número de serie '{request.SerialNumber}' ya existe registrado en el equipo ID: {existingBySerial.Id}.");
		}

		// Regla Canónica stp_ValidaPlacaSerieUnidad:
		var existingByPlate = await _dbContext.TowingEquipments
			.FirstOrDefaultAsync(e => e.LicensePlate == normalizedPlate, ct);

		if (existingByPlate != null)
		{
			throw new InvalidOperationException($"Regla de Equipos (stp_ValidaPlacaSerieUnidad): La Placa '{request.LicensePlate}' capturada ya se cuenta registrada en otro equipo (ID: {existingByPlate.Id}).");
		}

		ITrailerMaintenancePolicy policy = CurrentPolicy;
		TowingEquipment entity = new TowingEquipment
		{
			CompanyId = targetCompanyId,
			EquipmentCode = normalizedCode,
			EquipmentType = request.EquipmentType,
			Brand = request.Brand.Trim(),
			ModelYear = request.ModelYear.Trim(),
			SerialNumber = normalizedSerial,
			LicensePlate = normalizedPlate,
			SctPermitNumber = request.SctPermitNumber.Trim(),
			AxleCount = request.AxleCount,
			TireCount = request.TireCount,
			SuspensionType = request.SuspensionType.Trim(),
			MinimumTireTreadDepthMm = ((request.MinimumTireTreadDepthMm > 0m) ? request.MinimumTireTreadDepthMm : policy.MinimumTireTreadDepthMm),
			HasReeferUnit = request.HasReeferUnit,
			ReeferBrand = (request.HasReeferUnit ? request.ReeferBrand : ReeferBrandType.None),
			ReeferModel = (request.HasReeferUnit ? request.ReeferModel.Trim() : string.Empty),
			ReeferSerialNumber = (request.HasReeferUnit ? request.ReeferSerialNumber.Trim() : string.Empty),
			ReeferEngineHours = (request.HasReeferUnit ? request.ReeferEngineHours : 0),
			TargetSetPointTemperatureCelsius = request.TargetSetPointTemperatureCelsius,
			CurrentKilometers = request.CurrentKilometers,
			NextScheduledMaintenanceKm = request.CurrentKilometers + policy.PreventiveMaintenanceIntervalKm,
			NextScheduledReeferServiceHours = request.ReeferEngineHours + policy.ReeferServiceIntervalHours,
			CurrentLocationYard = request.CurrentLocationYard.Trim(),
			OwnershipType = request.OwnershipType.Trim(),
			OwnerPartnerId = request.OwnerPartnerId,
			OwnerPartnerName = request.OwnerPartnerName,
			IsAvailableForDispatch = true,
			Status = TowingEquipmentStatus.ActiveAvailable,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = CurrentUser
		};
		entity.SecurityDigitalSealSha256 = policy.GenerateMaintenanceCertificationSeal(entity, new EquipmentMaintenanceOrder
		{
			Folio = "INIT",
			OrderType = MaintenanceOrderType.PreventiveScheduled
		}, CurrentUser);
		_dbContext.TowingEquipments.Add(entity);
		await _dbContext.SaveChangesAsync(ct);
		_logger.LogInformation("Creado equipo de arrastre {Code} (ID: {Id}) para empresa {Company}", entity.EquipmentCode, entity.Id, targetCompanyId);
		return MapToDto(entity);
	}

	public async Task<TowingEquipmentDto> UpdateEquipmentAsync(UpdateTowingEquipmentRequest request, CancellationToken ct = default(CancellationToken))
	{
		TowingEquipment? entity = await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == request.Id, ct);
		if (entity == null)
		{
			throw new KeyNotFoundException($"Equipo con ID {request.Id} no encontrado.");
		}

		var normalizedPlate = request.LicensePlate.Trim().ToUpperInvariant();
		var existingByPlate = await _dbContext.TowingEquipments
			.FirstOrDefaultAsync(e => e.Id != request.Id && e.LicensePlate == normalizedPlate, ct);

		if (existingByPlate != null)
		{
			throw new InvalidOperationException($"Regla de Equipos (stp_ValidaPlacaSerieUnidad): La Placa '{request.LicensePlate}' capturada ya se cuenta registrada en otro equipo (ID: {existingByPlate.Id}).");
		}

		entity.Brand = request.Brand.Trim();
		entity.ModelYear = request.ModelYear.Trim();
		entity.LicensePlate = normalizedPlate;
		entity.SctPermitNumber = request.SctPermitNumber.Trim();
		entity.CurrentKilometers = request.CurrentKilometers;
		entity.ReeferEngineHours = request.ReeferEngineHours;
		entity.TargetSetPointTemperatureCelsius = request.TargetSetPointTemperatureCelsius;
		entity.CurrentLocationYard = request.CurrentLocationYard.Trim();
		entity.IsAvailableForDispatch = request.IsAvailableForDispatch;
		entity.Status = request.Status;
		entity.UpdatedAtUtc = DateTime.UtcNow;
		entity.UpdatedBy = CurrentUser;
		await _dbContext.SaveChangesAsync(ct);
		return MapToDto(entity);
	}

	public async Task<bool> DeleteEquipmentAsync(int id, CancellationToken ct = default(CancellationToken))
	{
		TowingEquipment? entity = await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == id, ct);
		if (entity == null)
		{
			return false;
		}

		// Invariante de seguridad operativa: Bloquear eliminación si el equipo está acoplado en un Dolly/Full activo
		var isCoupled = await _dbContext.DollyCouplingAssignments
			.AnyAsync(c => c.IsActiveCoupling && (c.DollyId == id || c.LeadTrailerId == id || c.TrailingTrailerId == id), ct);

		if (isCoupled)
		{
			throw new InvalidOperationException($"Regla de Equipos: No se puede eliminar el equipo '{entity.EquipmentCode}' porque se encuentra acoplado activamente en un Dolly/Full.");
		}

		// Invariante de seguridad operativa stp_ValidaUnidadEnViajes: Bloquear eliminación si está en un viaje activo en ruta
		var isInTransit = await _dbContext.TripDispatchAuthorizations
			.AnyAsync(d => (d.Trailer1Code == entity.EquipmentCode || d.Trailer2Code == entity.EquipmentCode) &&
						   d.Status == TripDispatchStatus.DespachadoEnRuta &&
						   !d.IsDeleted, ct);

		if (isInTransit)
		{
			throw new InvalidOperationException($"Regla de Equipos (stp_ValidaUnidadEnViajes): No se puede eliminar el equipo '{entity.EquipmentCode}', tiene bitácoras activas de viaje en ruta. Favor de revisar.");
		}

		entity.IsDeleted = true;
		entity.DeletedAtUtc = DateTime.UtcNow;
		entity.DeletedBy = CurrentUser;
		entity.IsAvailableForDispatch = false;
		entity.Status = TowingEquipmentStatus.Decommissioned;
		await _dbContext.SaveChangesAsync(ct);
		return true;
	}

	public async Task<TowingEquipmentDto> ReactivateEquipmentAsync(int id, CancellationToken ct = default(CancellationToken))
	{
		TowingEquipment? entity = await _dbContext.TowingEquipments
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(e => e.Id == id && (CurrentCompanyId == 0 || e.CompanyId == CurrentCompanyId), ct);

		if (entity == null)
		{
			throw new KeyNotFoundException($"Equipo con ID {id} no encontrado.");
		}

		if (!entity.IsDeleted)
		{
			throw new InvalidOperationException($"El equipo '{entity.EquipmentCode}' no se encuentra dado de baja.");
		}

		entity.IsDeleted = false;
		entity.DeletedAtUtc = null;
		entity.DeletedBy = null;
		entity.IsAvailableForDispatch = true;
		entity.Status = TowingEquipmentStatus.ActiveAvailable;
		entity.UpdatedAtUtc = DateTime.UtcNow;
		entity.UpdatedBy = CurrentUser;

		await _dbContext.SaveChangesAsync(ct);
		_logger.LogInformation("Equipo {Code} (ID {Id}) reactivado exitosamente.", entity.EquipmentCode, entity.Id);

		return MapToDto(entity);
	}

	public async Task<List<DollyCouplingAssignmentDto>> GetActiveCouplingsAsync(CancellationToken ct = default(CancellationToken))
	{
		return await (from c in _dbContext.DollyCouplingAssignments.AsNoTracking()
			where c.IsActiveCoupling
			orderby c.CouplingDateUtc descending
			select MapCouplingDto(c)).ToListAsync(ct);
	}

	public async Task<DollyCouplingAssignmentDto> CoupleDollyAsync(CreateDollyCouplingRequest request, CancellationToken ct = default(CancellationToken))
	{
		var targetCompanyId = CurrentCompanyId != 0 ? CurrentCompanyId : TenantPolicyDefaults.StandardProfileId;
		TowingEquipment dolly = (await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == request.DollyId, ct)) ?? throw new KeyNotFoundException($"Dolly con ID {request.DollyId} no encontrado.");
		TowingEquipment leadTrailer = (await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == request.LeadTrailerId, ct)) ?? throw new KeyNotFoundException($"Remolque Delantero {request.LeadTrailerId} no encontrado.");
		TowingEquipment trailingTrailer = (await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == request.TrailingTrailerId, ct)) ?? throw new KeyNotFoundException($"Remolque Trasero {request.TrailingTrailerId} no encontrado.");
		DollyCouplingAssignment coupling = new DollyCouplingAssignment
		{
			CompanyId = targetCompanyId,
			DollyId = dolly.Id,
			DollyCode = dolly.EquipmentCode,
			LeadTrailerId = leadTrailer.Id,
			LeadTrailerCode = leadTrailer.EquipmentCode,
			TrailingTrailerId = trailingTrailer.Id,
			TrailingTrailerCode = trailingTrailer.EquipmentCode,
			AssignedTractorId = request.AssignedTractorId,
			AssignedTractorCode = request.AssignedTractorCode,
			AssignedOperatorId = request.AssignedOperatorId,
			AssignedOperatorName = request.AssignedOperatorName,
			CouplingDateUtc = DateTime.UtcNow,
			YardLocation = request.YardLocation.Trim(),
			FifthWheelPinLockVerified = request.FifthWheelPinLockVerified,
			SafetyChainsInspectionPassed = request.SafetyChainsInspectionPassed,
			AirBrakeHoseInspectionPassed = request.AirBrakeHoseInspectionPassed,
			ElectricalConnector7PinOk = request.ElectricalConnector7PinOk,
			IsActiveCoupling = true,
			Notes = request.Notes.Trim(),
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = CurrentUser
		};
		_dbContext.DollyCouplingAssignments.Add(coupling);
		await _dbContext.SaveChangesAsync(ct);
		_logger.LogInformation("Acoplado Dolly {Dolly} con Lead {Lead} y Trailing {Trailing} en {Yard}", dolly.EquipmentCode, leadTrailer.EquipmentCode, trailingTrailer.EquipmentCode, request.YardLocation);
		return MapCouplingDto(coupling);
	}

	public async Task<DollyCouplingAssignmentDto> DecoupleDollyAsync(DecoupleDollyRequest request, CancellationToken ct = default(CancellationToken))
	{
		DollyCouplingAssignment coupling = (await _dbContext.DollyCouplingAssignments.FirstOrDefaultAsync((DollyCouplingAssignment c) => c.Id == request.CouplingId, ct)) ?? throw new KeyNotFoundException($"Acoplamiento con ID {request.CouplingId} no encontrado.");
		coupling.IsActiveCoupling = false;
		coupling.DecouplingDateUtc = DateTime.UtcNow;
		coupling.YardLocation = request.YardLocation.Trim();
		coupling.Notes = (string.IsNullOrWhiteSpace(coupling.Notes) ? ("Desacoplado: " + request.Notes) : (coupling.Notes + " | Desacoplado: " + request.Notes));
		coupling.UpdatedAtUtc = DateTime.UtcNow;
		coupling.UpdatedBy = CurrentUser;
		await _dbContext.SaveChangesAsync(ct);
		return MapCouplingDto(coupling);
	}

	private static TowingEquipmentDto MapToDto(TowingEquipment e)
	{
		return new TowingEquipmentDto(e.Id, e.CompanyId, e.EquipmentCode, e.EquipmentType, e.Brand, e.ModelYear, e.SerialNumber, e.LicensePlate, e.SctPermitNumber, e.AxleCount, e.TireCount, e.SuspensionType, e.MinimumTireTreadDepthMm, e.HasReeferUnit, e.ReeferBrand, e.ReeferModel, e.ReeferSerialNumber, e.ReeferEngineHours, e.TargetSetPointTemperatureCelsius, e.LastReeferCalibrationDateUtc, e.CurrentKilometers, e.NextScheduledMaintenanceKm, e.NextScheduledReeferServiceHours, e.LastMaintenanceDateUtc, e.LastInspectionDateUtc, e.CurrentLocationYard, e.OwnershipType, e.OwnerPartnerId, e.OwnerPartnerName, e.IsAvailableForDispatch, e.Status, e.SecurityDigitalSealSha256, e.CreatedAtUtc);
	}

	private static DollyCouplingAssignmentDto MapCouplingDto(DollyCouplingAssignment c)
	{
		return new DollyCouplingAssignmentDto(c.Id, c.CompanyId, c.DollyId, c.DollyCode, c.LeadTrailerId, c.LeadTrailerCode, c.TrailingTrailerId, c.TrailingTrailerCode, c.AssignedTractorId, c.AssignedTractorCode, c.AssignedOperatorId, c.AssignedOperatorName, c.CouplingDateUtc, c.DecouplingDateUtc, c.YardLocation, c.FifthWheelPinLockVerified, c.SafetyChainsInspectionPassed, c.AirBrakeHoseInspectionPassed, c.ElectricalConnector7PinOk, c.IsActiveCoupling, c.Notes, c.CreatedAtUtc);
	}
}
