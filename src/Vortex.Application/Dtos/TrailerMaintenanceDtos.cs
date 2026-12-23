using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;



public record TowingEquipmentDto(int Id, int CompanyId, string EquipmentCode, TowingEquipmentType EquipmentType, string Brand, string ModelYear, string SerialNumber, string LicensePlate, string SctPermitNumber, int AxleCount, int TireCount, string SuspensionType, decimal MinimumTireTreadDepthMm, bool HasReeferUnit, ReeferBrandType ReeferBrand, string ReeferModel, string ReeferSerialNumber, int ReeferEngineHours, decimal TargetSetPointTemperatureCelsius, DateTime? LastReeferCalibrationDateUtc, int CurrentKilometers, int NextScheduledMaintenanceKm, int NextScheduledReeferServiceHours, DateTime? LastMaintenanceDateUtc, DateTime? LastInspectionDateUtc, string CurrentLocationYard, string OwnershipType, int? OwnerPartnerId, string? OwnerPartnerName, bool IsAvailableForDispatch, TowingEquipmentStatus Status, string SecurityDigitalSealSha256, DateTime CreatedAtUtc);



public record CreateTowingEquipmentRequest(string EquipmentCode, TowingEquipmentType EquipmentType, string Brand, string ModelYear, string SerialNumber, string LicensePlate, string SctPermitNumber, int AxleCount, int TireCount, string SuspensionType, decimal MinimumTireTreadDepthMm, bool HasReeferUnit, ReeferBrandType ReeferBrand, string ReeferModel, string ReeferSerialNumber, int ReeferEngineHours, decimal TargetSetPointTemperatureCelsius, int CurrentKilometers, string CurrentLocationYard, string OwnershipType, int? OwnerPartnerId, string? OwnerPartnerName);



public record UpdateTowingEquipmentRequest(int Id, string Brand, string ModelYear, string LicensePlate, string SctPermitNumber, int CurrentKilometers, int ReeferEngineHours, decimal TargetSetPointTemperatureCelsius, string CurrentLocationYard, bool IsAvailableForDispatch, TowingEquipmentStatus Status);



public record DollyCouplingAssignmentDto(int Id, int CompanyId, int DollyId, string DollyCode, int LeadTrailerId, string LeadTrailerCode, int TrailingTrailerId, string TrailingTrailerCode, int? AssignedTractorId, string? AssignedTractorCode, int? AssignedOperatorId, string? AssignedOperatorName, DateTime CouplingDateUtc, DateTime? DecouplingDateUtc, string YardLocation, bool FifthWheelPinLockVerified, bool SafetyChainsInspectionPassed, bool AirBrakeHoseInspectionPassed, bool ElectricalConnector7PinOk, bool IsActiveCoupling, string Notes, DateTime CreatedAtUtc);


public record CreateDollyCouplingRequest(int DollyId, int LeadTrailerId, int TrailingTrailerId, int? AssignedTractorId, string? AssignedTractorCode, int? AssignedOperatorId, string? AssignedOperatorName, string YardLocation, bool FifthWheelPinLockVerified, bool SafetyChainsInspectionPassed, bool AirBrakeHoseInspectionPassed, bool ElectricalConnector7PinOk, string Notes);


public record DecoupleDollyRequest(int CouplingId, string YardLocation, string Notes);



public record EquipmentMaintenanceOrderDto(int Id, int CompanyId, string Folio, int EquipmentId, string EquipmentCode, TowingEquipmentType EquipmentType, MaintenanceOrderType OrderType, string Priority, string WorkshopType, string WorkshopLocation, int? ExternalVendorId, string? ExternalVendorName, string? ExternalInvoiceNumber, int OdometerKmAtService, int ReeferEngineHoursAtService, DateTime ScheduledDateUtc, DateTime? ServiceStartDateUtc, DateTime? ServiceCompletionDateUtc, DateTime? PromisedDeliveryDateUtc, decimal EstimatedCostMxn, decimal ActualLaborCostMxn, decimal ActualSparePartsCostMxn, decimal ActualTiresCostMxn, decimal TotalActualCostMxn, string ReportedDefectDescription, string WorkPerformedSummary, string AssignedTechnicianName, string SupervisorApprovedBy, MaintenanceOrderStatus Status, string CertificationDigitalSealSha256, DateTime CreatedAtUtc, List<MaintenanceTaskItemDto>? Tasks);



