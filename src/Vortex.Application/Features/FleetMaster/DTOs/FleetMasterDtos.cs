namespace Vortex.Application.Features.FleetMaster.DTOs;

public record UnitSummaryDto(
    int Id,
    int CompanyId,
    string EconomicNumber,
    string Vin,
    string Plate,
    string Brand,
    int ModelYear,
    string UnitType,
    string Status,
    string? CivilInsuranceCompany,
    string? CivilPolicyNumber,
    DateTime? CivilPolicyExpiryDate,
    int DaysUntilCivilInsuranceExpiry,
    decimal CurrentOdometerKm,
    DateTime CreatedAtUtc);

public record UnitSpecificationDto(
    string EngineBrand,
    string EngineModel,
    string EngineSerialNumber,
    string TransmissionType,
    string DifferentialRatio,
    string SuspensionType,
    decimal FuelTankCapacityLiters,
    decimal GrossVehicleWeightKg,
    string TireSize,
    string SctVehicleConfiguration);

public record UnitInsuranceDto(
    string CivilInsuranceCompany,
    string CivilPolicyNumber,
    DateTime? CivilPolicyExpiryDate,
    string CargoInsuranceCompany,
    string CargoPolicyNumber,
    DateTime? CargoPolicyExpiryDate,
    string EnvironmentalInsuranceCompany,
    string EnvironmentalPolicyNumber,
    DateTime? EnvironmentalPolicyExpiryDate,
    decimal AnnualInsurancePremium,
    bool IsCivilValid,
    bool IsCargoValid,
    bool IsEnvironmentalValid);

public record UnitSctInspectionDto(
    string SctPermitType,
    string SctPermitNumber,
    DateTime? MechanicalInspectionDate,
    DateTime? MechanicalInspectionExpiryDate,
    DateTime? EnvironmentalInspectionDate,
    DateTime? EnvironmentalInspectionExpiryDate,
    DateTime? CirculationCardExpiryDate,
    bool IsMechanicalValid,
    bool IsEnvironmentalValid);

public record UnitTelemetryDto(
    string GpsProvider,
    string GpsDeviceId,
    decimal CurrentOdometerKm,
    decimal MaintenanceOdometerKm,
    decimal LastLatitude,
    decimal LastLongitude,
    DateTime? LastPingAtUtc,
    decimal FuelEfficiencyKmPerLiter);

