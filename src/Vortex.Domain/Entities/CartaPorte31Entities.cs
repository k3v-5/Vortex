using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum CartaPorte31Status
{
    Borrador = 1,
    ValidadoListoTimbrar = 2,
    TimbradoSat = 3,
    ErrorTimbrado = 4,
    Cancelado = 5
}

public enum CartaPorteLocationType
{
    Origen = 1,
    DestinoIntermedio = 2,
    DestinoFinal = 3
}

public class CartaPorte31Comprobante : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public string Serie { get; set; } = "CP";
    public string Version { get; set; } = "3.1";
    public Guid IdCCP { get; set; } = Guid.NewGuid();
    public string TipoComprobante { get; set; } = "I"; 
    public int? AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerLegalName { get; set; } = string.Empty;
    public string OriginLocationCode { get; set; } = string.Empty;
    public string OriginLocationName { get; set; } = string.Empty;
    public string DestinationLocationCode { get; set; } = string.Empty;
    public string DestinationLocationName { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public decimal TotalWeightKg { get; set; }
    public decimal TotalGrossVehicleWeightKg { get; set; }
    public bool IsInternationalTransport { get; set; }
    public string? CustomsRegimeSat { get; set; }
    public bool HasReverseLogistics { get; set; }

    public int TractorUnitId { get; set; }
    public string TractorUnitCode { get; set; } = string.Empty;
    public string TractorLicensePlate { get; set; } = string.Empty;
    public string SctPermitNumber { get; set; } = string.Empty;
    public string SctPermitType { get; set; } = "TPAF01";
    public string VehicleConfigurationSat { get; set; } = "T3S2";

    public int? Trailer1Id { get; set; }
    public string? Trailer1Code { get; set; }
    public string? Trailer1LicensePlate { get; set; }
    public string? Trailer1SubtypeSat { get; set; }
    public int? Trailer2Id { get; set; }
    public string? Trailer2Code { get; set; }
    public string? Trailer2LicensePlate { get; set; }
    public string? Trailer2SubtypeSat { get; set; }

    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string DriverRfc { get; set; } = string.Empty;
    public string DriverFederalLicense { get; set; } = string.Empty;

    public string CivilLiabilityInsurer { get; set; } = string.Empty;
    public string CivilLiabilityPolicyNumber { get; set; } = string.Empty;
    public string? EnvironmentalInsurer { get; set; }
    public string? EnvironmentalPolicyNumber { get; set; }
    public string? CargoInsurer { get; set; }
    public string? CargoPolicyNumber { get; set; }

    public decimal Subtotal { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal VatRetentionPercentage { get; set; } = 4.0m;
    public decimal VatRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";

    public CartaPorte31Status Status { get; set; } = CartaPorte31Status.Borrador;
    public string? PacUuid { get; set; }
    public string? PacCertificateNumber { get; set; }
    public DateTime? PacStampedAtUtc { get; set; }
    public string? SatDigitalSeal { get; set; }
    public string? QrCodeData { get; set; }
    public string? PacErrorMessage { get; set; }
    public int StampingAttempts { get; set; }

    public string? CancellationReasonSat { get; set; }
    public string? CancellationReplacementUuid { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancelledByUser { get; set; }
    public string? CancellationAcknowledgementSha256 { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<CartaPorteLocationDetail> Locations { get; set; } = new();
    public List<CartaPorteHighwayStretch> HighwayStretches { get; set; } = new();
    public List<CartaPorteGoodItem> Goods { get; set; } = new();
}

public class CartaPorteLocationDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CartaPorteComprobanteId { get; set; }
    public CartaPorteLocationType LocationType { get; set; } = CartaPorteLocationType.Origen;
    public int SequenceNumber { get; set; }
    public string LocationIdSat { get; set; } = string.Empty; 
    public string LocationName { get; set; } = string.Empty;
    public string RfcRemitenteDestinatario { get; set; } = string.Empty;
    public string NombreRemitenteDestinatario { get; set; } = string.Empty;
    public DateTime ScheduledDateUtc { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Municipality { get; set; }
    public string? Colony { get; set; }
    public string StreetAddress { get; set; } = string.Empty;
    public decimal DistanceKmFromPrevious { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteHighwayStretch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CartaPorteComprobanteId { get; set; }
    public int StretchOrder { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public string DestinationLocationName { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public bool IsFederalJurisdiction { get; set; } = true;
    public string? HighwayCode { get; set; }
    public int EstimatedTravelTimeMinutes { get; set; }
    public bool IsHazardousMaterialRoute { get; set; }
    public bool IsCriticalSecurityRoute { get; set; }
    public bool HasTollBooths { get; set; }
    public int TollsCount { get; set; }
    public decimal ExpectedTollCostMxn { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteGoodItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CartaPorteComprobanteId { get; set; }
    public string SatProductServiceCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string SatUnitCode { get; set; } = "H87";
    public string UnitOfMeasure { get; set; } = "Piezas";
    public decimal WeightKg { get; set; }
    public decimal VolumeM3 { get; set; }
    public string PackagingTypeSat { get; set; } = "PX";
    public bool IsHazardousMaterial { get; set; }
    public string? HazMatCode { get; set; }
    public string? HazMatPackagingGroup { get; set; }
    public decimal EstimatedValueMxn { get; set; }
    public string? CustomsPedimentoNumber { get; set; }
    public string? SectorCofepris { get; set; }
    public string OriginLocationIdSat { get; set; } = "OR000001";
    public string DestinationLocationIdSat { get; set; } = "DE000001";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteCancellationLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CartaPorteComprobanteId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
    public string CancellationReasonCode { get; set; } = "02"; 
    public string? ReplacementUuid { get; set; }
    public string RequestedByUser { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string SatAcknowledgementHash { get; set; } = string.Empty;
    public string Status { get; set; } = "CANCELADO_SAT";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