public record CreateEquipmentMaintenanceOrderRequest(int EquipmentId, MaintenanceOrderType OrderType, string Priority, string WorkshopType, string WorkshopLocation, int? ExternalVendorId, string? ExternalVendorName, int OdometerKmAtService, int ReeferEngineHoursAtService, DateTime ScheduledDateUtc, DateTime? PromisedDeliveryDateUtc, decimal EstimatedCostMxn, string ReportedDefectDescription, string AssignedTechnicianName, string SupervisorApprovedBy);



public record UpdateEquipmentMaintenanceOrderStatusRequest(int OrderId, MaintenanceOrderStatus NewStatus, string WorkPerformedSummary, decimal ActualLaborCostMxn, decimal ActualSparePartsCostMxn, decimal ActualTiresCostMxn, string? ExternalInvoiceNumber);



public record MaintenanceTaskItemDto(int Id, int CompanyId, int MaintenanceOrderId, string TaskCode, string TaskName, string TaskCategory, bool IsPreventive, int StandardLaborMinutes, int ActualLaborMinutes, decimal CostLaborMxn, decimal CostPartsMxn, bool IsCompleted, string TechnicianNotes, DateTime CreatedAtUtc);


public record CreateMaintenanceTaskItemRequest(int MaintenanceOrderId, string TaskCode, string TaskName, string TaskCategory, bool IsPreventive, int StandardLaborMinutes, int ActualLaborMinutes, decimal CostLaborMxn, decimal CostPartsMxn, string TechnicianNotes);

public record CompleteTaskRequest(string? Notes = null);



public record ReeferTelemetryLogDto(int Id, int CompanyId, int EquipmentId, string EquipmentCode, DateTime ReadingTimestampUtc, decimal CurrentTemperatureCelsius, decimal SetPointTemperatureCelsius, decimal SupplyAirTemperatureCelsius, decimal ReturnAirTemperatureCelsius, decimal AmbientTemperatureCelsius, string OperatingMode, int EngineHoursTotal, decimal FuelLevelPercent, string? AlarmCode, bool IsTemperatureDeviationExceeded, decimal? GpsLatitude, decimal? GpsLongitude, DateTime CreatedAtUtc);


public record RecordReeferTelemetryRequest(int EquipmentId, decimal CurrentTemperatureCelsius, decimal SetPointTemperatureCelsius, decimal SupplyAirTemperatureCelsius, decimal ReturnAirTemperatureCelsius, decimal AmbientTemperatureCelsius, string OperatingMode, int EngineHoursTotal, decimal FuelLevelPercent, string? AlarmCode, decimal? GpsLatitude, decimal? GpsLongitude);



public record EquipmentInspectionRecordDto(int Id, int CompanyId, int EquipmentId, string EquipmentCode, string InspectionFolio, InspectionTypeCategory InspectionType, DateTime InspectionDateUtc, string InspectorName, string YardLocation, bool TiresConditionOk, decimal MinTreadDepthMeasuredMm, bool BrakesConditionOk, bool LightsElectricalOk, bool FloorAndRoofIntegrityOk, bool DoorsAndHingesOk, bool ReeferOperationOk, bool FifthWheelAndKingpinOk, bool Ctpat17PointSecurityPassed, int DefectsIdentifiedCount, bool CanDispatch, string Remarks, string DigitalSignatureSha256, DateTime CreatedAtUtc);



public record CreateEquipmentInspectionRequest(int EquipmentId, InspectionTypeCategory InspectionType, string InspectorName, string YardLocation, bool TiresConditionOk, decimal MinTreadDepthMeasuredMm, bool BrakesConditionOk, bool LightsElectricalOk, bool FloorAndRoofIntegrityOk, bool DoorsAndHingesOk, bool ReeferOperationOk, bool FifthWheelAndKingpinOk, bool Ctpat17PointSecurityPassed, int DefectsIdentifiedCount, string Remarks);



public record TrailerMaintenancePagedFilterRequest(int Page = 1, int PageSize = 50, string? SearchTerm = null, TowingEquipmentType? EquipmentType = null, TowingEquipmentStatus? Status = null, bool? HasReeferUnit = null, string? YardLocation = null);


public record TrailerMaintenanceKpisDto(int TotalTrailersAndDollys, int AvailableForDispatchCount, int InWorkshopCount, int ScheduledPreventiveCount, int ActiveFullCouplingsCount, int ReeferUnitsCount, int ActiveTemperatureAlarmsCount, decimal MaintenanceCompliancePercentage);