public record UnitDetailDto(
    int Id,
    int CompanyId,
    string EconomicNumber,
    string Vin,
    string Plate,
    string Brand,
    int ModelYear,
    string UnitType,
    string Status,
    UnitSpecificationDto? Specification,
    UnitInsuranceDto? Insurance,
    UnitSctInspectionDto? SctInspection,
    UnitTelemetryDto? Telemetry,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateUnitRequest(
    int CompanyId,
    string EconomicNumber,
    string Vin,
    string Plate,
    string Brand,
    int ModelYear,
    string UnitType = "TRACTOCAMION",
    string Status = "DISPONIBLE",

    string? EngineBrand = "CUMMINS",
    string? EngineModel = "ISX15",
    string? SctVehicleConfiguration = "T3S2",
    decimal GrossVehicleWeightKg = 48500m,

    string? CivilInsuranceCompany = "QUALITAS",
    string? CivilPolicyNumber = "POL-CIV-001",
    DateTime? CivilPolicyExpiryDate = null,
    string? CargoInsuranceCompany = "GNP",
    string? CargoPolicyNumber = null,
    DateTime? CargoPolicyExpiryDate = null,
    string? EnvironmentalInsuranceCompany = "CHUBB",
    string? EnvironmentalPolicyNumber = null,
    DateTime? EnvironmentalPolicyExpiryDate = null,

    string? SctPermitNumber = "SCT-102938",
    DateTime? MechanicalInspectionExpiryDate = null,

    string? GpsProvider = "OMNITRACS",
    string? GpsDeviceId = null,
    decimal CurrentOdometerKm = 0m);

public record UpdateUnitRequest(
    string Plate,
    string Brand,
    int ModelYear,
    string Status,
    decimal CurrentOdometerKm);

public record UnitTripReadinessDto(
    int UnitId,
    string EconomicNumber,
    bool IsReady,
    string Message,
    IReadOnlyList<string> Issues);

public record InsuranceAlertDto(
    int UnitId,
    string EconomicNumber,
    string Plate,
    string UnitType,
    string InsuranceType, 
    string PolicyOrPermitNumber,
    DateTime? ExpiryDate,
    int DaysUntilExpiry,
    string Severity); 

public record CompanySummaryDto(
    int Id,
    string BusinessName,
    string TradeName,
    string Rfc,
    string CompanyCode,
    string TaxRegime,
    bool HasCsdInstalled,
    int DaysUntilCertificateExpiry,
    bool IsActive,
    DateTime CreatedAtUtc,
    bool IsDemo = false,
    string EnvironmentType = "Production");

public record CompanyTaxProfileDto(
    string TaxRegime,
    string FiscalStreet,
    string ExteriorNumber,
    string? InteriorNumber,
    string Colony,
    string Municipality,
    string State,
    string PostalCode,
    string Country,
    string? ImssEmployerRegistration,
    string? CanacarRegistrationNumber,
    string? SctGeneralPermitNumber);

public record CompanyDigitalCertificateDto(
    string CertificateNumber,
    DateTime? CertificateExpirationDateUtc,
    bool HasCsdInstalled,
    int DaysUntilCertificateExpiry,
    bool IsCertificateValid);

public record CompanyBillingConfigDto(
    string InvoiceSeries,
    string CartaPorteSeries,
    int NextInvoiceFolio,
    int NextCartaPorteFolio,
    string DefaultCurrency,
    string CfdiVersion,
    string CartaPorteVersion,
    string PrimaryContactEmail,
    string PrimaryContactPhone,
    string TollSystemProvider);

public record CompanyDetailDto(
    int Id,
    string BusinessName,
    string TradeName,
    string Rfc,
    string CompanyCode,
    bool IsActive,
    CompanyTaxProfileDto? TaxProfile,
    CompanyDigitalCertificateDto? DigitalCertificate,
    CompanyBillingConfigDto? BillingConfig,
    DateTime CreatedAtUtc,
    string CreatedBy,
    bool IsDemo = false,
    string EnvironmentType = "Production");

public record CreateCompanyRequest(
    string BusinessName,
    string TradeName,
    string Rfc,
    string CompanyCode,
    string TaxRegime = "601",
    string FiscalStreet = "Av. de los Transportistas",
    string ExteriorNumber = "1000",
    string PostalCode = "64000",
    string Municipality = "Monterrey",
    string State = "Nuevo León",
    string SctGeneralPermitNumber = "SCT-FED-0099",
    string InvoiceSeries = "A",
    string CartaPorteSeries = "CP",
    string PrimaryContactEmail = "facturacion@empresa.com",
    string PrimaryContactPhone = "8181234567",
    DateTime? CertificateExpirationDate = null,
    bool IsDemo = false,
    string EnvironmentType = "Production");

public record UpdateCompanyRequest(
    string BusinessName,
    string TradeName,
    string PrimaryContactEmail,
    string PrimaryContactPhone,
    bool IsActive,
    bool IsDemo = false,
    string EnvironmentType = "Production");

public record CompanyComplianceDto(
    int CompanyId,
    string BusinessName,
    bool IsCompliant,
    string Message,
    IReadOnlyList<string> Issues);

public record VehicleOdometerInfoDto(
    int UnitId,
    string EconomicNumber,
    string AssetType,
    decimal MaintenanceOdometerKm,
    decimal CurrentOdometerKm,
    DateTime? LastCaptureDateUtc,
    decimal DifferenceKm);

public record UpdateVehicleOdometerRequest(
    int UnitId,
    decimal NewOdometerKm,
    DateTime? CaptureDateUtc = null,
    bool ApplyToPreventiveMaintenance = false,
    string? Comments = null);

public record VehicleOdometerUpdateResultDto(
    int UnitId,
    string EconomicNumber,
    decimal PreviousOdometerKm,
    decimal NewOdometerKm,
    decimal DifferenceKm,
    DateTime CaptureDateUtc,
    bool PreventiveMaintenanceUpdated,
    string Message);
