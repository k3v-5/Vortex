using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CfdiCartaPorteDocument : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string CcpVersion { get; set; } = "3.1"; 
    public string DocumentType { get; set; } = "Ingreso"; 
    public int? RelatedTripOrderId { get; set; }
    public string TripReferenceFolio { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string VehiclePlates { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string OperatorTaxId { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ClientTaxId { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public decimal TotalGrossWeightKg { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxIvaAmount { get; set; }
    public decimal TaxRetainedAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string StampingStatus { get; set; } = "BORRADOR"; 
    public string? SatFiscalUuid { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string? DigitalStampSat { get; set; }
    public string? DigitalStampEmisor { get; set; }
    public string? OriginalString { get; set; }
    public string? QrCodeUrl { get; set; }
    public string? PacProviderName { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<CartaPorteLocation> Locations { get; set; } = new();
    public List<CartaPorteMerchandise> Merchandises { get; set; } = new();
    public CartaPorteFederalTransport? FederalTransport { get; set; }
    public CartaPorteInsurance? Insurance { get; set; }
}

public class CartaPorteLocation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CartaPorteDocumentId { get; set; }
    public string LocationType { get; set; } = "ORIGEN"; 
    public int SequenceOrder { get; set; } = 1;
    public string LocationCodeIdSat { get; set; } = string.Empty; 
    public string TaxIdRfc { get; set; } = string.Empty;
    public string NameOrBusinessName { get; set; } = string.Empty;
    public DateTime EstimatedDateTimeUtc { get; set; }
    public decimal DistanceTraveledKm { get; set; }
    public string Street { get; set; } = string.Empty;
    public string ExteriorNumber { get; set; } = string.Empty;
    public string? InteriorNumber { get; set; }
    public string ColonyName { get; set; } = string.Empty;
    public string MunicipalityName { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty; 
    public string CountryCode { get; set; } = "MEX";
    public string PostalCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteMerchandise : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CartaPorteDocumentId { get; set; }
    public string SatProductCode { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string SatUnitCode { get; set; } = "KGM"; 
    public decimal WeightInKg { get; set; }
    public decimal DeclaredValueAmount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public bool IsHazardousMaterial { get; set; }
    public string? HazardousMaterialCode { get; set; } 
    public string? PackagingCode { get; set; } 
    public string? TariffFractionCode { get; set; } 
    public string? ForeignTradeUuid { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteFederalTransport : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CartaPorteDocumentId { get; set; }
    public string SctPermitType { get; set; } = "TPAF01"; 
    public string SctPermitNumber { get; set; } = string.Empty;
    public string VehicleConfigurationSat { get; set; } = "T3S2"; 
    public string LicensePlates { get; set; } = string.Empty;
    public int ModelYear { get; set; }
    public decimal GrossVehicleWeightTons { get; set; }
    public string? Trailer1SubtypeSat { get; set; } 
    public string? Trailer1Plates { get; set; }
    public string? Trailer2SubtypeSat { get; set; }
    public string? Trailer2Plates { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteTransportFigure : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CartaPorteDocumentId { get; set; }
    public string FigureTypeSat { get; set; } = "01"; 
    public string TaxIdRfc { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? DriverLicenseNumber { get; set; }
    public string? CountryCode { get; set; } = "MEX";
    public string? StateCode { get; set; }
    public string? PostalCode { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteInsurance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CartaPorteDocumentId { get; set; }
    public string CivilLiabilityInsurer { get; set; } = string.Empty;
    public string CivilLiabilityPolicyNumber { get; set; } = string.Empty;
    public string? EnvironmentalInsurer { get; set; }
    public string? EnvironmentalPolicyNumber { get; set; }
    public string? CargoInsurer { get; set; }
    public string? CargoPolicyNumber { get; set; }
    public decimal InsuranceCoverageAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CfdiCartaPorteCancellationLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CartaPorteDocumentId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string SatFiscalUuid { get; set; } = string.Empty;
    public string CancellationReasonCode { get; set; } = "02"; 
    public string? SubstitutionSatUuid { get; set; }
    public string RequestedByUserName { get; set; } = string.Empty;
    public string JustificationComments { get; set; } = string.Empty;
    public string SatCancellationStatus { get; set; } = "Cancelado";
    public string? SatAcknowledgmentXml { get; set; }
    public DateTime CancelledAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteInstructionLetter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string InstructionFolio { get; set; } = string.Empty;
    public int? RelatedCartaPorteId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string CommodityType { get; set; } = string.Empty;
    public string HandlingInstructions { get; set; } = string.Empty;
    public string TemperatureRangeRequirements { get; set; } = string.Empty;
    public string AuthorizedRouteCorridor { get; set; } = string.Empty;
    public bool RequiresArmedEscort { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TransitDamageRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DamageFolio { get; set; } = string.Empty;
    public int? RelatedCartaPorteId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string VehicleVin { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string RouteCorridor { get; set; } = string.Empty;
    public string DamageOriginCategory { get; set; } = "Tránsito"; 
    public string DamageCodeVw { get; set; } = string.Empty; 
    public string DamageDescription { get; set; } = string.Empty;
    public string SeverityLevel { get; set; } = "Menor"; 
    public decimal EstimatedRepairCost { get; set; }
    public string ClaimStatus { get; set; } = "En Investigación"; 
    public string? InsuranceClaimNumber { get; set; }
    public string ReportedByOperator { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime IncidentDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TransitDamageCatalogCode : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string DamageCode { get; set; } = string.Empty; 
    public string DamageAreaName { get; set; } = string.Empty; 
    public string DamageTypeName { get; set; } = string.Empty; 
    public string StandardSeverity { get; set; } = "Leve";
    public decimal StandardRepairHours { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
